using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using BepInEx.Logging;
using COTLMP.BaseFreedom.Followers;
using HarmonyLib;
using UnityEngine;

namespace COTLMP.BaseFreedom.Planting;

internal sealed class IndependentPlantingController : IDisposable
{
    private const string UiManagerTypeName = "Lamb.UI.UIManager";
    private const string SelectorTypeName = "Lamb.UI.UIItemSelectorOverlayController";
    private const string PlayerFarmingTypeName = "PlayerFarming";
    private const string ItemSelectorParamsTypeName = "Lamb.UI.ItemSelector+Params";

    private static readonly BindingFlags InstanceFlags =
        BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

    private static readonly BindingFlags StaticFlags =
        BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

    private static readonly BindingFlags AllMethodFlags =
        BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

    [ThreadStatic]
    private static int _pendingPlantingOpenDepth;

    private static IndependentPlantingController? _active;

    private readonly Harmony _harmony;
    private readonly ManualLogSource _log;
    private readonly PluginConfig _config;
    private readonly Dictionary<int, SelectorRegistration> _registrations = new();
    private readonly List<int> _staleSelectorBuffer = new(4);
    private readonly List<PlayerStateSnapshot> _stateSnapshotBuffer = new(4);
    private readonly List<MethodBase> _patchedMethods = new();

    private Type? _selectorType;
    private FieldInfo? _selectorPlayerField;
    private FieldInfo? _selectorOverlaysField;
    private PropertyInfo? _selectorIsHidingProperty;
    private MethodInfo? _selectorHideMethod;
    private bool _started;

    internal IndependentPlantingController(Harmony harmony, ManualLogSource log, PluginConfig config)
    {
        _harmony = harmony;
        _log = log;
        _config = config;
    }

    internal void Start()
    {
        if (_started || !_config.IndependentPlantingEnabled.Value)
        {
            return;
        }

        Type? uiManagerType = AccessTools.TypeByName(UiManagerTypeName);
        _selectorType = AccessTools.TypeByName(SelectorTypeName);

        if (uiManagerType == null || _selectorType == null)
        {
            _log.LogWarning(
                "[BF-PLANT] UIManager ou UIItemSelectorOverlayController não encontrado. " +
                "A independência de plantio permanecerá inativa.");
            return;
        }

        _selectorPlayerField = _selectorType.GetField("playerFarming", InstanceFlags);
        _selectorOverlaysField = _selectorType.GetField("SelectorOverlays", StaticFlags);
        _selectorIsHidingProperty = FindPropertyInHierarchy(_selectorType, "IsHiding");
        _selectorHideMethod = FindMethodInHierarchy(_selectorType, "Hide", parameterCount: 1);

        if (_selectorPlayerField == null ||
            _selectorOverlaysField == null ||
            _selectorIsHidingProperty == null ||
            _selectorHideMethod == null)
        {
            _log.LogWarning(
                "[BF-PLANT] O contrato refletido do seletor mudou. " +
                "Nenhum patch funcional de plantio foi aplicado.");
            return;
        }

        _active = this;

        PatchUiManagerShowMethods(uiManagerType);
        PatchSelectorShowMethods(_selectorType);
        PatchSingle(_selectorType, "CloseAllOverLays", 0, nameof(CloseAllOverlaysPrefix), null, null);
        PatchSingle(_selectorType, "OnDestroy", 0, nameof(SelectorOnDestroyPrefix), null, null);
        PatchSingle(_selectorType, "OnHideStarted", 0, nameof(SelectorOnHideStartedPrefix), nameof(SelectorOnHideStartedPostfix), null);
        PatchSingle(_selectorType, "UpdateSelectorLocations", 0, nameof(UpdateSelectorLocationsPrefix), nameof(UpdateSelectorLocationsPostfix), nameof(UpdateSelectorLocationsFinalizer));

        _started = _patchedMethods.Count > 0;

        _log.LogInfo(
            $"[BF-PLANT] STARTED enabled=true patched={_patchedMethods.Count} " +
            "scope=plant-and-fertiliser-selector-lifecycle");
    }

