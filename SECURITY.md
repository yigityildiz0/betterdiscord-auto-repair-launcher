# Security policy

## Supported version

Security fixes are made for the latest release only.

## Report a vulnerability

Open a private security advisory from the repository's **Security → Advisories → New draft advisory** page. Do not post tokens, private logs, or full Windows user paths in a public issue.

## Security model

- No telemetry, analytics, remote command, plugin download, or launcher self-update.
- No administrator requirement.
- No scheduled task, startup entry, service, or permanent watcher.
- Discord's original updater is executed but never replaced, renamed, patched, or blocked.
- Actual BetterDiscord injection is delegated to the official `BetterDiscord/cli` executable found in its exact WinGet package location and validated by its version output. The general executable `PATH` is not trusted. An advanced user may explicitly set `BDARL_BDCLI` to a manually verified official binary.
- A repair is limited to one per launch and protected by a per-channel mutex and cooldown.
- The BetterDiscord ASAR is backed up before the CLI can replace it.

## Unsigned binaries

Release executables are currently not Authenticode-signed. Verify the release ZIP with `SHA256SUMS.txt`, inspect the public source, or build it yourself. A hash proves file integrity relative to the release page; it is not a substitute for a trusted code-signing certificate.

## Third-party code

The release does not bundle BetterDiscord, Discord, the BetterDiscord CLI, plugins, or themes. The official CLI is installed separately from its official WinGet package. See [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md).
