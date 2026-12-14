# Handoff TODO

## Current implementation

- New Horizons adds two physical blueprint scrolls: Nomai engine thrust near the Timber Hearth launch-tower campfire, and an Owlk gyroscope design at Brittle Hollow's Escape Pod crash site.
- Slate's options appear only while the matching blueprint is held. Completing his dialogue unlocks that upgrade for the save.
- Custom Ship Log Modes provides the always-available Ship Upgrades mode. Unlocked upgrades start disabled and can be toggled there.
- Engine thrust increases translational thrust by 25%; gyroscope increases rotational thrust by 20%.
- Relay planets, tape recorders, and Slate's Shipyard dependency were removed.

## Verify in game

1. Pick up each scroll and confirm Slate offers **I found a blueprint!** only while it is held.
2. Complete Slate's dialogue and confirm the upgrade appears in Ship Upgrades.
3. Toggle each upgrade and verify its thrust effect; toggle it off and verify baseline thrust returns.
4. Confirm enabled state persists after a loop and a game restart.
5. Check OWML logs for missing prop paths, dialogue errors, or API errors.

## Current limits

- Both scrolls reuse a vanilla Nomai scroll model; no custom blueprint artwork is bundled.
- In-game checks remain unrun in this Linux workspace.
