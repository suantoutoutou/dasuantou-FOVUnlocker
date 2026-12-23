# Dasuantou FOV Unlocker

[中文说明](README_CN.md) · [Releases](https://github.com/suantoutoutou/dasuantou-FOVUnlocker/releases) · [ODDBA](https://sns.oddba.cn/article/3xyvFbX6ssQ)

![FOV Unlocker cover](assets/cover.png)

An unofficial client-side mod for SPT 5.0.0 (IL2CPP) that extends the native vertical field-of-view slider from 50–75 to 50–150. Free to use under the repository license. For separate offline SPT or consensual private PvE only; do not install on the official online EFT client.

## Features
- Native settings slider and in-raid FOV adjustment.
- No server database or save-file modifications by the plugin.
- Does not explicitly patch ADS, optics, sensitivity or camera methods.
- No fixed game installation path and no added networking or telemetry in the plugin.

## Compatibility and limitations
The v0.2.1 development build was tested with SPT 5.0.0 (6f2bdd), EFT build 1.3.5.1.48982 and Fika 3.0.0 installed, in a solo raid at FOV 50, 95 and 150. The v1.0.0 distributed DLL was version-metadata patched rather than rebuilt; final v1.0.0 runtime verification has not been confirmed here. Multiplayer, headless, standalone SPT without Fika, all optics, persistence after restart, and other versions remain unverified. Extreme FOV causes perspective distortion. Avoid conflicting FOV mods.

## Install / uninstall
1. Close the game and back up Game.ini and any previous copy of this plugin.
2. Download the player ZIP from Releases, not the automatic source archive. Extract its BepInEx folder into the SPT game root.
3. Start the game and adjust the native FOV slider.
4. To uninstall, set FOV back to 75, save, close the game and remove only `BepInEx/plugins/Dasuantou.FOVUnlocker` (folder casing may differ).

If generated, `BepInEx/config/com.dasuantou.fovunlocker.cfg` has `[Test]` options `EnableV2` and `MaximumFov` (75–150). Restart after changing them.

## Build from source
Requires .NET 10 SDK and a local compatible SPT installation with generated interop assemblies. Run `Build.bat` on Windows and enter your own SPT root, or run:

```powershell
dotnet build Dasuantou.FOVUnlocker.csproj -c Release "-p:GameDir=C:\Games\SPT" --configfile NuGet.Config
```

Replace the example path with your installation. The source package does not include game DLLs. The functional C# source is unchanged from the previous v1.0.0 source package; the build path defaults were removed for portability. Debug symbols are disabled for future builds. A new build is not guaranteed to be byte-identical to the distributed metadata-patched DLL.

## Security and feedback
- [VirusTotal report for the original release ZIP (0/67 at submission)](https://www.virustotal.com/gui/file/b0cd47b1bb0516f3d320df5cc8b9c8c36af1da7a19d00e374b43357a1924bf84)
- DLL SHA256: `3cecf3bd4b3184d873891d177e24c6b48d15bd5b13e5eb41f174ab5ec4213105`
- Zero detections do not guarantee safety. Please report bugs via Issues with game version, mod list and relevant `FOVTEST` log lines after removing personal details.

Created and tested by 蒜头头头 (suantoutoutou), with ChatGPT coding assistance. Thanks to the SPT, SPTushonka, BepInEx, Harmony, Fika and ILSpy communities.
