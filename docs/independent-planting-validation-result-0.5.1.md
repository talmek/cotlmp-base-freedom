# Independent planting validation result — 0.5.1

## Session

- Plugin: `COTLMP Base Freedom 0.5.1`.
- Runtime Diagnostics: disabled.
- Interaction Recorder: disabled.
- Independent Planting: enabled.
- Players: Lamb and Goat active in the base.

## Functional result

The local validation confirmed:

- two planting selectors can remain open simultaneously;
- each controller navigates only its own selector;
- both players can select and plant independently;
- fertiliser selectors also remain independent;
- the dynamic base camera continues operating;
- no Base Freedom exception was recorded during selector creation, navigation, confirmation or cleanup.

The log contains separate owner registrations and selection events for:

- `PlayerPrefab(Clone)`;
- `COOP PLAYER1`.

Both planting and fertiliser sessions entered multiplex mode with two owners and returned to the original navigator when only one selector remained.

## Observed defects

### Shared frame hitch on confirmation

A small pause was perceived when confirming a planting choice. Both controllers pause because the game runs on one Unity main thread.

The 0.5.1 diagnostic did not measure callback duration, so it cannot distinguish precisely between:

- allocations and repeated reflection in the first multiplexing implementation;
- the original synchronous planting callback (`ResourceCustomTarget.Create`, inventory mutation and crop visual updates);
- selector hide/destruction and navigator restoration in the same frame.

Version 0.5.2 replaces the first multiplexing implementation with a cached single-pass controller and records `durationMs` for every confirmation. It also logs `CONFIRM_SLOW` and `FRAME_BUDGET_EXCEEDED` when thresholds are exceeded.

### Selector overlap

When both players are close, the original world-to-screen positioning places both selector windows in nearly the same area. This is expected from the original `UpdateSelectorLocations` algorithm, which follows each player's camera bone.

Version 0.5.2 adds a dedicated layout controller. While two planting/fertiliser owners are active:

- the Lamb selector is assigned to the left lane;
- the Goat selector is assigned to the right lane;
- the vertical position remains based on the original game calculation;
- the original layout remains active with zero or one selector.

## Unrelated log entries

The session also contains existing Unity/FM​​OD/DOTween warnings and render-texture errors during shutdown. There is no evidence in this session connecting those entries to the independent planting implementation.

## 0.5.2 checkpoint

The next validation should focus only on:

1. confirming that simultaneous selectors no longer overlap;
2. confirming both owners still navigate and plant independently;
3. checking whether the confirmation hitch disappeared or was reduced;
4. reviewing `durationMs`, `CONFIRM_SLOW`, `FRAME_BUDGET_EXCEEDED` and `[BF-PLANT-LAYOUT]` lines.
