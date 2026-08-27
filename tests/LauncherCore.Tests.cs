using System;
using System.Collections.Generic;
using System.IO;
using BetterDiscordAutoRepair;

internal static class LauncherCoreTests
{
    private static int _passed;

    private static void Main()
    {
        Run("Channel whitelist accepts only known values", TestChannelWhitelist);
        Run("Numeric versions sort correctly", TestNumericVersionSort);
        Run("Dynamic desktop core suffix is supported", TestDynamicCoreDiscovery);
        Run("Running executable wins over stale higher folder", TestActiveProcessWins);
        Run("Injection health rejects a word-only false positive", TestInjectionHealth);
        Run("Post-update missing injection schedules one repair", TestUpdateRaceDecision);
        Run("Simulated updater switches inspection to the new core", TestSimulatedUpdaterRace);
        Run("Existing session is never interrupted", TestExistingSessionDecision);
        Run("Retry guard blocks loops and later cools down", TestRetryGuard);
        Run("Corrupt state fails closed", TestCorruptStateFailsClosed);
        Run("State JSON uses stable public field names", TestStateJsonNames);
        Run("ASAR backup restores a failed download", TestAsarBackupRestore);
        Run("Diagnostic redaction removes personal paths", TestRedaction);
        Run("Numbered Discord shortcuts are discovered without crossing channels", TestNumberedShortcutDiscovery);
        Run("Managed taskbar shortcut uses a launcher-owned stable name", TestManagedTaskbarShortcut);
        Console.WriteLine("PASS: " + _passed + " tests");
    }

    private static void TestChannelWhitelist()
    {
        Assert(ChannelDefinition.Parse("stable").Id == "stable", "stable");
        Assert(ChannelDefinition.Parse("PTB").Id == "ptb", "ptb");
        Assert(ChannelDefinition.Parse("canary").Id == "canary", "canary");
        AssertThrows<ArgumentException>(() => ChannelDefinition.Parse("preview"));
    }

    private static void TestNumericVersionSort()
    {
        string root = TempRoot();
        CreateInstall(root, "1.0.9999", "discord_desktop_core-1");
        CreateInstall(root, "1.0.10000", "discord_desktop_core-1");
        DiscordInstall install = DiscordInstallInspector.FindBest(root, "Discord.exe", null);
        Assert(install.VersionText == "1.0.10000", install.VersionText);
    }

    private static void TestDynamicCoreDiscovery()
    {
        string root = TempRoot();
        CreateInstall(root, "1.0.9255", "discord_desktop_core-2");
        DiscordInstall install = DiscordInstallInspector.FindBest(root, "Discord.exe", null);
        Assert(install.IndexPath.Contains("discord_desktop_core-2"), install.IndexPath);
    }

    private static void TestActiveProcessWins()
    {
        string root = TempRoot();
        string active = CreateInstall(root, "1.0.9255", "discord_desktop_core-1");
        CreateInstall(root, "9.9.9999", "discord_desktop_core-9");
        DiscordInstall install = DiscordInstallInspector.FindBest(root, "Discord.exe", Path.Combine(active, "Discord.exe"));
        Assert(install.VersionText == "1.0.9255", install.VersionText);
    }

    private static void TestInjectionHealth()
    {
        string root = TempRoot();
        string app = CreateInstall(root, "1.0.9255", "discord_desktop_core-1");
        string index = Path.Combine(app, "modules", "discord_desktop_core-1", "discord_desktop_core", "index.js");
        string asar = Path.Combine(root, "betterdiscord.asar");
        File.WriteAllText(asar, "not-empty");
        File.WriteAllText(index, "// BetterDiscord was here");
        Assert(!InjectionInspector.IsHealthy(index, asar), "word-only marker accepted");
        File.WriteAllText(index, "require(path.join(userConfig, 'BetterDiscord', 'data', 'betterdiscord.asar')); module.exports = require('./core.asar');");
        Assert(InjectionInspector.IsHealthy(index, asar), "valid markers rejected");
    }

    private static void TestUpdateRaceDecision()
    {
        RepairDecision decision = RepairPlanner.Decide(false, true, false, false, 0, false);
        Assert(decision == RepairDecision.RepairOnce, decision.ToString());
    }

    private static void TestSimulatedUpdaterRace()
    {
        string root = TempRoot();
        string oldApp = CreateInstall(root, "1.0.9999", "discord_desktop_core-1");
        string oldIndex = Path.Combine(oldApp, "modules", "discord_desktop_core-1", "discord_desktop_core", "index.js");
        File.WriteAllText(oldIndex, "require('BetterDiscord/data/betterdiscord.asar'); require('./core.asar');");
        string newApp = CreateInstall(root, "1.0.10000", "discord_desktop_core-2");
        DiscordInstall observed = DiscordInstallInspector.FindBest(root, "Discord.exe", Path.Combine(newApp, "Discord.exe"));
        Assert(observed.VersionText == "1.0.10000", observed.VersionText);
        Assert(observed.IndexPath.Contains("discord_desktop_core-2"), observed.IndexPath);
        Assert(RepairPlanner.Decide(false, true, false, false, 0, false) == RepairDecision.RepairOnce, "new core was not scheduled for repair");
    }

    private static void TestExistingSessionDecision()
    {
        RepairDecision decision = RepairPlanner.Decide(true, true, false, false, 0, false);
        Assert(decision == RepairDecision.DeferWithoutInterrupting, decision.ToString());
    }

