# Follower interaction validation result — 0.12.0

## Runtime result

The global-modal ownership sprint passed its functional checkpoint.

Validated in game:

- two follower wheels remained independently controlled;
- each player could execute routine follower commands on the correct follower;
- two Bless commands completed successfully during overlapping local sessions;
- Read Thoughts / follower summary opened for Player 1 and accepted only Player 1 input;
- the same summary path opened for Player 2 and accepted only Player 2 input;
- the non-originating wheel was closed before the global summary entered;
- modal ownership was released after the summary closed;
- no persistent frame-rate degradation returned;
- no Base Freedom modal, radial or layout failure marker appeared during gameplay.

Expected modal lifecycle was recorded for both owners:

```text
[BF-FOLLOWER-MODAL] PREPARED kind=follower-summary ...
[BF-FOLLOWER-MODAL] ENTER kind=follower-summary ...
[BF-FOLLOWER-MODAL] RELEASED kind=follower-summary ...
```

## Remaining visual defect

When a player cancelled a follower wheel with the controller B button, the wheel briefly moved back to the stock centered position before disappearing.

### Root cause

The stock `OnHideStarted` begins an asynchronous hide animation. The local interaction controller's postfix immediately:

- restored the original wheel scale;
- cleared `session.Wheel`;
- removed the wheel from the owner-head layout pipeline.

The stock animation therefore remained visible for a few frames without the local layout and rendered at its original centered position.

## 0.12.1 correction

`FollowerWheelCloseLayoutRetentionController` adds a narrow visual retention layer:

- captures the local wheel position and scale before `OnHideStarted`;
- reapplies both once after all hide-start postfixes so the stock tween starts from the correct visual state;
- pins only the screen position during subsequent render passes;
- leaves scale and alpha under the original hide animation;
- releases the pin when the wheel becomes inactive, is destroyed, or reaches the two-second fail-safe timeout;
- applies only to wheels still registered in a non-fallback local follower session;
- does not change command callbacks, input ownership, session cleanup or save effects.

## 0.12.1 checkpoint

1. Open one follower wheel and cancel it with B.
2. Confirm the wheel disappears above the initiating player's head without moving to the center.
3. Repeat with the other player.
4. Open two wheels and cancel Player 1 only; Player 2's wheel must remain stable.
5. Repeat in the opposite order.
6. Execute Bless and Read Thoughts again to confirm no regression.
7. Reopen several wheels after cancellation to verify pooled or recreated UI is not pinned to an old position.

Expected markers:

```text
[BF-FOLLOWER-LAYOUT-CLOSE] STARTED
[BF-FOLLOWER-LAYOUT-CLOSE] PINNED wheel=...
[BF-FOLLOWER-LAYOUT-CLOSE] RELEASED wheelId=... reason=inactive
```

Failure markers that must not appear:

```text
[BF-FOLLOWER-LAYOUT-CLOSE] START_FAILED
[BF-FOLLOWER-LAYOUT-CLOSE] PIN_FAILED
```
