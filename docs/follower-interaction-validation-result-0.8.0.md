# Independent follower interactions — validation result 0.8.0 / 0.8.1

## 0.8.0 result

The 0.8.0 runtime loaded successfully, with independent follower interactions enabled, the command scope configured, the eligibility matrix patched, and the runtime camera/conversation patches active.

No local follower session was created during the test. Every attempted interaction was routed to the original game path with:

```text
[BF-FOLLOWER] ORIGINAL_PATH ... reason=tutorial-active
```

The tested followers included Mya and Gusion. The visible result therefore remained identical to the original game: cinematic camera focus and global player blocking.

## 0.8.0 root cause

`DataManager.InTutorial` was treated as a blanket exclusion before the classifier inspected the concrete follower interaction.

That flag is broader than an active follower tutorial branch and may remain true while ordinary follower command wheels are already available. Using it as a global rejection condition prevented all routine interactions from reaching the local path in an early-game save.

## 0.8.1 correction and result

The global tutorial flag became advisory rather than a blanket fallback. Concrete tutorial and progression paths remained protected by objective, quest, task and command-level checks.

The following gameplay checkpoint confirmed the central objective:

- routine follower interaction no longer took over the cinematic camera;
- the shared camera remained active;
- the non-owner player remained free to move.

A layout defect remained: the radial wheel stayed at screen center instead of following the initiating player's on-screen head position while the shared camera moved.

The diagnostic file attached after this report still contained the older 0.8.0 session, so the successful 0.8.1 `LOCAL_BEGIN` and `WHEEL_LOCAL` markers were not captured.

## 0.8.2 action

A dedicated late-update wheel layout controller now:

- projects the initiating player's `CameraBone` through the shared camera;
- converts screen coordinates to the wheel parent's local canvas coordinates;
- avoids writing raw screen pixels directly to `Transform.position`;
- follows camera pan and zoom every frame;
- clamps the wheel inside the parent canvas bounds;
- reapplies the compact scale after the menu animation lifecycle.

Expected markers:

```text
[BF-FOLLOWER-LAYOUT] STARTED mode=owner-head-screen-to-canvas phase=late-update
[BF-FOLLOWER-LAYOUT] BOUND owner=... wheel=... mode=screen-to-parent-local
```

## Simultaneous interactions

The 0.8.2 checkpoint still permits only one local follower interaction at a time. The game exposes one global radial navigator; simultaneous wheels require a dedicated per-owner radial navigation layer before the existing guard can be removed safely.

## Safety

The corrections do not change save data, command callbacks, quest completion, tutorial objectives or cinematic routines.
