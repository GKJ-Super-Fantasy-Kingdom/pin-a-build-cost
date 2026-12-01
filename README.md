# Pin a Build Cost

Pin a building or upgrade to keep its material checklist beside the resource bar while you play. Close the building panel and you can still see what you need before you return to buy it.

## Installation

Get the released mod from [Thunderstore](https://thunderstore.io/c/super-fantasy-kingdom/p/GKJ/PinABuildCost/).

1. Select **Super Fantasy Kingdom** and your profile in Thunderstore Mod Manager. Use **Install with App** on this listing.
2. Allow the manager to install [BepInExPack](https://thunderstore.io/c/super-fantasy-kingdom/p/BepInEx/BepInExPack/) and [HideManagerGameObject_Config](https://thunderstore.io/c/super-fantasy-kingdom/p/BepInEx/HideManagerGameObject_Config/), then launch the modded game.

[Support GKJ Games on Ko-fi](https://ko-fi.com/gkj_games)

## Features

- Track one purchase at a time, including an unaffordable upgrade such as the Castle’s **Increase storage** or **Wall**.
- Each checklist row shows how much you have, the full cost, and any shortage. A check appears when you have enough, and the checklist uses the purchase card’s material icons when space allows.
- **Ready** means the purchase check passes. **Requirements Pending** means you have the materials but another rule still blocks the purchase.
- Building the tracked design on any plot clears a construction pin. An upgrade pin clears when that purchase completes on the chosen building. Demolishing a building also clears its upgrade pin.
- Continuing a kingdom restores the pin from its saved checkpoint at the current price. Replaying an earlier dawn restores that dawn’s pin. Old saves without a pin and new runs start empty.

## How to Use

1. Open a construction card or supported upgrade and choose **Pin Cost**. Click it with the mouse, or focus it with a controller and use the game’s confirm button.
2. For the shortcut, focus the offer and press **Tab** on keyboard, **Y** on Xbox, or **Triangle** on PlayStation by default. A panel with one offer also accepts the shortcut from another control, such as **Cancel** in Repair Church.
3. Choose **Replace Pin** on another offer to switch targets. Moving focus there keeps your original pin until you activate the button. Choose **Unpin** on the tracked offer to clear it. Your selection is recorded the next time the game saves a checkpoint.

### Configuration

Edit `BepInEx/config/sfk.pinabuildcost.cfg` in your mod profile after the first launch.

| Section | Setting | Default | Choices |
| --- | --- | --- | --- |
| HUD | Checklist | Full | **Full** shows all quantities and shortages. **MissingOnly** hides checked rows and keeps the purchase status. **Compact** shows icons, quantities, and checkboxes, with names when icons cannot fit. |
| HUD | Placement | Automatic | **Automatic** keeps the standard collision-aware placement. **PreferLeft** and **PreferRight** try the chosen side before falling back. |
| Notifications | ReadyNotification | false | When enabled, the game shows an alert when the pinned purchase becomes Ready. A purchase that's already Ready stays quiet. |
| Shortcuts | KeyboardShortcut | true | Disable the pin shortcut for keyboard and mouse. The button stays clickable. |
| Shortcuts | ControllerShortcut | true | Disable the pin shortcut for controllers. The button still supports focus and confirm. |

Ready alerts are limited to once per purchase per kingdom run. A replay uses the same alert history in the same profile. The history lives in `BepInEx/config/sfk.pinabuildcost.ready`, alongside the settings, and the pin itself stays in the kingdom checkpoint.

## Compatibility

This release was checked in the combined Human and Undead lineup on Super Fantasy Kingdom **0.8.071** (Steam build 27039786).

- Version 0.2.3 was tested on Super Fantasy Kingdom 0.8.070. The checklist follows changes to the game’s prices, available stock and purchase rules. Mods with private inventories or their own purchase menus can add pin support through the optional integration API. If a price cannot be read, the checklist shows **Cost Unavailable**.
- With [Daybook](https://thunderstore.io/c/super-fantasy-kingdom/p/GKJ/Daybook/) 0.4.2 and [Production Bottlenecks](https://thunderstore.io/c/super-fantasy-kingdom/p/GKJ/ProductionBottlenecks/) 0.2.2, opening the ledger or the Blocked Buildings list preserved the pin at both UI scales.
- With [LoneBonfire](https://thunderstore.io/c/super-fantasy-kingdom/p/ownlyme/LoneBonfire/) 1.1.1, a second Bonfire shows **Requirements Pending** when you have enough materials but already own a Bonfire.
- With [CheatMenu](https://thunderstore.io/c/super-fantasy-kingdom/p/ILM/CheatMenu/) 1.0.3, a doubled coin award reduced the pinned shortage by the full amount received.
- On game 0.8.067, [DemolishAll](https://thunderstore.io/c/super-fantasy-kingdom/p/sfkbutter/DemolishAll/) 1.0.3 failed to add its demolition button, so that action could not be tested. The game’s own demolition action cleared the demolished building’s upgrade pin.
- If a purchase lists one material twice, the checklist shows its combined total. **Ready** still follows the game’s purchase check, which can accept the two entries separately.
- The shortcut follows the game’s UI/Tab binding. If a panel disables that action and your binding uses a custom hold or release, click the pin button or use focused controller confirm.
- The HUD leaves room for native controls. If neither side has enough space, the checklist hides until space opens up and the target stays pinned.
- If another mod supplies a private purchase, reopen its card after continuing so it can provide its price and inventory again. The pin can return when the same owner and purchase can be identified.

## Screenshots

![Human Castle at 1× with a Storage pin, a two-ingot shortage, and Replace Pin under Wall.](docs/screenshots/current/human-castle-pin-1x.png)

**Human, 1× UI scale.** The restored Storage pin shows three of five ingots. Wall offers **Replace Pin**.

![Undead Castle at 1.5× with a Storage pin, a three-bone shortage, and Replace Pin under Wall.](docs/screenshots/current/undead-castle-pin-1p5x.png)

**Undead, 1.5× UI scale.** The restored Storage pin shows zero of three bone. **Unpin** is focused.

Captured with mod version 0.2.3 on game 0.8.070 at 1920 × 1080 with virtual controller input.

## Development

Set the build inputs in the [contributor guide](CONTRIBUTING.md#build-and-test) before running the build or package commands.

Build the [mod project](PinABuildCost.csproj) against the installed game and BepInEx profile. Set the MSBuild properties documented in the project when your install paths differ. See the [tests](tests) for available checks.

~~~powershell
dotnet build PinABuildCost.csproj -c Release
python package.py
~~~

The [Thunderstore player guide](thunderstore/README.md) supplies the packaged README.

## Contributing

See the [contributing guide](CONTRIBUTING.md) for workflow and issue reports.

## License and Credits

See the [repository license](LICENSE) for the mod code. Game assets retain their respective ownership.
