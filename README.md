# Outer Wilds Scrapyard

OWML/New Horizons prototype for the ship-upgrade progression in `MOD.md`.

## Current playable slice

- Adds Scrapyard Relay near Timber Hearth and Brittle Hollow Relay near Brittle Hollow.
- Spawns Slate's default shipyard on Scrapyard Relay.
- Places a Hearthian recorder at each relay; each carries a separately attributed design.
- Engine blueprint is Nomai-derived; gyroscope design is Owlk-derived from the Stranger's rotating ringworld.
- Picking up a blueprint reveals the shared `Ship Blueprints` ship-log entry.
- Slate has a one-time dialogue response for each discovered design.
- The engine blueprint increases translational thrust by 25%; the gyroscope blueprint increases rotational thrust by 20%.
- Each unlocked upgrade reapplies once when the solar-system scene loads.

Both sites use Hearthian recorder props; no faction-specific blueprint art is bundled. The custom ship model, Timber Hearth scrapyard, paint/custom parts, and more upgrades remain unimplemented. Slate responds to discovered Nomai and Owlk-derived designs.

## Requirements

- Outer Wilds 1.1.16.1372
- OWML 2.16.3
- New Horizons 1.29.9
- Slate's Shipyard 0.2.1
- .NET SDK with .NET Framework 4.8 targeting support

New Horizons 1.29.9 and Slate's Shipyard 0.2.1 are installed in the mounted Windows OWML setup. For other setups, install Slate through [OWML Mod Manager](owmods://install-mod/Locochoco.SlateShipyard) or download [release 0.2.1](https://github.com/loco-choco/SlateShipyard/releases/download/v0.2.1/Locochoco.SlateShipyard.zip).

## Build and install

Run `dotnet build`. Copy the complete output folder to the active OWML `Mods/CoderKearns.OuterWildsScrapyard` directory. Keep New Horizons and Slate's Shipyard enabled.

## In-game check

With both dependencies enabled, start a save, visit Scrapyard Relay, and confirm Slate's shipyard appears. Pick up either recorder, talk to Slate in the village, then board the ship and confirm its thrust upgrade. Check OWML logs for malformed config or missing prop-path errors.

## Current limits

- Both New Horizons and Slate's Shipyard are required.
- No Unity editor; custom ship model and Timber Hearth scrapyard remain unfinished.
- `dotnet` is unavailable; source compilation used Mono against the mounted Windows game and OWML assemblies.
- In-game checks remain unrun; this environment cannot launch the Windows game.
