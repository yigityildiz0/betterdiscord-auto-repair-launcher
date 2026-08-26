using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Json;
using System.Security.Cryptography;
using System.Text;
using System.Threading;

namespace BetterDiscordAutoRepair
{
    public sealed class AppLogger
    {
        private readonly string _path;
        private readonly object _gate = new object();

        public AppLogger(string path) { _path = path; }

        public void Write(string eventCode, string message)
        {
            try
            {
                lock (_gate)
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(_path));
                    RotateIfNeeded();
                    string safe = Privacy.Redact(message, Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), Environment.UserName);
                    File.AppendAllText(_path, DateTime.UtcNow.ToString("o") + " [" + eventCode + "] " + safe + Environment.NewLine, new UTF8Encoding(false));
                }
            }
            catch { }
        }

        private void RotateIfNeeded()
        {
            if (!File.Exists(_path) || new FileInfo(_path).Length < 1024 * 1024) return;
            string oldest = _path + ".2";
            if (File.Exists(oldest)) File.Delete(oldest);
            string previous = _path + ".1";
            if (File.Exists(previous)) File.Move(previous, oldest);
            File.Move(_path, previous);
        }
    }

    public sealed class StateStore
    {
        private readonly string _path;
        public StateStore(string path) { _path = path; }

        public RepairState Read()
        {
            try
            {
                if (!File.Exists(_path)) return NewState();
                using (FileStream stream = File.OpenRead(_path))
                {
                    var serializer = new DataContractJsonSerializer(typeof(RepairState));
                    return (RepairState)serializer.ReadObject(stream) ?? NewState();
                }
            }
            catch
            {
                return new RepairState { Version = "<corrupt>", ConsecutiveFailures = RetryGuard.MaximumFailures, LastAttemptUtc = DateTime.UtcNow, LastErrorCode = "STATE_CORRUPT" };
            }
        }

        public void Write(RepairState state)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_path));
            string temporary = _path + ".tmp-" + Guid.NewGuid().ToString("N");
            try
            {
                using (FileStream stream = File.Create(temporary))
                {
                    var serializer = new DataContractJsonSerializer(typeof(RepairState));
                    serializer.WriteObject(stream, state);
                    stream.Flush(true);
                }
                if (File.Exists(_path)) File.Replace(temporary, _path, _path + ".backup", true);
                else File.Move(temporary, _path);
            }
            finally
            {
                if (File.Exists(temporary)) File.Delete(temporary);
            }
        }

        public void MarkSuccess(string version)
        {
            Write(new RepairState { Version = version ?? string.Empty, ConsecutiveFailures = 0, LastAttemptUtc = DateTime.UtcNow, LastErrorCode = string.Empty });
        }

        public void MarkFailure(string version, string errorCode)
        {
            RepairState current = Read();
            int failures = string.Equals(current.Version, version, StringComparison.OrdinalIgnoreCase) ? current.ConsecutiveFailures + 1 : 1;
            Write(new RepairState { Version = version ?? string.Empty, ConsecutiveFailures = failures, LastAttemptUtc = DateTime.UtcNow, LastErrorCode = errorCode ?? "UNKNOWN" });
        }

        private static RepairState NewState()
        {
            return new RepairState { Version = string.Empty, ConsecutiveFailures = 0, LastAttemptUtc = DateTime.MinValue, LastErrorCode = string.Empty };
        }
    }

    public sealed class ProcessResult
    {
        public int ExitCode { get; set; }
        public bool TimedOut { get; set; }
        public string StandardOutput { get; set; }
        public string StandardError { get; set; }
    }

    public static class HiddenProcess
    {
        public static ProcessResult Run(string fileName, string arguments, int timeoutMilliseconds)
        {
            var output = new StringBuilder();
            var error = new StringBuilder();
            using (var process = new Process())
            {
                process.StartInfo = new ProcessStartInfo
                {
                    FileName = fileName,
                    Arguments = arguments,
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    WindowStyle = ProcessWindowStyle.Hidden,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true
                };
                process.OutputDataReceived += delegate(object sender, DataReceivedEventArgs e) { if (e.Data != null && output.Length < 16384) output.AppendLine(e.Data); };
                process.ErrorDataReceived += delegate(object sender, DataReceivedEventArgs e) { if (e.Data != null && error.Length < 16384) error.AppendLine(e.Data); };
                process.Start();
                process.BeginOutputReadLine();
                process.BeginErrorReadLine();
                bool exited = process.WaitForExit(timeoutMilliseconds);
                if (!exited)
                {
                    try { process.Kill(); process.WaitForExit(5000); } catch { }
                    return new ProcessResult { ExitCode = -1, TimedOut = true, StandardOutput = output.ToString(), StandardError = error.ToString() };
                }
                process.WaitForExit();
                return new ProcessResult { ExitCode = process.ExitCode, TimedOut = false, StandardOutput = output.ToString(), StandardError = error.ToString() };
            }
        }
    }

    public static class BdCliLocator
    {
        public static string Find(string localAppData)
        {
            var candidates = new List<string>();
            string explicitPath = Environment.GetEnvironmentVariable("BDARL_BDCLI");
            if (!string.IsNullOrWhiteSpace(explicitPath)) candidates.Add(explicitPath.Trim('"'));

            candidates.Add(Path.Combine(localAppData, "Microsoft", "WinGet", "Links", "bdcli.exe"));
            string packages = Path.Combine(localAppData, "Microsoft", "WinGet", "Packages");
            if (Directory.Exists(packages))
            {
                foreach (string package in Directory.GetDirectories(packages, "betterdiscord.cli_Microsoft.Winget.Source_*"))
                    candidates.Add(Path.Combine(package, "bdcli.exe"));
            }

            foreach (string candidate in candidates.Where(File.Exists).Distinct(StringComparer.OrdinalIgnoreCase))
            {
                try
                {
                    ProcessResult result = HiddenProcess.Run(candidate, "version", 15000);
                    string combined = (result.StandardOutput + " " + result.StandardError).ToLowerInvariant();
                    if (!result.TimedOut && result.ExitCode == 0 && combined.Contains("betterdiscord cli")) return candidate;
                }
                catch { }
            }
            return null;
        }
    }

    public sealed class AsarBackup : IDisposable
    {
        private readonly string _source;
        private readonly string _backup;
        private readonly bool _hadOriginal;
        private bool _kept;

        private AsarBackup(string source, string backup, bool hadOriginal)
        {
            _source = source; _backup = backup; _hadOriginal = hadOriginal;
        }

        public static AsarBackup Create(string source)
        {
            bool exists = File.Exists(source) && new FileInfo(source).Length > 0;
            string backup = Path.Combine(Path.GetTempPath(), "bdarl-asar-" + Guid.NewGuid().ToString("N") + ".bak");
            if (exists) File.Copy(source, backup, true);
            return new AsarBackup(source, backup, exists);
        }

        public void KeepNewFile() { _kept = true; }

        public void Dispose()
        {
            try
            {
                if (!_kept && _hadOriginal && File.Exists(_backup))
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(_source));
                    File.Copy(_backup, _source, true);
                }
            }
            finally
            {
                try { if (File.Exists(_backup)) File.Delete(_backup); } catch { }
            }
        }

        public static string Sha256(string path)
        {
            if (!File.Exists(path)) return string.Empty;
            using (SHA256 hash = SHA256.Create())
            using (FileStream stream = File.OpenRead(path))
                return BitConverter.ToString(hash.ComputeHash(stream)).Replace("-", string.Empty);
        }
    }
}
