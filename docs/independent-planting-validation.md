# Independent planting validation

## Scope

This protocol validates version `0.5.4` of the experimental independent planting flow.

The feature is restricted to item selectors whose context is:

- `Plant`;
- `AddFertiliser`.

It does not alter follower interactions, generic menus, inventory storage, saves or the dynamic base camera.

## Technical checkpoint

The implementation now covers:

1. independent selector creation;
2. ownership by initiating `PlayerFarming`;
3. suppression of global close only for planting/fertiliser construction;
4. one active selector per owner;
5. owner-specific hide callbacks and state restoration;
6. two-owner side-lane layout;
7. independent selection index and navigation delay per owner;
8. owner-specific accept and cancel input;
9. restoration of the original `UINavigatorNew` when fewer than two planting selectors remain;
10. prewarm of `ResourceCustomTarget` prefab and a two-object pool before gameplay;
11. detailed confirmation profiling;
12. fallback to original behavior when reflected contracts or input methods are unavailable.

The feature remains disabled by default.

## Preconditions

- Game closed before configuration or installation.
- Branch `agent/independent-planting` checked out.
- Runtime Diagnostics disabled.
- Interaction Recorder disabled.
- Two local players active with separate controllers.
- A save with at least two empty farm plots and more than one available seed type.

## Build and installation

```powershell
git switch agent/independent-planting
git pull

.\tools\configure-runtime-diagnostics.ps1 `
  -GamePath "C:\Games\Instalados\Cult of the Lamb" `
  -Enabled $false

.\tools\configure-interaction-recorder.ps1 `
  -GamePath "C:\Games\Instalados\Cult of the Lamb" `
  -Enabled $false

.\tools\configure-independent-planting.ps1 `
  -GamePath "C:\Games\Instalados\Cult of the Lamb" `
  -Enabled $false

.\tools\build-release.ps1

.\tools\install-local.ps1 `
  -GamePath "C:\Games\Instalados\Cult of the Lamb"

.\tools\configure-independent-planting.ps1 `
  -GamePath "C:\Games\Instalados\Cult of the Lamb" `
  -Enabled $true
```

Expected plugin log:

```text
Carregando COTLMP Base Freedom v0.5.4.
[BF-PLANT-PREWARM] PREFAB_READY
[BF-PLANT-PREWARM] POOL_READY
[BF-PLANT] STARTED
[BF-PLANT-NAV] STARTED
[BF-PLANT-LAYOUT] STARTED
[BF-PLANT-PERF] STARTED
```

A `POOL_PREPARE_FAILED` warning is acceptable only when followed by `fallback=prefab-only`. In that case the prefab load was still moved away from the confirmation.

## Focused test matrix

### A. Startup prewarm

1. Start the game after installing and enabling `0.5.4`.
2. Reach the title screen and load the save normally.

Pass criteria:

- plugin reaches `carregado com sucesso`;
- log contains `PREFAB_READY` or `PREFAB_ALREADY_READY`;
- no exception references `PlantingResourcePrewarmController`;
- any startup delay is limited to the loading phase and does not recur periodically.

### B. Simultaneous selector layout and input

1. Keep both players close together.
2. Player 1 opens one empty farm plot.
3. Player 2 opens a second plot.
4. Navigate independently with both controllers.

Pass criteria:

- Lamb menu remains in the left lane;
- Goat menu remains in the right lane;
- one control never moves the other selector;
- log contains `MULTIPLEX_ENTER owners=2`;
- no repeated frame-budget warnings occur while merely navigating.

### C. First confirmation after startup

1. With both selectors open, choose different seeds.
2. Player 1 confirms first.
3. Observe the shared frame hitch.
4. Leave Player 2 selector open for several seconds.

Pass criteria:

- one seed is consumed;
- the selected plot receives the correct resource target;
- Player 2 selector remains usable;
- confirmation hitch is substantially below the previous `1083.083 ms` measurement;
- log contains `CONFIRM`, `CONFIRM_BEGIN`, individual `STEP` entries and `CONFIRM_END`.

### D. Second confirmation in the same session

1. Player 2 confirms afterward.
2. Open two new selectors and confirm once more.

Pass criteria:

- no extra seed is consumed;
- no plot crossover occurs;
- repeated confirmations are not slower than the first;
- `ResourceCustomTarget.Create` duration identifies whether any residual delay remains in target creation or elsewhere.

### E. Fertiliser and regressions

1. Repeat one simultaneous confirmation with fertiliser when available.
2. Harvest wood, stone or berries.
3. Open one unrelated menu.
4. Separate the players and verify the dynamic camera.

Pass criteria:

- fertiliser is consumed once;
- unrelated interactions retain their previous behavior;
- camera remains functional;
- no periodic diagnostic pause returns.

## Diagnostic export

After closing the game:

```powershell
.\tools\export-interaction-diagnostics.ps1 `
  -GamePath "C:\Games\Instalados\Cult of the Lamb"
```

Expected file:

```text
diagnostics-local\interaction-session-latest.txt
```

The export includes:

- `[BF-PLANT-PREWARM]` load and pool timings;
- `[BF-PLANT]` lifecycle events;
- `[BF-PLANT-NAV]` selection and confirmation timings;
- `[BF-PLANT-LAYOUT]` lane application;
- `[BF-PLANT-PERF]` nested confirmation timings;
- plugin version, installed DLLs and configuration;
- exceptions and warnings from the same session.

## Immediate rollback

With the game closed:

```powershell
.\tools\configure-independent-planting.ps1 `
  -GamePath "C:\Games\Instalados\Cult of the Lamb" `
  -Enabled $false
```

The feature is runtime-configured and does not migrate or modify save data. Disabling it restores the original game selector behavior on the next launch.

## Stop conditions

Close the game and disable the feature immediately if any of these occurs:

- startup cannot reach the title screen;
- FPS collapse or repeated frame stalls;
- both selectors stop responding;
- one controller operates both selectors;
- confirmation consumes more than one item;
- the wrong plot receives the selected item;
- a player remains permanently inactive;
- an exception references a Base Freedom planting controller.