    /// <summary>
    /// Read-only view of one registered selector, published for the ownership indicator feature so
    /// it does not have to reflect over this controller's private registry.
    /// </summary>
    internal readonly struct SelectorView
    {
        internal SelectorView(object selector, object owner, string context, int selectorId)
        {
            Selector = selector;
            Owner = owner;
            Context = context;
            SelectorId = selectorId;
        }

        internal object Selector { get; }
        internal object Owner { get; }
        internal string Context { get; }
        internal int SelectorId { get; }
    }

    /// <summary>Typed access for sibling features; replaces private-field reflection.</summary>
    internal static IndependentPlantingController? Active => _active;

    /// <summary>
    /// Fills <paramref name="buffer"/> with the selectors that are currently alive and active.
    /// The caller owns the buffer, so nothing is allocated per call.
    /// </summary>
    internal void EnumerateActiveSelectors(List<SelectorView> buffer)
    {
        buffer.Clear();

        foreach (SelectorRegistration registration in _registrations.Values)
        {
            if (!IsSelectorActive(registration.Selector) ||
                !IsUnityObjectAlive(registration.Owner))
            {
                continue;
            }

            buffer.Add(new SelectorView(
                registration.Selector,
                registration.Owner,
                registration.Context,
                registration.SelectorId));
        }
    }

    /// <summary>Owning player of a selector, or null when it is not one of ours.</summary>
    internal object? TryGetSelectorOwner(object? selector)
    {
        int selectorId = GetObjectId(selector!);
        if (selectorId == 0 || !_registrations.TryGetValue(selectorId, out SelectorRegistration? registration))
        {
            return null;
        }

        return IsUnityObjectAlive(registration.Owner) ? registration.Owner : null;
    }

    internal void Tick()
    {
        if (!_started || _registrations.Count == 0)
        {
            return;
        }

        // Reusable buffer instead of a LINQ chain that allocated a closure, an iterator and an
        // array every frame for a dictionary that holds at most two selectors.
        _staleSelectorBuffer.Clear();
        foreach (KeyValuePair<int, SelectorRegistration> pair in _registrations)
        {
            if (!IsUnityObjectAlive(pair.Value.Selector))
            {
                _staleSelectorBuffer.Add(pair.Key);
            }
        }

        for (int index = 0; index < _staleSelectorBuffer.Count; index++)
        {
            _registrations.Remove(_staleSelectorBuffer[index]);
        }

        _staleSelectorBuffer.Clear();
    }

    public void Dispose()
    {
        if (!_started && !ReferenceEquals(_active, this))
        {
            return;
        }

        _registrations.Clear();
        _patchedMethods.Clear();
        _started = false;

        if (ReferenceEquals(_active, this))
        {
            _active = null;
        }

        _log.LogInfo("[BF-PLANT] STOPPED");
    }

    private void PatchUiManagerShowMethods(Type uiManagerType)
    {
        MethodInfo[] methods = uiManagerType
            .GetMethods(AllMethodFlags)
            .Where(method =>
                string.Equals(method.Name, "ShowItemSelector", StringComparison.Ordinal) &&
                method.ReturnType.FullName == SelectorTypeName)
            .ToArray();

        foreach (MethodInfo method in methods)
        {
            Patch(
                method,
                nameof(ShowItemSelectorPrefix),
                nameof(ShowItemSelectorPostfix),
                nameof(ShowItemSelectorFinalizer));
        }
    }

