# Contributing and development

## Project overview

Outer Wilds Scrapyard adds six physical blueprints for six upgrades through New Horizons. Ship Color is at Timber Hearth's launch-tower campfire; Hull Armor is at Brittle Hollow's Hanging City entrance; Stealth Engine is inside the Vessel in Dark Bramble; Owlk Gyroscope is at the Stranger's Light Side Docking Bay when Echoes of the Eye is installed; Scout Cannon is at Giant's Deep's Construction Yard; Nomai Engine Thrust is outside Ember Twin's High Energy Lab. Each blueprint uses the vanilla Hearthian paper prop. Slate's dialogue checks the held blueprint and unlocks its upgrade; Custom Ship Log Modes provides the persistent Ship Upgrades menu.


Source map:

- `OuterWildsScrapyard.cs` — OWML entry point, thrust multipliers, ship audio/noise patches, and ship-log setup.
- `ShipUpgradesMode.cs` — persistent blueprint conditions and upgrade toggle UI.
- `planets/*.json` — New Horizons blueprint placements.
- `planets/slate-scrapyard-dialogue.xml` — Slate's blueprint dialogue.
- `assets/ship-sketch.blend` and `assets/ship-sketch.glb` — source artwork; the game currently uses its vanilla paper prop.

Keep upgrade condition names consistent across C#, planet JSON, and dialogue XML. Blueprint pickup conditions must match the dialogue's `RequiredCondition`; the dialogue unlock condition must match the ship-log mode.

## Build and install

Target: .NET Framework 4.8, OWML 2.16.3, Outer Wilds 1.1.16.1372. The repository has no test project. This workstation runs Linux; use bash/POSIX commands and Linux paths. Build with Mono `mcs` and assemblies from your OWML installation:

```sh
scripts/build.sh
```

To also copy the complete build to `$OWML/Mods/CoderKearns.OuterWildsScrapyard/`, run:

```sh
scripts/deploy-live.sh
```

Set `OWML` to another OWML install root if needed. The scripts build with Mono `mcs`; `build.sh` recreates `bin/Debug/` and copies the manifest files and planet JSON/XML. `deploy-live.sh` rebuilds, then copies the package without replacing an existing `config.json`. Close Outer Wilds before deployment; do not replace loaded files. Restart the game after copying because OWML does not hot-reload compiled code. The OWML log reports the exact config path it loaded.

## In-game verification

Enable New Horizons and Custom Ship Log Modes in OWML Mod Manager. Use a fresh save or one with known upgrade conditions.

1. Pick up each blueprint and confirm Slate offers **I found a blueprint!** only while it is held.
2. Complete Slate's dialogue and confirm the upgrade appears in Ship Upgrades.
3. Toggle each upgrade and check its listed effect; toggle it off and confirm baseline behavior returns.
4. Enable stealth, use full thrust near an anglerfish, and check thruster audio and detection. Confirm impacts can still make noise. Disable stealth and confirm thruster audio returns.
5. Unlock Ship Color, cycle all eight colors, and confirm the hull and saved selection update after a loop and restart.
6. Compare ship impact damage with hull armor enabled and disabled.
7. Check scout launch speed, normal ship collision damage, and anglerfish stun/knockback.
8. Check that upgrade state persists after a loop and restart.
9. Review `$OWML/Logs/latest.txt` for mod load errors, missing prop paths, dialogue errors, or API errors.

Do not claim prop placement or runtime behavior is valid until checked in game. This Linux workspace has Outer Wilds and OWML installed, but in-game checks have not been run.

## Development constraints

- Use the [OW Object Browser](https://raicuparta.github.io/ow-object-browser/) to look up New Horizons object paths. Match existing New Horizons JSON/XML schema and vanilla object paths.
- Keep upgrade condition names consistent across `ShipUpgradesMode.cs`, planet JSON, and dialogue XML. Blueprint pickup conditions must match the dialogue's `RequiredCondition`; dialogue unlock conditions must match the ship-log mode.
- Stealth must suppress ship thrust audio and thrust-noise radius without changing thrust. Preserve impact noise; do not mute the whole ship.
- Update `README.md` when player-facing behavior changes. Keep verification instructions here current when behavior changes.
- This mod logs through `ModHelper.Console.WriteLine`. For runtime diagnosis, add specific temporary log lines and remove them before finishing. Do not assume a console command or hotkey exists; this mod defines none.

## GitHub releases

1. Check the latest GitHub release and set `manifest.json` to the next unused semantic version.
2. Commit with the eval `commit` helper; do not use `git add` or `git commit`. Push the branch before publishing.
3. Run `scripts/release.sh "Summarize user-visible changes and verification limits."`. It rebuilds `bin/Debug/`, creates `/tmp/CoderKearns.OuterWildsScrapyard.zip` with package files at its root, and publishes a GitHub release tagged with the manifest version. Set `PACKAGE` to change the ZIP path.
4. To install that build locally, run `scripts/deploy-live.sh` separately after closing Outer Wilds. It preserves an existing `config.json`.
5. Verify the release page lists the expected tag and `CoderKearns.OuterWildsScrapyard.zip`.

## Current limits and ideas

- Custom blueprint geometry needs a New Horizons Unity AssetBundle. The custom ship sketch is source artwork only; blueprints use the vanilla paper prop.
- Anglerfish have no health system, so scout hits stun and knock them back rather than damage or kill them.
- Longer-term ideas: a Timber Hearth ship workshop, additional ship visuals or models, a flight HUD, headlights, faster engines, warp technology, and further durability upgrades. These are ideas, not implemented features.
