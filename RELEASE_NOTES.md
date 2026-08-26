# BetterDiscord Auto Repair Launcher v1.0.1

Maintenance release of the short-lived Windows launcher that repairs BetterDiscord after Discord updates.

## Fixed

- Numbered Windows shortcut duplicates such as `Discord (2).lnk` are now detected and routed through the launcher.
- Existing v1.0.0 installations safely extend their shortcut backup manifest during upgrade, preserving uninstall restoration.

## Download

Download `BetterDiscord-Auto-Repair-Launcher-v1.0.1.zip`, extract it, then double-click `Install.cmd`.

## Highlights

- Checks the active Discord core after the updater finishes.
- Uses only the official BetterDiscord CLI for reinjection.
- Does not replace `Update.exe`, create a scheduled task, or run continuously.
- Stable/PTB/Canary, bounded retry, ASAR rollback, shortcut restore, and Turkish/English instructions.

## Verify

Compare the ZIP's SHA-256 with `SHA256SUMS.txt` attached to this release. The EXE is not Authenticode-signed; see `SECURITY.md` before running it.

## Important

BetterDiscord is unofficial and, according to BetterDiscord's FAQ, violates Discord's Terms of Service. This project is not affiliated with either organization.
