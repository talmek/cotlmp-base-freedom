using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Reflection;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace COTLMP.BaseFreedom.Followers;

/// <summary>
/// Owns every stock follower transition that leaves a local radial wheel for a global UI surface.
/// The game has one navigator and one global conversation/summary stack, so those surfaces are
/// serialized and pinned to the initiating PlayerFarming while local radial wheels remain independent.
/// </summary>
internal sealed class FollowerGlobalModalOwnershipController : IDisposable
{
    private const string InteractionTypeName = "interaction_FollowerInteraction";
    private const string WheelTypeName =
        "Lamb.UI.FollowerInteractionWheel.UIFollowerInteractionWheelOverlayController";
    private const string UiManagerTypeName = "Lamb.UI.UIManager";
    private const string ItemSelectorTypeName = "Lamb.UI.UIItemSelectorOverlayController";
    private const string ConversationTypeName = "MMTools.MMConversation";
    private const string NavigatorTypeName = "src.UINavigator.UINavigatorNew";
    private const int PriorityFirst = 900;
    private const int PriorityLast = 0;
    private const int MissingSessionFallbackTicks = 1800;

    /// <summary>How many object-graph scans a summary modal may cost before we stop looking.</summary>
    private const int MaximumSummaryCaptureAttempts = 4;
    private const double DuplicateCancelWindowMilliseconds = 120.0;

    private static readonly BindingFlags InstanceFlags =
        BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

    private static readonly BindingFlags StaticFlags =
        BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

    private static readonly BindingFlags AllFlags = InstanceFlags | StaticFlags;

    private static FollowerGlobalModalOwnershipController? _active;

    private readonly Harmony _harmony;
    private readonly ManualLogSource _log;
    private readonly PluginConfig _config;
    private readonly Dictionary<int, long> _lastCancelTimestampByWheel = new();

    private FieldInfo? _radialActiveField;
    private FieldInfo? _radialExecutionSessionField;
    private FieldInfo? _radialPendingSessionField;
    private FieldInfo? _radialWheelSessionsField;
    private FieldInfo? _radialCancelMethodField;
    private MethodInfo? _radialCollectMethod;
    private MethodInfo? _radialBeginScopeMethod;

    private FieldInfo? _interactionControllerActiveField;
    private FieldInfo? _interactionSessionsField;

    private PropertyInfo? _navigatorInstanceProperty;
    private PropertyInfo? _navigatorOwnerProperty;
    private FieldInfo? _navigatorOwnerField;

    private object? _pendingModalSession;
    private string _pendingCommand = string.Empty;

    private object? _activeModalSession;
    private object? _activeModalOwner;
    private object? _activeModalInstance;
    private GlobalModalKind _activeModalKind;
    private int _missingSessionTicks;
    private int _captureRetryTicks;

    private int _summaryEntryPatchCount;
    private int _summaryLifecyclePatchCount;
    private int _selectorShowPatchCount;
    private int _selectorClosePatchCount;
    private int _conversationPlayPatchCount;
    private int _conversationClosePatchCount;
    private bool _started;

    internal FollowerGlobalModalOwnershipController(
        Harmony harmony,
        ManualLogSource log,
        PluginConfig config)
    {
        _harmony = harmony;
        _log = log;
        _config = config;
    }

