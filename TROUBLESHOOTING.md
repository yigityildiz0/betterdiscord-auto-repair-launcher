# Troubleshooting / Sorun giderme

## `BDCLI_NOT_FOUND`

Open Windows Terminal and run:

```powershell
winget install betterdiscord.cli
bdcli version
```

Then fully close Discord from the system tray and use the Discord shortcut again.

## `REPAIR_DEFERRED`

Discord was already open and the launcher refused to terminate your session. Choose **Quit Discord** from its tray icon, confirm no Discord window remains, then use the configured shortcut once.

## `RETRY_GUARD`

Three repair attempts failed for the same Discord version. The launcher pauses for six hours to prevent a loop. Check:

```text
%LOCALAPPDATA%\BetterDiscordAutoRepairLauncher\stable\launcher.log
```

For PTB replace `stable` with `ptb`; for Canary use `canary`.

## Discord opens but BetterDiscord is absent

1. Fully quit Discord from the tray.
2. Run `bdcli --silent install --channel stable` once in Terminal.
3. Open Discord from the configured shortcut.
4. If it still fails, attach the redacted launcher log and Discord/CLI version to a GitHub issue. Do not attach plugins or private account data.

## Restore normal Discord immediately

Run `Uninstall.cmd` from the extracted release folder. Original shortcuts are restored. You can also launch Discord directly with `%LOCALAPPDATA%\Discord\Update.exe --processStart Discord.exe`.

## Turkish quick guide / Türkçe hızlı çözüm

- CLI yok: `winget install betterdiscord.cli`
- Discord zaten açık: tepsiden tamamen kapat, kısayoldan yeniden aç.
- Üç hata oldu: logu kontrol et; araç döngüyü önlemek için altı saat bekler.
- Eski hâle dön: `Uninstall.cmd`; eklenti ve temalar silinmez.
