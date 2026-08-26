# Contributing

Thanks for helping improve the launcher.

## Before opening an issue

1. Reproduce on the latest release.
2. Run the launcher's diagnostic mode or collect the channel log.
3. Remove Windows user names, private paths, account details, plugin lists, and tokens.
4. Include Windows version, Discord channel/version, launcher version, BetterDiscord CLI version, and the visible error code.

## Pull requests

- Keep the launcher short-lived and current-user only.
- Do not add scheduled tasks, startup entries, services, updater interception, telemetry, self-update, plugin downloads, or administrator requirements.
- Add a failing test before changing behavior.
- Run `./scripts/build.ps1` and `git diff --check`.
- Never use a real Discord process in automated tests.

By contributing, you agree that your contribution is licensed under the MIT License.