    internal void Start()
    {
        if (_started || !_config.IndependentFollowerInteractionsEnabled.Value)
        {
            return;
        }

        BindControllerContracts();
        BindNavigatorContracts();

        Type? interactionType = AccessTools.TypeByName(InteractionTypeName);
        Type? wheelType = AccessTools.TypeByName(WheelTypeName);
        Type? uiManagerType = AccessTools.TypeByName(UiManagerTypeName);
        Type? selectorType = AccessTools.TypeByName(ItemSelectorTypeName);
        Type? conversationType = AccessTools.TypeByName(ConversationTypeName) ??
            AccessTools.TypeByName("MMConversation");

        MethodInfo? finalized = interactionType?
            .GetMethods(InstanceFlags)
            .FirstOrDefault(method =>
                string.Equals(method.Name, "OnFollowerCommandFinalized", StringComparison.Ordinal) &&
                method.GetParameters().Length == 1);

        MethodInfo? onInteract = interactionType?
            .GetMethods(InstanceFlags)
            .FirstOrDefault(method =>
                string.Equals(method.Name, "OnInteract", StringComparison.Ordinal) &&
                method.GetParameters().Length == 1);

        MethodInfo? wheelCancel = wheelType?
            .GetMethods(InstanceFlags)
            .FirstOrDefault(method =>
                string.Equals(method.Name, "OnCancelButtonInput", StringComparison.Ordinal) &&
                method.GetParameters().Length == 0);

        if (!HasCoreContracts() ||
            interactionType == null ||
            finalized == null ||
            onInteract == null ||
            wheelCancel == null)
        {
            _log.LogWarning(
                "[BF-FOLLOWER-MODAL] START_FAILED reason=core-contract-missing " +
                "behavior=stock-global-modal-path");
            return;
        }

        _active = this;

        bool finalizedPatched = Patch(
            finalized,
            nameof(CommandFinalizedPrefix),
            PriorityFirst,
            null,
            PriorityLast,
            null,
            PriorityLast);

        bool interactPatched = Patch(
            onInteract,
            nameof(FollowerInteractPrefix),
            PriorityFirst,
            null,
            PriorityLast,
            null,
            PriorityLast);

        bool cancelPatched = Patch(
            wheelCancel,
            nameof(WheelCancelPrefix),
            PriorityFirst,
            null,
            PriorityLast,
            null,
            PriorityLast);

        if (uiManagerType != null)
        {
            foreach (MethodInfo summary in uiManagerType
                         .GetMethods(AllFlags)
                         .Where(method => string.Equals(
                             method.Name,
                             "ShowFollowerSummaryMenu",
                             StringComparison.Ordinal)))
            {
                if (Patch(
                        summary,
                        nameof(SummaryEntryPrefix),
                        PriorityFirst,
                        nameof(SummaryEntryPostfix),
                        PriorityLast,
                        nameof(GlobalModalEntryFinalizer),
                        PriorityLast))
                {
                    _summaryEntryPatchCount++;
                }
            }

            foreach (MethodInfo summaryClose in uiManagerType
                         .GetMethods(AllFlags)
                         .Where(method =>
                             method.Name.IndexOf("FollowerSummary", StringComparison.OrdinalIgnoreCase) >= 0 &&
                             (method.Name.StartsWith("Hide", StringComparison.OrdinalIgnoreCase) ||
                              method.Name.StartsWith("Close", StringComparison.OrdinalIgnoreCase))))
            {
                if (Patch(
                        summaryClose,
                        null,
                        PriorityFirst,
                        nameof(SummaryManagerClosePostfix),
                        PriorityLast,
                        null,
                        PriorityLast))
                {
                    _summaryLifecyclePatchCount++;
                }
            }
        }

        if (selectorType != null)
        {
            // DeclaredOnly matters here. Without it the item selector also yields the methods it
            // merely inherits from UIMenuBase — Show(bool), Hide(bool), OnDisable, OnDestroy,
            // OnHideStarted — and patching those installs on the base, so this modal-ownership
            // prefix would run for every menu in the game, not just the selector.
            foreach (MethodInfo show in selectorType
                         .GetMethods(InstanceFlags | BindingFlags.DeclaredOnly)
                         .Where(method =>
                             string.Equals(method.Name, "Show", StringComparison.Ordinal) &&
                             HarmonyPatchTargets.IsDeclaredImplementation(method, selectorType)))
            {
                if (Patch(
                        show,
                        nameof(ItemSelectorEntryPrefix),
                        PriorityFirst,
                        nameof(ItemSelectorEntryPostfix),
                        PriorityLast,
                        nameof(GlobalModalEntryFinalizer),
                        PriorityLast))
                {
                    _selectorShowPatchCount++;
                }
            }

            foreach (MethodInfo close in selectorType
                         .GetMethods(InstanceFlags | BindingFlags.DeclaredOnly)
                         .Where(method =>
                             IsLifecycleMethodName(method.Name) &&
                             HarmonyPatchTargets.IsDeclaredImplementation(method, selectorType)))
            {
                if (Patch(
                        close,
                        null,
                        PriorityFirst,
                        nameof(ItemSelectorClosePostfix),
                        PriorityLast,
                        null,
                        PriorityLast))
                {
                    _selectorClosePatchCount++;
                }
            }
        }

        if (conversationType != null)
        {
            foreach (MethodInfo play in conversationType
                         .GetMethods(AllFlags)
                         .Where(method => string.Equals(method.Name, "Play", StringComparison.Ordinal)))
            {
                if (Patch(
                        play,
                        nameof(ConversationEntryPrefix),
                        PriorityFirst,
                        nameof(ConversationEntryPostfix),
                        PriorityLast,
                        nameof(GlobalModalEntryFinalizer),
                        PriorityLast))
                {
                    _conversationPlayPatchCount++;
                }
            }

            foreach (MethodInfo close in conversationType
                         .GetMethods(InstanceFlags)
                         .Where(method => string.Equals(method.Name, "DoClose", StringComparison.Ordinal)))
            {
                if (Patch(
                        close,
                        null,
                        PriorityFirst,
                        nameof(ConversationClosePostfix),
                        PriorityLast,
                        null,
                        PriorityLast))
                {
                    _conversationClosePatchCount++;
                }
            }
        }

        _summaryLifecyclePatchCount += PatchSummaryLifecycleCandidates();

        _started = finalizedPatched &&
            interactPatched &&
            cancelPatched &&
            _summaryEntryPatchCount > 0;

        if (!_started)
        {
            _active = null;
            _log.LogWarning(
                "[BF-FOLLOWER-MODAL] START_FAILED reason=essential-patch-failed " +
                "summaryEntries=" + _summaryEntryPatchCount.ToString(CultureInfo.InvariantCulture) +
                " behavior=stock-global-modal-path");
            return;
        }

        _log.LogInfo(
            "[BF-FOLLOWER-MODAL] STARTED mode=single-global-ui-owner " +
            "summaryEntries=" + _summaryEntryPatchCount.ToString(CultureInfo.InvariantCulture) +
            " summaryLifecycles=" + _summaryLifecyclePatchCount.ToString(CultureInfo.InvariantCulture) +
            " selectorShows=" + _selectorShowPatchCount.ToString(CultureInfo.InvariantCulture) +
            " selectorCloses=" + _selectorClosePatchCount.ToString(CultureInfo.InvariantCulture) +
            " conversationPlays=" + _conversationPlayPatchCount.ToString(CultureInfo.InvariantCulture) +
            " conversationCloses=" + _conversationClosePatchCount.ToString(CultureInfo.InvariantCulture) +
            " targets=declared-only reentry=fail-closed cancel=deduplicated");

        // Restricting the patch set to declared implementations deliberately dropped the inherited
        // UIMenuBase members this module used to instrument. Losing every close edge would mean a
        // modal owner is never released, so that is reported rather than left to be discovered.
        if (_selectorClosePatchCount == 0)
        {
            _log.LogWarning(
                "[BF-FOLLOWER-MODAL] NO_SELECTOR_CLOSE_EDGE reason=no-declared-lifecycle-method " +
                "behavior=modal-owner-released-by-liveness-check-only");
        }

        if (_summaryLifecyclePatchCount == 0)
        {
            _log.LogWarning(
                "[BF-FOLLOWER-MODAL] NO_SUMMARY_CLOSE_EDGE reason=no-declared-lifecycle-method " +
                "behavior=modal-owner-released-by-liveness-check-only");
        }
    }

