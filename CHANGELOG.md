# Changelog

## 1.0.3 — 2026-08-27

- Read legacy and upgraded shortcut backup manifests safely during install/uninstall.
- Ignore empty backup fields instead of aborting removal.

## 1.0.2 — 2026-08-27

- Stop treating Discord's updater-owned taskbar `Discord.lnk` as the primary shortcut.
- Create a stable launcher-owned `Discord (BetterDiscord Auto Repair).lnk` taskbar shortcut that survives Squirrel version updates.
- Keep existing Start Menu/Desktop repair and uninstall backup behavior, while documenting the one-time taskbar pin step.

## 1.0.1 — 2026-08-26

- Discover and repair numbered Windows shortcut duplicates such as `Discord (2).lnk` without crossing Stable/PTB/Canary channels.
- Merge newly discovered shortcuts into the existing backup manifest during upgrades so uninstall can still restore the original targets.

## 1.0.0 — 2026-08-26

- Initial public release.
- Post-update active-core observation with a 60-second deadline.
- Stable, PTB, and Canary support.
- Official BetterDiscord CLI integration with ASAR rollback.
- Numeric version and dynamic core-folder discovery.
- Existing-session protection, one-repair limit, retry cooldown, and atomic state.
- Rotated/redacted logs, diagnostics, shortcut backup/restore, and one-click install/uninstall.
- English and Turkish beginner documentation.
