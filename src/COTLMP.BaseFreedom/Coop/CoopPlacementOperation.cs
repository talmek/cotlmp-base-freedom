using System;
using System.Collections.Generic;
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

/// <summary>Why a placement operation ended. The exit path, not just the confirmation flag.</summary>
internal enum CoopPlacementEndReason
{
    /// <summary>The stock path reported the placement or move as committed.</summary>
    Confirmed = 0,

    /// <summary>The preview was cancelled while the cursor was active.</summary>
    PreviewCancelled = 1,

    /// <summary>The catalogue itself was closed, ending the whole session.</summary>
    CatalogClosed = 2,

    Failed = 3,
    SceneTransition = 4,
    Recovery = 5,
    Dispose = 6
}

/// <summary>Where a cancellation started, read before the stock body could change anything.</summary>
internal enum CoopCancelOrigin
{
    /// <summary>No cooperative session owns this cancel.</summary>
    None = 0,

    /// <summary>The cursor was active: the player was positioning or moving something.</summary>
    Preview = 1,

    /// <summary>The player was browsing the catalogue.</summary>
    Catalog = 2
}

/// <summary>What a cancel signal must do.</summary>
internal enum CoopCancelOutcome
{
    /// <summary>Leave the preview and put the owner back on their catalogue.</summary>
    ReturnToCatalog = 0,

    /// <summary>This chain already returned; the signal is a duplicate and must do nothing.</summary>
    AlreadyReturned = 1,

    /// <summary>The catalogue itself was cancelled: close the session.</summary>
    EndSession = 2
}

/// <summary>
/// Decides what one cancel signal means.
///
/// A single user cancellation reaches this plugin twice: <c>PlacementRegion.ClearPrefabs</c> tears
/// the cursor down, and the catalogue's own <c>OnCancel</c> reaches
/// <c>Interaction_PlacementRegion.Cancel</c>. Reading the session state *after* the stock body ran
/// cannot tell those apart — by then the operation is null and the session is already back on
/// <c>OpeningCatalog</c>, so the second signal looked exactly like a fresh cancel from the catalogue
/// and closed the session the player had just been returned to.
///
/// So two things decide instead: the origin captured <em>before</em> the stock body, and whether
/// this chain has already returned that region. Pure logic with no Unity dependency, so the whole
/// two-signal sequence is exercised by the smoke tests.
/// </summary>
internal sealed class CoopBuilderCancelArbiter
{
    private readonly HashSet<BuilderSessionKey> _returnedThisChain = new(2);
    private int _chainFrame = -1;

    /// <summary>
    /// Opens the chain for this frame. Signals belonging to one user cancellation arrive in the
    /// same frame, so the frame is the chain.
    /// </summary>
    internal void BeginChain(int frame)
    {
        if (_chainFrame == frame)
        {
            return;
        }

        _chainFrame = frame;
        _returnedThisChain.Clear();
    }

    /// <summary>
    /// Records that this region has been put back on its catalogue during the current chain.
    /// Returns false when the chain had already done it, which is what stops a second window.
    /// </summary>
    internal bool TryRecordReturn(BuilderSessionKey session)
    {
        return _returnedThisChain.Add(session);
    }

    internal bool HasReturned(BuilderSessionKey session)
    {
        return _returnedThisChain.Contains(session);
    }

    /// <summary>
    /// Classifies a cancellation from the state that existed before the stock body ran.
    /// <paramref name="cursorHeld"/> is authoritative; the session mode covers the window between
    /// asking for the cursor and getting it.
    /// </summary>
    internal static CoopCancelOrigin Classify(CoopBuilderMode mode, bool cursorHeld)
    {
        if (cursorHeld)
        {
            return CoopCancelOrigin.Preview;
        }

        return mode switch
        {
            CoopBuilderMode.WaitingForCursor => CoopCancelOrigin.Preview,
            CoopBuilderMode.PositionNew => CoopCancelOrigin.Preview,
            CoopBuilderMode.SelectExisting => CoopCancelOrigin.Preview,
            CoopBuilderMode.MoveExisting => CoopCancelOrigin.Preview,
            _ => CoopCancelOrigin.Catalog
        };
    }

    /// <summary>
    /// Resolves one cancel signal.
    ///
    /// The already-returned test comes first and does not depend on the classification: whatever
    /// this signal looks like now, if the same chain already returned the region then it is the
    /// second half of one cancellation and must be inert.
    /// </summary>
    internal CoopCancelOutcome Resolve(CoopCancelOrigin origin, BuilderSessionKey session)
    {
        if (HasReturned(session))
        {
            return CoopCancelOutcome.AlreadyReturned;
        }

        return origin == CoopCancelOrigin.Preview
            ? CoopCancelOutcome.ReturnToCatalog
            : CoopCancelOutcome.EndSession;
    }

