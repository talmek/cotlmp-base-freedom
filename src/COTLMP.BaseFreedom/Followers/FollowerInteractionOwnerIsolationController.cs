using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace COTLMP.BaseFreedom.Followers;

internal sealed class FollowerInteractionOwnerIsolationController : IDisposable
{
    private static readonly BindingFlags InstanceFlags =
        BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

    private static readonly BindingFlags StaticFlags =
        BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

    private static FollowerInteractionOwnerIsolationController? _active;

    private readonly Harmony _harmony;
    private readonly ManualLogSource _log;
    private readonly PluginConfig _config;
    private readonly List<MethodBase> _patchedMethods = new();
    private readonly HashSet<string> _reportedBindings = new(StringComparer.Ordinal);
    private readonly HashSet<int> _reportedWaits = new();
    private readonly HashSet<int> _reportedOwnerFailures = new();

    private PropertyInfo? _navigatorInstanceProperty;
    private FieldInfo? _navigatorOwnerField;
    private FieldInfo? _currentSelectableField;
    private MethodInfo? _navigateToNewMethod;
    private Type? _selectableType;

    private FieldInfo? _concurrencyCurrentSessionField;
    private FieldInfo? _interactionControllerActiveField;
    private FieldInfo? _interactionSessionsField;

    private bool _started;
    private bool _serializingModal;

    internal FollowerInteractionOwnerIsolationController(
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

        Type concurrencyType = typeof(FollowerInteractionConcurrencyController);
        MethodInfo? setOwnerMethod = concurrencyType.GetMethod(
            "SetNavigatorOwner",
            InstanceFlags);
        MethodInfo? ensureSelectableMethod = concurrencyType.GetMethod(
            "EnsureSelectableBelongsToWheel",
            InstanceFlags);

        Type? navigatorType = AccessTools.TypeByName("src.UINavigator.UINavigatorNew");
        _selectableType = AccessTools.TypeByName("src.UINavigator.IMMSelectable");
        _navigatorInstanceProperty = navigatorType == null
            ? null
            : FindStaticPropertyInHierarchy(navigatorType, "Instance");
        _navigatorOwnerField = navigatorType == null
            ? null
            : FindFieldInHierarchy(navigatorType, "_allowInputOnlyFromPlayer");
        _currentSelectableField = navigatorType == null
            ? null
            : FindFieldInHierarchy(navigatorType, "_currentSelectable");
        _navigateToNewMethod = navigatorType == null
            ? null
            : FindMethodInHierarchy(navigatorType, "NavigateToNew", 1);

        _concurrencyCurrentSessionField = concurrencyType.GetField(
            "_currentNavigationSession",
            StaticFlags);

        Type interactionControllerType = typeof(IndependentFollowerInteractionController);
        _interactionControllerActiveField = interactionControllerType.GetField(
            "_active",
            StaticFlags);
        _interactionSessionsField = interactionControllerType.GetField(
            "_sessions",
            InstanceFlags);
        MethodInfo? interactionSetOwnerMethod = interactionControllerType.GetMethod(
            "SetNavigatorOwner",
            InstanceFlags);

        if (setOwnerMethod == null ||
            interactionSetOwnerMethod == null ||
            ensureSelectableMethod == null ||
            navigatorType == null ||
            _selectableType == null ||
            _navigatorInstanceProperty == null ||
            _navigatorOwnerField == null ||
            _currentSelectableField == null ||
            _navigateToNewMethod == null ||
            _concurrencyCurrentSessionField == null ||
            _interactionControllerActiveField == null ||
            _interactionSessionsField == null)
        {
            _log.LogWarning(
                "[BF-FOLLOWER-OWNER] START_FAILED reason=runtime-contract-missing " +
                "fallback=existing-concurrency-controller");
            return;
        }

        bool ownerPatch = Patch(
            setOwnerMethod,
            nameof(ConcurrencySetNavigatorOwnerPrefix));
        bool interactionOwnerPatch = Patch(
            interactionSetOwnerMethod,
            nameof(InteractionSetNavigatorOwnerPrefix));
        bool selectablePatch = Patch(
            ensureSelectableMethod,
            nameof(EnsureSelectablePrefix));

        PatchModalEntryPoints();

        _active = this;
        _started = ownerPatch &&
            interactionOwnerPatch &&
            selectablePatch;

        _log.LogInfo(
            "[BF-FOLLOWER-OWNER] STARTED mode=direct-owner-field-and-per-wheel-selectables " +
            "property-events=disabled failClosed=true modalPolicy=serialize-and-release-other-wheel");
    }

