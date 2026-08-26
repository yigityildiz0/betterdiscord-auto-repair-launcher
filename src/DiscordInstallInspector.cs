using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace BetterDiscordAutoRepair
{
    public static class DiscordInstallInspector
    {
        public static DiscordInstall FindBest(string rootPath, string executableName, string activeExecutablePath)
        {
            if (string.IsNullOrWhiteSpace(rootPath) || !Directory.Exists(rootPath)) return null;

            DiscordInstall active = FromExecutable(rootPath, executableName, activeExecutablePath);
            if (active != null) return active;

            var candidates = new List<DiscordInstall>();
            foreach (string appPath in SafeDirectories(rootPath, "app-*"))
            {
                DiscordInstall candidate = FromAppDirectory(rootPath, executableName, appPath);
                if (candidate != null) candidates.Add(candidate);
            }

            return candidates
                .OrderByDescending(item => item.Version)
                .ThenByDescending(item => SafeLastWriteUtc(item.AppPath))
                .FirstOrDefault();
        }

        public static DiscordInstall FromExecutable(string rootPath, string executableName, string executablePath)
        {
            if (string.IsNullOrWhiteSpace(executablePath) || !File.Exists(executablePath)) return null;
            string fullRoot = EnsureTrailingSeparator(Path.GetFullPath(rootPath));
            string fullExe = Path.GetFullPath(executablePath);
            if (!fullExe.StartsWith(fullRoot, StringComparison.OrdinalIgnoreCase)) return null;
            if (!string.Equals(Path.GetFileName(fullExe), executableName, StringComparison.OrdinalIgnoreCase)) return null;
            return FromAppDirectory(rootPath, executableName, Path.GetDirectoryName(fullExe));
        }

        private static DiscordInstall FromAppDirectory(string rootPath, string executableName, string appPath)
        {
            if (string.IsNullOrWhiteSpace(appPath)) return null;
            string folderName = Path.GetFileName(appPath);
            if (!folderName.StartsWith("app-", StringComparison.OrdinalIgnoreCase)) return null;
            Version version;
            string versionText = folderName.Substring(4);
            if (!Version.TryParse(versionText, out version)) return null;

            string executablePath = Path.Combine(appPath, executableName);
            if (!File.Exists(executablePath)) return null;
            string modulesPath = Path.Combine(appPath, "modules");
            if (!Directory.Exists(modulesPath)) return null;

            string corePath = SafeDirectories(modulesPath, "discord_desktop_core-*")
                .Where(path => File.Exists(Path.Combine(path, "discord_desktop_core", "core.asar")))
                .OrderByDescending(ParseCoreSuffix)
                .ThenByDescending(SafeLastWriteUtc)
                .Select(path => Path.Combine(path, "discord_desktop_core"))
                .FirstOrDefault();
            if (corePath == null) return null;

            return new DiscordInstall
            {
                RootPath = rootPath,
                AppPath = appPath,
                VersionText = versionText,
                Version = version,
                ExecutablePath = executablePath,
                CorePath = corePath,
                IndexPath = Path.Combine(corePath, "index.js"),
                CoreAsarPath = Path.Combine(corePath, "core.asar")
            };
        }

        private static int ParseCoreSuffix(string path)
        {
            string name = Path.GetFileName(path);
            int separator = name.LastIndexOf('-');
            int value;
            return separator >= 0 && int.TryParse(name.Substring(separator + 1), out value) ? value : 0;
        }

        private static IEnumerable<string> SafeDirectories(string path, string pattern)
        {
            try { return Directory.GetDirectories(path, pattern); }
            catch { return new string[0]; }
        }

        private static DateTime SafeLastWriteUtc(string path)
        {
            try { return Directory.GetLastWriteTimeUtc(path); }
            catch { return DateTime.MinValue; }
        }

        private static string EnsureTrailingSeparator(string path)
        {
            return path.EndsWith(Path.DirectorySeparatorChar.ToString(), StringComparison.Ordinal)
                ? path
                : path + Path.DirectorySeparatorChar;
        }
    }
}
