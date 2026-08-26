using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace BetterDiscordAutoRepair
{
    internal static class Program
    {
        private const int ObservationTimeoutMilliseconds = 60000;
        private const int RepairTimeoutMilliseconds = 180000;
        private static readonly string LocalAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        private static readonly string RoamingAppData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        private static readonly string DataRoot = Path.Combine(LocalAppData, "BetterDiscordAutoRepairLauncher");
        private static readonly string InstallRoot = Path.Combine(LocalAppData, "Programs", "BetterDiscordAutoRepairLauncher");
        private static readonly string BetterDiscordAsar = Path.Combine(RoamingAppData, "BetterDiscord", "data", "betterdiscord.asar");

        [STAThread]
        private static int Main(string[] args)
        {
            ChannelDefinition channel;
            try { channel = ParseChannel(args); }
            catch (Exception ex) { ShowError("BAD_CHANNEL", ex.Message); return 64; }

            string channelData = Path.Combine(DataRoot, channel.Id);
            var logger = new AppLogger(Path.Combine(channelData, "launcher.log"));
            try
            {
                if (HasArg(args, "--version"))
                {
                    Console.WriteLine(Assembly.GetExecutingAssembly().GetName().Version.ToString());
                    return 0;
                }

                string discordRoot = FindDiscordRoot(channel);
                if (HasArg(args, "--configure-shortcuts"))
                {
                    if (discordRoot == null) throw new DirectoryNotFoundException(channel.DisplayName + " is not installed.");
                    return ShortcutManager.Configure(channel, CurrentExecutable(), discordRoot, logger) > 0 ? 0 : 5;
                }

                string resultPath = ArgValue(args, "--self-test") ?? ArgValue(args, "--diagnose");
                if (resultPath != null) return WriteDiagnostics(channel, discordRoot, resultPath, logger);

                bool ownsMutex;
                using (var mutex = new Mutex(true, "Local\\BetterDiscordAutoRepairLauncher-" + channel.Id, out ownsMutex))
                {
                    if (!ownsMutex) return 0;
                    return RunLauncher(channel, discordRoot, channelData, logger);
                }
            }
            catch (Exception ex)
            {
                logger.Write("FATAL", ex.GetType().Name + ": " + ex.Message);
                ShowError("FATAL", "Discord could not be started through the launcher.\n\n" + ex.Message);
                return 1;
            }
        }

        private static int RunLauncher(ChannelDefinition channel, string discordRoot, string channelData, AppLogger logger)
        {
            if (discordRoot == null) throw new DirectoryNotFoundException(channel.DisplayName + " installation was not found.");
            string updatePath = Path.Combine(discordRoot, "Update.exe");
            if (!File.Exists(updatePath)) throw new FileNotFoundException("Discord Update.exe was not found.", updatePath);

            bool userSessionWasRunning = IsRunning(channel);
            DiscordInstall before = Inspect(channel, discordRoot);
            logger.Write("START", "channel=" + channel.Id + "; running=" + userSessionWasRunning + "; before=" + VersionOf(before));

            StartDiscord(updatePath, channel.ExecutableName);
            DiscordInstall current = ObserveInstall(channel, discordRoot, userSessionWasRunning ? 4000 : ObservationTimeoutMilliseconds);
            var stateStore = new StateStore(Path.Combine(channelData, "state.json"));
            RepairState state = stateStore.Read();
            bool healthy = current != null && InjectionInspector.IsHealthy(current.IndexPath, BetterDiscordAsar);
            bool coolingDown = current != null && !RetryGuard.CanAttempt(state, current.VersionText, DateTime.UtcNow);
            RepairDecision decision = RepairPlanner.Decide(userSessionWasRunning, current != null, healthy, false, state.ConsecutiveFailures, coolingDown);
            logger.Write("DECISION", decision + "; after=" + VersionOf(current));

            try
            {
                if (decision == RepairDecision.AlreadyHealthy)
                {
                    stateStore.MarkSuccess(current.VersionText);
                    return 0;
                }
                if (decision == RepairDecision.WaitForInstall)
                {
                    ShowError("DISCORD_NOT_READY", "Discord started, but its active installation could not be verified. Try the shortcut again after Discord finishes updating.");
                    return 3;
                }
                if (decision == RepairDecision.DeferWithoutInterrupting)
                {
                    ShowError("REPAIR_DEFERRED", "BetterDiscord is missing, but Discord was already open. Your session was not interrupted. Close Discord completely, then open it from this shortcut once.");
                    return 10;
                }
                if (decision == RepairDecision.BlockedByRetryGuard)
                {
                    ShowError("RETRY_GUARD", "Automatic repair was paused after repeated failures. It will try again after the cooldown. See the local log for details.");
                    return 20;
                }

                return RepairOnce(channel, discordRoot, current, stateStore, logger);
            }
            finally
            {
                ShortcutManager.Configure(channel, CurrentExecutable(), discordRoot, logger);
            }
        }

        private static int RepairOnce(ChannelDefinition channel, string discordRoot, DiscordInstall current, StateStore stateStore, AppLogger logger)
        {
            if (!RetryGuard.CanAttempt(stateStore.Read(), current.VersionText, DateTime.UtcNow)) return 20;
            string bdCli = BdCliLocator.Find(LocalAppData);
            if (bdCli == null)
            {
                stateStore.MarkFailure(current.VersionText, "BDCLI_NOT_FOUND");
                logger.Write("BDCLI_NOT_FOUND", "Official BetterDiscord CLI was not found.");
                ShowError("BDCLI_NOT_FOUND", "The official BetterDiscord CLI is missing. Install it with: winget install betterdiscord.cli");
                return 21;
            }

            logger.Write("REPAIR_START", "version=" + current.VersionText + "; bdcli=" + Path.GetFileName(bdCli));
            using (AsarBackup backup = AsarBackup.Create(BetterDiscordAsar))
            {
                ProcessResult result = HiddenProcess.Run(bdCli, "--silent install --channel " + channel.Id, RepairTimeoutMilliseconds);
                DiscordInstall repaired = ObserveInstall(channel, discordRoot, 30000) ?? Inspect(channel, discordRoot);
                bool healthy = repaired != null && InjectionInspector.IsHealthy(repaired.IndexPath, BetterDiscordAsar);
                if (healthy)
                {
                    backup.KeepNewFile();
                    stateStore.MarkSuccess(repaired.VersionText);
                    logger.Write(result.ExitCode == 0 ? "REPAIR_OK" : "REPAIR_PARTIAL", "Injection verified; bdcli exit=" + result.ExitCode + ".");
                    return 0;
                }

                string errorCode = result.TimedOut ? "BDCLI_TIMEOUT" : "BDCLI_EXIT_" + result.ExitCode;
                stateStore.MarkFailure(current.VersionText, errorCode);
                logger.Write("REPAIR_FAILED", errorCode + "; stderr=" + result.StandardError.Trim());
                ShowError(errorCode, "BetterDiscord repair could not be verified. Discord itself can still be used normally. See the local log for details.");
                return 22;
            }
        }

        private static DiscordInstall ObserveInstall(ChannelDefinition channel, string root, int timeoutMilliseconds)
        {
            Stopwatch timer = Stopwatch.StartNew();
            string lastSignature = null;
            int stableSamples = 0;
            while (timer.ElapsedMilliseconds < timeoutMilliseconds)
            {
                DiscordInstall install = Inspect(channel, root);
                bool running = IsRunning(channel);
                string signature = install == null ? string.Empty : install.VersionText + "|" + install.CorePath;
                if (running && signature.Length > 0 && string.Equals(signature, lastSignature, StringComparison.OrdinalIgnoreCase)) stableSamples++;
                else stableSamples = 0;
                lastSignature = signature;
                if (running && stableSamples >= 10) return install;
                Thread.Sleep(500);
            }
            return Inspect(channel, root);
        }

        private static DiscordInstall Inspect(ChannelDefinition channel, string root)
        {
            return DiscordInstallInspector.FindBest(root, channel.ExecutableName, ActiveExecutablePath(channel, root));
        }

        private static string ActiveExecutablePath(ChannelDefinition channel, string root)
        {
            string fullRoot = Path.GetFullPath(root).TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
            foreach (Process process in Process.GetProcessesByName(channel.ProcessName))
            {
                try
                {
                    string path = process.MainModule.FileName;
                    if (path.StartsWith(fullRoot, StringComparison.OrdinalIgnoreCase)) return path;
                }
                catch { }
                finally { process.Dispose(); }
            }
            return null;
        }

        private static bool IsRunning(ChannelDefinition channel)
        {
            Process[] processes = Process.GetProcessesByName(channel.ProcessName);
            foreach (Process process in processes) process.Dispose();
            return processes.Length > 0;
        }

        private static void StartDiscord(string updatePath, string executableName)
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = updatePath,
                Arguments = "--processStart " + executableName,
                UseShellExecute = false,
                CreateNoWindow = true,
                WindowStyle = ProcessWindowStyle.Hidden
            });
        }

        private static int WriteDiagnostics(ChannelDefinition channel, string discordRoot, string resultPath, AppLogger logger)
        {
            DiscordInstall install = discordRoot == null ? null : Inspect(channel, discordRoot);
            string bdCli = BdCliLocator.Find(LocalAppData);
            bool healthy = install != null && InjectionInspector.IsHealthy(install.IndexPath, BetterDiscordAsar);
            var lines = new[]
            {
                "LauncherVersion=" + Assembly.GetExecutingAssembly().GetName().Version,
                "Channel=" + channel.Id,
                "DiscordInstalled=" + (discordRoot != null),
                "DiscordVersion=" + VersionOf(install),
                "DiscordRunning=" + IsRunning(channel),
                "BdCliAvailable=" + (bdCli != null),
                "BetterDiscordAsarAvailable=" + (File.Exists(BetterDiscordAsar) && new FileInfo(BetterDiscordAsar).Length > 0),
                "InjectionHealthy=" + healthy,
                "BackgroundServiceUsed=False",
                "ScheduledTaskUsed=False",
                "PluginsOrThemesModified=False"
            };
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(resultPath)));
            File.WriteAllLines(resultPath, lines, new UTF8Encoding(false));
            logger.Write("DIAGNOSTICS", "Diagnostic report written.");
            return discordRoot != null && bdCli != null && install != null ? 0 : 2;
        }

        private static ChannelDefinition ParseChannel(string[] args)
        {
            return ChannelDefinition.Parse(ArgValue(args, "--channel") ?? "stable");
        }

        private static bool HasArg(string[] args, string name)
        {
            return args.Any(arg => string.Equals(arg, name, StringComparison.OrdinalIgnoreCase));
        }

        private static string ArgValue(string[] args, string name)
        {
            for (int i = 0; i < args.Length; i++)
                if (string.Equals(args[i], name, StringComparison.OrdinalIgnoreCase) && i + 1 < args.Length) return args[i + 1];
            return null;
        }

        private static string FindDiscordRoot(ChannelDefinition channel)
        {
            string programData = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData);
            return channel.CandidateRoots(LocalAppData, programData, Environment.UserName)
                .FirstOrDefault(root => File.Exists(Path.Combine(root, "Update.exe")));
        }

        private static string CurrentExecutable()
        {
            return Process.GetCurrentProcess().MainModule.FileName;
        }

        private static string VersionOf(DiscordInstall install)
        {
            return install == null ? "not-found" : install.VersionText;
        }

        private static void ShowError(string code, string message)
        {
            MessageBox.Show(message + "\n\nError code: " + code, "BetterDiscord Auto Repair Launcher", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