    internal void Tick()
    {
        if (!_started || !_config.IndependentFollowerInteractionsEnabled.Value)
        {
            return;
        }

        TrimCancelDebounceCache();

        if (_pendingModalSession != null &&
            !SessionStillRegistered(_pendingModalSession) &&
            !ReferenceEquals(_pendingModalSession, _activeModalSession))
        {
            ClearPendingModal();
        }

        if (_activeModalSession == null)
        {
            return;
        }

        if (!IsUnityObjectAlive(_activeModalOwner))
        {
            ReleaseActiveModal("owner-destroyed");
            return;
        }

        PinNavigatorOwnerValidated(_activeModalOwner);

        if (_activeModalKind == GlobalModalKind.FollowerSummary &&
            _activeModalInstance == null)
        {
            // FindActiveSummaryMenu is a Resources.FindObjectsOfTypeAll<Component> scan — the whole
            // loaded object graph. Retrying it every 30 ticks for as long as the modal is open was a
            // periodic stall. A few attempts are enough for a menu that is being instantiated; after
            // that the modal is simply tracked without its instance.
            _captureRetryTicks++;
            if (_captureRetryTicks <= MaximumSummaryCaptureAttempts * 30 &&
                (_captureRetryTicks == 1 || _captureRetryTicks % 30 == 0))
            {
                _activeModalInstance = FindActiveSummaryMenu();
            }
        }

        if (_activeModalInstance != null && !IsUnityObjectAlive(_activeModalInstance))
        {
            ReleaseActiveModal("modal-instance-destroyed");
            return;
        }

        if (SessionStillRegistered(_activeModalSession))
        {
            _missingSessionTicks = 0;
            return;
        }

        _missingSessionTicks++;
        int fallbackTicks = _activeModalKind == GlobalModalKind.FollowerSummary &&
            _summaryLifecyclePatchCount > 0
                ? MissingSessionFallbackTicks
                : 120;

        if (_missingSessionTicks >= fallbackTicks)
        {
            ReleaseActiveModal("session-missing-fallback");
        }
    }

    public void Dispose()
    {
        ClearPendingModal();
        ReleaseActiveModal("plugin-dispose", log: false);
        _lastCancelTimestampByWheel.Clear();
        _started = false;

        if (ReferenceEquals(_active, this))
        {
            _active = null;
        }

        _log.LogInfo("[BF-FOLLOWER-MODAL] STOPPED");
    }

    private void BindControllerContracts()
    {
        Type radialType = typeof(FollowerInteractionRadialIsolationController);
        _radialActiveField = radialType.GetField("_active", StaticFlags);
        _radialExecutionSessionField = radialType.GetField(
            "_currentExecutionSession",
            StaticFlags);
        _radialPendingSessionField = radialType.GetField(
            "_pendingCommandSession",
            InstanceFlags);
        _radialWheelSessionsField = radialType.GetField("_wheelSessions", InstanceFlags);
        _radialCancelMethodField = radialType.GetField("_wheelCancelMethod", InstanceFlags);
        _radialCollectMethod = radialType.GetMethod("CollectWheelSessions", InstanceFlags);
        _radialBeginScopeMethod = radialType.GetMethod("BeginWheelScope", InstanceFlags);

        Type interactionControllerType = typeof(IndependentFollowerInteractionController);
        _interactionControllerActiveField = interactionControllerType.GetField(
            "_active",
            StaticFlags);
        _interactionSessionsField = interactionControllerType.GetField(
            "_sessions",
            InstanceFlags);
    }

    private void BindNavigatorContracts()
    {
        Type? navigatorType = AccessTools.TypeByName(NavigatorTypeName);
        if (navigatorType == null)
        {
            return;
        }

        _navigatorInstanceProperty = FindStaticPropertyInHierarchy(navigatorType, "Instance");
        _navigatorOwnerProperty = FindPropertyInHierarchy(
            navigatorType,
            "AllowInputOnlyFromPlayer");
        _navigatorOwnerField = FindFieldInHierarchy(
            navigatorType,
            "_allowInputOnlyFromPlayer");
    }

    private bool HasCoreContracts()
    {
        return _radialActiveField != null &&
            _radialExecutionSessionField != null &&
            _radialPendingSessionField != null &&
            _radialWheelSessionsField != null &&
            _radialCancelMethodField != null &&
            _radialCollectMethod != null &&
            _radialBeginScopeMethod != null &&
            _interactionControllerActiveField != null &&
            _interactionSessionsField != null &&
            _navigatorInstanceProperty != null &&
            (_navigatorOwnerField != null || _navigatorOwnerProperty != null);
    }

    private static void CommandFinalizedPrefix(
        object __instance,
        object[] __args)
    {
        FollowerGlobalModalOwnershipController? active = _active;
        if (active == null || !active._started)
        {
            return;
        }

        object? session = active.FindSessionByInteraction(__instance) ??
            active.ResolveRadialOriginSession();
        if (session == null)
        {
            return;
        }

        string command = DescribeCommand(__args.Length > 0 ? __args[0] : null);
        active._pendingModalSession = session;
        active._pendingCommand = command;