    private void PatchSelectorShowMethods(Type selectorType)
    {
        MethodInfo[] methods = selectorType
            .GetMethods(AllMethodFlags)
            .Where(method =>
                string.Equals(method.Name, "Show", StringComparison.Ordinal) &&
                method.GetParameters().Any(parameter => parameter.ParameterType.Name == PlayerFarmingTypeName) &&
                method.GetParameters().Any(parameter => parameter.ParameterType.FullName == ItemSelectorParamsTypeName))
            .ToArray();

        foreach (MethodInfo method in methods)
        {
            Patch(method, nameof(SelectorShowPrefix), null, null);
        }
    }

    private void PatchSingle(
        Type type,
        string methodName,
        int parameterCount,
        string? prefixName,
        string? postfixName,
        string? finalizerName)
    {
        // Prefer the override the concrete selector declares. Without DeclaredOnly this returned the
        // inherited UIMenuBase member reflected through the selector, which HarmonyX rejects and
        // which would install the patch on the base — instrumenting every menu in the game.
        MethodInfo? method = FindDeclared(type, methodName, parameterCount);

        if (method == null)
        {
            // Not overridden here: walk up and patch the type that really declares it. That is a
            // deliberate base patch, so it is reported rather than applied silently.
            for (Type? current = type.BaseType; current != null && method == null; current = current.BaseType)
            {
                method = FindDeclared(current, methodName, parameterCount);
            }

            if (method != null)
            {
                _log.LogInfo(
                    $"[BF-PLANT] METHOD_ON_BASE method={methodName} " +
                    $"declaringType={method.DeclaringType?.FullName} requestedType={type.FullName}");
            }
        }

        if (method == null)
        {
            _log.LogWarning($"[BF-PLANT] METHOD_MISSING type={type.FullName} method={methodName}");
            return;
        }

        if (!HarmonyPatchTargets.TryRegister(
                method,
                out HarmonyPatchTargets.TargetRejection rejection))
        {
            _log.LogWarning(
                $"[BF-PLANT] METHOD_REJECTED method={HarmonyPatchTargets.Describe(method)} " +
                $"reason={rejection}");
            return;
        }

        Patch(method, prefixName, postfixName, finalizerName);
    }

    /// <summary>Method declared by this exact type, with a real body.</summary>
    private static MethodInfo? FindDeclared(Type type, string methodName, int parameterCount)
    {
        return type
            .GetMethods(AllMethodFlags | BindingFlags.DeclaredOnly)
            .FirstOrDefault(candidate =>
                string.Equals(candidate.Name, methodName, StringComparison.Ordinal) &&
                candidate.GetParameters().Length == parameterCount &&
                HarmonyPatchTargets.HasBody(candidate));
    }

    private void Patch(
        MethodBase original,
        string? prefixName,
        string? postfixName,
        string? finalizerName)
    {
        try
        {
            HarmonyMethod? prefix = prefixName == null
                ? null
                : new HarmonyMethod(typeof(IndependentPlantingController), prefixName);
            HarmonyMethod? postfix = postfixName == null
                ? null
                : new HarmonyMethod(typeof(IndependentPlantingController), postfixName);
            HarmonyMethod? finalizer = finalizerName == null
                ? null
                : new HarmonyMethod(typeof(IndependentPlantingController), finalizerName);

            _harmony.Patch(original, prefix, postfix, finalizer: finalizer);
            _patchedMethods.Add(original);

            _log.LogInfo(
                $"[BF-PLANT] PATCHED type={original.DeclaringType?.FullName} " +
                $"method={original.Name} parameters={original.GetParameters().Length}");
        }
        catch (Exception exception)
        {
            _log.LogWarning(
                $"[BF-PLANT] PATCH_FAILED type={original.DeclaringType?.FullName} " +
                $"method={original.Name} error={Sanitize(exception.Message)}");
        }
    }

    private static void ShowItemSelectorPrefix(object[]? __args, out OpenCallState __state)
    {
        IndependentPlantingController? active = _active;
        __state = active?.CreateOpenCallState(__args) ?? OpenCallState.Empty;

        if (__state.IsPlanting)
        {
            _pendingPlantingOpenDepth++;
        }
    }

