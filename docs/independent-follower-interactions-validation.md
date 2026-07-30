# Independent follower interactions validation

## Current candidate

- Branch: `agent/independent-follower-interactions`
- Version: `0.13.0`
- Status: final local release candidate
- Feature flag: disabled by default

## Validated foundation through 0.12.0

- two stock follower radial wheels can coexist;
- each wheel reads only its initiating player's Rewired input;
- selection, eye, labels, descriptions, submenus and callbacks remain stock;
- Bless reaches the correct follower for both players and can overlap;
- canceling one wheel leaves the other usable;
- Read Thoughts / follower summary is serialized and pinned to the initiating player;
- Player 1 and Player 2 both controlled their own summary in symmetric tests;
- global conversations are serialized to avoid the persistent FPS collapse reproduced before 0.11.1;
- camera remains shared and dynamic.

## 0.12.1 result

The attempted close-position retention did not solve the visual jump. Every captured close position was `960,540,0` at 1920x1080, proving that `OnHideStarted` was entered after the stock path had already reset the wheel to screen center.

The same session also exposed:

- repeated `OnCancelButtonInput` dispatch for the same wheel instance;
- a close-grace session consuming a local interaction slot;
- perceptible stutter around overlapping Bless while two visible close tweens were being retained.

Detailed evidence: `docs/follower-interaction-validation-result-0.12.1.md`.

## 0.13.0 architecture

### Radial ownership

`FollowerInteractionRadialIsolationController` scopes stock radial Update and coroutine execution to each wheel's owner and suspends the global navigator only while two wheels are present.

### Global surfaces

`FollowerConversationSerializationController` and `FollowerGlobalModalOwnershipController` serialize stock singleton surfaces and pin them to the origin owner.

### Open layout

`FollowerInteractionWheelLayoutController` positions active wheels above their owners after world-to-screen conversion and applies adaptive separation.

### Finalization boundary

`FollowerWheelCloseLayoutRetentionController` now owns the final edge of the lifecycle:

- caches the last rendered local pose in LateUpdate, after the open-layout controller;
- never trusts the RectTransform read during `OnHideStarted`;
- runs the original hide lifecycle, then makes the centered stock tween immediately invisible;
- holds the invisible wheel at the cached local pose until stock deactivation;
- restores scale only after the object is inactive;
- deduplicates cancel per wheel for the complete close edge;
- ignores sessions that have no wheel/conversation and are only waiting for close-grace cleanup.

## Final checkpoint

1. Open one wheel with Player 1 away from screen center and press B.
2. Repeat with Player 2.
3. Confirm no centered frame is visible.
4. Open two wheels; cancel one and verify the other stays stable and controllable.
5. Mash B on one wheel and verify only one close occurs.
6. Immediately open another interaction after cancel and verify no transient block.
7. Execute Bless with both players as close to simultaneously as practical.
8. Confirm no perceptible freeze and correct followers/effects.
9. Revalidate Read Thoughts with both origin owners.
10. Close and reopen wheels repeatedly to verify pooled UI state is clean.

## Expected markers

```text
Carregando COTLMP Base Freedom v0.13.0.
[BF-FOLLOWER-FINALIZE] STARTED
[BF-FOLLOWER-FINALIZE] HIDDEN ... source=last-render
[BF-FOLLOWER-FINALIZE] RELEASED ... reason=inactive
```

Possible defensive markers:

```text
[BF-FOLLOWER-FINALIZE] CANCEL_DUPLICATE_SUPPRESSED
[BF-FOLLOWER-FINALIZE] CLOSING_SESSION_IGNORED
```

Must not appear:

```text
[BF-FOLLOWER-FINALIZE] START_FAILED
[BF-FOLLOWER-FINALIZE] PATCH_FAILED
[BF-FOLLOWER-FINALIZE] HIDE_FAILED
[BF-FOLLOWER-RADIAL] CANCEL_FAILED
[BF-FOLLOWER-RADIAL] OWNER_SCOPE_FAILED
[BF-FOLLOWER-MODAL] SERIALIZE_FAILED
```

A recurring `reason=timeout` is also a failure; normal release should be `inactive` or, less commonly, `destroyed`.