        if (IsSummaryCommand(__args.Length > 0 ? __args[0] : null))
        {
            int released = active.CancelOtherWheels(session);
            active.PinNavigatorOwnerValidated(ReadMemberValue(session, "Owner"));
            active._log.LogInfo(
                "[BF-FOLLOWER-MODAL] PREPARED kind=follower-summary origin=" +
                FormatOwner(session) +
                " command=" + Sanitize(command) +
                " releasedOtherWheels=" +
                released.ToString(CultureInfo.InvariantCulture));
        }
    }

    private static bool FollowerInteractPrefix(object __instance)
    {
        FollowerGlobalModalOwnershipController? active = _active;
        if (active == null || !active._started)
        {
            return true;
        }

        object? blockingSession = active._activeModalSession ??
            (IsSummaryCommand(active._pendingCommand)
                ? active._pendingModalSession
                : null);
        if (blockingSession == null)
        {
            return true;
        }

        object? blockingInteraction = ReadMemberValue(blockingSession, "Interaction");
        if (SameUnityObject(blockingInteraction, __instance))
        {
            return true;
        }

        active._log.LogInfo(
            "[BF-FOLLOWER-MODAL] INTERACTION_BLOCKED activeKind=" +
            FormatKind(active._activeModalKind) +
            " activeOrigin=" + FormatOwner(blockingSession) +
            " requested=" + FormatUnityObject(__instance) +
            " behavior=wait-for-global-modal-close");
        return false;
    }

    private static bool WheelCancelPrefix(object __instance)
    {
        FollowerGlobalModalOwnershipController? active = _active;
        return active == null || active.AllowWheelCancel(__instance);
    }

    private static bool SummaryEntryPrefix(out ModalEntryState __state)
    {
        FollowerGlobalModalOwnershipController? active = _active;
        if (active == null)
        {
            __state = ModalEntryState.Inactive;
            return true;
        }

        return active.TryEnterModal(
            GlobalModalKind.FollowerSummary,
            null,
            out __state);
    }

    private static void SummaryEntryPostfix(ModalEntryState __state)
    {
        FollowerGlobalModalOwnershipController? active = _active;
        if (active == null || !__state.Entered)
        {
            return;
        }

        active._activeModalInstance = active.FindActiveSummaryMenu();
        active.PinActiveModalOwner();
    }

    private static void SummaryManagerClosePostfix()
    {
        FollowerGlobalModalOwnershipController? active = _active;
        if (active?._activeModalKind == GlobalModalKind.FollowerSummary)
        {
            active.ReleaseActiveModal("summary-manager-close");
        }
    }

    private static bool ItemSelectorEntryPrefix(
        object __instance,
        out ModalEntryState __state)
    {
        FollowerGlobalModalOwnershipController? active = _active;
        if (active == null || !IsSelectorCommand(active._pendingCommand))
        {
            __state = ModalEntryState.Inactive;
            return true;
        }

        return active.TryEnterModal(
            GlobalModalKind.ItemSelector,
            __instance,
            out __state);
    }

    private static void ItemSelectorEntryPostfix(
        object __instance,
        ModalEntryState __state)
    {
        FollowerGlobalModalOwnershipController? active = _active;
        if (active == null || !__state.Entered)
        {
            return;
        }

        active._activeModalInstance = __instance;
        active.PinActiveModalOwner();
    }

    private static void ItemSelectorClosePostfix(object __instance)
    {
        FollowerGlobalModalOwnershipController? active = _active;
        if (active != null &&
            active._activeModalKind == GlobalModalKind.ItemSelector &&
            SameUnityObject(active._activeModalInstance, __instance))
        {
            active.ReleaseActiveModal("item-selector-closed");
        }
    }

    private static bool ConversationEntryPrefix(out ModalEntryState __state)
    {
        FollowerGlobalModalOwnershipController? active = _active;
        if (active == null)
        {
            __state = ModalEntryState.Inactive;
            return true;
        }

        return active.TryEnterModal(
            GlobalModalKind.Conversation,
            null,
            out __state);
    }

    private static void ConversationEntryPostfix(ModalEntryState __state)
    {
        if (__state.Entered)
        {
            _active?.PinActiveModalOwner();
        }
    }

    private static void ConversationClosePostfix()
    {
        FollowerGlobalModalOwnershipController? active = _active;
        if (active?._activeModalKind == GlobalModalKind.Conversation)
        {
            active.ReleaseActiveModal("conversation-closed");
        }
    }

    private static void SummaryLifecyclePostfix(object __instance)
    {
        FollowerGlobalModalOwnershipController? active = _active;
        if (active != null &&
            active._activeModalKind == GlobalModalKind.FollowerSummary &&
            IsSummaryMenuType(__instance.GetType()) &&
            (active._activeModalInstance == null ||
             SameUnityObject(active._activeModalInstance, __instance)))
        {
            active.ReleaseActiveModal("follower-summary-closed");
        }
    }

    private static Exception? GlobalModalEntryFinalizer(
        Exception? __exception,
        ModalEntryState __state)
    {
        if (__exception != null && __state.Entered && _active != null)
        {
            _active._log.LogWarning(
                "[BF-FOLLOWER-MODAL] ENTRY_FAILED kind=" +
                FormatKind(__state.Kind) +
                " error=" + Sanitize(Unwrap(__exception).Message));
            _active.ReleaseActiveModal("entry-exception");
        }

        return __exception;
    }

