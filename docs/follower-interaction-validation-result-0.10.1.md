# Follower interaction validation — 0.10.1

## Runtime result

The local interaction shell remained correct:

- the first player opened a follower wheel without locking the camera;
- the second player could approach and open another follower interaction;
- two wheel instances and two owners were registered;
- the two wheels remained positioned separately;
- the game reported distinct player identities and distinct Rewired players.

The input result was still rejected:

- moving player 1 also moved player 2's wheel;
- player 2 could no longer operate its own wheel independently.

## Evidence

The session registered distinct bindings:

```text
owner=PlayerFarming:COOP PLAYER1 ... playerID=1 rewired=Rewired.Player#1
owner=PlayerFarming:PlayerPrefab(Clone) ... playerID=0 rewired=Rewired.Player#0
```

This disproved the previous hypothesis that both local players had been assigned the same Rewired player.

The direct-navigation diagnostic sometimes logged selection for only one owner while both wheels moved visually. Therefore the visible selection was not owned exclusively by the replacement navigation state.

## Static source finding

The stock follower wheel inherits `UIRadialMenuBase`.

Each wheel instance already owns the correct independent state:

- `_targetVector`;
- `_pointerSelectedOption`;
- wheel item list;
- cached selection inside `DoWheelLoop`;
- eye/pupil transforms;
- radial material;
- item title and description.

However, the stock implementation reads one global owner in two separate paths:

1. `UIRadialMenuBase.Update` reads horizontal and vertical input from `UINavigatorNew.AllowInputOnlyFromPlayer` and writes that value into the instance `_targetVector`.
2. The `DoWheelLoop` coroutine reads the accept button from the same global owner before invoking the selected wheel item's original click callback.

Consequently, two valid wheel instances still follow whichever player was most recently written into the singleton navigator.

`UIMenuBase.Awake` also subscribes every active menu to the singleton navigator's `OnCancelDown`. A global cancel event can therefore reach both wheels.

## Why 0.9.x and 0.10.x could not be completed incrementally

The previous layers attempted to solve the symptom at the wrong abstraction level:

- replaying `UINavigatorNew.Update` preserved one global navigator;
- assigning owners to `MMButton` did not change the radial menu's `_targetVector` source;
- direct Rewired selection created a second selection model while the original wheel coroutine continued to update its own selection and visuals;
- multiple controllers patched overlapping ownership, selection and command-origin concerns.

The correct boundary is the stock radial wheel instance, not the global navigator and not a parallel replacement selection model.

## Consolidated 0.11.0 architecture

`FollowerInteractionRadialIsolationController` replaces the experimental concurrency layers.

For every stock follower-wheel instance it:

- resolves the wheel's local session and owner;
- scopes `UINavigatorNew.AllowInputOnlyFromPlayer` to that owner only while the wheel's original `Update` executes;
- applies the same scope to every `MoveNext` of that wheel's original `DoWheelLoop` coroutine;
- preserves the game's original analog selection, visual transitions, labels, submenus, confirmation and command callbacks;
- suspends the global `UINavigatorNew.Update` only while two follower wheels are active;
- polls cancel per `PlayerFarming` and dispatches it only to the matching wheel;
- retains an explicit origin session for delayed command callbacks;
- serializes global summary/conversation UI by closing the non-originating wheel first;
- restores the normal single-wheel path when one wheel remains.

`FollowerInteractionBaseOwnerGuardPatch` prevents the base session maintenance loop from rewriting the singleton owner during overlap. When one wheel remains while another command session is cleaning up, only the active wheel is allowed to maintain navigator ownership.

The following obsolete layers were removed:

- `FollowerInteractionConcurrencyController`;
- `FollowerInteractionDirectNavigationController`;
- `FollowerInteractionOwnerIsolationController`;
- `FollowerInteractionSelectableBridge`;
- `FollowerInteractionModalSerializationPatch`.

## Safety policy

- Maximum of two simultaneous follower wheels in this milestone.
- Story, tutorial, quest, level-up and unknown command branches remain on the original path.
- Original command callbacks and save effects remain authoritative.
- Global dialogue/summary singletons remain serialized.
- Missing essential reflection contracts keep the second follower interaction blocked.
- No Unity operation runs on a worker thread.
- Feature remains disabled by default.

## 0.11.0 validation checkpoint

1. Open one wheel with each player.
2. Move only player 1 and verify only player 1's stock radial selection, eye and labels change.
3. Move only player 2 and verify only player 2's wheel changes.
4. Confirm a simple command on one wheel and verify a single command callback for the correct owner/follower.
5. Cancel either wheel and verify the other remains controllable through the normal single-wheel path.
6. Open two wheels and select Read Thoughts; verify the other wheel closes and releases its player before the global summary opens.
7. Repeat after reopening interactions to verify cleanup and subscription stability.
