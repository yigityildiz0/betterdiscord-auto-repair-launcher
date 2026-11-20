<picture>
  <source media="(prefers-color-scheme: dark)" srcset="assets/hero-dark.svg">
  <img src="assets/hero-light.svg" width="1280" alt="BetterDiscord Auto Repair Launcher: inspect the active Discord client, repair when needed, launch and verify">
</picture>

# BetterDiscord Auto Repair Launcher

[English](README.md) · [Türkçe](README.tr.md) · [Latest release](https://github.com/yigityildiz0/betterdiscord-auto-repair-launcher/releases/latest) · [Change log](CHANGELOG.md)

**A Windows launcher that checks your active Discord installation after an update and, if BetterDiscord is gone, repairs it once through the official BetterDiscord CLI.** It runs only when you open Discord, installs no service or scheduled task, and does not touch plugins or themes. Not an official Discord or BetterDiscord product.

**Quick start:** download the ZIP from the [latest release](https://github.com/yigityildiz0/betterdiscord-auto-repair-launcher/releases/latest), extract it, double-click `Install.cmd`, then pin the new **Discord (BetterDiscord Auto Repair)** shortcut once.

## Requirements

- Windows 10 or 11 with Discord already installed for your user account (Stable, PTB or Canary).
- The official BetterDiscord CLI. The installer adds it through `winget` if it is missing.
- No administrator rights.

## Install

1. Open the [latest release](https://github.com/yigityildiz0/betterdiscord-auto-repair-launcher/releases/latest) and download the ZIP and `SHA256SUMS.txt` from the **same release**. Compare the ZIP's SHA-256 with the checksum file.
2. Extract the ZIP completely and run the file for your channel:
   - Stable: `Install.cmd`
   - PTB: `Install-PTB.cmd`
   - Canary: `Install-Canary.cmd`
3. Pin the new `Discord (BetterDiscord Auto Repair)` shortcut to the taskbar once and use it from now on. Discord's own `Discord.lnk` can be recreated by every update, so do not pin that one.

The executable is open source but not code-signed, so Windows SmartScreen may warn you. Read [SECURITY.md](SECURITY.md) before running it. Modifying the Discord client can conflict with Discord's terms or break with a future update; understand that trade-off first.

## Uninstall

Double-click `Uninstall.cmd` in the extracted folder. Your original shortcuts are restored and the launcher's local state is removed. BetterDiscord, plugins and themes stay untouched.

## How the launch decision works

~~~mermaid
flowchart LR
 A[Inspect selected channel] --> B{Existing session?}
 B -->|Yes| C[Do not interrupt]
 B -->|No| D[Inspect active core]
 D --> E{Repair needed?}
 E -->|No| F[Launch]
 E -->|Yes| G[Guarded repair]
 G --> H[Reinspect and launch]
~~~

| Behavior | Why it matters |
|---|---|
| Active-process and numeric-version discovery | Avoid choosing a stale folder after a Discord update. |
| Injection-health inspection | A matching word alone is not proof that injection works. |
| Retry/cooldown state | Avoid automatic repair loops. |
| Existing-session boundary | An already-running client should not be interrupted by a new launch request. |
| ASAR backup/restore path | Preserve a recovery path when replacement fails. |
| Diagnostic path redaction | Share relevant evidence without publishing personal home paths. |

## Troubleshooting

Start with the [troubleshooting guide](TROUBLESHOOTING.md) (error codes such as `BDCLI_NOT_FOUND`, `REPAIR_DEFERRED` and `RETRY_GUARD`), then [SUPPORT.md](SUPPORT.md). To collect a diagnostic report for a channel (`stable`, `ptb` or `canary`), run this in PowerShell:

~~~powershell
& "$env:LOCALAPPDATA\Programs\BetterDiscordAutoRepairLauncher\BetterDiscordAutoRepairLauncher.exe" --channel stable --diagnose "$env:TEMP\bdarl-diagnostics.txt"
Get-Content "$env:TEMP\bdarl-diagnostics.txt"
~~~

The report contains booleans and versions only, no plugin lists or personal paths. Do not paste tokens, full private logs or unredacted user paths into an issue.

<details>
<summary><strong>Build and test from source</strong></summary>

~~~powershell
powershell -NoProfile -ExecutionPolicy Bypass -File scripts/build.ps1
powershell -NoProfile -ExecutionPolicy Bypass -File tests/Package.Tests.ps1
~~~

[Build script](scripts/build.ps1) compiles the launcher and isolated core tests. [Package tests](tests/Package.Tests.ps1) inspect installer/package invariants; they do not prove live Discord compatibility. Do not run the installer or repair a real client as a harmless unit test.

The C# tests use temporary fixtures. A permission failure creating those fixtures is an environment/test limitation, not proof of a Discord installation problem. Review the [CI workflow](.github/workflows/ci.yml) for reproducible Windows checks.

</details>

## More

- Design: [architecture](docs/ARCHITECTURE.md) and [research notes](docs/RESEARCH.md). Privacy: [PRIVACY.md](PRIVACY.md). Contributing: [CONTRIBUTING.md](CONTRIBUTING.md).
- Source: [launcher implementation](src) and [tests](tests).
- Passing packaging checks and unit tests is not the same as proven compatibility with every Discord build; see the release notes for each version.
- License: [MIT](LICENSE).

Made by [Yiğit Yıldız](https://github.com/yigityildiz0).
