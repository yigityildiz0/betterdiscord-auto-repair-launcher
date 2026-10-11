<picture>
  <source media="(prefers-color-scheme: dark)" srcset="assets/hero-dark.svg">
  <img src="assets/hero-light.svg" width="1280" alt="BetterDiscord Auto Repair — clear questions, repeatable workflows, reviewable results">
</picture>

# BetterDiscord Auto Repair Launcher

[English](README.md) · [Türkçe](README.tr.md) · [Latest release](https://github.com/yigityildiz0/betterdiscord-auto-repair-launcher/releases/latest) · [Change log](CHANGELOG.md)

**A Windows launch helper that checks the active Discord installation and performs a bounded BetterDiscord repair when needed.** This is a desktop utility, not an AI skill or an official Discord/BetterDiscord product.

## Download and start

1. Open the [latest release](https://github.com/yigityildiz0/betterdiscord-auto-repair-launcher/releases/latest). Download the Windows ZIP and the checksum file from the **same release**.
2. Extract the ZIP and run **Install or Update**. The installer lets you choose Stable, PTB or Canary. Choose only the channel you use.
3. Review the shortcut/startup choices. This is installation on your Windows account, not a browser extension.
4. Use the managed shortcut. If something looks wrong, collect diagnostics before attempting repeated repairs.

The latest-release link remains valid when the version changes; do not combine an older versioned asset name with a newer tag. This project is distributed as-is. Third-party client modification can conflict with Discord’s terms or future updates; understand those tradeoffs before installation.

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

## Diagnostics and recovery

Start with [the support guide](SUPPORT.md), [security policy](SECURITY.md) and [change log](CHANGELOG.md). The launcher’s diagnostics command reports the selected channel and inspection state:

~~~powershell
BetterDiscordAutoRepairLauncher.exe --channel stable --diagnose
~~~

Use the supported uninstall path rather than manually deleting unrelated Discord files or other applications. Do not paste tokens, complete private logs or unredacted user paths into an issue.

<details>
<summary><strong>Build and test from source</strong></summary>

~~~powershell
powershell -NoProfile -ExecutionPolicy Bypass -File scripts/build.ps1
powershell -NoProfile -ExecutionPolicy Bypass -File tests/Package.Tests.ps1
~~~

[Build script](scripts/build.ps1) compiles the launcher and isolated core tests. [Package tests](tests/Package.Tests.ps1) inspect installer/package invariants; they do not prove live Discord compatibility. Do not run the installer or repair a real client as a harmless unit test.

The C# tests use temporary fixtures. A permission failure creating those fixtures is an environment/test limitation, not proof of a Discord installation problem. Review the [CI workflow](.github/workflows/ci.yml) for reproducible Windows checks.

</details>

## Scope and maintenance

- Source: [launcher implementation](src) and [tests](tests).
- License: [MIT](LICENSE).
- Changes are bounded to this utility; no AI account, model or paid API is involved.
- Successful packaging, unit tests and real-client compatibility are distinct claims. Check release notes for the applicable version.

Part of [Yigit Yildiz’s project directory](https://github.com/yigityildiz0). For AI workflows, use the [separate skill library](https://github.com/yigityildiz0/universal-ai-skill-library).
