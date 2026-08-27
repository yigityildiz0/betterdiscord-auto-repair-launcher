# Architecture

## Design constraints

The launcher exists for one narrow problem: a Discord update can replace the active desktop core and remove BetterDiscord's injection. It must fix that without becoming a permanent updater, modifying Discord's updater, or managing third-party plugins.

## Launch state machine

1. Acquire a channel-specific named mutex.
2. Record whether that Discord channel was already running.
3. start the channel's original `Update.exe --processStart <channel>.exe`.
4. Observe the running executable and disk layout for at most 60 seconds.
5. Select the active executable's `app-*` directory when available. Otherwise choose the highest numeric version with a valid executable and desktop core.
6. Consider the injection healthy only when all of these exist together:
   - active `discord_desktop_core/index.js` with BetterDiscord ASAR and `core.asar` loader markers;
   - active `core.asar`;
   - non-empty `%APPDATA%\BetterDiscord\data\betterdiscord.asar`.
7. If healthy, reset the failure counter and exit.
8. If unhealthy and Discord was already open, do not interrupt the session; show `REPAIR_DEFERRED`.
9. Otherwise back up the ASAR and run the official `bdcli --silent install --channel <channel>` once.
10. Verify the postcondition on disk. A nonzero CLI exit can still be accepted if injection is healthy, because the CLI may install successfully but fail only while restarting Discord.
11. On failure, restore the prior ASAR, increment the version-specific counter, and show an error.
12. Re-assert Start Menu/Desktop shortcuts and maintain a separate launcher-owned taskbar shortcut after the updater has completed.

## Loop and failure controls

- One repair call per launcher process.
- Three consecutive failures per Discord version trigger a six-hour cooldown.
- Corrupt state fails closed for the same cooldown instead of resetting the counter.
- All waits have explicit deadlines.
- No scheduled task, Run key, startup shortcut, resident service, WMI consumer, or filesystem watcher is created.

## Trust boundaries

- The launcher itself performs no network request.
- BetterDiscord download/install is delegated to the separately installed official BetterDiscord CLI.
- The launcher never loads a plugin or theme.
- Install/uninstall scripts change only the current user's launcher folders and known shortcut paths.
- Existing shortcuts are copied byte-for-byte before first replacement and restored on uninstall.
- The updater-owned taskbar name (`Discord.lnk`) is never the primary managed pin; the launcher uses a stable `Discord (BetterDiscord Auto Repair).lnk` name instead.

## Why not intercept `Update.exe`?

Replacing, renaming, or disabling the Squirrel updater changes Discord's update trust chain and can break future updates. This project treats it as an external executable: start it, observe the resulting active installation, then verify the postcondition.

## Source layout

| Path | Responsibility |
|---|---|
| `src/DiscordInstallInspector.cs` | Active/numeric version and dynamic core discovery |
| `src/InjectionInspector.cs` | Multi-marker health check |
| `src/Models.cs` | Channel whitelist, decisions, retry guard |
| `src/Infrastructure.cs` | Atomic state, bounded process execution, ASAR backup, log rotation |
| `src/ShortcutManager.cs` | Atomic shortcut rewrite |
| `src/Program.cs` | Short-lived launch orchestration |
| `scripts/install.ps1` | Current-user install and first-time shortcut backup |
| `scripts/uninstall.ps1` | Restore and narrow cleanup |
| `tests/` | Temporary-directory unit and privacy/package checks |
