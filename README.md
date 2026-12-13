# Radial Scroll & Walk

[![Total Downloads](https://img.shields.io/github/downloads/leatherneck6017/TLD-RadialScrollWalk/total.svg?label=total%20downloads)](https://github.com/leatherneck6017/TLD-RadialScrollWalk/releases)
[![Latest Downloads](https://img.shields.io/github/downloads/leatherneck6017/TLD-RadialScrollWalk/latest/total.svg?label=latest%20downloads)](https://github.com/leatherneck6017/TLD-RadialScrollWalk/releases/latest)

Two small upgrades for the radial menu in The Long Dark: flip through pages when a category has more items than fit, and keep walking while the radial is open.

Check out [Lithar's showcase video](https://www.youtube.com/watch?v=wi-HU-6LTBk) to see it in action.

The FOOD, DRINK and FIRST AID radials only have room for a handful of items, and anything past that just doesn't show up. This mod splits the list into pages you can flip through with the mouse wheel, so every item is reachable. It also lets you keep moving with the movement keys while you pick something, instead of stopping dead every time you open the radial.

## Features

- Mouse wheel flips through pages in the FOOD, DRINK and FIRST AID radials when there are more items than arms.
- A page counter like (2/3) shows next to the item name while a category has more than one page.
- Optional keys for previous and next page, on top of the mouse wheel.
- Walk with the movement keys while the radial is open. The camera stays still so the mouse can still pick items, and sprinting is blocked.
- No more short stop when the radial closes while you're walking.
- Walking turns itself off while any other menu is open, like the inventory, map or a confirmation popup, and on a controller, since the left stick picks items there.

## Requirements
- The Long Dark (tested on v2.61)
- MelonLoader v0.7.2
- ModSettings

## Settings
Find them in OPTIONS > MOD SETTINGS > RADIAL SCROLL & WALK.

- **Enable paging**: turns the pages and the mouse wheel on or off.
- **Previous page key** and **Next page key**: optional keys for flipping pages. None by default.
- **Walk while radial is open**: lets you walk while the radial is open. Keyboard and mouse only.

## Compatibility
- Works with Walk While Eating, so you can keep walking after eating from the radial.
- Works with TinyTweaks' Pause On Radial. Game time slows way down while the radial is open, so you'll walk in slow motion.

## Installation
<details><summary>Instructions</summary>

1. Install MelonLoader v0.7.2 and ModSettings.
2. Put the `RadialScrollWalk` folder (with `RadialScrollWalk.dll` and `manifest.json`) in your `Mods` folder.

</details>

## Credits

- Hinterland Studio for creating this amazing game
- The TLD Modding Discord for feedback and guidance

## Building from Source
<details><summary>Instructions</summary>

1. Set `TLDPath` in `src/RadialScrollWalk/RadialScrollWalk.csproj` to your The Long Dark folder.
2. Build `RadialScrollWalk.slnx` in Release. The build copies the files to `Mods/RadialScrollWalk` and relaunches the game.

</details>

## Issues

If you encounter any, please report them on the [GitHub Issues](https://github.com/leatherneck6017/TLD-RadialScrollWalk/issues) page or contact me directly on the [TLD Modding Discord](https://discord.gg/tldmodding) (@leatherneck6017).

## AI Disclaimer

AI tools were used during development for research and troubleshooting. All code was reviewed and tested in-game.

## License

This project is open source and available under the [MIT License](LICENSE.txt).