    public void Dispose()
    {
        _reportedBindings.Clear();
        _reportedWaits.Clear();
        _reportedOwnerFailures.Clear();
        _patchedMethods.Clear();
        _serializingModal = false;
        _started = false;

        if (ReferenceEquals(_active, this))
        {
            _active = null;
        }

        _log.LogInfo("[BF-FOLLOWER-OWNER] STOPPED");
    }

    private void PatchModalEntryPoints()
    {
        Type? uiManagerType = AccessTools.TypeByName("Lamb.UI.UIManager");
        MethodInfo? showSummary = uiManagerType?
            .GetMethods(InstanceFlags)
            .FirstOrDefault(method =>
                string.Equals(
                    method.Name,
                    "ShowFollowerSummaryMenu",
                    StringComparison.Ordinal) &&
                method.GetParameters().Length == 1);

        if (showSummary != null)
        {
            Patch(showSummary, nameof(ModalEntryPrefix));
        }

        Type? conversationType = AccessTools.TypeByName("MMConversation");
        if (conversationType == null)
        {
            return;
        }

        foreach (MethodInfo play in conversationType
                     .GetMethods(InstanceFlags | StaticFlags)
                     .Where(method =>
                         string.Equals(method.Name, "Play", StringComparison.Ordinal)))
        {
            Patch(play, nameof(ModalEntryPrefix));
        }
    }

    private static bool ConcurrencySetNavigatorOwnerPrefix(object[] __args)
    {
        FollowerInteractionOwnerIsolationController? active = _active;
        if (active == null ||
            !active._started ||
            !active._config.IndependentFollowerInteractionsEnabled.Value ||
            __args.Length < 2)
        {
            return true;
        }

        object navigator = __args[0];
        object? owner = __args[1];

        try
        {
            active._navigatorOwnerField!.SetValue(navigator, owner);
            return false;
        }
        catch (Exception exception)
        {
            active._log.LogWarning(
                "[BF-FOLLOWER-OWNER] DIRECT_OWNER_FAILED error=" +
                Sanitize(Unwrap(exception).Message) +
                " fallback=property-setter");
            return true;
        }
    }

    private static bool InteractionSetNavigatorOwnerPrefix(object[] __args)
    {
        FollowerInteractionOwnerIsolationController? active = _active;
        if (active == null ||
            !active._started ||
            !active._config.IndependentFollowerInteractionsEnabled.Value ||
            __args.Length < 1)
        {
            return true;
        }

        object? owner = __args[0];

        try
        {
            object? navigator =
                active._navigatorInstanceProperty!.GetValue(null);
            if (navigator == null)
            {
                return true;
            }

            active._navigatorOwnerField!.SetValue(
                navigator,
                owner);
            return false;
        }
        catch (Exception exception)
        {
            active._log.LogWarning(
                "[BF-FOLLOWER-OWNER] DIRECT_INTERACTION_OWNER_FAILED error=" +
                Sanitize(Unwrap(exception).Message) +
                " fallback=property-setter");
            return true;
        }
    }

    private static bool EnsureSelectablePrefix(object[] __args)
    {
        FollowerInteractionOwnerIsolationController? active = _active;
        if (active == null ||
            !active._started ||
            !active._config.IndependentFollowerInteractionsEnabled.Value ||
            __args.Length < 2)
        {
            return true;
        }

        return !active.PrepareOwnerSession(
            __args[0],
            __args[1]);
    }

