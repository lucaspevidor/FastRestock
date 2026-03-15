# Fast Restock

Fast Restock is a lightweight MelonLoader mod for GHPC that removes the player's weapon restock delay by patching the game's `LoadoutManager` logic.

## Features
- Reduces by a lot the restock time for the current player only.
- Simple configuration via MelonLoader preferences.
- Optional console logging for debugging.

## Requirements
- GHPC (Radian Simulations)
- MelonLoader installed for the game (supports MelonLoader-managed mods)
- Built against .NET Framework 4.7.2 (project targets C# 7.3)

## Installation
1. Download the latest release from [here](https://github.com/lucaspevidor/FastRestock/releases/tag/v1.0.0) or build the project in Visual Studio (Release). The mod assembly will be the compiled DLL (for example `FastRestock.dll`).
2. Copy the compiled DLL to the game's `Mods` folder (the root `Mods` directory where MelonLoader loads managed mods).
3. Start the game. MelonLoader will load the mod automatically.

## Configuration
The mod uses MelonLoader's built-in preferences system. After the first run a preferences file will be created under MelonLoader's user data. The available settings are:

- `Enabled` (bool) — Enable or disable the mod. Default: `true`.
- `RestockSpeed` (float) — Time in seconds to use for restock. Default: `0.05` (50 ms).
- `LogToConsole` (bool) — If `true`, the mod logs restock events to MelonLoader's console. Default: `false`.

## Behavior
The mod patches `LoadoutManager.SetUpNextRestockSegment` and short-circuits the restock segment timer for the player's unit only. Non-player units are unchanged.

## Troubleshooting
- If the mod does not load, ensure MelonLoader is installed and the DLL is placed in the correct `Mods` folder.
- If the game updates and the mod stops working, internal field names used via reflection may have changed; the patch may require updating.

## Development
- Project targets `.NET Framework 4.7.2`; keep target framework when building.
- Harmony is used for runtime patching; MelonLoader provides a Harmony dependency at runtime.

## Credits
- Author: lucaspevidor

## License
- This project is licensed under [GPL-v3 License](./LICENSE)
