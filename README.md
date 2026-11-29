# Lighthouse Flashlight

A Lethal Company mod that adds the **Lighthouse Flashlight**, a high-output, wide-angle flashlight with a warm rosy beam, a light-pink body, and 20 minutes of battery life.

## Features

- Adds **Lighthouse Flashlight** to the Terminal store via [LethalLib](https://thunderstore.io/c/lethal-company/p/Evaisa/LethalLib/).
- Wide `155°` beam (`220m` range) with reduced HDRP volumetric fog glare so it lights up rooms and corridors without creating a blinding white wall in front of you.
- Warm white light with a soft rose tint (`#FFE4EC`) and a pastel pink body and inventory icon.
- Syncs the player's shoulder/helmet light when pocketed or toggled with mods like `FlashlightToggle` (`F` key), restoring the default helmet light when switching back to other flashlights.
- Full BepInEx configuration (`felip.LighthouseFlashlight.cfg`) for price, weight, battery duration, intensity, range, cone angles, fog glare, light color, and body tint.

## Configuration

Run the game once with the mod installed to generate `BepInEx/config/felip.LighthouseFlashlight.cfg`:

| Setting | Default | Description |
| --- | --- | --- |
| `ItemName` | `Lighthouse Flashlight` | Name shown in the Terminal and inventory |
| `Price` | `15` | Store price in credits (test default) |
| `WeightLbs` | `0` | Item weight in lbs (test default) |
| `BatteryDurationMinutes` | `20` | Battery life in minutes |
| `Intensity` | `3800` | Spotlight intensity in HDRP lumens |
| `Range` | `220` | Beam reach in meters |
| `SpotAngle` / `InnerSpotAngle` | `155` / `115` | Outer and inner cone angles in degrees |
| `ColorHex` | `#FFE4EC` | Light color in hex |
| `VolumetricDimmer` | `0.08` | Fog glare multiplier (`0` to `2`) |
| `BodyColorHex` | `#FFB8D6` | Flashlight body and icon tint in hex |

## Requirements

- [BepInExPack](https://thunderstore.io/c/lethal-company/p/BepInEx/BepInExPack/)
- [LethalLib](https://thunderstore.io/c/lethal-company/p/Evaisa/LethalLib/)

All players in a multiplayer lobby need the mod installed.

## Building from source

```bash
dotnet build -c Release -p:LethalCompanyDir="C:\Path\To\Lethal Company" -p:ThunderstoreProfileDir="C:\Path\To\Profile"
```

Pass `-p:InstallToThunderstore=false` if you only want the compiled DLL in `bin/Release/netstandard2.1/`.