    private static void ModalEntryPrefix()
    {
        FollowerInteractionOwnerIsolationController? active = _active;
        if (active == null ||
            !active._started ||
            !active._config.IndependentFollowerInteractionsEnabled.Value)
        {
            return;
        }

        active.SerializeCurrentModal();
    }

    private bool PrepareOwnerSession(
        object navigator,
        object boxedSession)
    {
        if (!TryReadSession(
                boxedSession,
                out object? owner,
                out object? wheel,
                out int wheelId) ||
            owner == null ||
            wheel == null)
        {
            return false;
        }

        SetNavigatorOwnerDirect(navigator, owner);

        if (!IsUnityObjectAlive(wheel) ||
            wheel is Component wheelComponent &&
            !wheelComponent.gameObject.activeInHierarchy)
        {
            _currentSelectableField!.SetValue(navigator, null);
            return true;
        }

        WheelBinding binding = BindWheelSelectables(
            wheel,
            owner,
            wheelId);

        object? current = _currentSelectableField!.GetValue(navigator);
        if (current != null &&
            SelectableBelongsToWheel(current, wheel) &&
            SelectableOwnerMatches(current, owner))
        {
            ReportBinding(
                wheelId,
                owner,
                binding.SelectableCount,
                currentReady: true);
            return true;
        }

        if (binding.DefaultSelectable != null)
        {
            try
            {
                _navigateToNewMethod!.Invoke(
                    navigator,
                    new[] { binding.DefaultSelectable });

                _reportedWaits.Remove(wheelId);
                ReportBinding(
                    wheelId,
                    owner,
                    binding.SelectableCount,
                    currentReady: true);
                return true;
            }
            catch (Exception exception)
            {
                _log.LogWarning(
                    "[BF-FOLLOWER-OWNER] NAVIGATE_FAILED wheelId=" +
                    wheelId.ToString(CultureInfo.InvariantCulture) +
                    " error=" + Sanitize(Unwrap(exception).Message));
            }
        }

        // Fail closed. Never leave another wheel's selectable active for this owner.
        _currentSelectableField.SetValue(navigator, null);

        if (_reportedWaits.Add(wheelId))
        {
            _log.LogInfo(
                "[BF-FOLLOWER-OWNER] WAIT_SELECTABLE wheelId=" +
                wheelId.ToString(CultureInfo.InvariantCulture) +
                " owner=" + FormatUnityObject(owner) +
                " bound=" + binding.SelectableCount.ToString(CultureInfo.InvariantCulture) +
                " behavior=input-suspended-until-wheel-configured");
        }

        return true;
    }

    private WheelBinding BindWheelSelectables(
        object wheel,
        object owner,
        int wheelId)
    {
        object? wheelItems = ReadMemberValue(wheel, "_wheelItems");
        if (wheelItems is not IEnumerable items)
        {
            return WheelBinding.Empty;
        }

        object? configuredDefault = null;
        int selectableCount = 0;

        foreach (object? item in items)
        {
            if (item == null ||
                !TryResolveSelectable(
                    item,
                    out object? selectable,
                    out string source) ||
                selectable == null)
            {
                continue;
            }

            selectableCount++;

            if (!SetSelectableOwner(
                    selectable,
                    owner,
                    wheelId))
            {
                continue;
            }

            bool active = IsSelectableActive(selectable);
            bool interactable = IsSelectableInteractable(selectable);
            if (!active || !interactable)
            {
                continue;
            }

            if (IsWheelItemConfigured(item))
            {
                configuredDefault ??= selectable;
            }

            string bindingKey =
                item.GetType().FullName + "|" +
                selectable.GetType().FullName + "|" +
                source;
            if (_reportedBindings.Add(bindingKey))
            {
                _log.LogInfo(
                    "[BF-FOLLOWER-OWNER] SELECTABLE_CONTRACT itemType=" +
                    Sanitize(item.GetType().FullName) +
                    " selectableType=" +
                    Sanitize(selectable.GetType().FullName) +
                    " source=" + Sanitize(source));
            }
        }

        return new WheelBinding(
            configuredDefault,
            selectableCount);
    }

