# Agent Notes

## Project map

- `OuterWildsScrapyard.cs`: OWML entry point, thrust multipliers, Harmony patches for ship audio/noise, and ship-log setup.
- `ShipUpgradesMode.cs`: persistent blueprint conditions and upgrade toggle UI.
- `planets/*.json`: New Horizons blueprint placements; `planets/slate-scrapyard-dialogue.xml`: Slate unlock dialogue.
- [OW Object Browser](https://raicuparta.github.io/ow-object-browser/): search game hierarchy paths for New Horizons props.
- `README.md`: supported versions, build/install command, player progression.
- Target: .NET Framework 4.8; OWML 2.16.3 and Outer Wilds 1.1.16.1372.

## Build and install

This workstation runs Linux. Use bash/POSIX commands and Linux paths; do not give or run Windows CMD/PowerShell commands or Windows paths.

The repository has no test project. Follow the `mcs` command in `README.md`; its references come from `$OWML` (default: `$HOME/.local/share/OuterWildsModManager/OWML`). Build output goes to `bin/Debug/`. After every successful code or content build, deploy the complete current package to `$OWML/Mods/CoderKearns.OuterWildsScrapyard/`; do not stop at `bin/Debug/`. Copy current planet JSON/XML into both `bin/Debug/planets/` and the live mod folder. Preserve `config.json`. If Outer Wilds is running, do not replace loaded files; ask the user to close it, then deploy.

Close Outer Wilds before replacing the DLL or assets. OWML does not hot-reload this mod's compiled code; restart the game after copying. Preserve `config.json` when updating an existing install, and remove obsolete mod files as the README directs.

`mcs` only compiles the DLL. Copy the current `planets/*.json` and `planets/*.xml` into both `bin/Debug/planets/` and the installed mod directory; compare the installed files with the source when content is missing. The OWML log reports the exact config path it loaded.

## GitHub releases

1. Check the latest GitHub release and use the next unused semantic version in `manifest.json`.
2. Build and deploy the package using the steps above; preserve `config.json`.
3. Create the ZIP with package files at its root:
   ```sh
   PACKAGE="/tmp/CoderKearns.OuterWildsScrapyard.zip"
   rm -f "$PACKAGE"
   (cd bin/Debug && zip -r "$PACKAGE" manifest.json addon-manifest.json default-config.json OuterWildsScrapyard.dll planets)
   ```
4. Commit with the eval `commit` helper; do not use `git add` or `git commit`. Push the branch before publishing.
5. Publish the ZIP and tag with GitHub CLI:
   ```sh
   VERSION="$(jq -r '.version' manifest.json)"
   PACKAGE="/tmp/CoderKearns.OuterWildsScrapyard.zip"
   gh release create "$VERSION" "$PACKAGE" --title "Outer Wilds Scrapyard $VERSION" --notes "Summarize user-visible changes and verification limits."
   ```
6. Verify the release page lists the expected tag and `CoderKearns.OuterWildsScrapyard.zip`.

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
