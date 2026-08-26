# Privacy

The launcher has no telemetry and does not send logs, file names, plugin names, themes, account details, or Discord content anywhere.

Local data is limited to:

- channel-specific repair state;
- rotated launcher logs;
- byte-for-byte backups of shortcuts replaced during installation.

Paths are under `%LOCALAPPDATA%\BetterDiscordAutoRepairLauncher`. Error text written by the launcher redacts the current Windows profile path and user name. Diagnostic reports contain booleans and versions, not plugin lists or personal paths.

When repair is needed, the separately installed official BetterDiscord CLI connects to BetterDiscord's official distribution endpoints. That behavior belongs to the CLI, not this launcher.

Uninstall removes this launcher's local state and restores its shortcut backups. It does not remove BetterDiscord data, plugins, or themes.