    private bool SetSelectableOwner(
        object selectable,
        object owner,
        int wheelId)
    {
        try
        {
            PropertyInfo? property = FindPropertyInHierarchy(
                selectable.GetType(),
                "playerFarming");
            if (property?.CanWrite == true)
            {
                property.SetValue(selectable, owner);
            }
            else
            {
                FieldInfo? field = FindFieldInHierarchy(
                    selectable.GetType(),
                    "_playerFarming");
                if (field == null)
                {
                    LogOwnerFailureOnce(
                        wheelId,
                        "selectable-owner-member-missing");
                    return false;
                }

                field.SetValue(selectable, owner);
            }

            if (!SelectableOwnerMatches(selectable, owner))
            {
                LogOwnerFailureOnce(
                    wheelId,
                    "selectable-owner-verification-failed");
                return false;
            }

            return true;
        }
        catch (Exception exception)
        {
            LogOwnerFailureOnce(
                wheelId,
                "selectable-owner-write-failed:" +
                Sanitize(Unwrap(exception).Message));
            return false;
        }
    }

    private static bool SelectableOwnerMatches(
        object selectable,
        object owner)
    {
        object? selectableOwner =
            FindPropertyInHierarchy(
                selectable.GetType(),
                "playerFarming")?.GetValue(selectable) ??
            FindFieldInHierarchy(
                selectable.GetType(),
                "_playerFarming")?.GetValue(selectable);

        return SameUnityObject(
            selectableOwner,
            owner);
    }

    private static bool TryResolveSelectable(
        object item,
        out object? selectable,
        out string source)
    {
        Type? selectableType = _active?._selectableType;
        if (selectableType == null)
        {
            selectable = null;
            source = string.Empty;
            return false;
        }

        if (selectableType.IsInstanceOfType(item))
        {
            selectable = item;
            source = "wheel-item";
            return true;
        }

        string[] preferredMembers =
        {
            "_button",
            "Button",
            "button",
            "Selectable",
            "selectable"
        };

        for (int index = 0; index < preferredMembers.Length; index++)
        {
            object? candidate = ReadMemberValue(
                item,
                preferredMembers[index]);
            if (TryResolveSelectableCandidate(
                    candidate,
                    selectableType,
                    out selectable))
            {
                source = "member:" + preferredMembers[index];
                return true;
            }
        }

        for (Type? current = item.GetType();
             current != null;
             current = current.BaseType)
        {
            foreach (FieldInfo field in current.GetFields(
                         InstanceFlags | BindingFlags.DeclaredOnly))
            {
                if (field.IsStatic)
                {
                    continue;
                }

                object? candidate;
                try
                {
                    candidate = field.GetValue(item);
                }
                catch
                {
                    continue;
                }

                if (TryResolveSelectableCandidate(
                        candidate,
                        selectableType,
                        out selectable))
                {
                    source = "field:" + field.Name;
                    return true;
                }
            }
        }

        selectable = null;
        source = string.Empty;
        return false;
    }

    private static bool TryResolveSelectableCandidate(
        object? candidate,
        Type selectableType,
        out object? selectable)
    {
        if (candidate != null &&
            selectableType.IsInstanceOfType(candidate))
        {
            selectable = candidate;
            return true;
        }

        selectable = null;
        return false;
    }

    private static bool IsWheelItemConfigured(object item)
    {
        if (ReadMemberValue(item, "CommandItem") != null ||
            ReadMemberValue(item, "_commandItem") != null)
        {
            return true;
        }

        object? followerCommand =
            ReadMemberValue(item, "FollowerCommand") ??
            ReadMemberValue(item, "_followerCommand");

        if (followerCommand == null)
        {
            return false;
        }

        string commandName = followerCommand.ToString() ?? string.Empty;
        return !string.IsNullOrWhiteSpace(commandName) &&
            !string.Equals(commandName, "None", StringComparison.OrdinalIgnoreCase);
    }

