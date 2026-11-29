# Lighthouse Flashlight

A Lethal Company mod that adds the **Lighthouse Flashlight**, a high-output, wide-angle flashlight with a warm rosy beam, a light-pink body, and 20 minutes of battery life.

## Features

- Adds **Lighthouse Flashlight** to the Terminal store via [LethalLib](https://thunderstore.io/c/lethal-company/p/Evaisa/LethalLib/).
- Wide `155°` beam (`220m` range) with reduced HDRP volumetric fog glare so it lights up rooms and corridors without creating a blinding white wall in front of you.
- Warm white light with a soft peach-rose tint (`#FFCEBE`) and a pastel pink body and inventory icon.
- The shoulder/helmet light matches the Lighthouse beam when the flashlight is pocketed or toggled with mods like `FlashlightToggle` (`F` key), including what other players see, and goes back to the default helmet light for other flashlights.
- Full BepInEx configuration (`Muowl.LighthouseFlashlight.cfg`) for price, weight, battery duration, intensity, range, cone angles, fog glare, light color, and body tint.

## Configuration

Run the game once with the mod installed to generate `BepInEx/config/Muowl.LighthouseFlashlight.cfg`:

| Setting | Default | Description |
| --- | --- | --- |
| `ItemName` | `Lighthouse Flashlight` | Name shown in the Terminal and inventory |
| `Price` | `30` | Store price in credits |
| `TerminalColorHex` | `#FFB8D6` | Item name color in the Terminal store (empty = default green) |
| `WeightLbs` | `5` | Item weight in lbs |
| `BatteryDurationMinutes` | `20` | Battery life in minutes |
| `Intensity` | `3800` | Spotlight intensity in HDRP lumens |
| `Range` | `220` | Beam reach in meters |
| `SpotAngle` / `InnerSpotAngle` | `155` / `115` | Outer and inner cone angles in degrees |
| `ColorHex` | `#FFCEBE` | Light color in hex |
| `VolumetricDimmer` | `0.08` | Fog glare multiplier (`0` = none, `1` = full, max `2`) |
| `GlowIntensity` / `GlowRange` | `35` / `12` | Near-lens ambient fill intensity and range in meters |
| `BodyColorHex` | `#FFB8D6` | Flashlight body and icon tint in hex |

## Requirements

- [BepInExPack](https://thunderstore.io/c/lethal-company/p/BepInEx/BepInExPack/)
- [LethalLib](https://thunderstore.io/c/lethal-company/p/Evaisa/LethalLib/)

All players in a multiplayer lobby need the mod installed and should use the same config values (config is not synced over the network).

## Building from source

```bash
dotnet build -c Release -p:LethalCompanyDir="C:\Path\To\Lethal Company" -p:ThunderstoreProfileDir="C:\Path\To\Profile"
```

Pass `-p:InstallToThunderstore=false` if you only want the compiled DLL in `bin/Release/netstandard2.1/`.
