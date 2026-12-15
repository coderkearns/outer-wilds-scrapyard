# Handoff TODO

## Current implementation

- New Horizons adds six physical blueprint artifacts: five beside the Timber Hearth launch-tower campfire and an Owlk gyroscope design at Brittle Hollow's Escape Pod crash site. All use the vanilla Hearthian paper prop instead of Nomai vases.
- `assets/ship-sketch.blend` and `assets/ship-sketch.glb` contain a custom Scout-ship paper sketch; the game still uses its vanilla paper prop because custom geometry needs an NH AssetBundle.
- Slate's options appear only while the matching blueprint is held. Completing his dialogue unlocks that upgrade for the save.
- Custom Ship Log Modes provides the always-available Ship Upgrades mode. Unlocked upgrades start disabled and can be toggled there.
- Engine thrust doubles translational thrust; gyroscope increases rotational thrust by 20%.
- Stealth engine mutes all ship thruster audio without reducing thrust while enabled.
- Hull armor halves the impact speed used in ship collision damage checks while enabled.
- Scout cannon launches the scout at four times normal speed, stuns/knocks back anglerfish, and uses normal ship collision damage.
- Ship color blueprint unlocks eight persistent exterior hull colors selectable in Ship Upgrades.
- Relay planets, tape recorders, and Slate's Shipyard dependency were removed.

## Verify in game

1. Pick up each blueprint artifact and confirm Slate offers **I found a blueprint!** only while it is held.
2. Complete Slate's dialogue and confirm the upgrade appears in Ship Upgrades.
3. Toggle each upgrade and verify its listed effect; toggle it off and verify baseline behavior returns.
4. Enable stealth, fly at full thrust near an anglerfish, and confirm the thrusters stay silent and it does not investigate.
5. Disable stealth and confirm thruster audio returns.
6. Unlock Ship Color; cycle all eight colors and confirm selection persists after a loop and restart.
7. Enable hull armor and compare ship impact damage with armor off.
8. Enable scout cannon; verify launch speed, ship collision damage, and anglerfish knockback/stun.
9. Confirm enabled state persists after a loop and a game restart.
10. Check OWML logs for missing prop paths, dialogue errors, or API errors.

## Current limits

- Blueprint artifacts reuse a vanilla Hearthian paper model; the custom Blender sketch remains source artwork because New Horizons requires a Unity AssetBundle to load custom geometry.
- Anglerfish have no health system; the scout cannon stuns and throws them back instead of damaging or killing them.
- In-game checks remain unrun in this Linux workspace.