    private static bool IsSelectableActive(object selectable)
    {
        return selectable is not Component component ||
            component.gameObject.activeInHierarchy;
    }

    private static bool IsSelectableInteractable(object selectable)
    {
        try
        {
            PropertyInfo? property = FindPropertyInHierarchy(
                selectable.GetType(),
                "Interactable");
            return property?.GetValue(selectable) is not bool interactable ||
                interactable;
        }
        catch
        {
            return true;
        }
    }

    private static bool SelectableBelongsToWheel(
        object selectable,
        object wheel)
    {
        Transform? selectableTransform = ResolveTransform(selectable);
        if (selectableTransform == null)
        {
            object? selectableComponent =
                ReadMemberValue(selectable, "Selectable");
            selectableTransform = ResolveTransform(selectableComponent);
        }

        Transform? wheelTransform = ResolveTransform(wheel);
        return selectableTransform != null &&
            wheelTransform != null &&
            (ReferenceEquals(
                 selectableTransform,
                 wheelTransform) ||
             selectableTransform.IsChildOf(wheelTransform));
    }

    private void SetNavigatorOwnerDirect(
        object navigator,
        object? owner)
    {
        try
        {
            _navigatorOwnerField!.SetValue(
                navigator,
                owner);
        }
        catch
        {
        }
    }

    private void SerializeCurrentModal()
    {
        if (_serializingModal)
        {
            return;
        }

        object? originSession =
            _concurrencyCurrentSessionField?.GetValue(null);
        if (originSession == null)
        {
            return;
        }

        object? interactionController =
            _interactionControllerActiveField?.GetValue(null);
        object? sessionsObject = interactionController == null
            ? null
            : _interactionSessionsField?.GetValue(interactionController);
        if (sessionsObject == null)
        {
            return;
        }

        List<object> otherWheels = new();
        foreach (object? session in EnumerateSessionValues(sessionsObject))
        {
            if (session == null ||
                ReferenceEquals(session, originSession))
            {
                continue;
            }

            object? wheel = ReadMemberValue(session, "Wheel");
            if (wheel == null ||
                !IsUnityObjectAlive(wheel) ||
                wheel is Component component &&
                !component.gameObject.activeInHierarchy)
            {
                continue;
            }

            otherWheels.Add(wheel);
        }

        if (otherWheels.Count == 0)
        {
            return;
        }

        _serializingModal = true;
        int closed = 0;

        try
        {
            for (int index = 0;
                 index < otherWheels.Count;
                 index++)
            {
                if (TryCancelWheel(otherWheels[index]))
                {
                    closed++;
                }
            }
        }
        finally
        {
            _serializingModal = false;
        }

        _log.LogInfo(
            "[BF-FOLLOWER-OWNER] MODAL_SERIALIZED origin=" +
            FormatUnityObject(
                ReadMemberValue(originSession, "Owner")) +
            " releasedOtherWheels=" +
            closed.ToString(CultureInfo.InvariantCulture) +
            " reason=global-dialog-or-summary-ui");
    }

    private static bool TryCancelWheel(object wheel)
    {
        try
        {
            MethodInfo? cancel = FindMethodInHierarchy(
                wheel.GetType(),
                "OnCancelButtonInput",
                0);
            if (cancel != null)
            {
                cancel.Invoke(wheel, null);
                return true;
            }

            MethodInfo? hide = FindMethodInHierarchy(
                wheel.GetType(),
                "Hide",
                0);
            if (hide != null)
            {
                hide.Invoke(wheel, null);
                return true;
            }
        }
        catch
        {
        }

        return false;
    }

    private static IEnumerable<object?> EnumerateSessionValues(
        object sessionsObject)
    {
        IEnumerable values = sessionsObject is IDictionary dictionary
            ? dictionary.Values
            : sessionsObject as IEnumerable ??
              Array.Empty<object>();