    private bool TryEnterModal(
        GlobalModalKind kind,
        object? modalInstance,
        out ModalEntryState state)
    {
        state = ModalEntryState.Inactive;
        if (!_started)
        {
            return true;
        }

        object? origin = ResolveOriginSession();
        if (origin == null)
        {
            return true;
        }

        NormalizeActiveModal();

        if (_activeModalSession != null &&
            !ReferenceEquals(_activeModalSession, origin))
        {
            _log.LogWarning(
                "[BF-FOLLOWER-MODAL] SECOND_MODAL_BLOCKED kind=" +
                FormatKind(kind) +
                " origin=" + FormatOwner(origin) +
                " activeKind=" + FormatKind(_activeModalKind) +
                " activeOrigin=" + FormatOwner(_activeModalSession) +
                " behavior=single-global-ui-protected");
            return false;
        }

        if (ReferenceEquals(_activeModalSession, origin) &&
            _activeModalKind == kind)
        {
            PinActiveModalOwner();
            return true;
        }

        int released = CancelOtherWheels(origin);
        _activeModalSession = origin;
        _activeModalOwner = ReadMemberValue(origin, "Owner");
        _activeModalInstance = modalInstance;
        _activeModalKind = kind;
        _missingSessionTicks = 0;
        _captureRetryTicks = 0;

        if (ReferenceEquals(_pendingModalSession, origin))
        {
            ClearPendingModal();
        }

        PinActiveModalOwner();

        _log.LogInfo(
            "[BF-FOLLOWER-MODAL] ENTER kind=" + FormatKind(kind) +
            " origin=" + FormatOwner(origin) +
            " releasedOtherWheels=" +
            released.ToString(CultureInfo.InvariantCulture));

        state = new ModalEntryState(origin, kind);
        return true;
    }

    private void NormalizeActiveModal()
    {
        if (_activeModalSession != null && !IsUnityObjectAlive(_activeModalOwner))
        {
            ReleaseActiveModal("owner-destroyed");
        }
    }

    private void PinActiveModalOwner()
    {
        PinNavigatorOwnerValidated(_activeModalOwner);
    }

    /// <summary>
    /// Pins the navigator to the modal originator through the coordinator, which validates the
    /// owner and is the only place in the mod allowed to write navigator ownership.
    /// </summary>
    private void PinNavigatorOwnerValidated(object? owner)
    {
        if (!NavigatorOwnershipCoordinator.Pin(owner))
        {
            OperationalLog.Detail(
                _log,
                "[BF-FOLLOWER-MODAL] PIN_SKIPPED reason=owner-not-installable owner=" +
                FormatUnityObject(owner));
        }
    }

    private void PinNavigatorOwnerLegacy(object? owner)
    {
        if (!IsUnityObjectAlive(owner))
        {
            return;
        }

        try
        {
            object? navigator = _navigatorInstanceProperty?.GetValue(null);
            if (navigator == null)
            {
                return;
            }

            if (_navigatorOwnerField != null)
            {
                _navigatorOwnerField.SetValue(navigator, owner);
            }
            else if (_navigatorOwnerProperty?.CanWrite == true)
            {
                _navigatorOwnerProperty.SetValue(navigator, owner);
            }
        }
        catch (Exception exception)
        {
            _log.LogWarning(
                "[BF-FOLLOWER-MODAL] OWNER_PIN_FAILED kind=" +
                FormatKind(_activeModalKind) +
                " error=" + Sanitize(Unwrap(exception).Message));
        }
    }

    /// <summary>
    /// Hard release used at a scene boundary. Any global interface still attributed to a session
    /// from the outgoing scene is dropped, and the navigator pin is handed back to the stock owner
    /// rather than left pointing at a player that is about to be destroyed.
    /// </summary>
    internal int ReleaseForSceneTransition()
    {
        int released = 0;

        if (_activeModalSession != null)
        {
            released++;
            ReleaseActiveModal("scene-transition");
        }

        ClearPendingModal();
        _activeModalInstance = null;
        _activeModalOwner = null;
        _activeModalKind = GlobalModalKind.None;
        _missingSessionTicks = 0;
        _captureRetryTicks = 0;
        _lastCancelTimestampByWheel.Clear();

        NavigatorOwnershipCoordinator.ReleasePin(null);
        return released;
    }

    private void ReleaseActiveModal(
        string reason,
        bool log = true)
    {
        if (_activeModalSession == null)
        {
            return;
        }

        object session = _activeModalSession;
        GlobalModalKind kind = _activeModalKind;

        _activeModalSession = null;
        _activeModalOwner = null;
        _activeModalInstance = null;
        _activeModalKind = GlobalModalKind.None;
        _missingSessionTicks = 0;
        _captureRetryTicks = 0;

        SetNavigatorOwnerToRemainingWheel();

        if (log)
        {
            _log.LogInfo(
                "[BF-FOLLOWER-MODAL] RELEASED kind=" +
                FormatKind(kind) +
                " origin=" + FormatOwner(session) +
                " reason=" + Sanitize(reason));
        }
    }

    private void ClearPendingModal()
    {
        _pendingModalSession = null;
        _pendingCommand = string.Empty;
    }

    private bool AllowWheelCancel(object wheel)
    {
        int id = GetObjectId(wheel);
        if (id == 0)
        {
            return true;
        }

        long now = Stopwatch.GetTimestamp();
        if (_lastCancelTimestampByWheel.TryGetValue(id, out long previous))
        {
            double elapsedMilliseconds =
                (now - previous) * 1000.0 / Stopwatch.Frequency;
            if (elapsedMilliseconds >= 0.0 &&
                elapsedMilliseconds < DuplicateCancelWindowMilliseconds)
            {
                _log.LogInfo(
                    "[BF-FOLLOWER-MODAL] CANCEL_DUPLICATE_SUPPRESSED wheel=" +
                    FormatUnityObject(wheel));
                return false;
            }
        }

        _lastCancelTimestampByWheel[id] = now;
        return true;
    }

