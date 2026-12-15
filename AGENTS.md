# Agent Notes

## Project map

- `OuterWildsScrapyard.cs`: OWML entry point, thrust multipliers, Harmony patches for ship audio/noise, and ship-log setup.
- `ShipUpgradesMode.cs`: persistent blueprint conditions and upgrade toggle UI.
- `planets/*.json`: New Horizons blueprint placements; `planets/slate-scrapyard-dialogue.xml`: Slate unlock dialogue.
- `README.md`: supported versions, build/install command, player progression.
- Target: .NET Framework 4.8; OWML 2.16.3 and Outer Wilds 1.1.16.1372.

## Build and install

The repository has no test project. Follow the `mcs` command in `README.md`; its references come from `$OWML` (default: `$HOME/.local/share/OuterWildsModManager/OWML`). Build output goes to `bin/Debug/`. After building, copy output files to `$OWML/Mods/CoderKearns.OuterWildsScrapyard/` as shown in the README.

Close Outer Wilds before replacing the DLL or assets. OWML does not hot-reload this mod's compiled code; restart the game after copying. Preserve `config.json` when updating an existing install, and remove obsolete mod files as the README directs.

`mcs` only compiles the DLL. Copy the current `planets/*.json` and `planets/*.xml` into both `bin/Debug/planets/` and the installed mod directory; compare the installed files with the source when content is missing. The OWML log reports the exact config path it loaded.

## In-game verification

1. Enable New Horizons and Custom Ship Log Modes in OWML Mod Manager.
2. Start a fresh save or use a save where upgrade conditions are known. Pick up each blueprint, carry it to Slate, and finish the unlock dialogue.
3. Open the Ship Upgrades ship-log mode. Toggle upgrades with Interact; verify labels, thrust changes, and saved state after a loop/restart.
4. For Stealth Engine, enable it and use full thrust near an anglerfish. Verify thruster audio is muted and thrust-noise detection does not alert it. Verify ship impacts can still alert it. Disable the upgrade and verify normal engine audio/noise returns.
5. Check `$OWML/Logs/latest.txt` for mod load errors, New Horizons prop-path failures, dialogue errors, or Harmony/API errors.

In-game checks need Outer Wilds with the listed dependencies enabled. This Linux workspace has the game and OWML installed, but do not claim runtime verification unless the game was launched and these interactions were observed.

## OWML diagnostics

- This mod logs through `ModHelper.Console.WriteLine`; inspect live or final output in `$OWML/Logs/latest.txt`.
- Add temporary, specific log lines for runtime diagnostics, then remove them before finishing.
- Do not assume a console command or hotkey exists. This mod currently defines no runtime commands.

## Editing rules

- Keep upgrade condition names consistent across `ShipUpgradesMode.cs`, planet JSON, dialogue XML, and tests/docs.
- Blueprint pickup conditions must match the dialogue's `RequiredCondition`; the dialogue's unlock condition must match the ship-log mode.
- Stealth suppresses the ship's thrust audio and thrust-noise radius. Preserve impact noise; do not mute the whole ship or change thrust when toggling stealth.
- Match existing New Horizons JSON/XML schema and vanilla object paths. Do not claim a prop placement is valid until checked in-game.
- Update `README.md` and `TODO.md` when player-facing behavior or verification steps change.
