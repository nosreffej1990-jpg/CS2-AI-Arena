# CS2 AI ARENA — Bot Controller + Smarter Bot

## Pinned upstream packages

- Bot Controller v0.10.3 — Windows Metamod package and CounterStrikeSharp API package.
- CS2 Smarter Bot v1.10.6 — BotState plugin package.
- Upstream projects: https://github.com/XBribo/CS2-Bot-Controller and https://github.com/ed0ard/CS2-Smarter-Bot.

The Smarter Bot README explicitly requires Bot Controller. Its project references \`BotControllerApi.dll\` with \`Private=false\`; install the matching Controller CSS API package alongside the Metamod plugin.

## Installation implemented in the launcher

The Integrations window downloads the official release archives over HTTPS, verifies each pinned SHA-256, validates archive paths, and installs into \`game/csgo/addons\`. Existing files are backed up under \`%LocalAppData%\\CS2AIArena\\Integrations\\backups\`. A local manifest records installed paths and backup mappings. Restore removes managed files and restores files that existed before installation.

The launcher does not bundle upstream binaries in its own executable or repository. This avoids redistributing third-party components and keeps release versions explicit.

## Current pinned hashes

| Package | SHA-256 |
|---|---|
| BotController-MM-windows-0.10.3.zip | \`7c09a5301ce02d153b800d9caf1a588378eb7d2b00949d44dca82137bb0c20e8\` |
| BotController-CSS-API-0.10.3.zip | \`49d47a7311e5389d1c54e42d1ad59ac453a023d28528083f4f47a9f228f4f6ea\` |
| BotState.zip v1.10.6 | \`db2775d9f0155db50a1ad3fd0f401751757f82c9c2a37df7c2f22c8d94149b5c\` |

## Safety and limitations

- Intended only for offline bot matches and private servers controlled by the user.
- Requires a compatible CS2 server installation, Metamod:Source and CounterStrikeSharp. The launcher installs the two named projects' packages; it does not install the general Metamod or CounterStrikeSharp frameworks.
- It does not change \`gameinfo.gi\`, Steam launch options, anti-cheat settings, or matchmaking configuration.
- File presence is not proof that the server loaded a plugin. Restart the server and inspect its plugin logs / use the upstream \`bc_status\` command.
- Upstream projects are AGPL-3.0. The launcher downloads official release packages at install time; it does not bundle modified upstream source or binaries. Review upstream license notices before redistributing or modifying them.
- Bot Controller's upstream README documents Windows and Linux server packages. This launcher currently downloads the Windows package only.
