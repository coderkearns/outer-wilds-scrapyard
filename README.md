# Outer Wilds Scrapyard

Outer Wilds Scrapyard adds five ship upgrades, found as physical blueprint artifacts and installed through Slate.

## Install from a GitHub release

1. Close Outer Wilds.
2. Download `CoderKearns.OuterWildsScrapyard.zip` from the [latest GitHub release](https://github.com/coderkearns/outer-wilds-scrapyard/releases/latest).
3. Extract the ZIP contents into `OWML/Mods/CoderKearns.OuterWildsScrapyard/`. The archive has `manifest.json` at its root.
4. In OWML Mod Manager, install and enable New Horizons and Custom Ship Log Modes.

On Linux, the default OWML path and install command are:

```sh
OWML="${OWML:-$HOME/.local/share/OuterWildsModManager/OWML}"
MOD="$OWML/Mods/CoderKearns.OuterWildsScrapyard"
mkdir -p "$MOD"
unzip -o CoderKearns.OuterWildsScrapyard.zip -d "$MOD"
```

For upgrades, remove obsolete files from the existing mod folder before extracting. Preserve `config.json` if you need its settings.

## Progression

1. Pick up a blueprint and keep holding it.
2. Talk to Slate and choose **I found a blueprint!**
3. Read his installation dialogue.
4. Open the **Ship Upgrades** ship-log mode and select an upgrade to read its description.
5. Press Interact to switch it on or off.

Unlocked upgrades persist per save. Both start off.

## Upgrade effects

- **Nomai engine thrust**: doubles engine thrust power.
- **Owlk gyroscope**: increases rotational thrust by 20%.
- **Stealth engine**: mutes ship thruster audio and suppresses thrust noise without reducing thrust. Impacts can still make noise.
- **Hull armor**: halves impact speed used in ship collision damage checks while enabled.
- **Scout cannon**: launches the scout at four times normal speed. A scout hit stuns and knocks back an anglerfish; a ship collision uses normal ship damage.
- **Ship color**: cycles the ship's exterior hull through eight colors in the Ship Upgrades ship-log mode. Color choice persists per save.

## Blueprint locations

- **Timber Hearth**: beside the village launch-tower campfire. Nomai engine thrust, stealth engine, hull armor, scout cannon, and ship color.
- **Brittle Hollow**: at the Escape Pod crash site. Owlk gyroscope.
- Blueprints use the vanilla Hearthian paper prop, not Nomai vases or whiteboard scrolls.

## Verify in game

1. Pick up each blueprint artifact and confirm Slate offers **I found a blueprint!** only while it is held.
2. Complete Slate's dialogue and confirm the upgrade appears in Ship Upgrades.
3. Toggle each upgrade and verify its listed effect; toggle it off and verify baseline behavior returns.
4. Enable stealth, fly at full thrust near an anglerfish, and confirm the thrusters stay silent and it does not investigate.
5. Disable stealth and confirm thruster audio returns.
6. Unlock Ship Color; cycle each color and confirm the exterior hull updates and selection persists after a loop and restart.
7. Enable hull armor and compare ship impact damage with armor off.
8. Enable scout cannon; verify launch speed and ship collision damage, then hit an anglerfish and verify knockback and stun.
9. Confirm enabled state persists after a loop and a game restart.
10. Check OWML logs for missing prop paths, dialogue errors, or API errors.

## Requirements

- Outer Wilds 1.1.16.1372
- OWML 2.16.3
- New Horizons 1.29.9
- Custom Ship Log Modes 1.2.1
- Mono `mcs` compiler and OWML/game assemblies

## Build and install

Close Outer Wilds first. Build against the assemblies in your OWML install, then copy the package:

```sh
OWML="${OWML:-$HOME/.local/share/OuterWildsModManager/OWML}"
MOD="$OWML/Mods/CoderKearns.OuterWildsScrapyard"
mkdir -p bin/Debug/planets "$MOD/planets"

mcs -target:library -langversion:latest \
  -out:bin/Debug/OuterWildsScrapyard.dll \
  -r:"$OWML/netstandard.dll" \
  -r:"$OWML/Assembly-CSharp.dll" \
  -r:"$OWML/OWML.Common.dll" \
  -r:"$OWML/OWML.ModHelper.dll" \
  -r:"$OWML/0Harmony.dll" \
  -r:"$OWML/UnityEngine.dll" \
  -r:"$OWML/UnityEngine.CoreModule.dll" \
  -r:"$OWML/UnityEngine.UIModule.dll" \
  -r:"$OWML/UnityEngine.UI.dll" \
  -r:"$OWML/UnityEngine.InputLegacyModule.dll" \
  -r:"$OWML/UnityEngine.TextRenderingModule.dll" \
  *.cs

cp manifest.json addon-manifest.json default-config.json bin/Debug/
cp planets/*.json planets/*.xml bin/Debug/planets/
cp -a bin/Debug/. "$MOD/"
```

Set `OWML` to another OWML install root if needed. Enable New Horizons and Custom Ship Log Modes in OWML Mod Manager.
