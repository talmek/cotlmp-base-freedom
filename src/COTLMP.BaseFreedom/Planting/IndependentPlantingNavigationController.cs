using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace COTLMP.BaseFreedom.Planting;

internal sealed class IndependentPlantingNavigationController : IDisposable
{
    private const string SelectorTypeName = "Lamb.UI.UIItemSelectorOverlayController";
    private const string NavigatorTypeName = "src.UINavigator.UINavigatorNew";
    private const string InputManagerTypeName = "InputManager";
    private const string PlayerFarmingTypeName = "PlayerFarming";
    private const float AxisThreshold = 0.2f;
    private const float InitialSelectionDelay = 0.2f;
    private const float SelectionDelayReduction = 0.05f;
    private const float MinimumSelectionDelay = 0.05f;
    private const float ButtonDelay = 0.1f;

    private static readonly BindingFlags InstanceFlags =
        BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

    private static readonly BindingFlags StaticFlags =
        BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

    private static IndependentPlantingNavigationController? _active;

    private readonly Harmony _harmony;
    private readonly ManualLogSource _log;
    private readonly PluginConfig _config;
    private readonly Dictionary<int, OwnerNavigationState> _ownerStates = new();

    private Type? _selectorType;
    private Type? _navigatorType;
    private FieldInfo? _selectorOverlaysField;
    private FieldInfo? _selectorOwnerField;
    private FieldInfo? _selectorParamsField;
    private FieldInfo? _selectorInventoryItemsField;
    private PropertyInfo? _selectorIsHidingProperty;
    private MethodInfo? _selectorCancelMethod;
    private MethodInfo? _navigatorUpdateMethod;
    private PropertyInfo? _navigatorInstanceProperty;
    private PropertyInfo? _navigatorAllowOwnerProperty;
    private MethodInfo? _navigatorNavigateToNewMethod;
    private object? _inputUi;
    private MethodInfo? _acceptDownMethod;
    private MethodInfo? _cancelDownMethod;
    private MethodInfo? _horizontalAxisMethod;
    private MethodInfo? _verticalAxisMethod;
    private bool _started;
    private bool _multiplexing;
    private bool _warnedInputUnavailable;

    internal IndependentPlantingNavigationController(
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
        if (_started || !_config.IndependentPlantingEnabled.Value)
        {
            return;
        }

        _selectorType = AccessTools.TypeByName(SelectorTypeName);
        _navigatorType = AccessTools.TypeByName(NavigatorTypeName);

        if (_selectorType == null || _navigatorType == null)
        {
            _log.LogWarning(
                "[BF-PLANT-NAV] Seletor ou UINavigatorNew não encontrado. " +
                "A navegação simultânea permanecerá no comportamento original.");
            return;
        }

        _selectorOverlaysField = _selectorType.GetField("SelectorOverlays", StaticFlags);
        _selectorOwnerField = _selectorType.GetField("playerFarming", InstanceFlags);
        _selectorParamsField = _selectorType.GetField("_params", InstanceFlags);
        _selectorInventoryItemsField = _selectorType.GetField("_inventoryItems", InstanceFlags);
        _selectorIsHidingProperty = FindPropertyInHierarchy(_selectorType, "IsHiding");
        _selectorCancelMethod = FindMethodInHierarchy(_selectorType, "OnCancelButtonInput", 0);

        _navigatorUpdateMethod = FindMethodInHierarchy(_navigatorType, "Update", 0);
        _navigatorInstanceProperty = FindStaticPropertyInHierarchy(_navigatorType, "Instance");
        _navigatorAllowOwnerProperty = FindPropertyInHierarchy(_navigatorType, "AllowInputOnlyFromPlayer");
        _navigatorNavigateToNewMethod = FindMethodInHierarchy(_navigatorType, "NavigateToNew", 1);

        if (_selectorOverlaysField == null ||
            _selectorOwnerField == null ||
            _selectorParamsField == null ||
            _selectorInventoryItemsField == null ||
            _selectorIsHidingProperty == null ||
            _selectorCancelMethod == null ||
            _navigatorUpdateMethod == null)
        {
            _log.LogWarning(
                "[BF-PLANT-NAV] O contrato refletido da navegação mudou. " +
                "Nenhum patch de multiplexação foi aplicado.");
            return;
        }

        try
        {
            _active = this;
            _harmony.Patch(
                _navigatorUpdateMethod,
                prefix: new HarmonyMethod(
                    typeof(IndependentPlantingNavigationController),
                    nameof(NavigatorUpdatePrefix)));

            _started = true;
            _log.LogInfo(
                "[BF-PLANT-NAV] STARTED mode=per-owner-selector-navigation " +
                "fallback=original-navigator");
        }
        catch (Exception exception)
        {
            _active = null;
            _log.LogWarning(
                $"[BF-PLANT-NAV] PATCH_FAILED error={Sanitize(exception.Message)}");
        }
    }

