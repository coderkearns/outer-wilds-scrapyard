# Handoff TODO

## Current state

- OWML mod adds two New Horizons relay planetoids, pickupable blueprint records, a Slate shipyard pad, and two ship-thrust upgrades.
- Engine design is attributed to Nomai technology. Rotational-stability design is Owlk-derived from the Stranger's rotating ringworld. These factions and visual identities must remain separate.
- Slate gets one-time dialogue options gated by each blueprint fact.
- Dependencies found on the mounted Windows setup: New Horizons 1.29.9 and Slate's Shipyard 0.2.1. The project targets OWML 2.16.3 and Outer Wilds 1.1.16.1372.
- Current pickups are Hearthian recorders. No faction-specific blueprint artwork or custom ship assets are included.

## Verify on Windows

1. Build with `dotnet build` using the .NET Framework 4.8 targeting pack.
2. Keep New Horizons and Slate's Shipyard enabled in OWML Mod Manager.
3. Launch the game and confirm both relay bodies load without New Horizons errors.
4. Pick up the Nomai engine record; verify its ship-log fact and Slate's matching dialogue option.
5. Pick up the Owlk-derived rotational design; verify its separate fact and dialogue option.
6. Board the ship after each discovery and check thrust and rotational handling.
7. Check the OWML log for config, dialogue, missing-object, and API errors.

## Blockers and remaining work

- No Unity editor or custom AssetBundles. A distinct custom vehicle, Nomai/Owlk-styled blueprint props, and a true Timber Hearth scrapyard are not implemented.
- Slate's Shipyard supplies launch pads, not a vehicle. Do not describe the current pad as a working custom-ship builder.
- No in-game test has run; the Windows game could not be launched from the Linux workspace.
- The source compiled with Mono against the mounted Windows game assemblies, but `dotnet build` was not run here.
- No `LICENSE` is present. Public visibility does not grant reuse rights; ask the owner before adding a license.

## Next steps

- Run the Windows build and in-game checks above; fix any observed config or dialogue errors.
- If the owner permits Unity, create and test a custom vehicle AssetBundle with a style distinct from both Nomai and Owlk technology.
- Implement the Timber Hearth surface workshop, its next-loop note, and workshop growth stages from `MOD.md`.
- Keep faction labels and styles distinct in new assets, dialogue, ship-log text, and code.
