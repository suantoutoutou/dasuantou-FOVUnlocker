# dasuantou FOV Unlocker 1.0.1

Adjust vertical field of view from **50 to 150** with the original SPT settings slider, even during a raid. Try **85 or 95** first. A wider view makes distant targets look smaller and stretches the edges of the screen.

## Installation

1. Close the game. Back up `Game.ini` and remove any previous copy of FOV Unlocker from `BepInEx/plugins`.
2. Extract the player ZIP into the SPT game folder containing `EscapeFromTarkov.exe`.
3. Check for `BepInEx/plugins/Dasuantou.FOVUnlocker/Dasuantou.FOVUnlocker.dll`.
4. Start SPT and adjust **Settings → Game → Field of view**. You can change it again during a raid.

## Optional ceiling

After the first launch, close the game and open `BepInEx/config/com.dasuantou.fovunlocker.cfg`. Under `[Test]`, set `MaximumFov` to a whole number from 75 to 150. For example, use `MaximumFov = 100` to stop the slider at 100. Restart the game to apply the change.

## Compatibility

- Client plugin for SPT 5.0.0. No server install or changes to your profile are needed.
- Avoid other mods that change the FOV slider or its limits. This plugin does not directly modify optics, ADS or mouse sensitivity.
- The original build was tested at 50, 95 and 150 in solo raids with Fika 3.0.0 installed. Multiplayer and individual scopes have not been fully tested.
- Use only with a separate SPT installation. Keep it out of the official online client.

## Removal

Set FOV back to 75 and save. Close the game and remove only `BepInEx/plugins/Dasuantou.FOVUnlocker`.

Developed by dasuantou (suantoutoutou) with ChatGPT coding assistance. Released under the MIT License.

## Build and verify

Requires the .NET 10 SDK plus a working Windows SPT 5.0.0 installation with generated IL2CPP interop assemblies. From the directory containing the project, run

```powershell
dotnet build Dasuantou.FOVUnlocker.csproj -c Release "-p:GameDir=C:\Games\SPT" --configfile NuGet.Config
```

Replace the sample path with the SPT root. The DLL is produced in `bin/Release/net10.0`. The included Build.bat provides an interactive alternative. Use `python package.py` after compiling to create player and source archives in `dist`.

## 1.0.1

First Forge build for SPT 5.0.0. The BepInEx display name now follows the Forge naming convention. The GUID, configuration path and slider behavior are unchanged from 1.0.0. Remove older copies before installing.

[Project](https://github.com/suantoutoutou/dasuantou-FOVUnlocker) · [中文说明](README_CN.md) · [MIT License](LICENSE.md) · [Third-party notices](THIRD_PARTY_NOTICES.md)