    private void TrimCancelDebounceCache()
    {
        if (_lastCancelTimestampByWheel.Count <= 16)
        {
            return;
        }

        long now = Stopwatch.GetTimestamp();
        long maximumAge = (long)(Stopwatch.Frequency * 2.0);

        foreach (int key in _lastCancelTimestampByWheel
                     .Where(pair => now - pair.Value > maximumAge)
                     .Select(pair => pair.Key)
                     .ToArray())
        {
            _lastCancelTimestampByWheel.Remove(key);
        }
    }

    private object? ResolveOriginSession()
    {
        if (_pendingModalSession != null && SessionStillRegistered(_pendingModalSession))
        {
            return _pendingModalSession;
        }

        return ResolveRadialOriginSession();
    }

    private object? ResolveRadialOriginSession()
    {
        object? radial = _radialActiveField?.GetValue(null);
        return _radialExecutionSessionField?.GetValue(null) ??
            (radial == null ? null : _radialPendingSessionField?.GetValue(radial));
    }

    private object? FindSessionByInteraction(object interaction)
    {
        object? controller = _interactionControllerActiveField?.GetValue(null);
        object? sessionsObject = controller == null
            ? null
            : _interactionSessionsField?.GetValue(controller);
        if (sessionsObject == null)
        {
            return null;
        }

        foreach (object? session in EnumerateSessionValues(sessionsObject))
        {
            if (session != null &&
                SameUnityObject(ReadMemberValue(session, "Interaction"), interaction))
            {
                return session;
            }
        }

        return null;
    }

    private bool SessionStillRegistered(object session)
    {
        object? controller = _interactionControllerActiveField?.GetValue(null);
        object? sessionsObject = controller == null
            ? null
            : _interactionSessionsField?.GetValue(controller);
        if (sessionsObject == null)
        {
            return false;
        }

        return EnumerateSessionValues(sessionsObject)
            .Any(candidate => ReferenceEquals(candidate, session));
    }

    private int CancelOtherWheels(object originSession)
    {
        object? radial = _radialActiveField?.GetValue(null);
        if (radial == null)
        {
            return 0;
        }

        try
        {
            _radialCollectMethod?.Invoke(radial, null);
            object? sessionsObject = _radialWheelSessionsField?.GetValue(radial);
            MethodInfo? cancelMethod = _radialCancelMethodField?.GetValue(radial) as MethodInfo;
            if (sessionsObject is not IEnumerable wheelSessions || cancelMethod == null)
            {
                return 0;
            }

            List<object> snapshot = new();
            HashSet<int> seenWheels = new();
            foreach (object? entry in wheelSessions)
            {
                object? wheel = ReadMemberValue(entry, "Wheel");
                int wheelId = GetObjectId(wheel);
                if (entry != null && wheelId != 0 && seenWheels.Add(wheelId))
                {
                    snapshot.Add(entry);
                }
            }

            int released = 0;
            foreach (object view in snapshot)
            {
                object? candidateSession = ReadMemberValue(view, "Session");
                object? wheel = ReadMemberValue(view, "Wheel");
                if (wheel == null || ReferenceEquals(candidateSession, originSession))
                {
                    continue;
                }

                object? scope = null;
                try
                {
                    scope = _radialBeginScopeMethod?.Invoke(radial, new[] { wheel });
                    cancelMethod.Invoke(wheel, null);
                    released++;
                }
                catch (Exception exception)
                {
                    _log.LogWarning(
                        "[BF-FOLLOWER-MODAL] RELEASE_OTHER_FAILED error=" +
                        Sanitize(Unwrap(exception).Message));
                }
                finally
                {
                    RestoreExecutionScope(scope);
                }
            }

            return released;
        }
        catch (Exception exception)
        {
            _log.LogWarning(
                "[BF-FOLLOWER-MODAL] SERIALIZE_FAILED error=" +
                Sanitize(Unwrap(exception).Message));
            return 0;
        }
    }

    private void SetNavigatorOwnerToRemainingWheel()
    {
        object? radial = _radialActiveField?.GetValue(null);
        object? owner = null;

        if (radial != null)
        {
            try
            {
                _radialCollectMethod?.Invoke(radial, null);
                if (_radialWheelSessionsField?.GetValue(radial) is IEnumerable sessions)
                {
                    foreach (object? entry in sessions)
                    {
                        object? candidateOwner = ReadMemberValue(entry, "Owner");
                        if (IsUnityObjectAlive(candidateOwner))
                        {
                            owner = candidateOwner;
                            break;
                        }
                    }
                }
            }
            catch
            {
            }
        }

        try
        {
            object? navigator = _navigatorInstanceProperty?.GetValue(null);
            if (navigator == null)
            {
                return;
            }

            if (_navigatorOwnerField != null)
            {
                _navigatorOwnerField.SetValue(navigator, owner);
            }
            else if (_navigatorOwnerProperty?.CanWrite == true)
            {
                _navigatorOwnerProperty.SetValue(navigator, owner);
            }
        }
        catch
        {
        }
    }

    private object? FindActiveSummaryMenu()
    {
        try
        {
            foreach (Component component in Resources.FindObjectsOfTypeAll<Component>())
            {
                if (component != null &&
                    component.gameObject.activeInHierarchy &&
                    IsSummaryMenuType(component.GetType()))
                {
                    return component;
                }
            }
        }
        catch
        {
        }

        return null;
    }