        foreach (object? entry in values)
        {
            yield return sessionsObject is IDictionary
                ? entry
                : ReadDictionaryEntryValue(entry);
        }
    }

    private static bool TryReadSession(
        object boxedSession,
        out object? owner,
        out object? wheel,
        out int wheelId)
    {
        owner = ReadMemberValue(boxedSession, "Owner");
        wheel = ReadMemberValue(boxedSession, "Wheel");

        object? idValue = ReadMemberValue(
            boxedSession,
            "WheelId");
        wheelId = idValue == null
            ? GetObjectId(wheel)
            : Convert.ToInt32(
                idValue,
                CultureInfo.InvariantCulture);

        return owner != null &&
            wheel != null &&
            wheelId != 0;
    }

    private void ReportBinding(
        int wheelId,
        object owner,
        int selectableCount,
        bool currentReady)
    {
        string key =
            wheelId.ToString(CultureInfo.InvariantCulture) +
            "|" +
            GetObjectId(owner).ToString(CultureInfo.InvariantCulture);

        if (!_reportedBindings.Add(key))
        {
            return;
        }

        _log.LogInfo(
            "[BF-FOLLOWER-OWNER] OWNER_BOUND wheelId=" +
            wheelId.ToString(CultureInfo.InvariantCulture) +
            " owner=" + FormatUnityObject(owner) +
            " selectables=" +
            selectableCount.ToString(CultureInfo.InvariantCulture) +
            " currentReady=" +
            currentReady.ToString().ToLowerInvariant());
    }

    private void LogOwnerFailureOnce(
        int wheelId,
        string reason)
    {
        if (!_reportedOwnerFailures.Add(wheelId))
        {
            return;
        }

        _log.LogWarning(
            "[BF-FOLLOWER-OWNER] OWNER_BIND_FAILED wheelId=" +
            wheelId.ToString(CultureInfo.InvariantCulture) +
            " reason=" + Sanitize(reason) +
            " behavior=input-suspended");
    }

    private bool Patch(
        MethodBase original,
        string prefixName)
    {
        try
        {
            _harmony.Patch(
                original,
                prefix: new HarmonyMethod(
                    typeof(FollowerInteractionOwnerIsolationController),
                    prefixName));
            _patchedMethods.Add(original);
            return true;
        }
        catch (Exception exception)
        {
            _log.LogWarning(
                "[BF-FOLLOWER-OWNER] PATCH_FAILED method=" +
                Sanitize(original.DeclaringType?.FullName) +
                "." + Sanitize(original.Name) +
                " error=" +
                Sanitize(Unwrap(exception).Message));
            return false;
        }
    }

    private static object? ReadDictionaryEntryValue(
        object? entry)
    {
        if (entry == null)
        {
            return null;
        }

        if (entry is DictionaryEntry dictionaryEntry)
        {
            return dictionaryEntry.Value;
        }

        return entry.GetType()
            .GetProperty("Value", InstanceFlags)?
            .GetValue(entry);
    }

    private static object? ReadMemberValue(
        object? instance,
        string memberName)
    {
        if (instance == null)
        {
            return null;
        }

        for (Type? current = instance.GetType();
             current != null;
             current = current.BaseType)
        {
            try
            {
                FieldInfo? field = current.GetField(
                    memberName,
                    InstanceFlags |
                    BindingFlags.DeclaredOnly);
                if (field != null)
                {
                    return field.GetValue(instance);
                }

                FieldInfo? backingField = current.GetField(
                    "<" + memberName +
                    ">k__BackingField",
                    InstanceFlags |
                    BindingFlags.DeclaredOnly);
                if (backingField != null)
                {
                    return backingField.GetValue(instance);
                }

                PropertyInfo? property = current.GetProperty(
                    memberName,
                    InstanceFlags |
                    BindingFlags.DeclaredOnly);
                if (property != null &&
                    property.GetIndexParameters().Length == 0)
                {
                    return property.GetValue(instance);
                }
            }
            catch
            {
                return null;
            }
        }

        return null;
    }

