# LocalClock

A local-time overlay for Space Engineers 1 by ElectricViper. The clock appears at the top center of the screen in a world. It starts in your Windows time format with seconds visible.

| Shortcut | Action |
| --- | --- |
| Ctrl + Shift + F9 | Cycle through Windows default, 12-hour and 24-hour time |
| Ctrl + Shift + F10 | Show or hide seconds |

Your choices persist between sessions. To reset them, close the game and delete `%APPDATA%\SpaceEngineers\LocalClock.ini`.

## Install on Windows

Tested with Pulsar Interim 2.4.3 on .NET 10. For a manual install, close the game and copy LocalClock.dll and LocalClock.xml from the binary release to `%APPDATA%\Pulsar\Legacy\Local`. Launch Pulsar Interim and enable LocalClock under Plugins. Restart if prompted. Use only one copy of the plugin.

## Build from source

Install the .NET 10 SDK and Space Engineers 1. From the repository root run the following command, adjusting the game path to match your Steam library.

```powershell
dotnet build -c Release -p:GameBin="D:\SteamLibrary\steamapps\common\SpaceEngineers\Bin64"
```

The DLL and optional plugin information XML appear under `bin\Release\net10.0`. Game assemblies are excluded. To uninstall a manual copy, close the game and remove both files from the Local folder.

## 1.0.0

Initial release with local system time, automatic Windows format detection, manual format selection and saved preferences.

## License

[MIT License](LICENSE) © 2026 ElectricViper514.
