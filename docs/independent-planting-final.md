# Independent planting — final milestone

## Final scope

Version `0.6.0` keeps only the validated functional layers:

- independent selector lifecycle for `Plant` and `AddFertiliser`;
- one selector owner per `PlayerFarming`;
- simultaneous per-owner navigation and confirmation;
- separate side-lane layout for Lamb and Goat;
- original game callbacks, inventory consumption and plot destination.

## Validated behavior

Local sessions confirmed:

- two selectors remain open simultaneously;
- each controller navigates only its own selector;
- both players can plant independently;
- fertiliser selection is independent;
- exactly one selected item is consumed;
- the selected item reaches the expected plot;
- the dynamic base camera remains operational;
- no Base Freedom exception was observed in the validated functional path.

## Known limitation

A brief shared frame pause can occur when confirming a planting or fertiliser choice.

Focused profiling isolated the cost inside the original selector `OnHideStarted` path:

- first four-item seed selector: approximately `1042 ms`;
- second four-item seed selector: approximately `551 ms`.

Resource creation, inventory mutation, audio, layout and navigation were measured in only a few milliseconds. Experiments with prewarm, immediate hide and direct close did not remove the `OnHideStarted` cost.

The optimization was intentionally stopped because further work would require bypassing or reimplementing internal player-state and selector-cleanup logic, creating a disproportionate risk of stuck players, ghost menus and reserved plots. Planting is also a lower-frequency manual action after follower automation becomes available.

## Removed experiments

The final runtime does not include:

- confirmation profiler patches;
- resource prewarm;
- immediate-hide override;
- direct-close replacement.

Those experiments are retained only in the historical validation documents and Git history.

## Runtime configuration

The feature remains disabled by default for explicit opt-in and rollback:

```ini
[Independent Planting]
Enabled = true
```

The standard configuration script is:

```powershell
.\tools\configure-independent-planting.ps1 `
  -GamePath "C:\Games\Instalados\Cult of the Lamb" `
  -Enabled $true
```
