# Changelog

## 1.0.4

- The Lighthouse is now listed right below the Pro-flashlight in the Terminal store, with its name in the flashlight's light pink. Only the displayed text changes, so buying, sales and other store mods keep working.
- The Lighthouse info page title uses the same pink.
- New `[Shop] TerminalColorHex` setting (default `#FFB8D6`). Leave it empty to keep the Terminal's green.

## 1.0.3

- Fixed the Lighthouse disappearing after reloading a save. The item is cloned with LethalLib, whose template is hidden from Unity scene searches, and spawned copies inherited that, so the game never wrote them to the save file. Spawned Lighthouses are now visible to the game like any vanilla item.
- Slightly warmer default beam color `#FFCEBE` that keeps the rosy tint (was `#FFDCC8`). Configs still on a previous default are upgraded once; custom colors are kept.
- Logs a short diagnostic line when the ship's items are saved.

## 1.0.2

- Fixed the pocketed (shoulder/helmet) light becoming several times brighter after switching slots: HDRP skipped its lumen conversion when the beam was applied more than once.
- The shoulder/helmet light now stays in sync with the Lighthouse beam however it is turned on (slot switching, mouse wheel, `FlashlightToggle`, other players' view, late joiners).
- Warmer default beam color `#FFDCC8` (was `#FFE4EC`, which turned lilac when overexposed). Configs still on the old default are upgraded once; custom colors are kept.
- The vanilla Pro-flashlight is now found by its exact name before falling back to type ID 0.
- Logs light diagnostics (unit, intensity, shadows) at startup to help tune brightness.

## 1.0.1

- New minimalist package icon.

## 1.0.0

- Initial release of Lighthouse Flashlight.
- Adds a wide-angle (`155°`), long-range (`220m`), warm-rosy (`#FFE4EC`) flashlight with `20`-minute battery life, `30` credits default price, and `5 lbs` default weight.
- Pastel pink body and inventory icon built from the vanilla Pro-flashlight model.
- Reduced HDRP volumetric fog glare (`VolumetricDimmer`) for visual comfort.
- Syncs the player's helmet/shoulder light when pocketed or toggled via mods like `FlashlightToggle`.
- Full BepInEx configuration support.