    internal void Tick()
    {
        if (!_started || !_config.IndependentPlantingEnabled.Value)
        {
            return;
        }

        List<SelectorSnapshot> selectors = CollectActiveSelectors();
        int activeOwnerCount = selectors
            .Select(selector => selector.OwnerId)
            .Distinct()
            .Count();

        if (activeOwnerCount < 2 || !EnsureInputBinding())
        {
            ExitMultiplexing(selectors);
            RemoveStaleStates(selectors);
            return;
        }

        if (!_multiplexing)
        {
            _multiplexing = true;
            _log.LogInfo(
                $"[BF-PLANT-NAV] MULTIPLEX_ENTER owners={activeOwnerCount} selectors={selectors.Count}");
        }

        foreach (SelectorSnapshot selector in selectors)
        {
            OwnerNavigationState state = GetOrCreateState(selector);
            RefreshButtons(state, selector);
            ProcessOwnerInput(state);
        }

        RemoveStaleStates(selectors);
    }

    public void Dispose()
    {
        if (!_started && !ReferenceEquals(_active, this))
        {
            return;
        }

        ExitMultiplexing(Array.Empty<SelectorSnapshot>());

        foreach (OwnerNavigationState state in _ownerStates.Values)
        {
            ClearVisualSelection(state);
        }

        _ownerStates.Clear();
        _inputUi = null;
        _started = false;

        if (ReferenceEquals(_active, this))
        {
            _active = null;
        }

        _log.LogInfo("[BF-PLANT-NAV] STOPPED");
    }

    private static bool NavigatorUpdatePrefix()
    {
        IndependentPlantingNavigationController? active = _active;
        if (active == null ||
            !active._config.IndependentPlantingEnabled.Value ||
            !active._started)
        {
            return true;
        }

        if (!active.EnsureInputBinding())
        {
            return true;
        }

        return active.CountActiveOwnersQuick() < 2;
    }

    private bool EnsureInputBinding()
    {
        if (_inputUi != null &&
            _acceptDownMethod != null &&
            _cancelDownMethod != null &&
            _horizontalAxisMethod != null &&
            _verticalAxisMethod != null)
        {
            return true;
        }

        try
        {
            Type? inputManagerType = AccessTools.TypeByName(InputManagerTypeName);
            PropertyInfo? uiProperty = inputManagerType?.GetProperty("UI", StaticFlags);
            object? inputUi = uiProperty?.GetValue(null);
            if (inputUi == null)
            {
                return false;
            }

            Type inputUiType = inputUi.GetType();
            MethodInfo? acceptDown = FindCompatibleInputMethod(inputUiType, "GetAcceptButtonDown");
            MethodInfo? cancelDown = FindCompatibleInputMethod(inputUiType, "GetCancelButtonDown");
            MethodInfo? horizontalAxis = FindCompatibleInputMethod(inputUiType, "GetHorizontalAxis");
            MethodInfo? verticalAxis = FindCompatibleInputMethod(inputUiType, "GetVerticalAxis");

            if (acceptDown == null ||
                cancelDown == null ||
                horizontalAxis == null ||
                verticalAxis == null)
            {
                if (!_warnedInputUnavailable)
                {
                    _warnedInputUnavailable = true;
                    _log.LogWarning(
                        "[BF-PLANT-NAV] Métodos de input por PlayerFarming não encontrados. " +
                        "O navegador original continuará ativo.");
                }

                return false;
            }

            _inputUi = inputUi;
            _acceptDownMethod = acceptDown;
            _cancelDownMethod = cancelDown;
            _horizontalAxisMethod = horizontalAxis;
            _verticalAxisMethod = verticalAxis;
            _warnedInputUnavailable = false;

            _log.LogInfo(
                $"[BF-PLANT-NAV] INPUT_BOUND type={Sanitize(inputUiType.FullName)}");
            return true;
        }
        catch (Exception exception)
        {
            if (!_warnedInputUnavailable)
            {
                _warnedInputUnavailable = true;
                _log.LogWarning(
                    $"[BF-PLANT-NAV] INPUT_BIND_FAILED error={Sanitize(exception.Message)}");
            }

            return false;
        }
    }

