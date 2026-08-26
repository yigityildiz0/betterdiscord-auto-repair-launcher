using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;

namespace BetterDiscordAutoRepair
{
    public sealed class ChannelDefinition
    {
        private ChannelDefinition(string id, string displayName, string rootFolder, string processName, string shortcutName)
        {
            Id = id;
            DisplayName = displayName;
            RootFolder = rootFolder;
            ProcessName = processName;
            ExecutableName = processName + ".exe";
            ShortcutName = shortcutName;
        }

        public string Id { get; private set; }
        public string DisplayName { get; private set; }
        public string RootFolder { get; private set; }
        public string ProcessName { get; private set; }
        public string ExecutableName { get; private set; }
        public string ShortcutName { get; private set; }

        public static ChannelDefinition Parse(string value)
        {
            string normalized = (value ?? "stable").Trim().ToLowerInvariant();
            if (normalized == "stable") return new ChannelDefinition("stable", "Discord", "Discord", "Discord", "Discord");
            if (normalized == "ptb") return new ChannelDefinition("ptb", "Discord PTB", "DiscordPTB", "DiscordPTB", "Discord PTB");
            if (normalized == "canary") return new ChannelDefinition("canary", "Discord Canary", "DiscordCanary", "DiscordCanary", "Discord Canary");
            throw new ArgumentException("Unknown Discord channel: " + value + ". Use stable, ptb, or canary.");
        }

        public IEnumerable<string> CandidateRoots(string localAppData, string programData, string userName)
        {
            yield return Path.Combine(localAppData, RootFolder);
            if (!string.IsNullOrWhiteSpace(programData) && !string.IsNullOrWhiteSpace(userName))
            {
                yield return Path.Combine(programData, userName, RootFolder);
            }
        }
    }

    public sealed class DiscordInstall
    {
        public string RootPath { get; set; }
        public string AppPath { get; set; }
        public string VersionText { get; set; }
        public Version Version { get; set; }
        public string ExecutablePath { get; set; }
        public string CorePath { get; set; }
        public string IndexPath { get; set; }
        public string CoreAsarPath { get; set; }
    }

    public enum RepairDecision
    {
        AlreadyHealthy,
        WaitForInstall,
        RepairOnce,
        DeferWithoutInterrupting,
        BlockedByRetryGuard
    }

    public static class RepairPlanner
    {
        public static RepairDecision Decide(bool userSessionWasRunning, bool installAvailable, bool injectionHealthy, bool repairAlreadyAttempted, int failures, bool coolingDown)
        {
            if (injectionHealthy) return RepairDecision.AlreadyHealthy;
            if (!installAvailable) return RepairDecision.WaitForInstall;
            if (userSessionWasRunning) return RepairDecision.DeferWithoutInterrupting;
            if (repairAlreadyAttempted || (failures >= RetryGuard.MaximumFailures && coolingDown)) return RepairDecision.BlockedByRetryGuard;
            return RepairDecision.RepairOnce;
        }
    }

    [DataContract]
    public sealed class RepairState
    {
        [DataMember(Order = 1)]
        public string Version { get; set; }
        [DataMember(Order = 2)]
        public int ConsecutiveFailures { get; set; }
        [DataMember(Order = 3)]
        public DateTime LastAttemptUtc { get; set; }
        [DataMember(Order = 4)]
        public string LastErrorCode { get; set; }
    }

    public static class RetryGuard
    {
        public const int MaximumFailures = 3;
        public static readonly TimeSpan Cooldown = TimeSpan.FromHours(6);

        public static bool CanAttempt(RepairState state, string version, DateTime utcNow)
        {
            if (state != null && string.Equals(state.LastErrorCode, "STATE_CORRUPT", StringComparison.OrdinalIgnoreCase))
                return utcNow - state.LastAttemptUtc >= Cooldown;
            if (state == null || !string.Equals(state.Version, version, StringComparison.OrdinalIgnoreCase)) return true;
            if (state.ConsecutiveFailures < MaximumFailures) return true;
            return utcNow - state.LastAttemptUtc >= Cooldown;
        }
    }
}
