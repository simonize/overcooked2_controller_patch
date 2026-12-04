# Overcooked! 2 controller patch for macOS

A small [BepInEx](https://github.com/BepInEx/BepInEx) plugin that makes **Xbox Wireless Controllers
(Xbox Series X|S style) connected over Bluetooth** work in the native macOS version of
*Overcooked! 2* on Steam. Several controllers at once are supported, so two players can each use their own.

> Unofficial fan-made fix. Not affiliated with or endorsed by Team17, Ghost Town Games, Valve,
> Microsoft or Apple. It contains no game code or assets; you need your own copy of the game.

## Why this exists

On a Mac, Xbox controllers paired over Bluetooth work everywhere: in macOS, in Steam's Big Picture
overlay, in Apple Game Center. *Overcooked! 2*, however, ignores them completely. The title screen
waits for a button press that never arrives. Switching Steam Input on or off makes no difference.
People have reported this in the Steam forums since 2018, and Team17's
2023 "OSX Controller Update" that was meant to fix it was rolled back a day after release.

**The cause:** the game reads controllers through the *InControl* input library (version 1.5.12),
which recognises a controller only by the name Unity reports for it. An Xbox Wireless Controller over
Bluetooth reports itself as `Microsoft Xbox Wireless Controller`. None of the game's built-in
controller profiles accepts that name, so InControl files the controller as an "Unknown
Controller", and its buttons are never translated into anything the game listens for.

This plugin adds a controller profile for that name, with a button mapping measured on real hardware,
so that everything one player per controller needs works, including pausing with the ≡ button.

### Tested setup

| | |
|---|---|
| Computer | MacBook Pro 16" (M4 Max) |
| macOS | 26.6.2 (25G83) |
| Game | *Overcooked! 2*, Steam, native macOS build (Unity 2017.4.8f1, InControl 1.5.12) |
| BepInEx | 5.4.23.5, macOS universal pack, installed with gib |
| Controllers | 2 × Xbox Wireless Controller (Xbox Series X\|S), Bluetooth |

Other Macs and macOS versions will most likely work too, but haven't been tested.

## What works and what doesn't

| Works | Doesn't work |
|---|---|
| Both sticks, A, B, X, Y, LB, RB, both stick clicks, Menu (≡, pauses the game) and View | **LT / RT**: Unity's old Mac input never receives the triggers at all. With one controller per player you don't need them: chop / throw is X, and the game only uses the triggers when two players share one controller. |
| Several controllers at once, each controlling its own chef | **D-pad**: arrives rotated by 45° and reads as "up" while untouched, so it's left unmapped. The game only uses it as an alternative to the left stick and to B / Y. |
| A controller that drops out and reconnects is picked up again within about a second | **Button prompts** show PlayStation-style symbols. When the game asks for "X" / ✕, press **A** (it's the same bottom button). |

In-game controls follow the usual Xbox layout: **A** pick up / drop, **X** chop / throw, **B** dash,
**Y** emote, left stick to move.

## Installation

### 1. Before you start

- *Overcooked! 2* from Steam, installed and started at least once.
- Your controller(s) paired in **System Settings → Bluetooth**.
- **Turn Steam Input off for the game:** in Steam, right-click *Overcooked! 2* → **Properties → Controller**
  → **Disable Steam Input**. The patch works with the controller's own input, not Steam's translation of it.

### 2. Install BepInEx 5

BepInEx is the mod loader that loads this plugin into the game. It doesn't change any game files;
it's started through a Steam launch option.

#### Option A: with gib (easiest)

[gib](https://github.com/toebeann/gib) installs BepInEx and sets up Steam for you.

1. Download **BepInEx 5.4.23.5** for macOS:
   [`BepInEx_macos_universal_5.4.23.5.zip`](https://github.com/BepInEx/BepInEx/releases/download/v5.4.23.5/BepInEx_macos_universal_5.4.23.5.zip),
   and unzip it.
   > ⚠️ Use 5.4.23.5, **not** 5.4.23.6. BepInEx 5.4.23.6 rewrote its macOS run script, and gib
   > (0.10.3 at the time of writing) rejects it with *"BepInEx run script does not support macOS"*,
   > even though the pack is fine. For 5.4.23.6, use option B.
2. Run gib in Terminal:
   ```sh
   curl -fsSL https://cdn.jsdelivr.net/gh/toebeann/gib/gib.sh | bash
   ```
3. When it asks for the BepInEx pack, drag `run_bepinex.sh` from the unzipped folder into the Terminal
   window (or select it in Finder, press **⌥⌘C** to copy its path and **⌘V** to paste it) and press Return.
4. When it asks for the game, open the game folder from Steam (**right-click *Overcooked! 2* →
   Manage → Browse local files**) and drag **`Overcooked2.app`** into Terminal the same way.
5. Let gib quit Steam, set the launch options and test-launch the game. You can skip the optional
   "vanilla" shortcut it offers.

#### Option B: manually (works with any BepInEx 5 macOS pack, including 5.4.23.6)

1. Download the macOS pack from the [BepInEx releases](https://github.com/BepInEx/BepInEx/releases)
   (`BepInEx_macos_universal_….zip`) and unzip it.
2. Copy it into the game folder (adjust the first path to where your pack was unzipped):
   ```sh
   cd ~/Library/Application\ Support/Steam/steamapps/common/'Overcooked! 2'
   cp -R ~/Downloads/BepInEx_macos_universal_5.4.23.6/. .
   chmod u+x run_bepinex.sh
   xattr -dr com.apple.quarantine BepInEx libdoorstop.dylib run_bepinex.sh
   ```
   The `/.` also copies a hidden `.doorstop_version` file. The `xattr` line stops macOS from
   blocking the downloaded `libdoorstop.dylib`.
3. In Steam: **right-click *Overcooked! 2* → Properties → General → Launch Options**, and enter
   (with your own user name):
   ```
   "/Users/<you>/Library/Application Support/Steam/steamapps/common/Overcooked! 2/run_bepinex.sh" %command%
   ```

#### Check that BepInEx works

Start the game from Steam once and quit. The game folder should now contain `BepInEx/LogOutput.log`,
and `~/Library/Logs/Unity/Player.log` should contain lines starting with `[Message:   BepInEx]`.

### 3. Install the plugin

1. Download **`Overcooked2ControllerPatch.dll`** from the
   [latest release](https://github.com/simonize/overcooked2_controller_patch/releases/latest).
2. Put it in the game's `BepInEx/plugins` folder (create the folder if it isn't there yet):
   ```sh
   cd ~/Library/Application\ Support/Steam/steamapps/common/'Overcooked! 2'
   mkdir -p BepInEx/plugins
   cp ~/Downloads/Overcooked2ControllerPatch.dll BepInEx/plugins/
   ```
3. Turn the controllers on and start the game from Steam. Press **A** on the title screen.

## Checking the logs

The plugin writes two kinds of line, to both `~/Library/Logs/Unity/Player.log` and
`BepInEx/LogOutput.log` in the game folder. Both files are rewritten on every launch:

```
[Info   :Overcooked 2 Controller Patch] Patch applied: Xbox Wireless Controller profile will be registered
[Info   :Overcooked 2 Controller Patch] InControl devices: [Xbox Wireless Controller] [Xbox Wireless Controller]
```

One `[Xbox Wireless Controller]` per connected controller means everything works.
`[Unknown Controller]` means the patch isn't active for that controller (see troubleshooting).

## Troubleshooting

These are the problems that came up while getting this working, and what solved them.

- **gib says "BepInEx run script does not support macOS".** You're using BepInEx 5.4.23.6 or newer.
  Use 5.4.23.5 with gib, or install manually (option B).
- **Terminal says `event not found` or mangles the path.** zsh treats `!` inside double quotes
  specially, and the game folder is called `Overcooked! 2`. Put that part in single quotes, as in the
  commands above, or drag the folder into Terminal instead of typing it.
- **No BepInEx lines in the log at all.** The launch options aren't right, or macOS blocked
  `libdoorstop.dylib`. Check the launch options for typos and run the `xattr` line from option B.
- **The controller works in macOS and Steam but does nothing in the game.**
  - Check that **Steam Input is disabled** for the game (see step 1).
  - Look at the `InControl devices` line. If there's no `Patch applied` line, the plugin isn't
    in `BepInEx/plugins`. If it says `[Unknown Controller]`, your controller reports a different
    name; run the calibration tool below and open an issue with its output.
  - Check **System Settings → Privacy & Security → Input Monitoring**: the game reads controllers
    through low-level HID access, which macOS can restrict. Make sure **Overcooked2** and **Steam** are
    listed and switched on (add them with **+** if not), then restart the game.
- **The game asks for "X" but nothing happens.** The prompts are PlayStation-style; press **A**.
- **Triggers or D-pad do nothing.** Known limitation, see above.

### Uninstalling

Clear the Steam launch option for *Overcooked! 2* and the game runs without any mods again.
To remove everything, also delete `BepInEx/`, `run_bepinex.sh`, `libdoorstop.dylib` and
`.doorstop_version` from the game folder.

## FAQ

**Does this modify the game?** No. Game files aren't touched. The plugin changes how InControl
recognises controllers in memory while the game runs.

**Will Steam updates or "Verify integrity of game files" break it?** They only touch Steam's own files,
so BepInEx and the plugin stay in place. If a future update changed the InControl code this plugin
hooks into, the log would show a Harmony error and the game would run without the patch.

**Does it affect online play, saves or achievements?** No. It only changes how your own controllers
are read.

## How it works

InControl builds its list of controller profiles in the private method
`UnityInputDeviceManager.AddSystemDeviceProfiles()`, before it looks at the connected controllers.
A [Harmony](https://github.com/BepInEx/HarmonyX) postfix on that method inserts
`XboxSeriesMacBTProfile` at the front of the list (`systemDeviceProfiles`). The profile matches the
name `Microsoft Xbox Wireless Controller` (plus anything containing `Xbox Wireless Controller`) and
maps the raw Unity inputs like this:

| Control | Unity input |
|---|---|
| A / B / X / Y | button 0 / 1 / 3 / 4 |
| LB / RB | button 6 / 7 |
| View / Menu | button 10 / 11, sent as InControl's `Back` / `Start`, which is what the game listens for |
| Left / right stick click | button 13 / 14 |
| Left stick | analog 0 (right = +), analog 1 (up = −) |
| Right stick | analog 2 (right = +), analog 3 (up = −) |
| LT / RT | not visible to Unity |
| D-pad | analog 4 / 5, rotated by 45°, unmapped |

## Other controllers

Many other controllers fail on the Mac the same way (8BitDo, Switch Pro, GameSir and others have been
reported). The calibration tool in [`tools/ControllerCalibration`](tools/ControllerCalibration) helps you
find out what your controller looks like to the game:

1. Build it (see below). The build drops `Overcooked2ControllerCalibration.dll` into `BepInEx/plugins`.
2. Start the game. A box at the top of the screen asks for 20 controls one at a time.
   Press **N** to skip a control that doesn't register and **R** to start over.
3. Quit and look for `Calibration finished:` in `~/Library/Logs/Unity/Player.log`. You'll find
   the controller's name (`Unity joysticks: [...]`) and every button and axis number there.
4. Delete `Overcooked2ControllerCalibration.dll` from `BepInEx/plugins` again.

With that list you can write a profile like `XboxSeriesMacBTProfile.cs` for your controller.
Issues with calibration output and pull requests with new profiles are welcome.

## Building from source

You need macOS, the [.NET SDK](https://dotnet.microsoft.com/download) (tested with .NET 11), and
*Overcooked! 2* installed. The build references the game's own `Assembly-CSharp.dll` from your
installation. That file is never part of this repository.

```sh
git clone https://github.com/simonize/overcooked2_controller_patch.git
cd overcooked2_controller_patch/src/Overcooked2ControllerPatch
dotnet build -c Release
```

The plugin ends up in `bin/Release/net35/`. If BepInEx is installed, the build also copies it straight
into the game's `BepInEx/plugins`. If your Steam library is somewhere else, add
`-p:GameDir="/path/to/Overcooked! 2"`. The plugin targets .NET Framework 3.5, because the game runs
on Unity 2017.4's .NET 3.5 runtime.

### Looking at the game's input code yourself

To investigate another controller, you can decompile InControl's classes from your own copy of the game
with [ILSpy's command line](https://github.com/icsharpcode/ILSpy):

```sh
dotnet tool install -g ilspycmd
export PATH="$PATH:$HOME/.dotnet/tools"
export DOTNET_ROLL_FORWARD=Major   # needed if ilspycmd was built for an older .NET than you have installed
DLL="$HOME/Library/Application Support/Steam/steamapps/common/"'Overcooked! 2'"/Overcooked2.app/Contents/Resources/Data/Managed/Assembly-CSharp.dll"
ilspycmd -l c "$DLL" | grep -i -E 'xbox|UnityInputDevice'
ilspycmd -t InControl.XboxOneMacProfile "$DLL" > XboxOneMacProfile.cs
```

Keep decompiled code for your own reference only. Don't commit it: it's the game's code, not ours.
A `decompiled/` folder is already in `.gitignore`.

## Credits

- [Overcooked2DS4BT](https://github.com/AlvinHV/Overcooked2DS4BT) by AlvinHV, the DualShock 4 fix
  that showed the way (and whose project setup this one started from)
- [BepInEx](https://github.com/BepInEx/BepInEx) and [HarmonyX](https://github.com/BepInEx/HarmonyX)
- [gib](https://github.com/toebeann/gib) by toebeann, for painless BepInEx installs on macOS
- InControl by Gallant Games, the input library the game uses

## License

[MIT](LICENSE) © 2026 simonize
