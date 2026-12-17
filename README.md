# LocalClock

Keep track of real-world time while playing **Space Engineers 1**. LocalClock shows your PC’s clock at the top center of the screen, with white text and a dark shadow. It follows your Windows clock format and shows seconds on first use.

**[Download LocalClock v1.0.1 for Windows](https://github.com/ElectricViper514/SE-LocalClock/releases/download/v1.0.1/LocalClock-v1.0.1.zip)** · [Release notes](CHANGELOG.md) · [Report a problem](https://github.com/ElectricViper514/SE-LocalClock/issues)

![LocalClock showing 12:25:24 above a planet in Space Engineers 1](LocalClock.jpg)

## Install with Pulsar Interim

For Windows with Pulsar Interim 2.4.3 (.NET 10).

1. Close Space Engineers and Pulsar. Extract **LocalClock-v1.0.1.zip** from the download above.
2. Paste `%APPDATA%\Pulsar\Legacy\Local` into the File Explorer address bar. Pulsar Interim uses the Legacy folder.
3. Copy **LocalClock.dll** and **LocalClock.xml** directly into that folder. Keep only one copy of the plugin.
4. Launch Pulsar Interim, enable **LocalClock** in Plugins and restart if prompted.
5. Load a world and look at the top center of the screen.

If the plugin is missing, check that the DLL is directly inside Local and that you downloaded the release ZIP. GitHub’s automatic source archives contain no compiled DLL.

## Change the display

Use the full HUD. LocalClock hides with the hidden or minimal HUD. Hold Ctrl and Shift, then tap the main keyboard **=** or **/** key (US layout). The numeric keypad uses different keys. These replace the old F9 and F10 shortcuts.

| Shortcut | Action |
| --- | --- |
| Ctrl + Shift + = | Cycle through Windows default, 12-hour and 24-hour time |
| Ctrl + Shift + / | Show or hide seconds |

| Format | Seconds on | Seconds off |
| --- | --- | --- |
| 12-hour | 9:05:07 PM | 9:05 PM |
| 24-hour | 21:05:07 | 21:05 |

Preferences save automatically. To follow Windows again, cycle back to **System**.

## Reset or uninstall

Settings live in `Storage\LocalClock.ini` under the active game data folder, including a custom `-appdata` folder. When you first load a world, LocalClock moves the old LocalClock.ini from that same folder into Storage if no new file exists. Separate profiles stay independent. To import settings into a custom profile, close the game and copy your old INI to its Storage folder before first use.

Close the game first. The following reset path assumes the default game folder. To reset preferences, delete `%APPDATA%\SpaceEngineers\Storage\LocalClock.ini`. To uninstall a manual copy, remove LocalClock.dll and LocalClock.xml from the Local folder.

## Build from source

Install the .NET 10 SDK and Space Engineers 1. From the repository root run the following command, adjusting the game path to match your Steam library.

```powershell
dotnet build -c Release -p:GameBin="D:\SteamLibrary\steamapps\common\SpaceEngineers\Bin64"
```

The DLL and optional plugin information XML appear under `bin\Release\net10.0`. Game assemblies are excluded.

## License

[MIT License](LICENSE) · Copyright (c) 2026 ElectricViper514.