    private static void ShowItemSelectorPostfix(object? __result, OpenCallState __state)
    {
        IndependentPlantingController? active = _active;
        if (active != null && __state.IsPlanting && __result != null && __state.Owner != null)
        {
            active.RegisterSelector(__result, __state.Owner, __state.Context, "ui-manager-result");
        }

        CompleteOpenCall(__state);
    }

    private static Exception? ShowItemSelectorFinalizer(Exception? __exception, OpenCallState __state)
    {
        CompleteOpenCall(__state);
        return __exception;
    }

    private static void CompleteOpenCall(OpenCallState state)
    {
        if (!state.IsPlanting || state.Completed)
        {
            return;
        }

        state.Completed = true;
        _pendingPlantingOpenDepth = Math.Max(0, _pendingPlantingOpenDepth - 1);
    }

    private static void SelectorShowPrefix(object __instance, object[]? __args)
    {
        IndependentPlantingController? active = _active;
        if (active == null)
        {
            return;
        }

        OpenCallState state = active.CreateOpenCallState(__args);
        if (!state.IsPlanting || state.Owner == null)
        {
            return;
        }

        active.RegisterSelector(__instance, state.Owner, state.Context, "selector-show");
    }

    private static bool CloseAllOverlaysPrefix()
    {
        IndependentPlantingController? active = _active;
        if (active == null || !active._config.IndependentPlantingEnabled.Value)
        {
            return true;
        }

        if (_pendingPlantingOpenDepth <= 0)
        {
            return true;
        }

        active._log.LogInfo(
            $"[BF-PLANT] SUPPRESS_CLOSE_ALL reason=planting-selector-awake depth={_pendingPlantingOpenDepth}");
        return false;
    }

    private static void SelectorOnDestroyPrefix(object __instance)
    {
        _active?.UnregisterSelector(__instance, "destroy");
    }

    private static void SelectorOnHideStartedPrefix(object __instance, out HideCallState __state)
    {
        IndependentPlantingController? active = _active;
        __state = active?.CaptureOtherOwnerStates(__instance) ?? HideCallState.Empty;
    }

    private static void SelectorOnHideStartedPostfix(HideCallState __state)
    {
        _active?.RestoreOtherOwnerStates(__state);
    }

    private static void UpdateSelectorLocationsPrefix(object __instance, out OverlayListCallState __state)
    {
        IndependentPlantingController? active = _active;
        __state = active?.IsolateSelectorList(__instance) ?? OverlayListCallState.Empty;
    }

    private static void UpdateSelectorLocationsPostfix(OverlayListCallState __state)
    {
        __state.Restore();
    }

    private static Exception? UpdateSelectorLocationsFinalizer(Exception? __exception, OverlayListCallState __state)
    {
        __state.Restore();
        return __exception;
    }