    private static MethodInfo? FindCompatibleInputMethod(Type type, string methodName)
    {
        return type
            .GetMethods(InstanceFlags)
            .FirstOrDefault(method =>
            {
                if (!string.Equals(method.Name, methodName, StringComparison.Ordinal))
                {
                    return false;
                }

                ParameterInfo[] parameters = method.GetParameters();
                return parameters.Length == 1 &&
                    parameters[0].ParameterType.Name == PlayerFarmingTypeName;
            });
    }

    private int CountActiveOwnersQuick()
    {
        return CollectActiveSelectors()
            .Select(selector => selector.OwnerId)
            .Distinct()
            .Take(2)
            .Count();
    }

    private List<SelectorSnapshot> CollectActiveSelectors()
    {
        var selectors = new List<SelectorSnapshot>();

        if (_selectorOverlaysField?.GetValue(null) is not IList overlayList)
        {
            return selectors;
        }

        foreach (object? selector in overlayList)
        {
            if (selector == null || !IsSelectorActive(selector))
            {
                continue;
            }

            object? owner = _selectorOwnerField?.GetValue(selector);
            if (!IsUnityObjectAlive(owner))
            {
                continue;
            }

            string context = ReadSelectorContext(selector);
            if (!IsPlantingContext(context))
            {
                continue;
            }

            selectors.Add(new SelectorSnapshot(
                GetObjectId(selector),
                selector,
                GetObjectId(owner!),
                owner!,
                context));
        }

        return selectors;
    }

    private string ReadSelectorContext(object selector)
    {
        try
        {
            object? parameters = _selectorParamsField?.GetValue(selector);
            if (parameters == null)
            {
                return string.Empty;
            }

            FieldInfo? contextField = parameters.GetType().GetField("Context", InstanceFlags);
            PropertyInfo? contextProperty = parameters.GetType().GetProperty("Context", InstanceFlags);
            object? value = contextField?.GetValue(parameters) ?? contextProperty?.GetValue(parameters);
            return value?.ToString() ?? string.Empty;
        }
        catch
        {
            return string.Empty;
        }
    }

