# Follower interaction validation result — 0.8.1

## Result

The 0.8.1 gameplay checkpoint confirmed the central camera and player-state objective:

- the cinematic follower camera no longer takes control for a routine interaction;
- the shared Base Freedom camera remains active;
- the non-owner player remains free to move while the follower wheel is open.

This is the first successful user-observed execution of the local follower path.

## Layout defect found

The follower wheel remained visually centered on the screen instead of following the initiating player. When the non-owner player moved and the shared camera reframed both players, the wheel did not remain attached to the initiator's on-screen head position.

The original implementation converted the initiator's world position to screen pixels and wrote those pixels directly to `Transform.position`. That is not a valid conversion for a scaled screen-space canvas and can be overwritten by the radial menu's UI/animation lifecycle.

## 0.8.2 correction

`FollowerInteractionWheelLayoutController` now:

- runs in `LateUpdate`, after the shared camera updates;
- projects the initiating player's `CameraBone` to screen space;
- converts the screen point into the wheel parent's local canvas coordinates with `RectTransformUtility.ScreenPointToLocalPointInRectangle`;
- converts that local coordinate back through the parent transform instead of treating pixels as world coordinates;
- reapplies the compact wheel scale;
- clamps the wheel inside the parent canvas bounds;
- follows camera pan and zoom every frame;
- keeps the previous position as fallback when a required UI contract is unavailable.

Expected markers:

```text
[BF-FOLLOWER-LAYOUT] STARTED mode=owner-head-screen-to-canvas phase=late-update
[BF-FOLLOWER-LAYOUT] BOUND owner=... wheel=... mode=screen-to-parent-local
```

## Concurrent follower interactions

The current checkpoint still permits only one local follower interaction at a time. A second follower interaction is deliberately blocked by the existing ownership guard. Concurrent follower wheels require per-owner radial navigation; enabling them before that navigator exists would cause one controller to operate both menus or make one wheel inaccessible.

Therefore, simultaneous follower interactions are not part of the 0.8.2 layout checkpoint and should not be tested as though they were supported. They remain a separate implementation milestone after single-wheel layout, command execution and cleanup are validated.

## Diagnostic note

The diagnostic file attached to this checkpoint still contained the older 0.8.0 session and `reason=tutorial-active`; it was not generated after the successful 0.8.1 gameplay run. The next checkpoint must export diagnostics after closing the game so the `LOCAL_BEGIN`, `WHEEL_LOCAL` and layout markers are captured.
