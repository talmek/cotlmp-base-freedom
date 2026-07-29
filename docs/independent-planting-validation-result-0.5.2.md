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

## Focused static review conclusion

The expanded export contained 41 source files and all manifest hashes were verified.

The reviewed bodies show:

- `InventoryItem.Init` only assigns type and quantity;
- `Structures_FarmerPlot.PlantSeed` performs small in-memory state updates;
- `Inventory.ChangeItemQuantity` changes quantity, removes zeroed entries and dispatches inventory events;
- `UpdateCropImage` and `UpdateWatered` perform Unity visual work but do not contain a synchronous asset load in the immediate callback;
- `ResourceCustomTarget.Create` performs a synchronous first-use `Resources.Load("Prefabs/Resources/ResourceCustomTarget")` whenever its static prefab field is null, followed by `ObjectPool.Spawn` and visual initialization.

The synchronous resource load is the strongest source-supported explanation for a one-time hitch of approximately one second.

## Mitigation decision

Version `0.5.4` introduces a narrow prewarm:

1. load the same `ResourceCustomTarget` prefab during Base Freedom startup;
2. assign it to the same static field consumed by the game;
3. request a two-object pool for simultaneous planting;
4. retain the original confirmation callback unchanged;
5. preserve detailed profiling to identify any residual inventory, audio, pool or visual cost.

No Unity operation is moved to a worker thread and no selection, consumption or plot ownership logic is rewritten.

The feature remains experimental and disabled by default until `0.5.4` is validated locally.
