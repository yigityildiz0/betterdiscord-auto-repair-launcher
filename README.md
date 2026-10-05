<!-- PROJECT-SCOPE -->
## Project scope

A Windows utility, not an AI skill. Use the existing release download and installation instructions below. For AI-agent packages, see [the maintained skill collections](https://github.com/yigityildiz0/universal-ai-skill-library). No new launcher binary or compatibility claim is made by this documentation update.
<!-- END-PROJECT-SCOPE -->

# BetterDiscord Auto Repair Launcher

![BetterDiscord Auto Repair Launcher social preview](assets/social-preview.svg)

[Türkçe](README.tr.md) · [Download latest ZIP](https://github.com/yigityildiz0/betterdiscord-auto-repair-launcher/releases/latest/download/BetterDiscord-Auto-Repair-Launcher-v1.0.3.zip) · [Troubleshooting](TROUBLESHOOTING.md)

A small, open-source Windows launcher that checks BetterDiscord **after Discord finishes its startup update**, repairs the injection with the official BetterDiscord CLI when needed, and then gets out of the way.

No scheduled task. No startup entry. No permanent polling. No VBS/WScript popup. Discord's real `Update.exe` is never replaced or disabled.

> Important: BetterDiscord is a third-party client modification. [BetterDiscord's own FAQ](https://docs.betterdiscord.app/users/getting-started/faq) says it is against [Discord's Terms of Service](https://discord.com/terms). This project is unofficial and is not affiliated with Discord or BetterDiscord. Decide whether that risk is acceptable before installing.

## Install — three steps

1. [Download the latest ZIP](https://github.com/yigityildiz0/betterdiscord-auto-repair-launcher/releases/latest/download/BetterDiscord-Auto-Repair-Launcher-v1.0.2.zip).
2. Right-click the ZIP, choose **Extract All**, and open the extracted folder.
3. Double-click **`Install.cmd`** for normal Discord. When it finishes, pin **`Discord (BetterDiscord Auto Repair)`** to the taskbar once and use that shortcut from now on.

For Discord PTB use `Install-PTB.cmd`; for Canary use `Install-Canary.cmd`.

The installer works only for your current Windows account and does not ask for administrator access. If the official BetterDiscord CLI is missing, it installs the official `betterdiscord.cli` package through Windows Package Manager.

### Windows warning about an unknown publisher

The release EXE is reproducibly built from this public source but is **not code-signed**, so SmartScreen may warn you. Check the ZIP against `SHA256SUMS.txt` on the release page before running it. Do not download mirrors or repackaged copies.

## What it does

```text
You click Discord
      │
      ▼
Run Discord's original Update.exe
      │
      ▼
Wait up to 60 seconds for the active app/core to settle
      │
      ├─ BetterDiscord healthy ──► leave Discord running
      │
      └─ injection missing ──────► official bdcli install, once
                                      │
                                      ▼
                               verify the new core on disk
```

- Detects Stable, PTB, and Canary separately.
- Uses the running Discord executable as the source of truth; otherwise compares `app-*` versions numerically.
- Supports changing core folder suffixes such as `discord_desktop_core-1`, `-2`, and later.
- Verifies `index.js`, `core.asar`, and the BetterDiscord ASAR together.
- Backs up the current BetterDiscord ASAR before repair and restores it if the official CLI download fails.
- Allows at most one repair per launch and pauses after three failures for six hours.
- Does not interrupt a Discord session that was already open. It asks you to close and reopen instead.
- Creates a launcher-owned taskbar shortcut whose filename is not controlled by Discord's updater.
- Rotates local logs and redacts the Windows user path in logged errors.

### Why did the taskbar icon disappear?

Discord's Squirrel updater creates a new `app-*` directory for each version and can rewrite its own `Discord.lnk`. Windows then treats the versioned target as a new app identity, so the old pin may disappear or point directly to Discord. The installer now creates **`Discord (BetterDiscord Auto Repair).lnk`**, a separate stable shortcut that Discord does not own. Pin it once after installation; updates do not replace that filename. You may unpin the old Discord icon after the new one works.

## What it does not do

- It does not modify, download, enable, disable, or validate plugins or themes.
- It does not replace Discord's updater or block Discord updates.
- It does not run continuously and cannot repair an update until Discord is launched through its configured shortcut.
- It does not make BetterDiscord or third-party plugins safe, supported, or compliant with Discord's rules.

## Files and changes

| Location | Purpose |
|---|---|
| `%LOCALAPPDATA%\Programs\BetterDiscordAutoRepairLauncher` | Launcher EXE |
| `%LOCALAPPDATA%\BetterDiscordAutoRepairLauncher` | Per-channel state, rotated logs, original shortcut backups |
| Start Menu/Desktop Discord shortcuts | Point to the launcher; original files are backed up first |
| `Discord (BetterDiscord Auto Repair).lnk` | Stable taskbar shortcut that starts the launcher |

The installer never touches `%APPDATA%\BetterDiscord\plugins` or `%APPDATA%\BetterDiscord\themes`.

## Uninstall

Open the extracted release folder and double-click **`Uninstall.cmd`**. It restores the original shortcuts and removes only this launcher's program/state folders. BetterDiscord, plugins, and themes stay installed.

## If something goes wrong

- `BDCLI_NOT_FOUND`: run `winget install betterdiscord.cli`, then open Discord again.
- `REPAIR_DEFERRED`: fully quit Discord from the system tray, then use the shortcut once.
- `RETRY_GUARD`: automatic repair stopped a loop; wait six hours or inspect the log.
- Log: `%LOCALAPPDATA%\BetterDiscordAutoRepairLauncher\stable\launcher.log`

See [TROUBLESHOOTING.md](TROUBLESHOOTING.md) for exact fixes.

## Why another launcher?

Discord updates can replace the active `discord_desktop_core/index.js`, which removes BetterDiscord's injection. Existing community tools commonly patch before the update, rename `Update.exe`, poll forever, hard-code version/core paths, or self-update without integrity checks. This launcher uses a bounded post-update check and delegates the actual injection to the official CLI.

The source comparison and design evidence are in [docs/RESEARCH.md](docs/RESEARCH.md). The implementation is explained in [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md).

## Build from source

Requirements: Windows 10/11 and .NET Framework 4.8.

```powershell
./scripts/build.ps1
./scripts/package.ps1 -Version 1.0.3
```

The project has no NuGet/runtime dependency. Tests use temporary directories and never stop your real Discord. Advanced users with a manually downloaded official CLI can set `BDARL_BDCLI` to its exact path; the general executable `PATH` is intentionally not searched.

## Security and privacy

Read [SECURITY.md](SECURITY.md) and [PRIVACY.md](PRIVACY.md). The launcher has no telemetry. Network access occurs only inside the separately installed official BetterDiscord CLI when a repair downloads BetterDiscord.

License: [MIT](LICENSE).

<!-- RELATED-AI-DOWNLOADS -->
## General AI workflow downloads / Genel AI skill paketleri

[![ChatGPT general workflows](https://img.shields.io/badge/ChatGPT-General_AI_skills-10a37f?style=for-the-badge)](https://github.com/yigityildiz0/universal-ai-skill-library/raw/refs/heads/main/downloads/General-ChatGPT.zip) [![Claude general workflows](https://img.shields.io/badge/Claude-General_AI_skills-d97757?style=for-the-badge)](https://github.com/yigityildiz0/universal-ai-skill-library/raw/refs/heads/main/downloads/General-Claude.zip)

These buttons download the related 12-skill Universal collection for research, writing, documents and everyday tasks. They do not install the website or Windows launcher. / Bu düğmeler ilgili 12 genel AI skill’ini indirir; site veya Windows uygulamasının kurulum dosyası değildir.
<!-- END-RELATED-AI-DOWNLOADS -->
