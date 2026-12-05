# Follower interaction validation result — 0.9.0

## Confirmed progress

The 0.9.0 checkpoint created two independent local follower sessions in the same gameplay frame.

The log contained two distinct pairs of:

```text
[BF-FOLLOWER] LOCAL_BEGIN
[BF-FOLLOWER] WHEEL_LOCAL
```

for different `PlayerFarming`, follower and wheel instances. The previous `BLOCK_SECOND_FOLLOWER` guard was therefore removed successfully.

The shared Base Freedom camera continued operating and no global interaction pause was applied.

## Layout failure

Both wheel instances remained in the original central position and visually overlapped. Their follower-name labels consequently overlapped as well.

The exact runtime marker was:

```text
[BF-FOLLOWER-LAYOUT] SKIP ... anchor=true wheelRect=true parentRect=false
```

The overlay root is a valid `RectTransform`, but its immediate parent is not a `RectTransform`. The 0.9.0 implementation incorrectly required the immediate parent to provide the coordinate frame.

## Navigation failure

The concurrency controller reached:

```text
[BF-FOLLOWER-CONCURRENCY] MULTIPLEX_ENTER owners=2
```

but immediately failed with:

```text
Object of type 'Lamb.UI.FollowerInteractionWheel.UIFollowerWheelInteractionItem'
cannot be converted to type 'src.UINavigator.IMMSelectable'.
```

`UIFollowerWheelInteractionItem` is a visual/configuration component. It is not itself the selectable object stored in `UINavigatorNew._currentSelectable`. The actual `IMMSelectable` must be resolved from the item or its component hierarchy.

After this conversion failure, the global navigator could no longer maintain independent state for either wheel, matching the observed inability to continue navigating or confirming commands.

## 0.9.1 correction

The next checkpoint changes only the two failed contracts:

- layout uses the Canvas or nearest `RectTransform` ancestor as a reference frame and writes the wheel world position derived from that frame;
- two projected wheel positions receive adaptive horizontal separation when they would overlap;
- wheel scale is reduced to `0.56` for a compact local overlay;
- a selectable bridge resolves the configured wheel item's actual `IMMSelectable` from direct members or the component hierarchy before calling `UINavigatorNew.NavigateToNew`;
- original follower command callbacks, save mutations, eligibility and camera suppression remain unchanged.

Expected new markers:

```text
[BF-FOLLOWER-SELECTABLE] STARTED
[BF-FOLLOWER-SELECTABLE] BOUND ...
[BF-FOLLOWER-LAYOUT] BOUND ... mode=screen-to-reference-world
[BF-FOLLOWER-CONCURRENCY] MULTIPLEX_ENTER owners=2
```

The 0.9.0 conversion error and `parentRect=false` marker must not recur.
