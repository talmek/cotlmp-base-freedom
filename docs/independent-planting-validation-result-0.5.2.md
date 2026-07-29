# Independent planting validation result — 0.5.2

## Environment

- Plugin: `COTLMP Base Freedom 0.5.2`.
- Game file version: `2022.3.62.7762112`.
- Runtime Diagnostics: disabled.
- Interaction Recorder: disabled.
- Independent Planting: enabled for the controlled session.
- Two local players active in the base.

The raw session log remains outside Git.

## Functional result

Validated successfully:

- two planting selectors can remain open at the same time;
- each player navigates only their own selector;
- the selected seed is planted on the expected plot;
- only one unit of the chosen seed is removed;
- the dynamic base camera remains operational;
- no exception was attributed to `[BF-PLANT]`, `[BF-PLANT-NAV]` or `[BF-PLANT-LAYOUT]`.

## Layout result

The two-owner side-lane layout resolved the visual collision:

- Lamb selector was assigned to the left lane;
- Goat selector was assigned to the right lane;
- canvas width observed: `1920`;
- selector width observed: `500`;
- applied lane offset: `384`;
- user validation: layout considered correct.

## Performance finding

The confirmation hitch remains and was perceived as worse than in 0.5.1.

Measured timings from the plugin:

- initial multiplex setup frame: `36.083 ms`;
- seed confirmation callback: `1083.083 ms`;
- complete confirmation frame: `1085.401 ms`.

The two-millisecond difference proves that almost the entire one-second pause occurs inside the original game selection callback invoked by `MMButton.TryPerformConfirmAction`, not in the per-frame navigation or layout controllers.

The original farm-plot callback performs, in sequence:

1. creates and initializes one `InventoryItem`;
2. adds it to `FarmPlot.ToDeposit`;
3. plays the material audio event;
4. calls `ResourceCustomTarget.Create(..., FarmPlot.PlantSeed)`;
5. removes one seed through `Inventory.ChangeItemQuantity`;
6. refreshes crop and watering visuals;
7. hides the selector.

The current timing does not distinguish which nested operation consumed the one second.

## Decision

Do not move Unity/gameplay operations to a worker thread and do not rewrite the callback speculatively.

Before another gameplay test:

1. inspect the focused decompiled bodies of the confirmation pipeline;
2. identify addressable loading, synchronous persistence, target creation or whole-inventory refresh work;
3. implement a narrow mitigation such as prewarming or staged main-thread execution only when supported by those bodies;
4. retain exact seed consumption and plot ownership semantics.

The feature remains experimental and disabled by default.
