using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;

namespace BetterDiscordAutoRepair
{
    public static class ShortcutManager
    {
        public static IList<string> GetStandardPaths(ChannelDefinition channel)
        {
            string programs = Environment.GetFolderPath(Environment.SpecialFolder.Programs);
            string desktop = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
            var paths = new List<string>
            {
                Path.Combine(programs, channel.ShortcutName + ".lnk"),
                Path.Combine(programs, "Discord Inc", channel.ShortcutName + ".lnk"),
                GetTaskbarShortcutPath(channel)
            };

            // Discord/Squirrel owns the standard taskbar name and may replace it after an update.
            // Keep repairing existing Start Menu/Desktop entries, but use our own stable taskbar name.
            string[] roots = { programs, Path.Combine(programs, "Discord Inc"), desktop };
            foreach (string root in roots)
                foreach (string existing in FindExistingChannelShortcuts(root, channel.ShortcutName))
                    AddUniquePath(paths, existing);
            return paths;
        }

        public static string GetTaskbarShortcutFileName(ChannelDefinition channel)
        {
            return channel.ShortcutName + " (BetterDiscord Auto Repair).lnk";
        }

        public static string GetTaskbarShortcutPath(ChannelDefinition channel)
        {
            string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            string taskbar = Path.Combine(appData, "Microsoft", "Internet Explorer", "Quick Launch", "User Pinned", "TaskBar");
            return Path.Combine(taskbar, GetTaskbarShortcutFileName(channel));
        }

        public static IList<string> FindExistingChannelShortcuts(string directory, string shortcutName)
        {
            var matches = new List<string>();
            if (string.IsNullOrWhiteSpace(directory) || string.IsNullOrWhiteSpace(shortcutName) || !Directory.Exists(directory)) return matches;

            foreach (string path in Directory.GetFiles(directory, "*.lnk", SearchOption.TopDirectoryOnly))
            {
                string name = Path.GetFileNameWithoutExtension(path);
                if (string.Equals(name, shortcutName, StringComparison.OrdinalIgnoreCase))
                {
                    matches.Add(path);
                    continue;
                }

                string prefix = shortcutName + " (";
                if (!name.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) || !name.EndsWith(")", StringComparison.Ordinal)) continue;
                string number = name.Substring(prefix.Length, name.Length - prefix.Length - 1);
                int duplicateIndex;
                if (int.TryParse(number, out duplicateIndex) && duplicateIndex > 0) matches.Add(path);
            }
            return matches;
        }

        private static void AddUniquePath(IList<string> paths, string candidate)
        {
            foreach (string path in paths)
                if (string.Equals(path, candidate, StringComparison.OrdinalIgnoreCase)) return;
            paths.Add(candidate);
        }

        public static int Configure(ChannelDefinition channel, string launcherPath, string discordRoot, AppLogger logger)
        {
            int configured = 0;
            string icon = Path.Combine(discordRoot, "app.ico");
            if (!File.Exists(icon)) icon = launcherPath;
            foreach (string path in GetStandardPaths(channel))
            {
                try
                {
                    CreateAtomic(path, launcherPath, "--channel " + channel.Id, icon);
                    configured++;
                }
                catch (Exception ex)
                {
                    logger.Write("SHORTCUT_FAILED", Path.GetFileName(path) + ": " + ex.Message);
                }
            }
            logger.Write("SHORTCUTS", configured + " shortcut(s) configured for " + channel.Id + ".");
            return configured;
        }

        private static void CreateAtomic(string shortcutPath, string launcherPath, string arguments, string iconPath)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(shortcutPath));
            string temporary = shortcutPath + ".bdarl.tmp.lnk";
            object shell = null;
            object shortcut = null;
            try
            {
                Type shellType = Type.GetTypeFromProgID("WScript.Shell", true);
                shell = Activator.CreateInstance(shellType);
                shortcut = shellType.InvokeMember("CreateShortcut", BindingFlags.InvokeMethod, null, shell, new object[] { temporary });
                Type shortcutType = shortcut.GetType();
                shortcutType.InvokeMember("TargetPath", BindingFlags.SetProperty, null, shortcut, new object[] { launcherPath });
                shortcutType.InvokeMember("Arguments", BindingFlags.SetProperty, null, shortcut, new object[] { arguments });
                shortcutType.InvokeMember("WorkingDirectory", BindingFlags.SetProperty, null, shortcut, new object[] { Path.GetDirectoryName(launcherPath) });
                shortcutType.InvokeMember("IconLocation", BindingFlags.SetProperty, null, shortcut, new object[] { iconPath + ",0" });
                shortcutType.InvokeMember("Save", BindingFlags.InvokeMethod, null, shortcut, null);
            }
            finally
            {
                if (shortcut != null && Marshal.IsComObject(shortcut)) Marshal.FinalReleaseComObject(shortcut);
                if (shell != null && Marshal.IsComObject(shell)) Marshal.FinalReleaseComObject(shell);
            }

            if (File.Exists(shortcutPath))
            {
                string backup = shortcutPath + ".bdarl.replace";
                try { File.Replace(temporary, shortcutPath, backup, true); }
                finally { if (File.Exists(backup)) File.Delete(backup); }
            }
            else File.Move(temporary, shortcutPath);
        }
    }
}