    private OpenCallState CreateOpenCallState(object[]? arguments)
    {
        if (!_config.IndependentPlantingEnabled.Value || arguments == null)
        {
            return OpenCallState.Empty;
        }

        object? owner = null;
        object? parameters = null;

        foreach (object? argument in arguments)
        {
            if (argument == null)
            {
                continue;
            }

            Type argumentType = argument.GetType();
            if (owner == null && argumentType.Name == PlayerFarmingTypeName)
            {
                owner = argument;
            }

            if (parameters == null && argumentType.FullName == ItemSelectorParamsTypeName)
            {
                parameters = argument;
            }
        }

        if (owner == null || parameters == null)
        {
            return OpenCallState.Empty;
        }

        string context = ReadFieldValue(parameters, "Context")?.ToString() ?? string.Empty;
        string key = ReadFieldValue(parameters, "Key")?.ToString() ?? string.Empty;
        bool isPlanting = string.Equals(context, "Plant", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(context, "AddFertiliser", StringComparison.OrdinalIgnoreCase);

        return isPlanting
            ? new OpenCallState(owner, context, key)
            : OpenCallState.Empty;
    }

    private void RegisterSelector(object selector, object owner, string context, string source)
    {
        if (!IsUnityObjectAlive(selector) || !IsUnityObjectAlive(owner))
        {
            return;
        }

        int selectorId = GetObjectId(selector);
        int ownerId = GetObjectId(owner);

        SelectorRegistration? previousForOwner = _registrations.Values
            .FirstOrDefault(registration =>
                registration.OwnerId == ownerId &&
                registration.SelectorId != selectorId &&
                IsSelectorActive(registration.Selector));

        if (previousForOwner != null)
        {
            TryHideSelector(previousForOwner.Selector, "replace-same-owner");
        }

        _registrations[selectorId] = new SelectorRegistration(
            selectorId,
            selector,
            ownerId,
            owner,
            context);

        _log.LogInfo(
            $"[BF-PLANT] REGISTER selector={FormatUnityObject(selector)} " +
            $"owner={FormatUnityObject(owner)} context={Sanitize(context)} source={source} " +
            $"activeOwners={CountActiveOwners()}");
    }

    private void UnregisterSelector(object selector, string reason)
    {
        int selectorId = GetObjectId(selector);
        if (!_registrations.Remove(selectorId))
        {
            return;
        }

        _log.LogInfo(
            $"[BF-PLANT] UNREGISTER selector={FormatUnityObject(selector)} reason={reason} " +
            $"remaining={_registrations.Count}");
    }

    private HideCallState CaptureOtherOwnerStates(object selector)
    {
        if (!_registrations.TryGetValue(GetObjectId(selector), out SelectorRegistration? current))
        {
            return HideCallState.Empty;
        }

        if (IsGlobalConversationStateActive())
        {
            return HideCallState.Empty;
        }

        // Runs on the confirm/close critical path. The buffer is reused, and the state array is
        // only materialised when another owner actually has a live selector to protect.
        _stateSnapshotBuffer.Clear();

        foreach (SelectorRegistration registration in _registrations.Values)
        {
            if (registration.OwnerId == current.OwnerId || !IsSelectorActive(registration.Selector))
            {
                continue;
            }

            if (TryReadCurrentState(registration.Owner, out object? stateValue, out FieldInfo? currentStateField, out object? stateMachine))
            {
                _stateSnapshotBuffer.Add(new PlayerStateSnapshot(
                    registration.OwnerId,
                    registration.Owner,
                    stateMachine!,
                    currentStateField!,
                    stateValue));
            }
        }

        if (_stateSnapshotBuffer.Count == 0)
        {
            return HideCallState.Empty;
        }

        PlayerStateSnapshot[] snapshots = _stateSnapshotBuffer.ToArray();
        _stateSnapshotBuffer.Clear();
        return new HideCallState(snapshots);
    }

    private void RestoreOtherOwnerStates(HideCallState state)
    {
        if (state.Snapshots.Count == 0 || IsGlobalConversationStateActive())
        {
            return;
        }

        foreach (PlayerStateSnapshot snapshot in state.Snapshots)
        {
            if (!HasActiveSelectorForOwner(snapshot.OwnerId))
            {
                continue;
            }

            try
            {
                snapshot.CurrentStateField.SetValue(snapshot.StateMachine, snapshot.StateValue);
            }
            catch (Exception exception)
            {
                _log.LogWarning(
                    $"[BF-PLANT] STATE_RESTORE_FAILED owner={FormatUnityObject(snapshot.Owner)} " +
                    $"error={Sanitize(exception.Message)}");
            }
        }
    }

    private OverlayListCallState IsolateSelectorList(object selector)
    {
        if (!_registrations.ContainsKey(GetObjectId(selector)) || _selectorOverlaysField == null)
        {
            return OverlayListCallState.Empty;
        }

        if (_selectorOverlaysField.GetValue(null) is not IList list || list.Count <= 1)
        {
            return OverlayListCallState.Empty;
        }

        object[] snapshot = new object[list.Count];
        list.CopyTo(snapshot, 0);
        list.Clear();
        list.Add(selector);

        return new OverlayListCallState(list, snapshot);
    }

    private bool HasActiveSelectorForOwner(int ownerId)
    {
        return _registrations.Values.Any(registration =>
            registration.OwnerId == ownerId && IsSelectorActive(registration.Selector));
    }

    private int CountActiveOwners()
    {
        return _registrations.Values
            .Where(registration => IsSelectorActive(registration.Selector))
            .Select(registration => registration.OwnerId)
            .Distinct()
            .Count();
    }

    private bool IsSelectorActive(object selector)
    {
        if (!IsUnityObjectAlive(selector))
        {
            return false;
        }

        try
        {
            object? isHidingValue = _selectorIsHidingProperty?.GetValue(selector);
            if (isHidingValue is bool isHiding && isHiding)
            {
                return false;
            }

            if (selector is Component component)
            {
                return component.gameObject.activeInHierarchy;
            }

            return true;
        }
        catch
        {
            return false;
        }
    }

    private void TryHideSelector(object selector, string reason)
    {
        try
        {
            if (!IsSelectorActive(selector) || _selectorHideMethod == null)
            {
                return;
            }

            _selectorHideMethod.Invoke(selector, new object[] { false });
            _log.LogInfo(
                $"[BF-PLANT] HIDE selector={FormatUnityObject(selector)} reason={reason}");
        }
        catch (Exception exception)
        {
            _log.LogWarning(
                $"[BF-PLANT] HIDE_FAILED selector={FormatUnityObject(selector)} " +
                $"reason={reason} error={Sanitize(exception.Message)}");
        }
    }

    private static bool TryReadCurrentState(
        object owner,
        out object? stateValue,
        out FieldInfo? currentStateField,
        out object? stateMachine)
    {
        stateValue = null;
        currentStateField = null;
        stateMachine = null;

        try
        {
            FieldInfo? stateField = owner.GetType().GetField("state", InstanceFlags);
            stateMachine = stateField?.GetValue(owner);
            if (stateMachine == null)
            {
                return false;
            }

            currentStateField = stateMachine.GetType().GetField("CURRENT_STATE", InstanceFlags);
            if (currentStateField == null)
            {
                return false;
            }

            stateValue = currentStateField.GetValue(stateMachine);
            return true;
        }
        catch
        {
            return false;
        }
    }

    private static bool IsGlobalConversationStateActive()
    {
        return ReadStaticBoolean("MMConversation", "isPlaying") ||
            ReadStaticBoolean("LetterBox", "IsPlaying");
    }

    private static bool ReadStaticBoolean(string typeName, string memberName)
    {
        try
        {
            Type? type = AccessTools.TypeByName(typeName);
            if (type == null)
            {
                return false;
            }

            FieldInfo? field = type.GetField(memberName, StaticFlags);
            if (field?.GetValue(null) is bool fieldValue)
            {
                return fieldValue;
            }

            PropertyInfo? property = type.GetProperty(memberName, StaticFlags);
            return property?.GetValue(null) is bool propertyValue && propertyValue;
        }
        catch
        {
            return false;
        }
    }

    private static object? ReadFieldValue(object instance, string fieldName)
    {
        try
        {
            return instance.GetType().GetField(fieldName, InstanceFlags)?.GetValue(instance);
        }
        catch
        {
            return null;
        }
    }

    private static PropertyInfo? FindPropertyInHierarchy(Type type, string propertyName)
    {
        for (Type? current = type; current != null; current = current.BaseType)
        {
            PropertyInfo? property = current.GetProperty(propertyName, InstanceFlags | BindingFlags.DeclaredOnly);
            if (property != null)
            {
                return property;
            }
        }

        return null;
    }

    private static MethodInfo? FindMethodInHierarchy(Type type, string methodName, int parameterCount)
    {
        for (Type? current = type; current != null; current = current.BaseType)
        {
            MethodInfo? method = current
                .GetMethods(InstanceFlags | BindingFlags.DeclaredOnly)
                .FirstOrDefault(candidate =>
                    string.Equals(candidate.Name, methodName, StringComparison.Ordinal) &&
                    candidate.GetParameters().Length == parameterCount);

            if (method != null)
            {
                return method;
            }
        }

        return null;
    }

    private static bool IsUnityObjectAlive(object? instance)
    {
        return instance is UnityEngine.Object unityObject && unityObject != null;
    }

    private static int GetObjectId(object instance)
    {
        return instance is UnityEngine.Object unityObject
            ? unityObject.GetInstanceID()
            : instance.GetHashCode();
    }

    private static string FormatUnityObject(object? instance)
    {
        if (instance is not UnityEngine.Object unityObject || unityObject == null)
        {
            return "<null-or-destroyed>";
        }

        return $"{Sanitize(instance.GetType().FullName)}:{Sanitize(unityObject.name)}#{unityObject.GetInstanceID().ToString(CultureInfo.InvariantCulture)}";
    }

    private static string Sanitize(string? value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? "<empty>"
            : value.Replace('\r', ' ').Replace('\n', ' ').Replace('|', '/');
    }

    private sealed class OpenCallState
    {
        internal static readonly OpenCallState Empty = new(null, string.Empty, string.Empty, isPlanting: false);

        internal OpenCallState(object? owner, string context, string key, bool isPlanting = true)
        {
            Owner = owner;
            Context = context;
            Key = key;
            IsPlanting = isPlanting;
        }

        internal object? Owner { get; }
        internal string Context { get; }
        internal string Key { get; }
        internal bool IsPlanting { get; }
        internal bool Completed { get; set; }
    }

    private sealed class SelectorRegistration
    {
        internal SelectorRegistration(
            int selectorId,
            object selector,
            int ownerId,
            object owner,
            string context)
        {
            SelectorId = selectorId;
            Selector = selector;
            OwnerId = ownerId;
            Owner = owner;
            Context = context;
        }

        internal int SelectorId { get; }
        internal object Selector { get; }
        internal int OwnerId { get; }
        internal object Owner { get; }
        internal string Context { get; }
    }

    private sealed class HideCallState
    {
        internal static readonly HideCallState Empty = new(Array.Empty<PlayerStateSnapshot>());

        internal HideCallState(IReadOnlyList<PlayerStateSnapshot> snapshots)
        {
            Snapshots = snapshots;
        }

        internal IReadOnlyList<PlayerStateSnapshot> Snapshots { get; }
    }

    private sealed class PlayerStateSnapshot
    {
        internal PlayerStateSnapshot(
            int ownerId,
            object owner,
            object stateMachine,
            FieldInfo currentStateField,
            object? stateValue)
        {
            OwnerId = ownerId;
            Owner = owner;
            StateMachine = stateMachine;
            CurrentStateField = currentStateField;
            StateValue = stateValue;
        }

        internal int OwnerId { get; }
        internal object Owner { get; }
        internal object StateMachine { get; }
        internal FieldInfo CurrentStateField { get; }
        internal object? StateValue { get; }
    }

    private sealed class OverlayListCallState
    {
        internal static readonly OverlayListCallState Empty = new(null, Array.Empty<object>());

        private readonly IList? _list;
        private readonly object[] _snapshot;
        private bool _restored;

        internal OverlayListCallState(IList? list, object[] snapshot)
        {
            _list = list;
            _snapshot = snapshot;
        }

        internal void Restore()
        {
            if (_restored || _list == null)
            {
                return;
            }

            _restored = true;
            _list.Clear();
            foreach (object item in _snapshot)
            {
                if (IsUnityObjectAlive(item))
                {
                    _list.Add(item);
                }
            }
        }
    }
}
