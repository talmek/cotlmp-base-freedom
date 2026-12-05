# Follower interaction validation result — 0.10.0

## Observed result

The direct navigation controller started and bypassed the legacy `UINavigatorNew.Update` replay. Two distinct follower sessions, wheels and `PlayerFarming` owners were registered.

Despite that, moving either physical controller changed both radial menus.

## Diagnosis

The remaining cross-control was below the wheel/session layer. Version 0.10.0 called the `RewiredUIInputSource` overloads with different `PlayerFarming` instances, but both calls exposed the same effective UI axis state during concurrent follower wheels.

The following parts were already correct:

- two follower sessions;
- two wheel instances;
- wheel item discovery;
- owner-to-wheel association;
- bypass of the global navigator replay;
- camera and layout behavior.

The unresolved layer was the route from `RewiredUIInputSource` to the actual `Rewired.Player` assigned to each gameplay owner.

## Correction in 0.10.1

Concurrent follower wheels no longer read axes and buttons through `InputManager.UI`.

The controller now resolves both `PlayerFarming.rewiredPlayer` and `RewiredInputManager.GetPlayer(PlayerFarming.playerID)`, selects a provably distinct Rewired channel for each owner, and reads actions 34, 35, 38 and 39 directly from those players.

When distinct channels cannot be proven, both radial inputs are suspended instead of accepting shared input.

Expected markers:

```text
[BF-FOLLOWER-DIRECT-NAV] INPUT_BOUND type=Rewired.Player
[BF-FOLLOWER-DIRECT-NAV] INPUT_OWNER_BOUND owner=... rewired=Rewired.Player#0
[BF-FOLLOWER-DIRECT-NAV] INPUT_OWNER_BOUND owner=... rewired=Rewired.Player#1
[BF-FOLLOWER-DIRECT-NAV] SELECT owner=... rewired=Rewired.Player#0
```

Fail-closed marker:

```text
[BF-FOLLOWER-DIRECT-NAV] INPUT_CHANNEL_CONFLICT ... behavior=both-radial-inputs-suspended
```
