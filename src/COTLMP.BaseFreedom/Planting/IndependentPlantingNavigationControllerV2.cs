using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq.Expressions;
using System.Reflection;
using BepInEx.Logging;
using COTLMP.BaseFreedom.Followers;
using HarmonyLib;
using UnityEngine;

namespace COTLMP.BaseFreedom.Planting;

internal sealed class IndependentPlantingNavigationControllerV2 : IDisposable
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
    private const double SlowFrameThresholdMilliseconds = 8.0;
    private const double SlowConfirmThresholdMilliseconds = 16.0;
    private const float SlowLogCooldownSeconds = 2.0f;

    private static readonly BindingFlags InstanceFlags =
        BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

    private static readonly BindingFlags StaticFlags =
        BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

    private static IndependentPlantingNavigationControllerV2? _active;

    private readonly Harmony _harmony;
    private readonly ManualLogSource _log;
    private readonly PluginConfig _config;
    private readonly Dictionary<int, OwnerNavigationState> _ownerStates = new();
    private readonly Dictionary<Type, PropertyInfo?> _inventoryItemButtonProperties = new();
    private readonly Dictionary<Type, ButtonContract> _buttonContracts = new();
    private readonly List<SelectorSnapshot> _selectorBuffer = new(4);
    private readonly List<int> _staleOwnerBuffer = new(4);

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

    // Compiled once at bind time; removes four reflective dispatches per owner per frame.
    private Func<object, bool>? _acceptDownAccessor;
    private Func<object, bool>? _cancelDownAccessor;
    private Func<object, float>? _horizontalAxisAccessor;
    private Func<object, float>? _verticalAxisAccessor;
    private bool _started;
    private bool _multiplexing;
    private bool _warnedInputUnavailable;
    private float _lastFrameAt;
    private float _nextSlowLogAt;

    internal IndependentPlantingNavigationControllerV2(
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
                    typeof(IndependentPlantingNavigationControllerV2),
                    nameof(NavigatorUpdatePrefix)));

            _started = true;
            _log.LogInfo(
                "[BF-PLANT-NAV] STARTED mode=per-owner-cached-navigation " +
                "collection=single-pass fallback=original-navigator");
        }
        catch (Exception exception)
        {
            _active = null;
            _log.LogWarning(
                $"[BF-PLANT-NAV] PATCH_FAILED error={Sanitize(exception.Message)}");
        }
    }

    public void Dispose()
    {
        if (!_started && !ReferenceEquals(_active, this))
        {
            return;
        }

        ExitMultiplexing(_selectorBuffer);

        foreach (OwnerNavigationState state in _ownerStates.Values)
        {
            ClearVisualSelection(state);
        }

        _ownerStates.Clear();
        _selectorBuffer.Clear();
        _staleOwnerBuffer.Clear();
        _inventoryItemButtonProperties.Clear();
        _buttonContracts.Clear();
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
        IndependentPlantingNavigationControllerV2? active = _active;
        if (active == null ||
            !active._config.IndependentPlantingEnabled.Value ||
            !active._started)
        {
            return true;
        }

        return active.ProcessNavigatorFrame();
    }

    private bool ProcessNavigatorFrame()
    {
        long startedAt = Stopwatch.GetTimestamp();
        float now = Time.unscaledTime;
        float deltaTime = _lastFrameAt > 0.0f
            ? Math.Max(0.0f, Math.Min(0.25f, now - _lastFrameAt))
            : 0.016f;
        _lastFrameAt = now;

        CollectActiveSelectors(_selectorBuffer);
        int activeOwnerCount = CountDistinctOwners(_selectorBuffer, stopAt: 2);

        if (activeOwnerCount < 2 || !EnsureInputBinding())
        {
            ExitMultiplexing(_selectorBuffer);
            RemoveStaleStates(_selectorBuffer);
            return true;
        }

        if (!_multiplexing)
        {
            _multiplexing = true;
            _log.LogInfo(
                $"[BF-PLANT-NAV] MULTIPLEX_ENTER owners={activeOwnerCount} selectors={_selectorBuffer.Count}");
        }

        for (int index = 0; index < _selectorBuffer.Count; index++)
        {
            SelectorSnapshot selector = _selectorBuffer[index];
            OwnerNavigationState state = GetOrCreateState(selector);
            EnsureButtons(state, selector);
            ProcessOwnerInput(state, deltaTime);
        }

        RemoveStaleStates(_selectorBuffer);
        LogSlowFrameIfNeeded(startedAt, now);
        return false;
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

            _acceptDownAccessor = TryCompileInputAccessor<bool>(inputUi, acceptDown);
            _cancelDownAccessor = TryCompileInputAccessor<bool>(inputUi, cancelDown);
            _horizontalAxisAccessor = TryCompileInputAccessor<float>(inputUi, horizontalAxis);
            _verticalAxisAccessor = TryCompileInputAccessor<float>(inputUi, verticalAxis);

            int compiled =
                (_acceptDownAccessor != null ? 1 : 0) +
                (_cancelDownAccessor != null ? 1 : 0) +
                (_horizontalAxisAccessor != null ? 1 : 0) +
                (_verticalAxisAccessor != null ? 1 : 0);

            _warnedInputUnavailable = false;

            _log.LogInfo(
                $"[BF-PLANT-NAV] INPUT_BOUND type={Sanitize(inputUiType.FullName)} " +
                $"delegates={compiled.ToString(CultureInfo.InvariantCulture)}/4 " +
                "fallback=cached-methodinfo");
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
        MethodInfo[] methods = type.GetMethods(InstanceFlags);
        for (int index = 0; index < methods.Length; index++)
        {
            MethodInfo method = methods[index];
            if (!string.Equals(method.Name, methodName, StringComparison.Ordinal))
            {
                continue;
            }

            ParameterInfo[] parameters = method.GetParameters();
            if (parameters.Length == 1 &&
                parameters[0].ParameterType.Name == PlayerFarmingTypeName)
            {
                return method;
            }
        }

        return null;
    }

    private void CollectActiveSelectors(List<SelectorSnapshot> destination)
    {
        destination.Clear();

        if (_selectorOverlaysField?.GetValue(null) is not IList overlayList)
        {
            return;
        }

        for (int index = 0; index < overlayList.Count; index++)
        {
            object? selector = overlayList[index];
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

            destination.Add(new SelectorSnapshot(
                GetObjectId(selector),
                selector,
                GetObjectId(owner!),
                owner!,
                context));
        }
    }

    private static int CountDistinctOwners(IReadOnlyList<SelectorSnapshot> selectors, int stopAt)
    {
        int firstOwnerId = int.MinValue;
        int count = 0;

        for (int index = 0; index < selectors.Count; index++)
        {
            int ownerId = selectors[index].OwnerId;
            if (count == 0)
            {
                firstOwnerId = ownerId;
                count = 1;
            }
            else if (ownerId != firstOwnerId)
            {
                count = 2;
            }

            if (count >= stopAt)
            {
                return count;
            }
        }

        return count;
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
            if (state.SelectorId != selector.SelectorId)
            {
                ClearVisualSelection(state);
                state.Buttons.Clear();
                state.SelectedIndex = -1;
                state.SelectorId = selector.SelectorId;
                state.Selector = selector.Selector;
                state.Context = selector.Context;
            }

            state.Owner = selector.Owner;
            state.InputArguments[0] = selector.Owner;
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

    private void EnsureButtons(OwnerNavigationState state, SelectorSnapshot selector)
    {
        if (state.Buttons.Count > 0 && AllButtonsAlive(state.Buttons))
        {
            return;
        }

        object? previouslySelected = state.SelectedButton;
        state.Buttons.Clear();
        ReadSelectorButtons(selector.Selector, state.Buttons);

        int selectedIndex = -1;
        if (previouslySelected != null)
        {
            selectedIndex = state.Buttons.FindIndex(button => ReferenceEquals(button, previouslySelected));
        }

        if (selectedIndex < 0 && state.Buttons.Count > 0)
        {
            selectedIndex = 0;
        }

        SetSelection(state, selectedIndex, "refresh");
    }

    private static bool AllButtonsAlive(IReadOnlyList<object> buttons)
    {
        for (int index = 0; index < buttons.Count; index++)
        {
            if (!IsUnityObjectAlive(buttons[index]))
            {
                return false;
            }
        }

        return true;
    }

    private void ReadSelectorButtons(object selector, List<object> destination)
    {
        try
        {
            if (_selectorInventoryItemsField?.GetValue(selector) is not IList inventoryItems)
            {
                return;
            }

            for (int index = 0; index < inventoryItems.Count; index++)
            {
                object? inventoryItem = inventoryItems[index];
                if (inventoryItem == null)
                {
                    continue;
                }

                Type inventoryItemType = inventoryItem.GetType();
                if (!_inventoryItemButtonProperties.TryGetValue(inventoryItemType, out PropertyInfo? buttonProperty))
                {
                    buttonProperty = FindPropertyInHierarchy(inventoryItemType, "Button");
                    _inventoryItemButtonProperties.Add(inventoryItemType, buttonProperty);
                }

                object? button = buttonProperty?.GetValue(inventoryItem);
                if (IsUnityObjectAlive(button))
                {
                    destination.Add(button!);
                    _ = GetButtonContract(button!.GetType());
                }
            }
        }
        catch (Exception exception)
        {
            _log.LogWarning(
                $"[BF-PLANT-NAV] BUTTON_SCAN_FAILED selector={FormatUnityObject(selector)} " +
                $"error={Sanitize(exception.Message)}");
        }
    }

    private void ProcessOwnerInput(OwnerNavigationState state, float deltaTime)
    {
        if (_inputUi == null || state.Buttons.Count == 0 || !IsUnityObjectAlive(state.Owner))
        {
            return;
        }

        state.ButtonDelay = Math.Max(0.0f, state.ButtonDelay - deltaTime);
        state.SelectionDelay = Math.Max(0.0f, state.SelectionDelay - deltaTime);

        if (state.ButtonDelay <= 0.0f)
        {
            if (InvokeInputBoolean(_acceptDownAccessor, _acceptDownMethod, state))
            {
                ConfirmSelection(state);
                state.ButtonDelay = ButtonDelay;
                return;
            }

            if (InvokeInputBoolean(_cancelDownAccessor, _cancelDownMethod, state))
            {
                CancelSelector(state);
                state.ButtonDelay = ButtonDelay;
                return;
            }
        }

        float horizontal = InvokeInputFloat(_horizontalAxisAccessor, _horizontalAxisMethod, state);
        float vertical = InvokeInputFloat(_verticalAxisAccessor, _verticalAxisMethod, state);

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

        ButtonContract contract = GetButtonContract(current.GetType());
        MethodInfo? navigationMethod = direction switch
        {
            NavigationDirection.Left => contract.NavigateLeft,
            NavigationDirection.Right => contract.NavigateRight,
            NavigationDirection.Up => contract.NavigateUp,
            NavigationDirection.Down => contract.NavigateDown,
            _ => null
        };

        object? candidate = InvokeOptional(current, navigationMethod, Array.Empty<object>());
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

        ButtonContract contract = GetButtonContract(candidate.GetType());
        object? candidateOwner = contract.OwnerProperty?.GetValue(candidate) ?? contract.OwnerField?.GetValue(candidate);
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
            ButtonContract previousContract = GetButtonContract(previous.GetType());
            InvokeOptional(previous, previousContract.OnDeselect, previousContract.SingleNullArgument);
            InvokeOptional(previous, previousContract.SetNormalTransitionState, Array.Empty<object>());
        }

        state.SelectedIndex = newIndex;
        ButtonContract nextContract = GetButtonContract(next.GetType());
        InvokeOptional(next, nextContract.OnSelect, nextContract.SingleNullArgument);

        _log.LogInfo(
            $"[BF-PLANT-NAV] SELECT owner={FormatUnityObject(state.Owner)} " +
            $"index={newIndex.ToString(CultureInfo.InvariantCulture)} " +
            $"count={state.Buttons.Count.ToString(CultureInfo.InvariantCulture)} reason={reason}");
    }

    private void ClearVisualSelection(OwnerNavigationState state)
    {
        object? selected = state.SelectedButton;
        if (selected != null && IsUnityObjectAlive(selected))
        {
            ButtonContract contract = GetButtonContract(selected.GetType());
            InvokeOptional(selected, contract.OnDeselect, contract.SingleNullArgument);
            InvokeOptional(selected, contract.SetNormalTransitionState, Array.Empty<object>());
        }

        state.SelectedIndex = -1;
    }

    /// <summary>
    /// Consumes the accept input exactly once and dispatches the stock confirm callback for the
    /// selected button. The mod adds no wait of its own: the button contract is resolved from a
    /// per-type cache, the argument array is the shared empty one, and the routine log line is
    /// verbose-only so the critical path does not perform a synchronous BepInEx disk write.
    ///
    /// The timing split lets a real regression be attributed. "mod" is everything this method does
    /// besides the callback; "stock" is the game's own TryPerformConfirmAction, which is where seed
    /// and fertiliser application, asset loads and the overlay close actually happen.
    /// </summary>
    private void ConfirmSelection(OwnerNavigationState state)
    {
        object? selected = state.SelectedButton;
        if (selected == null || state.ConfirmDispatched)
        {
            return;
        }

        // A single accept edge must never reach the stock callback twice: the overlay may stay
        // alive for a frame after confirming, and the stock navigator can also be polling it.
        state.ConfirmDispatched = true;

        long enteredAt = Stopwatch.GetTimestamp();
        ButtonContract contract = GetButtonContract(selected.GetType());
        double modMilliseconds = GetElapsedMilliseconds(enteredAt);

        long callbackAt = Stopwatch.GetTimestamp();
        InvokeOptional(selected, contract.Confirm, Array.Empty<object>());
        double stockMilliseconds = GetElapsedMilliseconds(callbackAt);

        OperationalLog.Detail(
            _log,
            $"[BF-PLANT-NAV] CONFIRM owner={FormatUnityObject(state.Owner)} " +
            $"index={state.SelectedIndex.ToString(CultureInfo.InvariantCulture)} " +
            $"modMs={modMilliseconds.ToString("0.###", CultureInfo.InvariantCulture)} " +
            $"stockMs={stockMilliseconds.ToString("0.###", CultureInfo.InvariantCulture)}");

        double totalMilliseconds = modMilliseconds + stockMilliseconds;
        if (totalMilliseconds >= SlowConfirmThresholdMilliseconds)
        {
            _log.LogWarning(
                $"[BF-PLANT-PERF] SLOW_CONFIRM owner={FormatUnityObject(state.Owner)} " +
                $"totalMs={totalMilliseconds.ToString("0.###", CultureInfo.InvariantCulture)} " +
                $"modMs={modMilliseconds.ToString("0.###", CultureInfo.InvariantCulture)} " +
                $"stockMs={stockMilliseconds.ToString("0.###", CultureInfo.InvariantCulture)} " +
                "scope=game-selection-callback");
        }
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

        if (selectors.Count == 1 &&
            _ownerStates.TryGetValue(selectors[0].OwnerId, out OwnerNavigationState? state))
        {
            RestoreOriginalNavigator(state);
        }

        _log.LogInfo(
            $"[BF-PLANT-NAV] MULTIPLEX_EXIT remainingOwners={CountDistinctOwners(selectors, int.MaxValue)}");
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
        _staleOwnerBuffer.Clear();

        foreach (int ownerId in _ownerStates.Keys)
        {
            bool active = false;
            for (int index = 0; index < selectors.Count; index++)
            {
                if (selectors[index].OwnerId == ownerId)
                {
                    active = true;
                    break;
                }
            }

            if (!active)
            {
                _staleOwnerBuffer.Add(ownerId);
            }
        }

        for (int index = 0; index < _staleOwnerBuffer.Count; index++)
        {
            int ownerId = _staleOwnerBuffer[index];
            OwnerNavigationState state = _ownerStates[ownerId];
            ClearVisualSelection(state);
            _ownerStates.Remove(ownerId);

            _log.LogInfo(
                $"[BF-PLANT-NAV] OWNER_UNREGISTER ownerId={ownerId.ToString(CultureInfo.InvariantCulture)}");
        }
    }

    /// <summary>
    /// Reads one boolean input for an owner. With two selectors open the navigation loop asks for
    /// accept, cancel and two axes per owner every frame; going through MethodInfo.Invoke for all
    /// eight meant eight reflective dispatches and eight boxed return values per frame. A compiled
    /// delegate is bound once at input-bind time and used from then on. If the runtime refuses to
    /// compile the delegate the cached MethodInfo is still used, so behaviour never regresses.
    /// </summary>
    private bool InvokeInputBoolean(
        Func<object, bool>? accessor,
        MethodInfo? method,
        OwnerNavigationState state)
    {
        try
        {
            if (accessor != null)
            {
                return accessor(state.Owner);
            }

            return method?.Invoke(_inputUi, state.InputArguments) is bool value && value;
        }
        catch
        {
            return false;
        }
    }

    private float InvokeInputFloat(
        Func<object, float>? accessor,
        MethodInfo? method,
        OwnerNavigationState state)
    {
        try
        {
            if (accessor != null)
            {
                return accessor(state.Owner);
            }

            object? result = method?.Invoke(_inputUi, state.InputArguments);
            return result == null
                ? 0.0f
                : Convert.ToSingle(result, CultureInfo.InvariantCulture);
        }
        catch
        {
            return 0.0f;
        }
    }

    /// <summary>
    /// Builds a closed-over delegate for <paramref name="method"/> bound to the input singleton.
    /// Returns null when the expression cannot be compiled, in which case the caller keeps using
    /// the cached MethodInfo.
    /// </summary>
    private static Func<object, TResult>? TryCompileInputAccessor<TResult>(
        object inputUi,
        MethodInfo? method)
    {
        if (method == null)
        {
            return null;
        }

        try
        {
            ParameterInfo[] parameters = method.GetParameters();
            if (parameters.Length != 1 || method.ReturnType != typeof(TResult))
            {
                return null;
            }

            ParameterExpression ownerParameter = Expression.Parameter(typeof(object), "owner");
            MethodCallExpression call = Expression.Call(
                Expression.Constant(inputUi),
                method,
                Expression.Convert(ownerParameter, parameters[0].ParameterType));

            return Expression.Lambda<Func<object, TResult>>(call, ownerParameter).Compile();
        }
        catch
        {
            return null;
        }
    }

    private ButtonContract GetButtonContract(Type buttonType)
    {
        if (_buttonContracts.TryGetValue(buttonType, out ButtonContract? contract))
        {
            return contract;
        }

        contract = new ButtonContract(
            FindMethodInHierarchy(buttonType, "TryNavigateLeft", 0),
            FindMethodInHierarchy(buttonType, "TryNavigateRight", 0),
            FindMethodInHierarchy(buttonType, "TryNavigateUp", 0),
            FindMethodInHierarchy(buttonType, "TryNavigateDown", 0),
            FindMethodInHierarchy(buttonType, "TryPerformConfirmAction", 0),
            FindMethodInHierarchy(buttonType, "OnSelect", 1),
            FindMethodInHierarchy(buttonType, "OnDeselect", 1),
            FindMethodInHierarchy(buttonType, "SetNormalTransitionState", 0),
            FindPropertyInHierarchy(buttonType, "playerFarming"),
            FindFieldInHierarchy(buttonType, "_playerFarming"));

        _buttonContracts.Add(buttonType, contract);
        return contract;
    }

    private void LogSlowFrameIfNeeded(long startedAt, float now)
    {
        double elapsedMilliseconds = GetElapsedMilliseconds(startedAt);
        if (elapsedMilliseconds < SlowFrameThresholdMilliseconds || now < _nextSlowLogAt)
        {
            return;
        }

        _nextSlowLogAt = now + SlowLogCooldownSeconds;
        _log.LogWarning(
            $"[BF-PLANT-NAV] FRAME_BUDGET_EXCEEDED durationMs={elapsedMilliseconds.ToString("0.###", CultureInfo.InvariantCulture)} " +
            $"owners={_ownerStates.Count.ToString(CultureInfo.InvariantCulture)}");
    }

    private static double GetElapsedMilliseconds(long startedAt)
    {
        long elapsedTicks = Stopwatch.GetTimestamp() - startedAt;
        return elapsedTicks * 1000.0 / Stopwatch.Frequency;
    }

    private static object? InvokeOptional(object instance, MethodInfo? method, object?[] arguments)
    {
        if (method == null)
        {
            return null;
        }

        try
        {
            return method.Invoke(instance, arguments);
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

    private static FieldInfo? FindFieldInHierarchy(Type type, string fieldName)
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

    private static MethodInfo? FindMethodInHierarchy(Type type, string methodName, int parameterCount)
    {
        for (Type? current = type; current != null; current = current.BaseType)
        {
            MethodInfo[] methods = current.GetMethods(InstanceFlags | BindingFlags.DeclaredOnly);
            for (int index = 0; index < methods.Length; index++)
            {
                MethodInfo method = methods[index];
                if (string.Equals(method.Name, methodName, StringComparison.Ordinal) &&
                    method.GetParameters().Length == parameterCount)
                {
                    return method;
                }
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

    private readonly struct SelectorSnapshot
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
            InputArguments = new[] { owner };
        }

        internal int OwnerId { get; }
        internal object Owner { get; set; }
        internal int SelectorId { get; set; }
        internal object Selector { get; set; }
        internal string Context { get; set; }
        internal List<object> Buttons { get; } = new();
        internal object[] InputArguments { get; }
        internal int SelectedIndex { get; set; } = -1;
        internal float SelectionDelay { get; set; }
        internal float ButtonDelay { get; set; }

        /// <summary>
        /// Latched when the accept edge has already been forwarded to the stock callback for this
        /// selector, so a second poll in the same lifetime cannot plant or fertilise twice.
        /// </summary>
        internal bool ConfirmDispatched { get; set; }
        internal int NavigationHold { get; set; }

        internal object? SelectedButton =>
            SelectedIndex >= 0 && SelectedIndex < Buttons.Count
                ? Buttons[SelectedIndex]
                : null;
    }

    private sealed class ButtonContract
    {
        internal ButtonContract(
            MethodInfo? navigateLeft,
            MethodInfo? navigateRight,
            MethodInfo? navigateUp,
            MethodInfo? navigateDown,
            MethodInfo? confirm,
            MethodInfo? onSelect,
            MethodInfo? onDeselect,
            MethodInfo? setNormalTransitionState,
            PropertyInfo? ownerProperty,
            FieldInfo? ownerField)
        {
            NavigateLeft = navigateLeft;
            NavigateRight = navigateRight;
            NavigateUp = navigateUp;
            NavigateDown = navigateDown;
            Confirm = confirm;
            OnSelect = onSelect;
            OnDeselect = onDeselect;
            SetNormalTransitionState = setNormalTransitionState;
            OwnerProperty = ownerProperty;
            OwnerField = ownerField;
        }

        internal MethodInfo? NavigateLeft { get; }
        internal MethodInfo? NavigateRight { get; }
        internal MethodInfo? NavigateUp { get; }
        internal MethodInfo? NavigateDown { get; }
        internal MethodInfo? Confirm { get; }
        internal MethodInfo? OnSelect { get; }
        internal MethodInfo? OnDeselect { get; }
        internal MethodInfo? SetNormalTransitionState { get; }
        internal PropertyInfo? OwnerProperty { get; }
        internal FieldInfo? OwnerField { get; }
        internal object?[] SingleNullArgument { get; } = { null };
    }

    private enum NavigationDirection
    {
        Left,
        Right,
        Up,
        Down
    }
}
