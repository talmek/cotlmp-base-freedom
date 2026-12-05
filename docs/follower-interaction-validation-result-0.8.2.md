# Follower interaction validation result — 0.8.2

## Confirmed behavior

The 0.8.2 runtime loaded and entered the local follower path successfully.

The session log contained repeated instances of:

```text
[BF-FOLLOWER] LOCAL_BEGIN
[BF-FOLLOWER] WHEEL_LOCAL
[BF-FOLLOWER] SUPPRESS_GLOBAL
```

The shared Base Freedom camera continued framing both players and the non-owner player remained free to move.

## Layout failure

The layout controller started:

```text
[BF-FOLLOWER-LAYOUT] STARTED
```

but no interaction produced:

```text
[BF-FOLLOWER-LAYOUT] BOUND
```

The gameplay video confirmed that the radial wheel remained at screen center while the camera reframed the players.

Root cause:

- the controller enumerated the private session dictionary as generic entries and failed to recover its values reliably;
- the wheel contract required the controller's direct `transform` to already be a `RectTransform` with a `RectTransform` parent;
- failure of those preconditions returned silently, so neither positioning nor a useful diagnostic marker occurred.

## Concurrent interaction failure

The second player repeatedly attempted to interact with a different follower while the first wheel was open. Every attempt was intentionally rejected by the existing guard:

```text
[BF-FOLLOWER] BLOCK_SECOND_FOLLOWER
```

This was expected from the interim implementation but does not satisfy the final product requirement.

## 0.9.0 correction

### Layout

The layout controller now:

- enumerates session dictionary values directly;
- resolves properties and private backing fields;
- discovers the wheel `RectTransform` directly or from reflected fields/properties;
- writes `anchoredPosition` in the parent canvas;
- applies again in `Canvas.willRenderCanvases`, after UI animation/layout;
- emits `BOUND` on success and `SKIP` with the exact missing contract on fallback.

### Concurrency

A per-owner radial navigator multiplexer now:

- permits a second local follower session;
- saves and restores navigator state per wheel;
- replays `UINavigatorNew.Update` once for each owner;
- directs input and cancellation to the matching wheel;
- preserves the command's originating session;
- restores the global navigator state after each frame.

Two simultaneous radial wheels are part of the 0.9.0 checkpoint. Two simultaneous global `MMConversation` text sequences remain outside this first concurrency validation because the game owns a single global conversation instance.
