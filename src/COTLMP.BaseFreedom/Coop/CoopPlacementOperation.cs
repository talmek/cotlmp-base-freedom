using System;
using COTLMP.BaseFreedom.Followers;
using UnityEngine;

namespace COTLMP.BaseFreedom.Coop;

/// <summary>
/// Lifecycle of one placement or move driven through the singleton
/// <c>PlacementRegion.Instance</c> cursor.
/// </summary>
internal enum CoopPlacementOperationState
{
    Requested = 0,
    WaitingForCursor = 1,
    Positioning = 2,
    Confirming = 3,
    Cancelled = 4,
    Completed = 5,
    Failed = 6
}

/// <summary>
/// One in-flight use of the singleton placement cursor.
///
/// <c>PlacementRegion</c> exposes a <c>static Instance</c> with a single <c>CurrentMode</c> and a
/// single <c>CurrentStructureToMove</c>. Both new placement (<c>Play</c>) and movement
/// (<c>PlayMove</c>) drive that one cursor, so both must go through this operation and both must
/// hold the <see cref="CoopGlobalSurface.BuildCatalog"/> surface. Only one operation may be in
/// <see cref="CoopPlacementOperationState.Positioning"/> or
/// <see cref="CoopPlacementOperationState.Confirming"/> at a time; the other player keeps browsing
/// their own catalogue window, which is a separate instance.
/// </summary>
internal sealed class CoopPlacementOperation
{
    internal CoopPlacementOperation(
        int operationId,
        object owner,
        CoopPlayerSlot slot,
        object sourceRegion,
        object? sourceMenu,
        object? movedStructure,
        float createdAt)
    {
        OperationId = operationId;
        Owner = owner;
        Slot = slot;
        SourceRegion = sourceRegion;
        SourceMenu = sourceMenu;
        MovedStructure = movedStructure;
        Generation = FollowerSceneGeneration.Current;
        CreatedAt = createdAt;
        State = CoopPlacementOperationState.Requested;
    }

    internal int OperationId { get; }
    internal object Owner { get; }
    internal CoopPlayerSlot Slot { get; }
    internal object SourceRegion { get; }
    internal object? SourceMenu { get; }
    internal int Generation { get; }
    internal float CreatedAt { get; }

    /// <summary>Set only for a move; null for a brand-new placement.</summary>
    internal object? MovedStructure { get; }

    internal CoopPlacementOperationState State { get; set; }

    /// <summary>Pose the moved structure had before the cursor took it.</summary>
    internal Vector3 OriginalPosition { get; set; }

    internal Quaternion OriginalRotation { get; set; }

    /// <summary>Active state the moved structure's GameObject had before PlayMove deactivated it.</summary>
    internal bool OriginalActiveState { get; set; }

    /// <summary>
    /// True once the stock path reported the placement or move as committed. Anything that ends the
    /// operation without this restores the original pose.
    /// </summary>
    internal bool Confirmed { get; set; }

    internal bool IsMove => MovedStructure != null;

    internal bool HoldsCursor =>
        State == CoopPlacementOperationState.Positioning ||
        State == CoopPlacementOperationState.Confirming;

    internal bool IsStale =>
        !FollowerSceneGeneration.IsCurrent(Generation) ||
        !UnityLiveness.IsAlive(Owner) ||
        (IsMove && !UnityLiveness.IsAlive(MovedStructure));
}

/// <summary>
/// Thread-local scope that carries the owning builder session through a stock callback.
///
/// The stock callbacks (<c>OnBuildingChosen</c> → <c>PlaceBuilding</c>, <c>OnCancel</c> →
/// <c>Cancel</c>) do not pass the menu or the player. Guessing the owner from "there is exactly one
/// session" is wrong precisely in the normal two-player case, where both have a catalogue open. The
/// menu's own invocation is therefore wrapped, and the callback reads the owner from this scope.
/// </summary>
internal static class BuilderCallbackScope
{
    [ThreadStatic]
    private static object? _currentSession;

    [ThreadStatic]
    private static int _depth;

    /// <summary>Session that owns the stock callback currently running, or null.</summary>
    internal static object? Current => _depth > 0 ? _currentSession : null;

    internal static bool IsActive => _depth > 0;

    /// <summary>
    /// Enters the scope. Idempotent by depth, so nested stock calls do not lose the owner and an
    /// unbalanced exit cannot leave a stale session visible.
    /// </summary>
    internal static void Enter(object session)
    {
        if (_depth == 0)
        {
            _currentSession = session;
        }

        _depth++;
    }

    internal static void Exit()
    {
        if (_depth == 0)
        {
            return;
        }

        _depth--;

        if (_depth == 0)
        {
            _currentSession = null;
        }
    }

    /// <summary>Hard reset used on a scene boundary and on teardown.</summary>
    internal static void Reset()
    {
        _depth = 0;
        _currentSession = null;
    }
}