    private static FieldInfo? FindFieldInHierarchy(
        Type type,
        string name)
    {
        for (Type? current = type;
             current != null;
             current = current.BaseType)
        {
            FieldInfo? field = current.GetField(
                name,
                InstanceFlags |
                StaticFlags |
                BindingFlags.DeclaredOnly);
            if (field != null)
            {
                return field;
            }
        }

        return null;
    }

    private static PropertyInfo? FindPropertyInHierarchy(
        Type type,
        string name)
    {
        for (Type? current = type;
             current != null;
             current = current.BaseType)
        {
            PropertyInfo? property =
                current.GetProperty(
                    name,
                    InstanceFlags |
                    BindingFlags.DeclaredOnly);
            if (property != null)
            {
                return property;
            }
        }

        return null;
    }

    private static PropertyInfo? FindStaticPropertyInHierarchy(
        Type type,
        string name)
    {
        for (Type? current = type;
             current != null;
             current = current.BaseType)
        {
            PropertyInfo? property =
                current.GetProperty(
                    name,
                    StaticFlags |
                    BindingFlags.DeclaredOnly);
            if (property != null)
            {
                return property;
            }
        }

        return null;
    }

    private static MethodInfo? FindMethodInHierarchy(
        Type type,
        string name,
        int parameterCount)
    {
        for (Type? current = type;
             current != null;
             current = current.BaseType)
        {
            MethodInfo? method = current
                .GetMethods(
                    InstanceFlags |
                    StaticFlags |
                    BindingFlags.DeclaredOnly)
                .FirstOrDefault(candidate =>
                    string.Equals(
                        candidate.Name,
                        name,
                        StringComparison.Ordinal) &&
                    candidate.GetParameters().Length ==
                    parameterCount);
            if (method != null)
            {
                return method;
            }
        }

        return null;
    }

    private static Transform? ResolveTransform(
        object? instance)
    {
        if (instance is Component component &&
            component != null)
        {
            return component.transform;
        }

        return ReadMemberValue(
            instance,
            "transform") as Transform;
    }

    private static bool SameUnityObject(
        object? left,
        object? right)
    {
        if (ReferenceEquals(left, right))
        {
            return true;
        }

        return IsUnityObjectAlive(left) &&
            IsUnityObjectAlive(right) &&
            GetObjectId(left) ==
            GetObjectId(right);
    }

    private static bool IsUnityObjectAlive(
        object? instance)
    {
        if (instance == null)
        {
            return false;
        }

        return instance is not UnityEngine.Object unityObject ||
            unityObject != null;
    }

    private static int GetObjectId(
        object? instance)
    {
        return instance is UnityEngine.Object unityObject &&
            unityObject != null
            ? unityObject.GetInstanceID()
            : instance?.GetHashCode() ?? 0;
    }

    private static string FormatUnityObject(
        object? instance)
    {
        if (!IsUnityObjectAlive(instance) ||
            instance == null)
        {
            return "<null-or-destroyed>";
        }

        return Sanitize(
                   instance.GetType().FullName) +
            ":" +
            Sanitize(
                (instance as UnityEngine.Object)?.name) +
            "#" +
            GetObjectId(instance)
                .ToString(CultureInfo.InvariantCulture);
    }

    private static Exception Unwrap(
        Exception exception)
    {
        return exception is TargetInvocationException
            { InnerException: not null } invocation
            ? invocation.InnerException
            : exception;
    }

    private static string Sanitize(
        string? value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? "<empty>"
            : value
                .Replace('\r', ' ')
                .Replace('\n', ' ')
                .Replace('|', '/');
    }

    private readonly struct WheelBinding
    {
        internal static WheelBinding Empty =>
            new(null, 0);

        internal WheelBinding(
            object? defaultSelectable,
            int selectableCount)
        {
            DefaultSelectable = defaultSelectable;
            SelectableCount = selectableCount;
        }

        internal object? DefaultSelectable { get; }
        internal int SelectableCount { get; }
    }
}
