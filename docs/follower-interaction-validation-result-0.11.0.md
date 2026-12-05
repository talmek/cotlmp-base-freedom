# Follower interaction validation result — 0.11.0

## Environment

- Plugin: `COTLMP Base Freedom 0.11.0`.
- Game file version: `2022.3.62.7762112`.
- Runtime Diagnostics: disabled.
- Interaction Recorder: disabled.
- Independent Planting: enabled.
- Independent Follower Interactions: enabled.
- Two local players active in the base.

## Validated behavior

The stock radial isolation architecture resolved the previous input crossover:

- Player 1 and Player 2 opened separate follower wheels;
- both wheels remained visually separated and attached to their owners;
- each controller moved only its own stock radial selection;
- both players could independently confirm commands on different followers;
- per-owner cancel worked and the remaining wheel returned to the original single-wheel path;
- no `START_FAILED`, `PATCH_FAILED`, `OWNER_SCOPE_FAILED`, `INPUT_UNAVAILABLE` or `CANCEL_FAILED` marker was recorded;
- no obsolete concurrency/direct-navigation/selectable controller marker returned.

This validates the 0.11.0 per-instance `UIRadialMenuBase.Update` and `DoWheelLoop.MoveNext` owner scoping.

## Rejected behavior

After both players confirmed commands that opened follower dialogue, the game dropped to approximately 15 FPS and did not recover during the session.

The log recorded:

- two separate `DIALOG_LOCAL_BEGIN` entries;
- `BASE_OWNER_UPDATES_FILTERED ... conversations=2`;
- two `TextAnimator: couldn't start coroutine because the gameobject is not active` warnings;
- no matching `DIALOG_LOCAL_END` before shutdown;
- both logical follower sessions remained active while the stock global conversation object was reused.

## Root cause

`MMTools.MMConversation` exposes one global `mmConversation` instance. The 0.11.0 modal serializer had two gaps:

1. the origin wheel was hidden before `MMConversation.Play`, leaving only the non-origin wheel visible;
2. `SerializeOtherWheels` returned unless two wheels were still collected, so the single remaining wheel was not cancelled;
3. the command-origin session could be cleared by the interaction `Close` postfix before the delayed conversation entry;
4. the second player could therefore confirm another command and start a second logical local conversation on the same stock singleton.

The radial input architecture itself was not the source of the FPS regression.

## 0.11.1 correction

Version `0.11.1` adds `FollowerConversationSerializationController`:

- preserves the pending origin session across the interaction `Close` sequence;
- runs before the existing local-conversation prefix;
- cancels every remaining non-origin wheel, including the one-wheel-after-origin-close case;
- allows only one stock `MMConversation` session at a time;
- blocks a second overlapping `Play` fail-closed;
- releases the guard when the stock conversation closes;
- leaves two simultaneous follower wheels and their per-owner radial input unchanged.

## Next checkpoint

1. Open two follower wheels and verify independent radial input remains correct.
2. Confirm a dialogue-producing command with one player.
3. Verify the other wheel closes before the dialogue starts and its player is released.
4. Verify only one `DIALOG_LOCAL_BEGIN` remains active.
5. Close the dialogue and confirm `DIALOG_LOCAL_END` plus `[BF-FOLLOWER-CONVERSATION] RELEASED`.
6. Reopen two wheels and repeat with the opposite player.
7. Confirm FPS returns to and remains at the normal baseline.
8. Confirm no `SECOND_DIALOG_BLOCKED`, `SERIALIZE_FAILED`, `PLAY_FAILED` or Base Freedom exception appears in the normal path.
