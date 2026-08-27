# Research and design evidence

Research date: 26 August 2026.

## Primary-source findings

- Discord updates can replace the file BetterDiscord modifies, so reinjection may be required. The long-running official request is [BetterDiscord issue #1231](https://github.com/BetterDiscord/BetterDiscord/issues/1231); recent reports include [#1898](https://github.com/BetterDiscord/BetterDiscord/issues/1898) and [#2108](https://github.com/BetterDiscord/BetterDiscord/issues/2108).
- `bdcli update` updates the BetterDiscord ASAR; it does not rewrite Discord's injection. See the official [v0.3.1 update command](https://raw.githubusercontent.com/BetterDiscord/cli/v0.3.1/cmd/update.go).
- The correct reinjection command is `bdcli install`/`reinstall` with a strictly validated channel. See [install.go](https://raw.githubusercontent.com/BetterDiscord/cli/v0.3.1/cmd/install.go), [injection.go](https://raw.githubusercontent.com/BetterDiscord/cli/v0.3.1/internal/discord/injection.go), and the [CLI guide](https://docs.betterdiscord.app/users/guides/cli).
- The CLI's `info` command checks the global ASAR, not the active Discord core injection. See [info.go](https://raw.githubusercontent.com/BetterDiscord/cli/v0.3.1/cmd/info.go). This launcher therefore verifies both disk locations.
- The Squirrel update model creates a new app-version directory and rewrites shortcuts. See its [update process](https://github.com/Squirrel/Squirrel.Windows/blob/develop/docs/using/update-process.md) and [install process](https://github.com/Squirrel/Squirrel.Windows/blob/develop/docs/using/install-process.md).
- A taskbar pin that uses Discord's updater-owned `Discord.lnk` can therefore become stale or disappear when the target `app-*` directory changes. The implementation uses a launcher-owned filename instead of a resident watcher or a modified `Update.exe`.
- The official CLI may truncate its target ASAR before a failed download. See [BetterDiscord download.go](https://raw.githubusercontent.com/BetterDiscord/cli/v0.3.1/internal/betterdiscord/download.go) and [utility download.go](https://raw.githubusercontent.com/BetterDiscord/cli/v0.3.1/internal/utils/download.go). This is why the launcher creates a temporary backup first.

## Community project comparison

| Project | Useful idea | Risk or missing behavior | Used here? |
|---|---|---|---|
| [BetterDiscord/cli](https://github.com/BetterDiscord/cli), Apache-2.0 | Official multi-channel injection | Not a post-update launcher | Yes, as an external tool |
| [nicola02nb/BetterDiscordAutoUpdate](https://github.com/nicola02nb/BetterDiscordAutoUpdate), GPL-3.0 | Native channel-aware launcher | Replaces `Update.exe`; its README documents a first-update race | No code; race informed design |
| [Zwylair/BetterDiscordAutoInstaller](https://github.com/Zwylair/BetterDiscordAutoInstaller), MIT | Watches for updater completion | Unbounded polling, self-update without integrity verification, third-party plugin download | Only the post-update observation concept |
| [joshuah345/bd-launcher](https://github.com/joshuah345/bd-launcher), no license found | Launcher with channel/custom-path ideas | PowerShell 7 dependency and fixed waits | No code |
| [bb010g/betterdiscordctl](https://github.com/bb010g/betterdiscordctl), MIT | Clear status/reporting model | Linux-oriented; fixed core suffix caused breakage in [issue #169](https://github.com/bb010g/betterdiscordctl/issues/169) | Dynamic status idea only |
| [Everstorm1/BetterDiscord_AutoInstaller](https://github.com/Everstorm1/BetterDiscord_AutoInstaller), no license found | Minimal manual flow | Hard-coded user, app version, and core suffix | No |
| [minimelkav/BetterDiscordUpdates](https://github.com/minimelkav/BetterDiscordUpdates), BSD notice in source | Small script | Renames the updater and blocks normal updates | No |

No source code was copied from these projects. Their failure modes were converted into tests and design constraints.

## Resulting requirements

- Run the original updater and validate after it settles.
- Bound observation to 60 seconds; never poll permanently.
- Prefer the running executable, then numeric version ordering.
- Discover every `discord_desktop_core-*` suffix dynamically.
- Whitelist Stable, PTB, and Canary before passing a channel to the CLI.
- One repair per launch, version-specific retry guard, atomic state.
- Preserve a known-good ASAR around CLI network failure.
- Never interrupt a session that predated the launcher invocation.
- Back up and restore shortcuts; never alter plugins or themes.
- No self-update and no third-party plugin download.

## Uncertainty

Discord's current Windows updater is closed source. Squirrel documentation matches the observed install layout, but Discord can change its process in the future. The launcher therefore observes files and the running executable rather than parsing updater log text or assuming one fixed core number.