    private int PatchSummaryLifecycleCandidates()
    {
        HashSet<MethodBase> methods = new();
        foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
        {
            foreach (Type type in GetTypesSafe(assembly))
            {
                if (!IsSummaryMenuType(type))
                {
                    continue;
                }

                // Declared implementations only. A summary card that merely inherits OnDisable from
                // UIMenuBase or UIInfoCardController<,> must not drag the base method into the
                // patch set: that installs on the base and instruments every menu and every card.
                foreach (MethodInfo method in type
                             .GetMethods(InstanceFlags | BindingFlags.DeclaredOnly)
                             .Where(method =>
                                 IsLifecycleMethodName(method.Name) &&
                                 HarmonyPatchTargets.IsDeclaredImplementation(method, type)))
                {
                    methods.Add(method);
                }
            }
        }

        int patched = 0;
        foreach (MethodBase method in methods)
        {
            if (Patch(
                    method,
                    null,
                    PriorityFirst,
                    nameof(SummaryLifecyclePostfix),
                    PriorityLast,
                    null,
                    PriorityLast))
            {
                patched++;
            }
        }

        return patched;
    }

    private bool Patch(
        MethodBase original,
        string? prefixName,
        int prefixPriority,
        string? postfixName,
        int postfixPriority,
        string? finalizerName,
        int finalizerPriority)
    {
        try
        {
            HarmonyMethod? prefix = CreateHarmonyMethod(prefixName, prefixPriority);
            HarmonyMethod? postfix = CreateHarmonyMethod(postfixName, postfixPriority);
            HarmonyMethod? finalizer = CreateHarmonyMethod(finalizerName, finalizerPriority);
            _harmony.Patch(original, prefix, postfix, finalizer: finalizer);
            return true;
        }
        catch (Exception exception)
        {
            _log.LogWarning(
                "[BF-FOLLOWER-MODAL] PATCH_FAILED method=" +
                Sanitize(original.DeclaringType?.FullName) + "." +
                Sanitize(original.Name) +
                " error=" + Sanitize(Unwrap(exception).Message));
            return false;
        }
    }

    private static HarmonyMethod? CreateHarmonyMethod(
        string? name,
        int priority)
    {
        return name == null
            ? null
            : new HarmonyMethod(
                typeof(FollowerGlobalModalOwnershipController),
                name)
            {
                priority = priority
            };
    }

    private static bool IsLifecycleMethodName(string name)
    {
        return string.Equals(name, "OnHideStarted", StringComparison.Ordinal) ||

            // UIFollowerSummaryMenuController declares exactly one close edge — OnHideCompleted —
            // and nothing else. While this module patched the members it merely inherited from
            // UIMenuBase, the summary was covered by accident; restricting the patch set to declared
            // implementations left it with none, which the NO_SUMMARY_CLOSE_EDGE warning reported.
            string.Equals(name, "OnHideCompleted", StringComparison.Ordinal) ||

            string.Equals(name, "OnDestroy", StringComparison.Ordinal) ||
            string.Equals(name, "OnDisable", StringComparison.Ordinal) ||
            string.Equals(name, "Close", StringComparison.Ordinal) ||
            string.Equals(name, "Hide", StringComparison.Ordinal);
    }

    private static bool IsSummaryMenuType(Type type)
    {
        string name = (type.FullName ?? type.Name).ToLowerInvariant();
        return name.Contains("follower", StringComparison.Ordinal) &&
            (name.Contains("summary", StringComparison.Ordinal) ||
             name.Contains("information", StringComparison.Ordinal) ||
             name.Contains("info", StringComparison.Ordinal) ||
             name.Contains("trait", StringComparison.Ordinal) ||
             name.Contains("stat", StringComparison.Ordinal) ||
             name.Contains("detail", StringComparison.Ordinal)) &&
            (name.Contains("menu", StringComparison.Ordinal) ||
             name.Contains("overlay", StringComparison.Ordinal) ||
             name.Contains("controller", StringComparison.Ordinal));
    }

    private static bool IsSummaryCommand(object? value)
    {
        return ContainsCommand(value, "Surveillance") ||
            ContainsCommand(value, "ViewTraits");
    }

    private static bool IsSummaryCommand(string value)
    {
        return value.IndexOf("Surveillance", StringComparison.Ordinal) >= 0 ||
            value.IndexOf("ViewTraits", StringComparison.Ordinal) >= 0;
    }

    private static bool IsSelectorCommand(string value)
    {
        string normalized = value.ToLowerInvariant();
        return normalized.Contains("gift", StringComparison.Ordinal) ||
            normalized.Contains("necklace", StringComparison.Ordinal) ||
            normalized.Contains("eat", StringComparison.Ordinal) ||
            normalized.Contains("food", StringComparison.Ordinal) ||
            normalized.Contains("drink", StringComparison.Ordinal) ||
            normalized.Contains("feed", StringComparison.Ordinal) ||
            normalized.Contains("item", StringComparison.Ordinal);
    }

    private static bool ContainsCommand(
        object? value,
        string expected)
    {
        if (value == null)
        {
            return false;
        }

        if (value is IEnumerable values && value is not string)
        {
            foreach (object? item in values)
            {
                if (ContainsCommand(item, expected))
                {
                    return true;
                }
            }

            return false;
        }

        return string.Equals(
            value.ToString(),
            expected,
            StringComparison.Ordinal);
    }

    private static string DescribeCommand(object? value)
    {
        if (value == null)
        {
            return "<null>";
        }

        if (value is IEnumerable values && value is not string)
        {
            return string.Join(
                ",",
                values.Cast<object?>()
                    .Select(DescribeCommand)
                    .Where(item => !string.IsNullOrWhiteSpace(item)));
        }

        return value.ToString() ?? value.GetType().Name;
    }

