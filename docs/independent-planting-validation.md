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

## Validated behavior through 0.5.4

Confirmed locally:

- two selectors remain open at the same time;
- each controller navigates only its owner selector;
- different seeds can be selected and planted independently;
- exactly one selected seed is consumed;
- fertiliser selection is independent;
- the dynamic base camera remains operational;
- side-lane layout prevents selector overlap;
- resource prefab and pool prewarm complete successfully;
- no Base Freedom exception was observed.

## Confirmed performance bottleneck

Detailed profiling proved that the remaining confirmation pause is not caused by resource creation, inventory mutation, audio or crop updates.

Observed seed confirmation:

- `ResourceCustomTarget.Create`: `1.101 ms`;
- `Inventory.ChangeItemQuantity`: `2.850 ms`;
- `UIMenuBase.Hide(bool)`: `1066.913 ms`;
- complete confirmation: `1076.519 ms`.

Observed fertiliser confirmation:

- `ResourceCustomTarget.Create`: `0.100 ms`;
- `Inventory.ChangeItemQuantity`: `0.329 ms`;
- `UIMenuBase.Hide(bool)`: `558.120 ms`;
- complete confirmation: `562.934 ms`.

The remaining hitch is inside the original animated selector hide path.

## 0.5.5 checkpoint

Version `0.5.5` adds `IndependentPlantingFastHideController`.

When two distinct players have planting or fertiliser selectors active:

1. both selector instance IDs are marked as belonging to the concurrent session;
2. when either selector calls `UIMenuBase.Hide(false)`, the existing `immediate` argument is changed to `true`;
3. the original `UIMenuBase.Hide` method still executes and retains its callbacks, state restoration and destruction;
4. the expensive DOTween exit animation is bypassed only for selectors that belonged to that two-owner session;
5. unrelated menus and normal single-selector sessions keep the original animation;
6. eligibility is removed on hide or selector destruction.

Expected startup log:

```text
[BF-PLANT-HIDE] STARTED mode=immediate-for-two-owner-session
```

Expected confirmation log for both owners:

```text
[BF-PLANT-HIDE] FORCE_IMMEDIATE ... reason=selector-belonged-to-two-owner-session
```

## Focused test

1. Open two seed selectors simultaneously.
2. Confirm with Player 1.
3. Confirm with Player 2 after the first selector has disappeared.
4. Repeat once with fertiliser.
5. Confirm that layout, ownership, destination and single-item consumption remain correct.
6. Observe whether the short hitch disappears from both confirmations.

The detailed profiler remains active. `UIMenuBase.Hide(bool)` should fall from hundreds of milliseconds to a small single-frame value.

## Diagnostic export

After closing the game:

```powershell
.\tools\export-interaction-diagnostics.ps1 `
  -GamePath "C:\Games\Instalados\Cult of the Lamb"
```

The export includes:

- `[BF-PLANT]` lifecycle events;
- `[BF-PLANT-NAV]` navigation timings;
- `[BF-PLANT-LAYOUT]` lane assignment;
- `[BF-PLANT-PREWARM]` resource preparation;
- `[BF-PLANT-PERF]` nested confirmation timings;
- `[BF-PLANT-HIDE]` immediate-hide decisions.

## Rollback

After the controlled session:

```powershell
.\tools\configure-independent-planting.ps1 `
  -GamePath "C:\Games\Instalados\Cult of the Lamb" `
  -Enabled $false
```
