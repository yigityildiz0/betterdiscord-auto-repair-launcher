using System;
using System.IO;

namespace BetterDiscordAutoRepair
{
    public static class InjectionInspector
    {
        public static bool IsHealthy(string indexPath, string betterDiscordAsarPath)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(indexPath) || !File.Exists(indexPath)) return false;
                if (string.IsNullOrWhiteSpace(betterDiscordAsarPath) || !File.Exists(betterDiscordAsarPath)) return false;
                if (new FileInfo(betterDiscordAsarPath).Length == 0) return false;
                string content = File.ReadAllText(indexPath);
                return content.IndexOf("betterdiscord.asar", StringComparison.OrdinalIgnoreCase) >= 0
                    && content.IndexOf("BetterDiscord", StringComparison.OrdinalIgnoreCase) >= 0
                    && content.IndexOf("core.asar", StringComparison.OrdinalIgnoreCase) >= 0
                    && content.IndexOf("require", StringComparison.OrdinalIgnoreCase) >= 0;
            }
            catch { return false; }
        }
    }
}