    private static IEnumerable<object?> EnumerateSessionValues(object sessionsObject)
    {
        IEnumerable values = sessionsObject is IDictionary dictionary
            ? dictionary.Values
            : sessionsObject as IEnumerable ?? Array.Empty<object>();

        foreach (object? entry in values)
        {
            if (sessionsObject is IDictionary)
            {
                yield return entry;
                continue;
            }

            yield return ReadMemberValue(entry, "Value") ?? entry;
        }
    }

    private static IEnumerable<Type> GetTypesSafe(Assembly assembly)
    {
        try
        {
            return assembly.GetTypes();
        }
        catch (ReflectionTypeLoadException exception)
        {
            return exception.Types.Where(type => type != null).Cast<Type>();
        }
        catch
        {
            return Array.Empty<Type>();
        }
    }

    private static PropertyInfo? FindStaticPropertyInHierarchy(
        Type type,
        string propertyName)
    {
        for (Type? current = type; current != null; current = current.BaseType)
        {
            PropertyInfo? property = current.GetProperty(
                propertyName,
                StaticFlags | BindingFlags.DeclaredOnly);
            if (property != null)
            {
                return property;
            }
        }

        return null;
    }

    private static PropertyInfo? FindPropertyInHierarchy(
        Type type,
        string propertyName)
    {
        for (Type? current = type; current != null; current = current.BaseType)
        {
            PropertyInfo? property = current.GetProperty(
                propertyName,
                InstanceFlags | BindingFlags.DeclaredOnly);
            if (property != null)
            {
                return property;
            }
        }

        return null;
    }

    private static FieldInfo? FindFieldInHierarchy(
        Type type,
        string fieldName)
    {
        for (Type? current = type; current != null; current = current.BaseType)
        {
            FieldInfo? field = current.GetField(
                fieldName,
                InstanceFlags | BindingFlags.DeclaredOnly);
            if (field != null)
            {
                return field;
            }
        }

        return null;
    }

    private static object? ReadMemberValue(
        object? instance,
        string memberName)
    {
        if (instance == null)
        {
            return null;
        }

        for (Type? current = instance.GetType(); current != null; current = current.BaseType)
        {
            try
            {
                PropertyInfo? property = current.GetProperty(
                    memberName,
                    InstanceFlags | BindingFlags.DeclaredOnly);
                if (property != null)
                {
                    return property.GetValue(instance);
                }

                FieldInfo? field = current.GetField(
                    memberName,
                    InstanceFlags | BindingFlags.DeclaredOnly);
                if (field != null)
                {
                    return field.GetValue(instance);
                }
            }
            catch
            {
                return null;
            }
        }

        return null;
    }

    private static void RestoreExecutionScope(object? scope)
    {
        if (scope == null)
        {
            return;
        }

        try
        {
            scope.GetType()
                .GetMethod("Restore", InstanceFlags)?
                .Invoke(scope, null);
        }
        catch
        {
        }
    }

    private static bool SameUnityObject(
        object? left,
        object? right)
    {
        if (left == null || right == null)
        {
            return false;
        }

        if (ReferenceEquals(left, right))
        {
            return true;
        }

        if (left is UnityEngine.Object leftObject &&
            right is UnityEngine.Object rightObject)
        {
            return leftObject != null &&
                rightObject != null &&
                leftObject.GetInstanceID() == rightObject.GetInstanceID();
        }

        return false;
    }

    private static bool IsUnityObjectAlive(object? value)
    {
        return value switch
        {
            null => false,
            UnityEngine.Object unityObject => unityObject != null,
            _ => true
        };
    }

    private static int GetObjectId(object? value)
    {
        return value is UnityEngine.Object unityObject && unityObject != null
            ? unityObject.GetInstanceID()
            : value == null
                ? 0
                : value.GetHashCode();
    }

    private static string FormatOwner(object? session)
    {
        return FormatUnityObject(ReadMemberValue(session, "Owner"));
    }

    private static string FormatUnityObject(object? value)
    {
        if (value is UnityEngine.Object unityObject && unityObject != null)
        {
            return Sanitize(value.GetType().FullName) + ":" +
                Sanitize(unityObject.name) + "#" +
                unityObject.GetInstanceID().ToString(CultureInfo.InvariantCulture);
        }

        return value == null ? "<null>" : Sanitize(value.ToString());
    }

    private static string FormatKind(GlobalModalKind kind)
    {
        return kind switch
        {
            GlobalModalKind.FollowerSummary => "follower-summary",
            GlobalModalKind.ItemSelector => "item-selector",
            GlobalModalKind.Conversation => "conversation",
            _ => "none"
        };
    }

    private static Exception Unwrap(Exception exception)
    {
        return exception is TargetInvocationException
            { InnerException: not null } invocation
                ? invocation.InnerException
                : exception;
    }

    private static string Sanitize(string? value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? "<empty>"
            : value.Replace('\r', ' ').Replace('\n', ' ').Replace('|', '/');
    }

    private enum GlobalModalKind
    {
        None,
        FollowerSummary,
        ItemSelector,
        Conversation
    }

    private readonly struct ModalEntryState
    {
        internal static readonly ModalEntryState Inactive = new(null, GlobalModalKind.None);

        internal ModalEntryState(
            object? session,
            GlobalModalKind kind)
        {
            Session = session;
            Kind = kind;
        }

        internal object? Session { get; }
        internal GlobalModalKind Kind { get; }
        internal bool Entered => Session != null;
    }
}
