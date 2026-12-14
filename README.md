<a id="english"></a>

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="assets/hero-dark.svg">
  <img src="assets/hero-light.svg" width="1280" alt="BetterDiscord Auto Repair Launcher: inspect the active Discord client, repair when needed, launch and verify">
</picture>

# BetterDiscord Auto Repair Launcher

**English** | [Türkçe](#turkce)

A Windows launcher that checks your active Discord installation each time you open it and, if a Discord update removed BetterDiscord, repairs it once through the official BetterDiscord CLI.

[![Latest release](https://img.shields.io/github/v/release/yigityildiz0/betterdiscord-auto-repair-launcher?label=release)](https://github.com/yigityildiz0/betterdiscord-auto-repair-launcher/releases/latest)
[![License: MIT](https://img.shields.io/github/license/yigityildiz0/betterdiscord-auto-repair-launcher)](LICENSE)
[![Platform: Windows 10 | 11](https://img.shields.io/badge/platform-Windows%2010%20%7C%2011-0078D6?logo=windows&logoColor=white)](#requirements)
[![Docs: EN | TR](https://img.shields.io/badge/docs-EN%20%7C%20TR-informational)](#turkce)
[![Windows build and tests](https://github.com/yigityildiz0/betterdiscord-auto-repair-launcher/actions/workflows/ci.yml/badge.svg)](https://github.com/yigityildiz0/betterdiscord-auto-repair-launcher/actions/workflows/ci.yml)

> [!WARNING]
> **Unofficial tool.** This is not a Discord or BetterDiscord product. Modifying the Discord client can conflict with Discord's terms (BetterDiscord's own FAQ says so) and can break with a future Discord update. Understand that trade-off before installing.

<p>
  <a href="https://github.com/yigityildiz0/betterdiscord-auto-repair-launcher/releases/latest"><img src="https://img.shields.io/badge/Download-latest%20release-5865F2?style=for-the-badge&logo=windows&logoColor=white" alt="Download the latest release"></a>
  <a href="https://github.com/yigityildiz0/betterdiscord-auto-repair-launcher/releases"><img src="https://img.shields.io/badge/Releases-all%20versions-24292F?style=for-the-badge&logo=github&logoColor=white" alt="All releases"></a>
  <a href="CHANGELOG.md"><img src="https://img.shields.io/badge/Changelog-read-2EA44F?style=for-the-badge" alt="Change log"></a>
</p>

Open Discord on Windows using the launcher’s shortcut.  
It checks whether a Discord update removed BetterDiscord.  
If it did, the launcher tries to restore BetterDiscord once using BetterDiscord's official tool, then opens Discord.

```mermaid
flowchart LR
    A["Open the shortcut"] --> B{"Did an update<br/>remove BetterDiscord?"}
    B -->|Yes| C["Try to restore<br/>BetterDiscord once"]
    B -->|No| D["Open Discord"]
    C --> D
```

<p align="center">
  <a href="#install"><img src="https://img.shields.io/badge/Install-5865F2?style=for-the-badge" alt="Install"></a>
  <a href="#how-it-works"><img src="https://img.shields.io/badge/How%20it%20works-24292F?style=for-the-badge" alt="How it works"></a>
  <a href="#faq"><img src="https://img.shields.io/badge/FAQ-24292F?style=for-the-badge" alt="FAQ"></a>
</p>

The download button opens the latest release page. Each release has a version-numbered ZIP (`BetterDiscord-Auto-Repair-Launcher-vX.Y.Z.zip`) and a matching `SHA256SUMS.txt`.

## Contents

- [Quick start](#quick-start)
- [Requirements](#requirements)
- [Install](#install)
- [How it works](#how-it-works)
- [Troubleshooting](#troubleshooting)
- [FAQ](#faq)
- [Uninstall](#uninstall)
- [Privacy and security](#privacy-and-security)
- [Advanced](#advanced)
- [More documentation](#more-documentation)

## Quick start

1. Download the ZIP from the [latest release](https://github.com/yigityildiz0/betterdiscord-auto-repair-launcher/releases/latest) and extract it completely.
2. Double-click `Install.cmd` (or `Install-PTB.cmd` / `Install-Canary.cmd`).
3. Pin the new **Discord (BetterDiscord Auto Repair)** shortcut to the taskbar once and open Discord from it from now on.

That's it. The launcher only runs when you open Discord. It installs no service, scheduled task or startup entry, and it does not touch plugins or themes.

## Requirements

| Item | Detail |
|---|---|
| Operating system | Windows 10 or 11 |
| Discord | Installed for your Windows user: Stable, PTB or Canary |
| BetterDiscord CLI | The official `betterdiscord.cli`. The installer adds it through `winget` if it is missing. |
| Permissions | No administrator rights needed |

## Install

1. Open the [latest release](https://github.com/yigityildiz0/betterdiscord-auto-repair-launcher/releases/latest) and download the ZIP and `SHA256SUMS.txt` from the **same release**.
2. Compare the ZIP's SHA-256 with the value in `SHA256SUMS.txt`. In PowerShell, inside the download folder:

   ```powershell
   Get-FileHash .\BetterDiscord-Auto-Repair-Launcher-v*.zip -Algorithm SHA256
   Get-Content .\SHA256SUMS.txt
   ```

3. Extract the ZIP completely and run the file for your channel:

   | Channel | Run | Shortcut to pin |
   |---|---|---|
   | Stable | `Install.cmd` | `Discord (BetterDiscord Auto Repair)` |
   | PTB | `Install-PTB.cmd` | `Discord PTB (BetterDiscord Auto Repair)` |
   | Canary | `Install-Canary.cmd` | `Discord Canary (BetterDiscord Auto Repair)` |

4. Pin the new shortcut to the taskbar once. Do not pin Discord's own `Discord.lnk`: Discord's updater can recreate it on every update, so that pin breaks.

> [!NOTE]
> The executable is open source but not code-signed, so Windows SmartScreen may warn you. Read [SECURITY.md](SECURITY.md) before running it, or build it yourself (see [Advanced](#advanced)).

<details>
<summary><strong>What the installer changes</strong></summary>

- Copies `BetterDiscordAutoRepairLauncher.exe` to `%LOCALAPPDATA%\Programs\BetterDiscordAutoRepairLauncher`.
- Installs the official BetterDiscord CLI with `winget install --id betterdiscord.cli --exact` only if it is not already present.
- Backs up existing Discord shortcuts for that channel byte-for-byte (Start Menu, `Discord Inc` folder, Desktop, taskbar, including numbered duplicates such as `Discord (2).lnk`), then points them to the launcher.
- Creates the launcher-owned taskbar shortcut, whose name Discord's updater does not use.
- If anything fails, it restores the shortcut backups and the previous launcher executable.

</details>

## How it works

Every launch follows the same guarded path. A repair runs at most once per launch, and only when Discord was not already open.

~~~mermaid
flowchart TD
  A["Shortcut starts the launcher"] --> B["Record whether Discord is already running"]
  B --> C["Start Discord via its own Update.exe"]
  C --> D["Observe the active core, up to 60 s"]
  D --> E{"BetterDiscord injection healthy?"}
  E -->|"Yes"| F["Done: reset failure counter"]
  E -->|"No"| G{"Active install found?"}
  G -->|"No"| H["DISCORD_NOT_READY"]
  G -->|"Yes"| I{"Was Discord already open?"}
  I -->|"Yes"| J["REPAIR_DEFERRED: session not interrupted"]
  I -->|"No"| K{"3 failures and cooldown active?"}
  K -->|"Yes"| L["RETRY_GUARD"]
  K -->|"No"| M["Back up ASAR, run bdcli --silent install"]
  M --> N{"Injection verified on disk?"}
  N -->|"Yes"| O["Keep the new ASAR"]
  N -->|"No"| P["Restore ASAR, count the failure"]
~~~

After each launch the launcher re-points the channel's Start Menu and Desktop shortcuts and keeps its own taskbar shortcut in place.

| Behavior | Why it matters |
|---|---|
| Active-process and numeric-version discovery | Avoid choosing a stale `app-*` folder after a Discord update. |
| Injection-health inspection | A matching word alone is not proof that injection works; the loader markers, `core.asar` and a non-empty `betterdiscord.asar` must all be present. |
| Retry/cooldown state | Three failures for the same Discord version pause repair for six hours, so it cannot loop. |
| Existing-session boundary | An already-running client is never interrupted by a new launch request. |
| ASAR backup/restore path | If the repair cannot be verified, the previous BetterDiscord ASAR is restored. |
| Diagnostic path redaction | Share relevant evidence without publishing personal home paths. |

## Troubleshooting

Start with the [troubleshooting guide](TROUBLESHOOTING.md), then [SUPPORT.md](SUPPORT.md). The launcher shows an error code in a message box when something goes wrong.

<details>
<summary><strong>Error codes</strong></summary>

| Code | Meaning | What to do |
|---|---|---|
| `BDCLI_NOT_FOUND` | The official BetterDiscord CLI is missing. | Run `winget install betterdiscord.cli`, quit Discord from the tray, open it from the shortcut again. |
| `REPAIR_DEFERRED` | BetterDiscord is missing, but Discord was already open. | Choose **Quit Discord** from the tray icon, then open Discord from the shortcut once. |
| `RETRY_GUARD` | Three repair attempts failed for this Discord version. | Wait for the six-hour cooldown and check the log (see below). |
| `DISCORD_NOT_READY` | Discord started, but its active installation could not be verified. | Let Discord finish updating, then use the shortcut again. |
| `BDCLI_TIMEOUT`, `BDCLI_EXIT_<n>` | The CLI ran, but the repair could not be verified. The old ASAR was restored. | Discord itself still works. Read the log, then see [TROUBLESHOOTING.md](TROUBLESHOOTING.md). |
| `BAD_CHANNEL` | The shortcut has an unknown `--channel` value. | Reinstall with the right `Install*.cmd`. |
| `FATAL` | Discord could not be started through the launcher. | Read the log; you can always start Discord directly or run `Uninstall.cmd`. |

The log for each channel is at `%LOCALAPPDATA%\BetterDiscordAutoRepairLauncher\<channel>\launcher.log`, where `<channel>` is `stable`, `ptb` or `canary`.

</details>

<details>
<summary><strong>Collect a diagnostic report</strong></summary>

Run this in PowerShell. Replace `stable` with `ptb` or `canary` if needed. The `| Out-Null` makes PowerShell wait for the launcher to finish before reading the file.

```powershell
& "$env:LOCALAPPDATA\Programs\BetterDiscordAutoRepairLauncher\BetterDiscordAutoRepairLauncher.exe" --channel stable --diagnose "$env:TEMP\bdarl-diagnostics.txt" | Out-Null
Get-Content "$env:TEMP\bdarl-diagnostics.txt"
```

The report contains booleans and versions only (launcher version, Discord version, whether the CLI and the BetterDiscord ASAR are available, whether injection is healthy). It has no plugin lists or personal paths. Do not paste tokens, full private logs or unredacted user paths into an issue.

</details>

<details>
<summary><strong>Discord opens but BetterDiscord is absent</strong></summary>

1. Fully quit Discord from the tray.
2. Run `bdcli --silent install --channel stable` once in Terminal (use `ptb` or `canary` for those channels).
3. Open Discord from the launcher shortcut.
4. If it still fails, open a GitHub issue with the redacted launcher log and your Discord and CLI versions. Do not attach plugins or private account data.

</details>

<details>
<summary><strong>The taskbar Discord icon disappears after an update</strong></summary>

Discord's updater replaces its versioned `Discord.lnk`; this is not the launcher updating itself. Install the latest release and pin **Discord (BetterDiscord Auto Repair)** once. Windows does not let programs pin taskbar items silently, so this one step is manual. If both icons are visible, unpin the old one only after the new one opens Discord correctly.

</details>

## FAQ

<details>
<summary><strong>Does it run in the background?</strong></summary>

No. It runs only when you open Discord through its shortcut, then exits. It creates no scheduled task, startup entry, service or file watcher.

</details>

<details>
<summary><strong>Will it interrupt Discord if it is already open?</strong></summary>

No. If Discord is already running and BetterDiscord is missing, the launcher shows `REPAIR_DEFERRED` and leaves your session alone. Quit Discord from the tray and open it from the shortcut to let the repair run.

</details>

<details>
<summary><strong>Does it change my plugins or themes?</strong></summary>

No. The launcher never loads, downloads or edits plugins or themes. The actual BetterDiscord install is done by the official CLI.

</details>

<details>
<summary><strong>Does the launcher connect to the internet?</strong></summary>

The launcher itself makes no network requests. When a repair is needed, the separately installed BetterDiscord CLI contacts BetterDiscord's official distribution endpoints. See [PRIVACY.md](PRIVACY.md).

</details>

<details>
<summary><strong>Can I use it with more than one Discord channel?</strong></summary>

Yes. Run the installer for each channel you use. State, logs and shortcut backups are kept separately per channel. `Uninstall.cmd` removes the launcher for all channels at once.

</details>

<details>
<summary><strong>Why does Windows SmartScreen warn me?</strong></summary>

The release executable is not Authenticode-signed. Verify the ZIP with `SHA256SUMS.txt`, read the source, or build it yourself. A hash proves the file matches the release page; it does not replace a code-signing certificate.

</details>

## Uninstall

Double-click `Uninstall.cmd` in the extracted folder. Your original shortcuts are restored and the launcher's local state is removed. BetterDiscord, plugins and themes stay untouched.

<details>
<summary><strong>What uninstall does, step by step</strong></summary>

1. Restores every backed-up shortcut for every installed channel.
2. Removes shortcuts the launcher created, but only if they still point to the launcher folder.
3. Stops a running launcher process, if any.
4. Deletes `%LOCALAPPDATA%\Programs\BetterDiscordAutoRepairLauncher` and `%LOCALAPPDATA%\BetterDiscordAutoRepairLauncher`, after a path safety check.

To start Discord directly without the launcher at any time: `%LOCALAPPDATA%\Discord\Update.exe --processStart Discord.exe`.

</details>

## Privacy and security

No telemetry, no remote commands, no launcher self-update and no administrator rights. Full details: [PRIVACY.md](PRIVACY.md) and [SECURITY.md](SECURITY.md).

<details>
<summary><strong>What is stored locally</strong></summary>

Everything lives under `%LOCALAPPDATA%\BetterDiscordAutoRepairLauncher`:

| Data | Where |
|---|---|
| Repair state per channel | `<channel>\state.json` |
| Log per channel, rotated at 1 MB (two older copies kept) | `<channel>\launcher.log` |
| Byte-for-byte shortcut backups | `shortcut-backup-<channel>\` and `shortcuts-<channel>.json` |

Log messages redact your Windows profile path and user name.

</details>

<details>
<summary><strong>Trust boundaries</strong></summary>

- Discord's own updater is run, never replaced, renamed, patched or blocked.
- The CLI is found only in its exact WinGet package location and is validated by its version output. The general `PATH` is not trusted.
- The release ZIP does not bundle BetterDiscord, Discord, the CLI, plugins or themes. See [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md).
- To report a vulnerability, use a private security advisory as described in [SECURITY.md](SECURITY.md).

</details>

## Advanced

<details>
<summary><strong>Command-line options</strong></summary>

| Option | Purpose |
|---|---|
| `--channel stable\|ptb\|canary` | Which Discord channel to handle. The shortcuts pass this; the default is `stable`. |
| `--diagnose <file>` | Write a diagnostic report to `<file>` and exit without launching Discord. `--self-test <file>` does the same. |
| `--configure-shortcuts` | Re-point the channel's shortcuts to the launcher. The installer uses this. |

</details>

<details>
<summary><strong>Use a manually verified CLI binary</strong></summary>

Advanced users can set the `BDARL_BDCLI` environment variable to the full path of a manually verified official `bdcli.exe`. The launcher still checks its version output before using it.

</details>

<details>
<summary><strong>Build and test from source</strong></summary>

Requires the .NET Framework 4 C# compiler that ships with Windows.

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File scripts/build.ps1
powershell -NoProfile -ExecutionPolicy Bypass -File tests/Package.Tests.ps1
```

The [build script](scripts/build.ps1) compiles the launcher and runs the isolated core tests. The [package tests](tests/Package.Tests.ps1) inspect installer and package invariants; they do not prove live Discord compatibility. Do not run the installer or repair a real client as a harmless unit test. [`scripts/package.ps1`](scripts/package.ps1) builds the release ZIP and its `SHA256SUMS.txt`.

The C# tests use temporary fixtures. A permission failure creating those fixtures is an environment/test limitation, not proof of a Discord installation problem. Review the [CI workflow](.github/workflows/ci.yml) for reproducible Windows checks.

</details>

## More documentation

| Topic | Document |
|---|---|
| Plain-text quick start (also in the ZIP) | [QUICKSTART.txt](QUICKSTART.txt) |
| Troubleshooting | [TROUBLESHOOTING.md](TROUBLESHOOTING.md) |
| Support | [SUPPORT.md](SUPPORT.md) |
| Privacy | [PRIVACY.md](PRIVACY.md) |
| Security | [SECURITY.md](SECURITY.md) |
| Design | [Architecture](docs/ARCHITECTURE.md) and [research notes](docs/RESEARCH.md) |
| Release history | [CHANGELOG.md](CHANGELOG.md) and [RELEASE_NOTES.md](RELEASE_NOTES.md) |
| Contributing | [CONTRIBUTING.md](CONTRIBUTING.md) |
| Source | [Launcher implementation](src) and [tests](tests) |

Passing packaging checks and unit tests is not the same as proven compatibility with every Discord build; see the release notes for each version.

License: [MIT](LICENSE). Made by [Yiğit Yıldız](https://github.com/yigityildiz0).

---

<a id="turkce"></a>

<picture>
</picture>

# BetterDiscord Auto Repair Launcher

[English](#english) | **Türkçe**

Discord'u her açışında etkin kurulumu kontrol eden ve bir Discord güncellemesi BetterDiscord'u sildiyse onu resmî BetterDiscord CLI ile bir kez onaran Windows başlatıcısı.

[![Son sürüm](https://img.shields.io/github/v/release/yigityildiz0/betterdiscord-auto-repair-launcher?label=s%C3%BCr%C3%BCm)](https://github.com/yigityildiz0/betterdiscord-auto-repair-launcher/releases/latest)
[![Lisans: MIT](https://img.shields.io/github/license/yigityildiz0/betterdiscord-auto-repair-launcher?label=lisans)](LICENSE)
[![Belgeler: EN | TR](https://img.shields.io/badge/belgeler-EN%20%7C%20TR-informational)](#english)

> [!WARNING]
> **Resmî olmayan araç.** Discord'un ya da BetterDiscord'un ürünü değildir. Discord istemcisini değiştirmek Discord'un koşullarıyla çatışabilir (BetterDiscord'un kendi SSS'si de bunu söyler) ve gelecekteki bir Discord güncellemesinde bozulabilir. Kurmadan önce bu sınırı değerlendir.

<p>
  <a href="https://github.com/yigityildiz0/betterdiscord-auto-repair-launcher/releases/latest"><img src="https://img.shields.io/badge/%C4%B0ndir-son%20s%C3%BCr%C3%BCm-5865F2?style=for-the-badge&logo=windows&logoColor=white" alt="Son sürümü indir"></a>
  <a href="https://github.com/yigityildiz0/betterdiscord-auto-repair-launcher/releases"><img src="https://img.shields.io/badge/S%C3%BCr%C3%BCmler-t%C3%BCm%C3%BC-24292F?style=for-the-badge&logo=github&logoColor=white" alt="Tüm sürümler"></a>
  <a href="CHANGELOG.md"><img src="https://img.shields.io/badge/De%C4%9Fi%C5%9Fiklik%20g%C3%BCnl%C3%BC%C4%9F%C3%BC-oku-2EA44F?style=for-the-badge" alt="Değişiklik günlüğü"></a>
</p>

Windows'ta Discord'u başlatıcının kısayolundan açın.  
Başlatıcı, bir Discord güncellemesinin BetterDiscord'u kaldırıp kaldırmadığına bakar.  
Kaldırdıysa BetterDiscord'un resmî aracıyla bir kez geri yüklemeyi dener, ardından Discord'u açar.

```mermaid
flowchart LR
    A["Kısayolu aç"] --> B{"Güncelleme BetterDiscord'u<br/>kaldırmış mı?"}
    B -->|Evet| C["BetterDiscord'u geri yüklemeyi<br/>bir kez dene"]
    B -->|Hayır| D["Discord'u aç"]
    C --> D
```

<p align="center">
  <a href="#kurulum"><img src="https://img.shields.io/badge/Kurulum-5865F2?style=for-the-badge" alt="Kurulum"></a>
  <a href="#nasıl-çalışır"><img src="https://img.shields.io/badge/Nas%C4%B1l%20%C3%A7al%C4%B1%C5%9F%C4%B1r-24292F?style=for-the-badge" alt="Nasıl çalışır"></a>
  <a href="#sık-sorulan-sorular"><img src="https://img.shields.io/badge/S%C4%B1k%20sorulanlar-24292F?style=for-the-badge" alt="Sık sorulanlar"></a>
</p>

İndirme düğmesi son sürüm sayfasını açar. Her sürümde sürüm numaralı bir ZIP (`BetterDiscord-Auto-Repair-Launcher-vX.Y.Z.zip`) ve ona ait `SHA256SUMS.txt` bulunur.

## İçindekiler

- [Hızlı başlangıç](#hızlı-başlangıç)
- [Gereksinimler](#gereksinimler)
- [Kurulum](#kurulum)
- [Nasıl çalışır](#nasıl-çalışır)
- [Sorun giderme](#sorun-giderme)
- [Sık sorulan sorular](#sık-sorulan-sorular)
- [Kaldırma](#kaldırma)
- [Gizlilik ve güvenlik](#gizlilik-ve-güvenlik)
- [Gelişmiş](#gelişmiş)
- [Diğer belgeler](#diğer-belgeler)

## Hızlı başlangıç

1. [Son sürümden](https://github.com/yigityildiz0/betterdiscord-auto-repair-launcher/releases/latest) ZIP dosyasını indir ve tamamen çıkar.
2. `Install.cmd` dosyasına çift tıkla (PTB için `Install-PTB.cmd`, Canary için `Install-Canary.cmd`).
3. Oluşan **Discord (BetterDiscord Auto Repair)** kısayolunu görev çubuğuna bir kez sabitle ve Discord'u bundan sonra hep oradan aç.

Hepsi bu kadar. Başlatıcı yalnız sen Discord'u açtığında çalışır. Arka plan hizmeti, zamanlanmış görev ya da başlangıç kaydı kurmaz; eklenti ve temalara dokunmaz.

## Gereksinimler

| Gereken | Ayrıntı |
|---|---|
| İşletim sistemi | Windows 10 ya da 11 |
| Discord | Windows kullanıcı hesabına kurulu Stable, PTB veya Canary |
| BetterDiscord CLI | Resmî `betterdiscord.cli`. Yoksa kurulum betiği onu `winget` ile ekler. |
| Yetki | Yönetici hakkı gerekmez |

## Kurulum

1. [Son sürümü](https://github.com/yigityildiz0/betterdiscord-auto-repair-launcher/releases/latest) aç; ZIP dosyasını ve `SHA256SUMS.txt` dosyasını **aynı sürümden** indir.
2. ZIP'in SHA-256 değerini `SHA256SUMS.txt` içindeki değerle karşılaştır. İndirme klasöründe PowerShell'i açıp şunu çalıştır:

   ```powershell
   Get-FileHash .\BetterDiscord-Auto-Repair-Launcher-v*.zip -Algorithm SHA256
   Get-Content .\SHA256SUMS.txt
   ```

3. ZIP'i tamamen çıkar ve kanalına uygun dosyayı çalıştır:

   | Kanal | Çalıştır | Sabitlenecek kısayol |
   |---|---|---|
   | Stable | `Install.cmd` | `Discord (BetterDiscord Auto Repair)` |
   | PTB | `Install-PTB.cmd` | `Discord PTB (BetterDiscord Auto Repair)` |
   | Canary | `Install-Canary.cmd` | `Discord Canary (BetterDiscord Auto Repair)` |

4. Yeni kısayolu görev çubuğuna bir kez sabitle. Discord'un kendi `Discord.lnk` dosyasını sabitleme: Discord'un güncelleyicisi onu her güncellemede yeniden oluşturabilir, sabitleme de kopar.

> [!NOTE]
> Çalıştırılabilir dosya açık kaynaklıdır ama kod imzalı değildir; Windows SmartScreen uyarı verebilir. Çalıştırmadan önce [SECURITY.md](SECURITY.md) dosyasını oku ya da dosyayı kendin derle ([Gelişmiş](#gelişmiş) bölümüne bak).

<details>
<summary><strong>Kurulum betiği neleri değiştirir</strong></summary>

- `BetterDiscordAutoRepairLauncher.exe` dosyasını `%LOCALAPPDATA%\Programs\BetterDiscordAutoRepairLauncher` klasörüne kopyalar.
- Resmî BetterDiscord CLI'yi yalnız kurulu değilse `winget install --id betterdiscord.cli --exact` ile kurar.
- O kanalın mevcut Discord kısayollarını (Başlat menüsü, `Discord Inc` klasörü, masaüstü, görev çubuğu ve `Discord (2).lnk` gibi numaralı kopyalar) bayt bayt yedekler, sonra başlatıcıya yönlendirir.
- Adını Discord güncelleyicisinin kullanmadığı, başlatıcıya ait görev çubuğu kısayolunu oluşturur.
- Bir adım başarısız olursa kısayol yedeklerini ve önceki başlatıcı dosyasını geri yükler.

</details>

## Nasıl çalışır

Her açılış aynı korumalı yolu izler. Onarım bir açılışta en fazla bir kez çalışır, o da yalnız Discord önceden açık değilse.

~~~mermaid
flowchart TD
  A["Kısayol başlatıcıyı açar"] --> B["Discord zaten açık mı, not edilir"]
  B --> C["Discord kendi Update.exe dosyasıyla başlatılır"]
  C --> D["Etkin çekirdek en çok 60 sn izlenir"]
  D --> E{"BetterDiscord enjeksiyonu sağlam mı?"}
  E -->|"Evet"| F["Bitti: hata sayacı sıfırlanır"]
  E -->|"Hayır"| G{"Etkin kurulum bulundu mu?"}
  G -->|"Hayır"| H["DISCORD_NOT_READY"]
  G -->|"Evet"| I{"Discord önceden açık mıydı?"}
  I -->|"Evet"| J["REPAIR_DEFERRED: oturum kesilmez"]
  I -->|"Hayır"| K{"3 hata ve bekleme süresi var mı?"}
  K -->|"Evet"| L["RETRY_GUARD"]
  K -->|"Hayır"| M["ASAR yedeklenir, bdcli --silent install çalışır"]
  M --> N{"Enjeksiyon diskte doğrulandı mı?"}
  N -->|"Evet"| O["Yeni ASAR korunur"]
  N -->|"Hayır"| P["ASAR geri yüklenir, hata sayılır"]
~~~

Başlatıcı her açılışın sonunda kanalın Başlat menüsü ve masaüstü kısayollarını yeniden kendine yönlendirir, kendi görev çubuğu kısayolunu da yerinde tutar.

| Davranış | Amacı |
|---|---|
| Etkin işlem ve sayısal sürüm keşfi | Güncellemeden sonra eski `app-*` klasörünü seçmemek. |
| Enjeksiyon sağlığı kontrolü | Tek bir sözcük eşleşmesini çalışan enjeksiyon sanmamak; yükleyici işaretleri, `core.asar` ve boş olmayan `betterdiscord.asar` birlikte aranır. |
| Deneme/bekleme durumu | Aynı Discord sürümünde üç hatadan sonra onarım altı saat durur, döngüye girmez. |
| Açık oturum sınırı | Yeni başlatma isteği çalışan istemciyi asla kesmez. |
| ASAR yedek/geri alma yolu | Onarım doğrulanamazsa önceki BetterDiscord ASAR dosyası geri gelir. |
| Tanı yollarının temizlenmesi | Özel kullanıcı yollarını yayımlamadan gerekli kanıtı paylaşmak. |

## Sorun giderme

Önce [sorun giderme kılavuzuna](TROUBLESHOOTING.md), sonra [SUPPORT.md](SUPPORT.md) dosyasına bak. Bir şey ters giderse başlatıcı hata kodunu bir ileti kutusunda gösterir.

<details>
<summary><strong>Hata kodları</strong></summary>

| Kod | Anlamı | Ne yapmalı |
|---|---|---|
| `BDCLI_NOT_FOUND` | Resmî BetterDiscord CLI yok. | `winget install betterdiscord.cli` komutunu çalıştır, Discord'u tepsiden kapat, kısayoldan yeniden aç. |
| `REPAIR_DEFERRED` | BetterDiscord eksik ama Discord zaten açıktı. | Tepsi simgesinden **Quit Discord** seç, sonra Discord'u kısayoldan bir kez aç. |
| `RETRY_GUARD` | Bu Discord sürümünde üç onarım denemesi başarısız oldu. | Altı saatlik bekleme süresinin dolmasını bekle ve logu incele (aşağıda). |
| `DISCORD_NOT_READY` | Discord açıldı ama etkin kurulumu doğrulanamadı. | Discord'un güncellemesini bitirmesini bekle, kısayolu yeniden kullan. |
| `BDCLI_TIMEOUT`, `BDCLI_EXIT_<n>` | CLI çalıştı ama onarım doğrulanamadı; eski ASAR geri yüklendi. | Discord normal kullanılabilir. Logu oku, sonra [TROUBLESHOOTING.md](TROUBLESHOOTING.md) dosyasına bak. |
| `BAD_CHANNEL` | Kısayoldaki `--channel` değeri tanınmıyor. | Doğru `Install*.cmd` dosyasıyla yeniden kur. |
| `FATAL` | Discord başlatıcı üzerinden açılamadı. | Logu oku; Discord'u her zaman doğrudan açabilir ya da `Uninstall.cmd` çalıştırabilirsin. |

Her kanalın logu `%LOCALAPPDATA%\BetterDiscordAutoRepairLauncher\<kanal>\launcher.log` yolundadır; `<kanal>` yerine `stable`, `ptb` ya da `canary` gelir.

</details>

<details>
<summary><strong>Tanı raporu alma</strong></summary>

PowerShell'de şunu çalıştır; gerekirse `stable` yerine `ptb` ya da `canary` yaz. Sondaki `| Out-Null`, PowerShell'in dosyayı okumadan önce başlatıcının bitmesini beklemesini sağlar.

```powershell
& "$env:LOCALAPPDATA\Programs\BetterDiscordAutoRepairLauncher\BetterDiscordAutoRepairLauncher.exe" --channel stable --diagnose "$env:TEMP\bdarl-diagnostics.txt" | Out-Null
Get-Content "$env:TEMP\bdarl-diagnostics.txt"
```

Rapor yalnız doğru/yanlış değerleri ve sürümleri içerir: başlatıcı ve Discord sürümü, CLI'nin ve BetterDiscord ASAR dosyasının bulunup bulunmadığı, enjeksiyonun sağlam olup olmadığı. Eklenti listesi ya da kişisel yol yoktur. Issue'ya token, tam özel log veya temizlenmemiş kullanıcı yolu koyma.

</details>

<details>
<summary><strong>Discord açılıyor ama BetterDiscord yok</strong></summary>

1. Discord'u tepsiden tamamen kapat.
2. Terminal'de `bdcli --silent install --channel stable` komutunu bir kez çalıştır (PTB ve Canary için `ptb` ya da `canary` yaz).
3. Discord'u başlatıcı kısayolundan aç.
4. Yine olmazsa temizlenmiş başlatıcı logunu, Discord ve CLI sürümünü ekleyerek GitHub'da issue aç. Eklenti ya da özel hesap verisi ekleme.

</details>

<details>
<summary><strong>Güncellemeden sonra görev çubuğundaki Discord simgesi kayboluyor</strong></summary>

Bunu yapan, Discord güncelleyicisinin sürüme bağlı `Discord.lnk` dosyasını değiştirmesidir; başlatıcı kendini güncellemiyor. Son sürümü kur ve **Discord (BetterDiscord Auto Repair)** kısayolunu bir kez sabitle. Windows, programların görev çubuğuna sessizce öğe sabitlemesine izin vermez; bu tek adım elle yapılır. İki simge birden görünüyorsa eskisini, yenisinin Discord'u düzgün açtığını gördükten sonra kaldır.

</details>

## Sık sorulan sorular

<details>
<summary><strong>Arka planda çalışıyor mu?</strong></summary>

Hayır. Yalnız Discord'u kısayoldan açtığında çalışır, işi bitince kapanır. Zamanlanmış görev, başlangıç kaydı, hizmet ya da dosya izleyici oluşturmaz.

</details>

<details>
<summary><strong>Discord zaten açıksa oturumu keser mi?</strong></summary>

Hayır. Discord açıkken BetterDiscord eksikse başlatıcı `REPAIR_DEFERRED` gösterir ve oturuma dokunmaz. Onarımın çalışması için Discord'u tepsiden kapatıp kısayoldan aç.

</details>

<details>
<summary><strong>Eklentilerimi ya da temalarımı değiştirir mi?</strong></summary>

Hayır. Başlatıcı eklenti ya da tema yüklemez, indirmez, düzenlemez. Asıl BetterDiscord kurulumunu resmî CLI yapar.

</details>

<details>
<summary><strong>Başlatıcı internete bağlanıyor mu?</strong></summary>

Başlatıcının kendisi ağ isteği yapmaz. Onarım gerektiğinde ayrıca kurulu BetterDiscord CLI, BetterDiscord'un resmî dağıtım adreslerine bağlanır. Ayrıntı için [PRIVACY.md](PRIVACY.md).

</details>

<details>
<summary><strong>Birden çok Discord kanalıyla kullanabilir miyim?</strong></summary>

Evet. Kullandığın her kanal için ilgili kurulum dosyasını çalıştır. Durum, log ve kısayol yedekleri kanal başına ayrı tutulur. `Uninstall.cmd` başlatıcıyı bütün kanallardan tek seferde kaldırır.

</details>

<details>
<summary><strong>Windows SmartScreen neden uyarıyor?</strong></summary>

Sürümdeki çalıştırılabilir dosya Authenticode ile imzalı değildir. ZIP'i `SHA256SUMS.txt` ile doğrula, kaynağı oku ya da kendin derle. Özet değeri dosyanın sürüm sayfasındakiyle aynı olduğunu kanıtlar; kod imzalama sertifikasının yerini tutmaz.

</details>

## Kaldırma

Çıkardığın klasördeki `Uninstall.cmd` dosyasına çift tıkla. Özgün kısayolların geri gelir, başlatıcının yerel durumu silinir. BetterDiscord, eklentiler ve temalar olduğu gibi kalır.

<details>
<summary><strong>Kaldırma adım adım ne yapar</strong></summary>

1. Kurulu her kanal için yedeklenen bütün kısayolları geri yükler.
2. Başlatıcının oluşturduğu kısayolları siler, ama yalnız hâlâ başlatıcı klasörünü gösteriyorlarsa.
3. Çalışan bir başlatıcı işlemi varsa durdurur.
4. Yol güvenlik kontrolünden sonra `%LOCALAPPDATA%\Programs\BetterDiscordAutoRepairLauncher` ve `%LOCALAPPDATA%\BetterDiscordAutoRepairLauncher` klasörlerini siler.

Discord'u başlatıcı olmadan doğrudan açmak istersen: `%LOCALAPPDATA%\Discord\Update.exe --processStart Discord.exe`.

</details>

## Gizlilik ve güvenlik

Telemetri, uzaktan komut, başlatıcının kendi kendini güncellemesi ve yönetici hakkı yok. Ayrıntılar: [PRIVACY.md](PRIVACY.md) ve [SECURITY.md](SECURITY.md).

<details>
<summary><strong>Yerelde ne saklanır</strong></summary>

Hepsi `%LOCALAPPDATA%\BetterDiscordAutoRepairLauncher` altındadır:

| Veri | Yeri |
|---|---|
| Kanal başına onarım durumu | `<kanal>\state.json` |
| Kanal başına log; 1 MB'ta döndürülür, iki eski kopya tutulur | `<kanal>\launcher.log` |
| Kısayolların bayt bayt yedeği | `shortcut-backup-<kanal>\` ve `shortcuts-<kanal>.json` |

Log iletilerinde Windows profil yolu ve kullanıcı adı gizlenir.

</details>

<details>
<summary><strong>Güven sınırları</strong></summary>

- Discord'un kendi güncelleyicisi çalıştırılır; değiştirilmez, yeniden adlandırılmaz, yamalanmaz, engellenmez.
- CLI yalnız WinGet paketinin tam konumunda aranır ve sürüm çıktısıyla doğrulanır. Genel `PATH` güvenilir sayılmaz.
- Sürüm ZIP'i BetterDiscord'u, Discord'u, CLI'yi, eklenti ya da temaları içermez. Bkz. [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md).
- Güvenlik açığını [SECURITY.md](SECURITY.md) dosyasında anlatıldığı gibi özel güvenlik bildirimiyle (security advisory) ilet.

</details>

## Gelişmiş

<details>
<summary><strong>Komut satırı seçenekleri</strong></summary>

| Seçenek | İşlevi |
|---|---|
| `--channel stable\|ptb\|canary` | Hangi Discord kanalıyla çalışılacağı. Kısayollar bunu verir; varsayılan `stable`. |
| `--diagnose <dosya>` | Tanı raporunu `<dosya>` yoluna yazar ve Discord'u açmadan çıkar. `--self-test <dosya>` aynı işi yapar. |
| `--configure-shortcuts` | Kanalın kısayollarını yeniden başlatıcıya yönlendirir. Kurulum betiği bunu kullanır. |

</details>

<details>
<summary><strong>Elle doğrulanmış bir CLI dosyası kullanma</strong></summary>

İleri düzey kullanıcılar `BDARL_BDCLI` ortam değişkenine elle doğrulanmış resmî `bdcli.exe` dosyasının tam yolunu verebilir. Başlatıcı kullanmadan önce yine de sürüm çıktısını kontrol eder.

</details>

<details>
<summary><strong>Kaynaktan derleme ve test</strong></summary>

Windows'la gelen .NET Framework 4 C# derleyicisi gerekir.

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File scripts/build.ps1
powershell -NoProfile -ExecutionPolicy Bypass -File tests/Package.Tests.ps1
```

[Derleme betiği](scripts/build.ps1) başlatıcıyı derler ve izole çekirdek testlerini çalıştırır. [Paket testleri](tests/Package.Tests.ps1) kurulum ve paket kurallarını inceler; gerçek Discord uyumluluğunu tek başına kanıtlamaz. Gerçek istemciyi onarmak zararsız bir birim testi değildir. [`scripts/package.ps1`](scripts/package.ps1) sürüm ZIP'ini ve `SHA256SUMS.txt` dosyasını üretir.

C# testleri geçici örnekler kullanır. Bu örnekler oluşturulurken çıkan izin hatası test/ortam sınırıdır; Discord kurulumunun bozuk olduğunu göstermez. Tekrarlanabilir Windows kontrolleri [CI iş akışında](.github/workflows/ci.yml) bulunur.

</details>

## Diğer belgeler

| Konu | Belge |
|---|---|
| Düz metin hızlı başlangıç (ZIP'te de var, İngilizce) | [QUICKSTART.txt](QUICKSTART.txt) |
| Sorun giderme | [TROUBLESHOOTING.md](TROUBLESHOOTING.md) |
| Destek | [SUPPORT.md](SUPPORT.md) |
| Gizlilik | [PRIVACY.md](PRIVACY.md) |
| Güvenlik | [SECURITY.md](SECURITY.md) |
| Tasarım | [Mimari](docs/ARCHITECTURE.md) ve [araştırma notları](docs/RESEARCH.md) |
| Sürüm geçmişi | [CHANGELOG.md](CHANGELOG.md) ve [RELEASE_NOTES.md](RELEASE_NOTES.md) |
| Katkı | [CONTRIBUTING.md](CONTRIBUTING.md) |
| Kaynak | [Başlatıcı](src) ve [testler](tests) |

Paketleme kontrollerinin ve birim testlerin geçmesi, her Discord sürümüyle uyumun kanıtı değildir; ayrıntı için her sürümün notlarına bak.

Lisans: [MIT](LICENSE). [Yiğit Yıldız](https://github.com/yigityildiz0) tarafından yapıldı.
