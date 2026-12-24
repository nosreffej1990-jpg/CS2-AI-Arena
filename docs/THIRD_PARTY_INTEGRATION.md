# Third-party integration plan

## Decision

Use **CS2 Bot Improver** as the first upstream baseline for better offline/private-match bots. Do not rewrite its existing bot improvements from scratch.

Upstream:
- CS2 Bot Improver: https://github.com/ed0ard/CS2-Bot-Improver
- Releases: https://github.com/ed0ard/CS2-Bot-Improver/releases
- CS2 Smarter Bot: https://github.com/ed0ard/CS2-Smarter-Bot
- CS2 Bot Controller: https://github.com/XBribo/CS2-Bot-Controller

## Why this baseline

The upstream Bot Improver currently documents improvements for aim/combat, situational grenade use, movement and bot-stuck cases, strategy/awareness, economy, and per-bot personalities. Its release page currently shows v1.4.10 (25 November 2026). These capabilities map directly to the project's initial goals: less predictable opponents, better spacing and movement, more useful utility, and varied bot behavior.

## Integration strategy

1. Treat Bot Improver as the initial **bot-behavior foundation** for offline and self-hosted private matches.
2. Build our own CS2 AI ARENA launcher and configuration/diagnostics layer around it. The launcher mascots (ChatGPT/AK-47, Claude/M4A4, Gemini/Desert Eagle) are illustrative UI characters only.
3. Do not initially install CS2-Smarter-Bot or Bot-Controller as separate duplicate plugins. Bot Improver already credits several related projects, including these components. Audit the exact release package and dependency graph first to avoid overlapping hooks, patches, or incompatible versions.
4. Evaluate Bot Controller separately only if we later need additional low-level bot control not exposed by the selected Bot Improver build.
5. Keep upstream components isolated and version-pinned. Record upstream URL, release/tag, commit, local modifications, and checksums for every imported artifact.
6. Add custom CS2 AI ARENA behavior only where tests demonstrate a gap: map-wide role distribution, anti-clumping, adaptive rotations, utility selection/lineups, stuck detection/recovery, and difficulty/personality profiles.
7. Preserve a reversible installation: backup original CS2 files/configuration, provide uninstall/restore, and never silently overwrite user files.

## Licensing and redistribution gate

- CS2 Bot Improver repository states **AGPL-3.0**, except its `Panel/` directory, which is **PolyForm Strict 1.0.0**.
- CS2-Smarter-Bot states **AGPL-3.0**.
- CS2-Bot-Controller states **AGPL-3.0**.
- Do not copy, bundle, modify, or redistribute the upstream `Panel/` code/assets under the assumption that the whole repository is AGPL. Its stated PolyForm Strict license is a separate restriction.
- Before shipping modified or bundled AGPL components, review the complete license texts and comply with source-offer, notices, corresponding-source, and network-use obligations as applicable. If the distribution model is unclear, keep the upstream tool as a separately installed user-managed dependency and obtain legal review before redistribution.
- Keep third-party notices and exact license files in the repository for any component actually redistributed.

## Compatibility and safety gate

Bot Improver documents its intended use as offline bot matches and self-hosted private games. Do not use it in Valve official matchmaking, FACEIT, or third-party public servers. Do not add VAC bypass, anti-cheat evasion, stealth, or memory-injection features.

Before enabling an upstream release:
- Verify the CS2 build and the upstream release compatibility notes.
- Test on a disposable/offline setup first.
- Confirm launch, map load, bot spawn, movement, aim, grenades, round transitions, and shutdown.
- Capture logs and measure game stability/FPS.
- Verify that returning to normal CS2 play restores the original game configuration.

## Milestone: integration spike

1. Inspect the current CS2 AI ARENA repository and Windows build pipeline.
2. Create an integration manifest and version pin; do not vendor binaries yet.
3. Have the user install/test the upstream Bot Improver release separately on an offline/private setup.
4. Record observed behavior and failures.
5. Only then implement launcher detection, configuration, status checks, and safe enable/disable/restore workflows.

## Current status

Planning decision recorded. No upstream source, binaries, Panel code, or game files have been copied or modified by this commit.

## Verified installation notes from upstream README

The upstream Windows guide describes this flow:
1. Download and extract the Windows release archive (`CS2BotImprover.zip`; it also documents a separate `CS2BotImprover_rules_unchanged.zip` for dedicated servers that are not exclusively bot-match servers).
2. Keep `Panel.exe` separate; its `Panel/` licensing is not the same as the main AGPL-3.0 project.
3. Copy the remaining package files into the CS2 `game/csgo` directory.
4. Launch the upstream panel, select **Bot Mode**, and launch CS2.

The upstream README also documents that switching between its bot mode and normal online mode involves restoring a backed-up `gameinfo.gi` and changing the `-insecure` launch option. Therefore, CS2 AI ARENA must **not** silently install this package or toggle launch options. A future guided installer must:
- Show the exact files and launch options that will change.
- Create and verify backups before any change.
- Require an explicit user confirmation.
- Provide a tested restore-to-normal-mode workflow.
- Clearly state that Bot Improver is for offline bot matches/private bot games, not Valve matchmaking, FACEIT, or public third-party servers.

Source: upstream `README.md` at https://github.com/ed0ard/CS2-Bot-Improver/blob/main/README.md. Re-check this guide and the selected release at implementation time because paths, package contents, and compatibility may change.
