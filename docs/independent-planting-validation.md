# Independent planting validation

## Scope

Validate independent planting and fertiliser selectors for two local players without enabling broad runtime diagnostics.

## Safety setup

With the game closed:

```powershell
.\tools\configure-runtime-diagnostics.ps1 `
  -GamePath "C:\Games\Instalados\Cult of the Lamb" `
  -Enabled $false

.\tools\configure-interaction-recorder.ps1 `
  -GamePath "C:\Games\Instalados\Cult of the Lamb" `
  -Enabled $false

.\tools\configure-independent-planting.ps1 `
  -GamePath "C:\Games\Instalados\Cult of the Lamb" `
  -Enabled $true
```

## Validated behavior through 0.5.2

Confirmed locally:

- two selectors remain open at the same time;
- each controller navigates only its owner selector;
- different seeds can be selected and planted independently;
- exactly one selected seed is consumed;
- fertiliser selection is independent;
- the dynamic base camera remains operational;
- side-lane layout prevents selector overlap;
- no Base Freedom exception was observed.

## Open performance issue

Version 0.5.2 measured a confirmation callback at approximately one second. Almost all of the frame time was spent inside the original game selection callback, not in the navigation or layout controller.

Do not repeat gameplay validation until the focused source review of the confirmation pipeline is complete.

## Focused static review

The focused export must include:

- `ResourceCustomTarget.cs`;
- `Inventory.cs`;
- `InventoryItem.cs`;
- `Structures_FarmerPlot.cs`;
- `StructureBrain.cs`;
- `Structure.cs`;
- `ObjectiveManager.cs`;
- `AudioManager.cs`;
- the already reviewed farm-plot and selector classes.

Generate it from `agent/game-knowledge-infrastructure`:

```powershell
.\tools\export-focused-decompiled-sources.ps1
```

The resulting ZIP is local diagnostic material and must not be added to Git.

## Detailed confirmation profiling

Version 0.5.3 prepares a scoped profiler that is active only while confirming a planting or fertiliser selector with at least two owners. It records nested durations for:

- selector click and hide lifecycle;
- `InventoryItem.Init`;
- `AudioManager.PlayOneShot`;
- `ResourceCustomTarget.Create`;
- `Inventory.ChangeItemQuantity`;
- `FarmPlot.UpdateCropImage` and `UpdateWatered`;
- `FarmPlot.PlantSeed` and `Structures_FarmerPlot.PlantSeed`;
- objective completion.

The profiler does not change method arguments, return values or execution order.

## Rollback

After any controlled session:

```powershell
.\tools\configure-independent-planting.ps1 `
  -GamePath "C:\Games\Instalados\Cult of the Lamb" `
  -Enabled $false
```
