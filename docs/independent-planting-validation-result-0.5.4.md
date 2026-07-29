# Independent planting validation result — 0.5.4

## Environment

- Plugin: `COTLMP Base Freedom 0.5.4`.
- Game file version: `2022.3.62.7762112`.
- Runtime Diagnostics: disabled.
- Interaction Recorder: disabled.
- Independent Planting: enabled for the controlled session.
- Two local players active in the base.

The raw log and gameplay video remain outside Git.

## Functional result

Still validated:

- two planting selectors remain independent;
- side-lane layout remains correct;
- each controller operates only its own selector;
- the selected seed reaches the expected plot;
- exactly one item is consumed;
- fertiliser selection remains independent;
- no Base Freedom exception was observed.

## Prewarm result

The prewarm completed successfully during plugin startup:

- `ResourceCustomTarget` prefab load: `5.146 ms`;
- two-instance pool preparation: `7.307 ms`.

During confirmation, the previously suspected operation became inexpensive:

- seed `ResourceCustomTarget.Create`: `1.101 ms`;
- fertiliser `ResourceCustomTarget.Create`: `0.100 ms`.

Therefore the synchronous resource load and pool initialization were real first-use costs, but they were not the source of the remaining confirmation hitch.

## Confirmed bottleneck

Seed confirmation:

- `InventoryItem.Init`: `0.054 ms`;
- audio: `0.029 ms`;
- `ResourceCustomTarget.Create`: `1.101 ms`;
- `Inventory.ChangeItemQuantity`: `2.850 ms`;
- crop and water visual updates combined: below `0.020 ms`;
- selector `OnHideStarted`: `0.512 ms`;
- `UIMenuBase.Hide(bool)`: `1066.913 ms`;
- complete confirmation: `1076.519 ms`.

Fertiliser confirmation:

- `ResourceCustomTarget.Create`: `0.100 ms`;
- `Inventory.ChangeItemQuantity`: `0.329 ms`;
- crop and water updates combined: `0.207 ms`;
- selector `OnHideStarted`: `0.007 ms`;
- `UIMenuBase.Hide(bool)`: `558.120 ms`;
- complete confirmation: `562.934 ms`.

The remaining pause is therefore inside the original animated selector hide path. The gameplay video also places the visible hitch at the point where the selected overlay closes.

## Relevant original behavior

`UIMenuBase.Hide(false)` starts the normal hide coroutine. The item selector hide animation:

1. kills existing selector tweens;
2. creates scale and fade DOTween operations;
3. waits through two realtime animation stages;
4. eventually hides and destroys the selector.

The same session ended with DOTween safe-mode reports for missing targets, reinforcing that the selector animation path is not healthy in the simultaneous-overlay scenario.

## 0.5.5 decision and implementation

A narrow Harmony prefix was added to `UIMenuBase.Hide(bool)`:

- detect `Plant` and `AddFertiliser` selectors;
- when two distinct owners are active, mark both selectors as members of the concurrent session;
- force `immediate=true` when either marked selector closes, including the second selector after the first one has disappeared;
- retain the original `UIMenuBase.Hide` implementation, callbacks, player-state restoration and selector destruction;
- remove eligibility on hide or selector destruction;
- preserve the normal animation for unrelated menus and sessions that never became concurrent.

Expected log:

```text
[BF-PLANT-HIDE] FORCE_IMMEDIATE ... reason=selector-belonged-to-two-owner-session
```

The fast-hide controller, profiler, scripts and safe defaults compiled successfully in CI. The detailed profiler remains enabled for the next controlled session so the new `UIMenuBase.Hide` duration can be compared directly with `1066.913 ms` and `558.120 ms`.
