# Follower interaction validation result — 0.11.1

## Runtime result

The 0.11.1 local checkpoint confirmed a major functional advance:

- two follower wheels can remain open simultaneously;
- each wheel responds only to its initiating controller;
- both players can execute routine follower commands independently;
- simultaneous Bless commands completed for the correct followers;
- the shared base camera remained operational;
- the persistent 15 FPS regression from overlapping stock conversations was not reproduced.

The radial isolation boundary is therefore retained. The next work is limited to transitions from an independent radial wheel into a stock global UI surface.

## Remaining defect — Read Thoughts owner handoff

With two wheels open, Player 1 selected `Surveillance` / Read Thoughts. The follower summary opened, but only Player 2's controller could navigate it.

The session log proves the command origin was correct:

```text
[BF-FOLLOWER] COMMAND owner=PlayerFarming:PlayerPrefab(Clone) ... command=Surveillance
```

Immediately afterward the radial controller returned to a single remaining wheel owned by the other player:

```text
[BF-FOLLOWER-RADIAL] DUAL_EXIT remaining=1 owner=PlayerFarming:COOP PLAYER1
```

No `BF-FOLLOWER-CONVERSATION` entry marker and no `MODAL_SERIALIZED` marker appeared for the summary. This is expected from the original game architecture: Read Thoughts enters `Lamb.UI.UIManager.ShowFollowerSummaryMenu`, not `MMTools.MMConversation.Play`.

The 0.11.1 serializer protected only the conversation singleton. The older optional summary patch also searched only instance methods and retained a two-wheel threshold. At command finalization the origin wheel was already hidden, so only the non-origin wheel remained and its owner became the global navigator owner inherited by the summary.

## Additional loose end — duplicate cancel

The same session recorded two `BF-FOLLOWER-RADIAL CANCEL` events for the same wheel in one transition. This can happen when the per-owner cancel path and a stock/global cancel path observe the same button edge before the wheel is fully removed.

It did not corrupt the validated session, but it is unsafe to leave duplicate lifecycle calls in a global UI transition.

## 0.12.0 sprint — Global Modal Ownership Hardening

`FollowerGlobalModalOwnershipController` introduces one explicit boundary for every stock global UI reached from a local follower command.

### Ownership

- capture the originating local session at `OnFollowerCommandFinalized`;
- discover `ShowFollowerSummaryMenu` across static and instance overloads;
- close every non-origin wheel, including the single wheel left after the origin wheel hides;
- set and continuously pin `UINavigatorNew.AllowInputOnlyFromPlayer` to the origin owner;
- reapply the owner after the stock modal entry method returns;
- restore the remaining wheel owner, or clear ownership, when the modal closes.

### Covered global surfaces

- follower summary / Read Thoughts;
- View Traits and related follower-information menus;
- stock `MMConversation` flows;
- follower item selectors used by food, drink, gifts and necklaces.

### Serialization and re-entry

- only one stock global follower modal may be active at a time;
- a new follower interaction is blocked while a summary, conversation or follower item selector is active;
- unrelated gameplay and safe non-follower interactions remain outside this guard;
- missing origin or changed reflection contracts fall back to the original game path.

### Cleanup

- summary lifecycle candidates are discovered from the loaded game assembly;
- UI manager close entry points, summary menu lifecycle, selector hide/destroy and conversation `DoClose` release ownership;
- session disappearance remains a bounded fallback rather than the primary close signal;
- duplicate cancel calls for the same wheel inside a short edge window are suppressed.

## 0.12.0 validation checkpoint

1. Open two wheels and reconfirm independent radial input.
2. Select Read Thoughts with Player 1.
3. Confirm the other wheel closes before the summary opens.
4. Confirm only Player 1 controls every page/action in the summary.
5. Close the summary and verify both players return to normal control.
6. Repeat with Player 2 as origin.
7. Repeat with View Traits when available.
8. Test one follower food/gift/necklace selector and confirm it belongs to the initiating player.
9. Attempt to start a second follower interaction while a global modal is open; it must be ignored safely.
10. Reopen two wheels, execute simultaneous routine commands and confirm no regression.
11. Verify FPS remains stable before, during and after every modal.

Expected markers:

```text
[BF-FOLLOWER-MODAL] STARTED
[BF-FOLLOWER-MODAL] PREPARED kind=follower-summary
[BF-FOLLOWER-MODAL] ENTER kind=follower-summary
[BF-FOLLOWER-MODAL] RELEASED kind=follower-summary
```

Failure markers that must not appear:

```text
[BF-FOLLOWER-MODAL] START_FAILED
[BF-FOLLOWER-MODAL] PATCH_FAILED
[BF-FOLLOWER-MODAL] OWNER_PIN_FAILED
[BF-FOLLOWER-MODAL] SERIALIZE_FAILED
[BF-FOLLOWER-MODAL] ENTRY_FAILED
```