    internal void Reset()
    {
        _returnedThisChain.Clear();
        _chainFrame = -1;
    }
}

/// <summary>
/// One in-flight opening of a catalogue window.
///
/// <c>Interaction_PlacementRegion.OnInteract</c> starts <c>OpenBuildMenu()</c>, a coroutine, and the
/// window only appears some frames later. With two players the coroutines interleave, so "the first
/// session that has no menu yet" binds the wrong window. This context travels with the coroutine's
/// own state machine instance, which is unique per opening.
/// </summary>
internal sealed class BuilderMenuOpenContext
{
    internal BuilderMenuOpenContext(
        int contextId,
        int regionId,
        object region,
        object owner,
        CoopPlayerSlot slot)
    {
        ContextId = contextId;
        RegionId = regionId;
        Region = region;
        Owner = owner;
        Slot = slot;
        Generation = FollowerSceneGeneration.Current;
    }

    internal int ContextId { get; }
    internal int RegionId { get; }
    internal object Region { get; }
    internal object Owner { get; }
    internal CoopPlayerSlot Slot { get; }
    internal int Generation { get; }

    /// <summary>Set once the window this opening produced has been bound.</summary>
    internal bool Consumed { get; set; }

    internal bool IsStale =>
        !FollowerSceneGeneration.IsCurrent(Generation) ||
        !UnityLiveness.IsAlive(Owner) ||
        !UnityLiveness.IsAlive(Region);
}

/// <summary>
/// Scope carrying the catalogue opening that is currently executing.
///
/// Opened for the duration of a single <c>MoveNext</c> of the <c>OpenBuildMenu</c> coroutine and for
/// the duration of <c>OnInteract</c>, never across frames. <c>UIBuildMenuController.Show</c> reads
/// the exact opening from here instead of searching the session table.
/// </summary>
internal static class BuilderMenuCreationScope
{
    [ThreadStatic]
    private static BuilderMenuOpenContext? _current;

    [ThreadStatic]
    private static int _depth;

    internal static BuilderMenuOpenContext? Current => _depth > 0 ? _current : null;

    internal static bool IsActive => _depth > 0;

    internal static void Enter(BuilderMenuOpenContext context)
    {
        if (_depth == 0)
        {
            _current = context;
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
            _current = null;
        }
    }

    internal static void Reset()
    {
        _depth = 0;
        _current = null;
    }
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

/// <summary>
/// Identity of one builder session: a region plus the player who opened it.
///
/// Keying only on the region meant a single Build sign could hold one session, so the second player
/// interacting with the same sign either replaced the first session or was refused outright. The
/// catalogue window is instantiated per interaction, so the region is shared and the session is not.
/// </summary>
internal readonly struct BuilderSessionKey : IEquatable<BuilderSessionKey>
{
    internal BuilderSessionKey(int regionId, CoopPlayerSlot slot)
    {
        RegionId = regionId;
        Slot = slot;
    }

    internal int RegionId { get; }
    internal CoopPlayerSlot Slot { get; }

    public bool Equals(BuilderSessionKey other)
    {
        return RegionId == other.RegionId && Slot == other.Slot;
    }

    public override bool Equals(object? obj)
    {
        return obj is BuilderSessionKey other && Equals(other);
    }

    public override int GetHashCode()
    {
        unchecked
        {
            return (RegionId * 397) ^ (int)Slot;
        }
    }
}

/// <summary>
/// Menu instance whose stock callback is executing right now.
///
/// <c>UIBuildMenuController.ChosenBuilding</c> and <c>OnCancelButtonInput</c> are instance methods
/// on the window, so patching them is the one place the owner is unambiguous. Both players' windows
/// call back into the same <c>Interaction_PlacementRegion</c>, so without this the callback could
/// only be attributed when a single catalogue was open on that sign.
///
/// Lives for the duration of one callback, never across frames.
/// </summary>
internal static class BuilderMenuScope
{
    [ThreadStatic]
    private static int _menuId;

    [ThreadStatic]
    private static int _depth;

    internal static int CurrentMenuId => _depth > 0 ? _menuId : 0;

    internal static bool IsActive => _depth > 0;

    internal static void Enter(int menuId)
    {
        if (_depth == 0)
        {
            _menuId = menuId;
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
            _menuId = 0;
        }
    }

    internal static void Reset()
    {
        _depth = 0;
        _menuId = 0;
    }
}
