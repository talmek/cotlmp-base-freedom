# COTLMP Base Freedom

An independent C# companion plugin for the Cult of the Lamb local multiplayer modding ecosystem. Its purpose is to make cooperative gameplay less restrictive by improving the base camera and giving players more independence during shared activities.

[Português (Brasil)](README.pt-BR.md)

## Status

The default branch contains version **0.6.0**, a development milestone with local in-game validation recorded in the project history. There is no published binary release. The two-player expansion (0.14.0 and 0.19.3 RC) remains in open pull requests and is not part of this version; the expansion has not been validated in a real two-player session. Three- and four-player support is an objective, not a verified capability of this plugin. This is not an online multiplayer implementation.

## Features in 0.6.0

- Progressive camera zoom in the base, based on active player separation, with restoration of the original camera limits outside supported conditions.
- Independent seed and fertiliser selectors for two local players, separate navigation and layout, and original inventory consumption and planting callbacks.
- Optional runtime diagnostics and focused interaction recording for development.
- Local build, installation and metadata analysis tools.

Camera, planting and diagnostics are disabled by default. A shared frame pause may occur when confirming planting; see [validation and known limitations](docs/independent-planting-final.md). The recorded results are historical and do not establish compatibility with newer game or mod versions.

## Build and install on Windows

Prerequisites: a legally obtained installation of Cult of the Lamb, a working compatible BepInEx and COTLMP installation, PowerShell and the .NET SDK (8 or compatible). Back up saves before experimenting with mods. Close the game.

From the repository root, set the example path to your actual game installation:

```powershell
$GamePath = "C:\Games\Cult of the Lamb"
.\tools\setup-references.ps1 -GamePath $GamePath
.\tools\build-release.ps1
.\tools\install-local.ps1 -GamePath $GamePath
```

The build produces `artifacts/Release/COTLMP.BaseFreedom.dll`. Check the BepInEx log after launching. Enable the desired features individually in the plugin configuration only after verifying the baseline.

```ini
[Base Camera]
Enabled = true

[Independent Planting]
Enabled = true
```

To uninstall, close the game and remove only the `BepInEx/plugins/COTLMP.BaseFreedom` directory from the game installation.

## Development and contributions

See [bootstrap instructions](docs/bootstrap-guide.md), [camera validation](docs/base-camera-prototype.md) and [planting validation](docs/independent-planting-final.md). Report reproducible problems with game, BepInEx and COTLMP versions, player count and a minimal reproduction; remove personal information from logs before sharing.

Game assemblies, assets, saves, decompiled sources, generated metadata and raw diagnostics must remain local. This repository does not grant rights to the game or third-party mods. Cult of the Lamb belongs to its respective rights holders; this is an unofficial, independent plugin, not affiliated with the game developer or publisher.

**Publication status:** source licensing and historical distribution review are pending. No open-source license is granted by this README.
