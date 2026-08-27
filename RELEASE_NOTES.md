# BetterDiscord Auto Repair Launcher v1.0.2

Maintenance release of the short-lived Windows launcher that repairs BetterDiscord after Discord updates and keeps its taskbar entry stable.

## Fixed

- Discord's updater-owned taskbar `Discord.lnk` is no longer the primary managed taskbar path.
- A launcher-owned `Discord (BetterDiscord Auto Repair).lnk` is created so the taskbar pin survives versioned Discord updates.
- Existing Start Menu/Desktop shortcut discovery and backup-manifest upgrade behavior remain intact.

## Download

Download `BetterDiscord-Auto-Repair-Launcher-v1.0.2.zip`, extract it, then double-click `Install.cmd`. Pin the new `Discord (BetterDiscord Auto Repair)` shortcut once.

## Highlights

- Checks the active Discord core after the updater finishes.
- Uses only the official BetterDiscord CLI for reinjection.
- Does not replace `Update.exe`, create a scheduled task, or run continuously.
- Stable/PTB/Canary, bounded retry, ASAR rollback, shortcut restore, and Turkish/English instructions.

## Verify

Compare the ZIP's SHA-256 with `SHA256SUMS.txt` attached to this release. The EXE is not Authenticode-signed; see `SECURITY.md` before running it.

## Important

BetterDiscord is unofficial and, according to BetterDiscord's FAQ, violates Discord's Terms of Service. This project is not affiliated with either organization.
