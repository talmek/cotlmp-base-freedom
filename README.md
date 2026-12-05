# COTLMP Base Freedom

Independent C# companion plugin for the Cult of the Lamb local multiplayer modding ecosystem. It aims to make everyday base interactions local to the player who initiated them while preserving original game callbacks, inventory, saves and lifecycle behavior.

[Português (Brasil)](README.pt-BR.md)

## Status and scope

Development version **0.19.10** (release candidate, no published binary). Designed for **two local players only**. It does not implement online multiplayer or claim support for three or four players. Requires a compatible, separately installed COTLMP multiplayer base and BepInEx. Optional third-party addons are not required by name.

All gameplay features and diagnostic collectors are disabled by default. Historical in-game tests cover earlier camera, planting and follower-interaction milestones. The current cooperative expansion has automated validation reported by its development PRs but has not been validated in a real two-player session. Compatibility with current game and mod versions remains unverified.

## Features

- **Base Camera:** progressive shared-camera zoom based on player separation in the base.
- **Independent Planting:** per-player seed and fertiliser menus, with original callbacks and inventory consumption. A shared frame pause during confirmation is a known historical limitation.
- **Independent Follower Interactions:** separate follower wheels for two players; global interfaces remain serialized to one owner. Special quests, tutorials and cinematics retain their original flow.

### Experimental cooperative expansion

| Module | Configuration section | Status |
| --- | --- | --- |
| Automatic recovery | Recovery | Runtime validation pending |
| Cooperative ping | Coop Ping | Runtime validation pending |
| Cooperative camera | Smart Camera | Runtime validation pending |
| Area transitions | Area Transitions | Partial |
| Ownership indicators | Ownership Indicators | Runtime validation pending |
| Independent prompts | Independent Prompts | Runtime validation pending |
| Cooperative building | Coop Building | Runtime validation pending |
| Independent base work | Independent Base Work | Runtime validation pending |

Building uses the game's singleton placement cursor; two simultaneous cursors are not supported. See the [test matrix](docs/coop-expansion-test-matrix.md) and [technical documentation index](docs/README.md). Enable features individually after baseline validation.

## Build and install (Windows)

Use a legally obtained game installation, compatible BepInEx and COTLMP, PowerShell and a .NET SDK compatible with the project. Back up saves and close the game. From the repository root, adjust the example installation path:

```powershell
$GamePath = "C:\Games\Cult of the Lamb"
.\tools\setup-references.ps1 -GamePath $GamePath
.\tools\build-release.ps1
.\tools\install-local.ps1 -GamePath $GamePath
```

The build produces `artifacts/Release/COTLMP.BaseFreedom.dll`. Check the BepInEx log, then enable desired features in `BepInEx/config/com.kauay.cotlmp.basefreedom.cfg`. To uninstall, close the game and remove only the plugin directory under `BepInEx/plugins/COTLMP.BaseFreedom`.

## Development and contributions

See the [bootstrap guide](docs/bootstrap-guide.md), [technical documentation](docs/README.md) and [validation matrix](docs/coop-expansion-test-matrix.md). Include game, mod and BepInEx versions, player count and reproduction steps when reporting issues. Remove personal information from diagnostics before sharing.

Third-party assemblies, assets, saves, decompiled sources, generated metadata and raw diagnostics must remain local. This is an unofficial project, not affiliated with the game developer or publisher. Third-party rights remain with their respective holders.

## License

Original project code and documentation for which the project contributors hold the necessary rights are available under the [MIT License](LICENSE). Cult of the Lamb, Unity, BepInEx, Harmony, COTLMP and other third-party components retain their respective licenses and rights. This license does not authorize redistribution of third-party game files, mods or materials. Obtain required dependencies separately from their authorized sources.