    private static void TestRetryGuard()
    {
        DateTime now = new DateTime(2026, 8, 26, 12, 0, 0, DateTimeKind.Utc);
        RepairState state = new RepairState { Version = "1.0.1", ConsecutiveFailures = 3, LastAttemptUtc = now.AddHours(-1) };
        Assert(!RetryGuard.CanAttempt(state, "1.0.1", now), "retry loop not blocked");
        Assert(RetryGuard.CanAttempt(state, "1.0.1", now.AddHours(7)), "cooldown never expired");
        Assert(RetryGuard.CanAttempt(state, "1.0.2", now), "new version stayed blocked");
    }

    private static void TestCorruptStateFailsClosed()
    {
        string root = TempRoot();
        string path = Path.Combine(root, "state.json");
        File.WriteAllText(path, "{broken");
        RepairState state = new StateStore(path).Read();
        Assert(!RetryGuard.CanAttempt(state, "1.0.1", DateTime.UtcNow), "corrupt state allowed an immediate retry");
    }

    private static void TestStateJsonNames()
    {
        string root = TempRoot();
        string path = Path.Combine(root, "state.json");
        new StateStore(path).Write(new RepairState { Version = "1.2.3", ConsecutiveFailures = 2, LastAttemptUtc = DateTime.UtcNow, LastErrorCode = "TEST" });
        string json = File.ReadAllText(path);
        Assert(json.Contains("\"Version\"") && !json.Contains("BackingField"), json);
    }

    private static void TestAsarBackupRestore()
    {
        string root = TempRoot();
        string path = Path.Combine(root, "betterdiscord.asar");
        File.WriteAllText(path, "known-good");
        using (AsarBackup backup = AsarBackup.Create(path)) File.WriteAllText(path, string.Empty);
        Assert(File.ReadAllText(path) == "known-good", "backup was not restored");
    }

    private static void TestRedaction()
    {
        string profile = Path.Combine(@"C:\", "Users", "Alice");
        string text = Path.Combine(profile, "AppData", "Local", "Discord", "app-1.0.1");
        string clean = Privacy.Redact(text, profile, "Alice");
        Assert(!clean.Contains("Alice") && clean.Contains("%USERPROFILE%"), clean);
    }

    private static void TestNumberedShortcutDiscovery()
    {
        string root = TempRoot();
        File.WriteAllText(Path.Combine(root, "Discord.lnk"), "stub");
        File.WriteAllText(Path.Combine(root, "Discord (2).lnk"), "stub");
        File.WriteAllText(Path.Combine(root, "Discord (x).lnk"), "stub");
        File.WriteAllText(Path.Combine(root, "Discord PTB.lnk"), "stub");
        File.WriteAllText(Path.Combine(root, "Not Discord.lnk"), "stub");
        IList<string> matches = ShortcutManager.FindExistingChannelShortcuts(root, "Discord");
        Assert(matches.Count == 2, "unexpected match count: " + matches.Count);
        Assert(ContainsFile(matches, "Discord.lnk"), "exact shortcut missing");
        Assert(ContainsFile(matches, "Discord (2).lnk"), "numbered duplicate missing");
    }

    private static void TestManagedTaskbarShortcut()
    {
        ChannelDefinition channel = ChannelDefinition.Parse("stable");
        string fileName = ShortcutManager.GetTaskbarShortcutFileName(channel);
        Assert(fileName == "Discord (BetterDiscord Auto Repair).lnk", fileName);
        Assert(!fileName.Equals("Discord.lnk", StringComparison.OrdinalIgnoreCase), "managed name is updater-owned");
        IList<string> paths = ShortcutManager.GetStandardPaths(channel);
        Assert(ContainsFile(paths, fileName), "managed taskbar shortcut missing");
        foreach (string path in paths)
            if (path.IndexOf("User Pinned\\TaskBar", StringComparison.OrdinalIgnoreCase) >= 0)
                Assert(string.Equals(Path.GetFileName(path), fileName, StringComparison.OrdinalIgnoreCase), "updater-owned taskbar path is still managed");
    }

    private static bool ContainsFile(IList<string> paths, string fileName)
    {
        foreach (string path in paths)
            if (string.Equals(Path.GetFileName(path), fileName, StringComparison.OrdinalIgnoreCase)) return true;
        return false;
    }

    private static string TempRoot()
    {
        string path = Path.Combine(Path.GetTempPath(), "bdarl-tests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(path);
        return path;
    }

    private static string CreateInstall(string root, string version, string coreName)
    {
        string app = Path.Combine(root, "app-" + version);
        string core = Path.Combine(app, "modules", coreName, "discord_desktop_core");
        Directory.CreateDirectory(core);
        File.WriteAllText(Path.Combine(app, "Discord.exe"), "stub");
        File.WriteAllText(Path.Combine(core, "core.asar"), "stub");
        File.WriteAllText(Path.Combine(core, "index.js"), "module.exports = require('./core.asar');");
        return app;
    }

    private static void Run(string name, Action test)
    {
        try { test(); _passed++; Console.WriteLine("PASS " + name); }
        catch (Exception ex) { Console.Error.WriteLine("FAIL " + name + ": " + ex.Message); Environment.Exit(1); }
    }

    private static void Assert(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }

    private static void AssertThrows<T>(Action action) where T : Exception
    {
        try { action(); }
        catch (T) { return; }
        throw new InvalidOperationException("Expected " + typeof(T).Name);
    }
}