    private static bool IsPlantingContext(string context)
    {
        return string.Equals(context, "Plant", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(context, "AddFertiliser", StringComparison.OrdinalIgnoreCase);
    }

    private bool IsSelectorActive(object selector)
    {
        if (!IsUnityObjectAlive(selector))
        {
            return false;
        }

        try
        {
            if (_selectorIsHidingProperty?.GetValue(selector) is bool isHiding && isHiding)
            {
                return false;
            }

            return selector is not Component component || component.gameObject.activeInHierarchy;
        }
        catch
        {
            return false;
        }
    }

    private OwnerNavigationState GetOrCreateState(SelectorSnapshot selector)
    {
        if (_ownerStates.TryGetValue(selector.OwnerId, out OwnerNavigationState? state))
        {
            state.SelectorId = selector.SelectorId;
            state.Selector = selector.Selector;
            state.Owner = selector.Owner;
            state.Context = selector.Context;
            return state;
        }

        state = new OwnerNavigationState(
            selector.OwnerId,
            selector.Owner,
            selector.SelectorId,
            selector.Selector,
            selector.Context);

        _ownerStates.Add(selector.OwnerId, state);

        _log.LogInfo(
            $"[BF-PLANT-NAV] OWNER_REGISTER owner={FormatUnityObject(selector.Owner)} " +
            $"selector={FormatUnityObject(selector.Selector)} context={Sanitize(selector.Context)}");

        return state;
    }

    private void RefreshButtons(OwnerNavigationState state, SelectorSnapshot selector)
    {
        List<object> buttons = ReadSelectorButtons(selector.Selector);

        bool changed = state.Buttons.Count != buttons.Count;
        if (!changed)
        {
            for (int index = 0; index < buttons.Count; index++)
            {
                if (!ReferenceEquals(state.Buttons[index], buttons[index]))
                {
                    changed = true;
                    break;
                }
            }
        }

        if (!changed)
        {
            if (state.SelectedIndex >= 0 &&
                state.SelectedIndex < state.Buttons.Count &&
                IsUnityObjectAlive(state.Buttons[state.SelectedIndex]))
            {
                return;
            }

            changed = true;
        }

        object? previouslySelected = state.SelectedButton;
        state.Buttons.Clear();
        state.Buttons.AddRange(buttons);

        int selectedIndex = previouslySelected == null
            ? -1
            : state.Buttons.FindIndex(button => ReferenceEquals(button, previouslySelected));

        if (selectedIndex < 0 && state.Buttons.Count > 0)
        {
            selectedIndex = 0;
        }

        SetSelection(state, selectedIndex, "refresh");
    }

    private List<object> ReadSelectorButtons(object selector)
    {
        var buttons = new List<object>();

        try
        {
            if (_selectorInventoryItemsField?.GetValue(selector) is not IList inventoryItems)
            {
                return buttons;
            }

            foreach (object? inventoryItem in inventoryItems)
            {
                if (inventoryItem == null)
                {
                    continue;
                }

                PropertyInfo? buttonProperty = FindPropertyInHierarchy(
                    inventoryItem.GetType(),
                    "Button");

                object? button = buttonProperty?.GetValue(inventoryItem);
                if (IsUnityObjectAlive(button))
                {
                    buttons.Add(button!);
                }
            }
        }
        catch (Exception exception)
        {
            _log.LogWarning(
                $"[BF-PLANT-NAV] BUTTON_SCAN_FAILED selector={FormatUnityObject(selector)} " +
                $"error={Sanitize(exception.Message)}");
        }

        return buttons;
    }

    private void ProcessOwnerInput(OwnerNavigationState state)
    {
        if (_inputUi == null || state.Buttons.Count == 0 || !IsUnityObjectAlive(state.Owner))
        {
            return;
        }

        float deltaTime = Math.Max(0.0f, Time.unscaledDeltaTime);
        state.ButtonDelay = Math.Max(0.0f, state.ButtonDelay - deltaTime);
        state.SelectionDelay = Math.Max(0.0f, state.SelectionDelay - deltaTime);

        if (state.ButtonDelay <= 0.0f)
        {
            if (InvokeInputBoolean(_acceptDownMethod, state.Owner))
            {
                ConfirmSelection(state);
                state.ButtonDelay = ButtonDelay;
                return;
            }

            if (InvokeInputBoolean(_cancelDownMethod, state.Owner))
            {
                CancelSelector(state);
                state.ButtonDelay = ButtonDelay;
                return;
            }
        }

        float horizontal = InvokeInputFloat(_horizontalAxisMethod, state.Owner);
        float vertical = InvokeInputFloat(_verticalAxisMethod, state.Owner);

        if (Math.Abs(horizontal) < AxisThreshold && Math.Abs(vertical) < AxisThreshold)
        {
            state.SelectionDelay = 0.0f;
            state.NavigationHold = 0;
            return;
        }

        if (state.SelectionDelay > 0.0f)
        {
            return;
        }

        NavigationDirection direction;
        if (Math.Abs(horizontal) > Math.Abs(vertical))
        {
            direction = horizontal > 0.0f
                ? NavigationDirection.Right
                : NavigationDirection.Left;
        }
        else
        {
            direction = vertical > 0.0f
                ? NavigationDirection.Up
                : NavigationDirection.Down;
        }

        if (MoveSelection(state, direction))
        {
            float reduction = Math.Max(
                0.0f,
                SelectionDelayReduction * Math.Max(0, state.NavigationHold - 2));

            state.SelectionDelay = Math.Max(
                MinimumSelectionDelay,
                InitialSelectionDelay - Math.Min(reduction, InitialSelectionDelay - MinimumSelectionDelay));

            state.NavigationHold++;
        }
    }

    private bool MoveSelection(OwnerNavigationState state, NavigationDirection direction)
    {
        object? current = state.SelectedButton;
        if (current == null)
        {
            return false;
        }

        string methodName = direction switch
        {
            NavigationDirection.Left => "TryNavigateLeft",
            NavigationDirection.Right => "TryNavigateRight",
            NavigationDirection.Up => "TryNavigateUp",
            NavigationDirection.Down => "TryNavigateDown",
            _ => string.Empty
        };

        object? candidate = InvokeOptional(current, methodName);
        int candidateIndex = FindOwnedButtonIndex(state, candidate);

        if (candidateIndex < 0 &&
            (direction == NavigationDirection.Left || direction == NavigationDirection.Right))
        {
            int offset = direction == NavigationDirection.Right ? 1 : -1;
            int proposedIndex = state.SelectedIndex + offset;
            if (proposedIndex >= 0 && proposedIndex < state.Buttons.Count)
            {
                candidateIndex = proposedIndex;
            }
        }

        if (candidateIndex < 0 || candidateIndex == state.SelectedIndex)
        {
            return false;
        }

        SetSelection(state, candidateIndex, direction.ToString().ToLowerInvariant());
        return true;
    }

    private int FindOwnedButtonIndex(OwnerNavigationState state, object? candidate)
    {
        if (candidate == null || !IsUnityObjectAlive(candidate))
        {
            return -1;
        }

        object? candidateOwner = ReadMemberValue(candidate, "playerFarming");
        if (candidateOwner == null || GetObjectId(candidateOwner) != state.OwnerId)
        {
            return -1;
        }

        return state.Buttons.FindIndex(button => ReferenceEquals(button, candidate));
    }

    private void SetSelection(OwnerNavigationState state, int newIndex, string reason)
    {
        if (newIndex < 0 || newIndex >= state.Buttons.Count)
        {
            ClearVisualSelection(state);
            state.SelectedIndex = -1;
            return;
        }

        object? previous = state.SelectedButton;
        object next = state.Buttons[newIndex];

        if (ReferenceEquals(previous, next))
        {
            state.SelectedIndex = newIndex;
            return;
        }

        if (previous != null && IsUnityObjectAlive(previous))
        {
            InvokeOptional(previous, "OnDeselect", new object?[] { null });
            InvokeOptional(previous, "SetNormalTransitionState");
        }

        state.SelectedIndex = newIndex;
        InvokeOptional(next, "OnSelect", new object?[] { null });

        _log.LogInfo(
            $"[BF-PLANT-NAV] SELECT owner={FormatUnityObject(state.Owner)} " +
            $"index={newIndex.ToString(CultureInfo.InvariantCulture)} " +
            $"count={state.Buttons.Count.ToString(CultureInfo.InvariantCulture)} reason={reason}");
    }

    private static void ClearVisualSelection(OwnerNavigationState state)
    {
        object? selected = state.SelectedButton;
        if (selected != null && IsUnityObjectAlive(selected))
        {
            InvokeOptional(selected, "OnDeselect", new object?[] { null });
            InvokeOptional(selected, "SetNormalTransitionState");
        }

        state.SelectedIndex = -1;
    }

    private void ConfirmSelection(OwnerNavigationState state)
    {
        object? selected = state.SelectedButton;
        if (selected == null)
        {
            return;
        }

        InvokeOptional(selected, "TryPerformConfirmAction");

        _log.LogInfo(
            $"[BF-PLANT-NAV] CONFIRM owner={FormatUnityObject(state.Owner)} " +
            $"index={state.SelectedIndex.ToString(CultureInfo.InvariantCulture)}");
    }

    private void CancelSelector(OwnerNavigationState state)
    {
        try
        {
            _selectorCancelMethod?.Invoke(state.Selector, Array.Empty<object>());
            _log.LogInfo(
                $"[BF-PLANT-NAV] CANCEL owner={FormatUnityObject(state.Owner)} " +
                $"selector={FormatUnityObject(state.Selector)}");
        }
        catch (Exception exception)
        {
            _log.LogWarning(
                $"[BF-PLANT-NAV] CANCEL_FAILED owner={FormatUnityObject(state.Owner)} " +
                $"error={Sanitize(exception.Message)}");
        }
    }

    private void ExitMultiplexing(IReadOnlyList<SelectorSnapshot> selectors)
    {
        if (!_multiplexing)
        {
            return;
        }

        _multiplexing = false;

        SelectorSnapshot? remaining = selectors.Count == 1
            ? selectors[0]
            : null;

        if (remaining != null &&
            _ownerStates.TryGetValue(remaining.OwnerId, out OwnerNavigationState? state))
        {
            RestoreOriginalNavigator(state);
        }

        _log.LogInfo(
            $"[BF-PLANT-NAV] MULTIPLEX_EXIT remainingOwners={selectors.Select(s => s.OwnerId).Distinct().Count()}");
    }

    private void RestoreOriginalNavigator(OwnerNavigationState state)
    {
        try
        {
            object? navigator = _navigatorInstanceProperty?.GetValue(null);
            object? selected = state.SelectedButton;
            if (navigator == null || selected == null)
            {
                return;
            }

            if (_navigatorAllowOwnerProperty?.CanWrite == true)
            {
                _navigatorAllowOwnerProperty.SetValue(navigator, state.Owner);
            }

            _navigatorNavigateToNewMethod?.Invoke(navigator, new[] { selected });
        }
        catch (Exception exception)
        {
            _log.LogWarning(
                $"[BF-PLANT-NAV] RESTORE_ORIGINAL_FAILED error={Sanitize(exception.Message)}");
        }
    }

    private void RemoveStaleStates(IReadOnlyList<SelectorSnapshot> selectors)
    {
        HashSet<int> activeOwners = selectors
            .Select(selector => selector.OwnerId)
            .ToHashSet();

        int[] staleOwnerIds = _ownerStates.Keys
            .Where(ownerId => !activeOwners.Contains(ownerId))
            .ToArray();

        foreach (int ownerId in staleOwnerIds)
        {
            OwnerNavigationState state = _ownerStates[ownerId];
            ClearVisualSelection(state);
            _ownerStates.Remove(ownerId);

            _log.LogInfo(
                $"[BF-PLANT-NAV] OWNER_UNREGISTER ownerId={ownerId.ToString(CultureInfo.InvariantCulture)}");
        }
    }

    private bool InvokeInputBoolean(MethodInfo? method, object owner)
    {
        try
        {
            return method?.Invoke(_inputUi, new[] { owner }) is bool value && value;
        }
        catch
        {
            return false;
        }
    }

    private float InvokeInputFloat(MethodInfo? method, object owner)
    {
        try
        {
            object? result = method?.Invoke(_inputUi, new[] { owner });
            return result == null
                ? 0.0f
                : Convert.ToSingle(result, CultureInfo.InvariantCulture);
        }
        catch
        {
            return 0.0f;
        }
    }

    private static object? InvokeOptional(object instance, string methodName, params object?[]? arguments)
    {
        try
        {
            int parameterCount = arguments?.Length ?? 0;
            MethodInfo? method = FindMethodInHierarchy(instance.GetType(), methodName, parameterCount);
            return method?.Invoke(instance, arguments ?? Array.Empty<object>());
        }
        catch
        {
            return null;
        }
    }

    private static object? ReadMemberValue(object instance, string memberName)
    {
        try
        {
            PropertyInfo? property = FindPropertyInHierarchy(instance.GetType(), memberName);
            if (property != null)
            {
                return property.GetValue(instance);
            }

            for (Type? current = instance.GetType(); current != null; current = current.BaseType)
            {
                FieldInfo? field = current.GetField(
                    memberName,
                    InstanceFlags | BindingFlags.DeclaredOnly);

                if (field != null)
                {
                    return field.GetValue(instance);
                }
            }
        }
        catch
        {
        }

        return null;
    }

    private static PropertyInfo? FindPropertyInHierarchy(Type type, string propertyName)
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

    private static PropertyInfo? FindStaticPropertyInHierarchy(Type type, string propertyName)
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

    private sealed class SelectorSnapshot
    {
        internal SelectorSnapshot(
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

    private sealed class OwnerNavigationState
    {
        internal OwnerNavigationState(
            int ownerId,
            object owner,
            int selectorId,
            object selector,
            string context)
        {
            OwnerId = ownerId;
            Owner = owner;
            SelectorId = selectorId;
            Selector = selector;
            Context = context;
        }

        internal int OwnerId { get; }
        internal object Owner { get; set; }
        internal int SelectorId { get; set; }
        internal object Selector { get; set; }
        internal string Context { get; set; }
        internal List<object> Buttons { get; } = new();
        internal int SelectedIndex { get; set; } = -1;
        internal float SelectionDelay { get; set; }
        internal float ButtonDelay { get; set; }
        internal int NavigationHold { get; set; }

        internal object? SelectedButton =>
            SelectedIndex >= 0 && SelectedIndex < Buttons.Count
                ? Buttons[SelectedIndex]
                : null;
    }

    private enum NavigationDirection
    {
        Left,
        Right,
        Up,
        Down
    }
}
