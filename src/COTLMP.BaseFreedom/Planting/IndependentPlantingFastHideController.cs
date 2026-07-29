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

namespace COTLMP.BaseFreedom.Planting;

internal sealed class IndependentPlantingFastHideController : IDisposable
{
    private const string SelectorTypeName = "Lamb.UI.UIItemSelectorOverlayController";
    private const string MenuBaseTypeName = "Lamb.UI.UIMenuBase";
    private const string NavigatorTypeName = "src.UINavigator.UINavigatorNew";

    private static readonly BindingFlags InstanceFlags =
        BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

    private static readonly BindingFlags StaticFlags =
        BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

    private static IndependentPlantingFastHideController? _active;

    private readonly Harmony _harmony;
    private readonly ManualLogSource _log;
    private readonly PluginConfig _config;
    private readonly HashSet<int> _twoOwnerSessionSelectors = new();
    private readonly HashSet<int> _closingSelectors = new();

    private Type? _selectorType;
    private FieldInfo? _selectorOverlaysField;
    private FieldInfo? _selectorOwnerField;
    private FieldInfo? _selectorParamsField;
    private PropertyInfo? _selectorIsHidingProperty;
    private FieldInfo? _activeMenusField;
    private FieldInfo? _canvasField;
    private FieldInfo? _canvasGroupField;
    private FieldInfo? _onHideField;
    private FieldInfo? _onHiddenField;
    private FieldInfo? _onFinalMenuHideField;
    private FieldInfo? _onFinalMenuHiddenField;
    private MethodInfo? _onHideStartedMethod;
    private MethodInfo? _onHideCompletedMethod;
    private MethodInfo? _navigatorClearMethod;
    private PropertyInfo? _navigatorInstanceProperty;
    private bool _started;

    internal IndependentPlantingFastHideController(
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
        Type? menuBaseType = AccessTools.TypeByName(MenuBaseTypeName);

        if (_selectorType == null || menuBaseType == null)
        {
            _log.LogWarning(
                "[BF-PLANT-CLOSE] Seletor ou UIMenuBase não encontrado. " +
                "O fechamento original será preservado.");
            return;
        }

        _selectorOverlaysField = _selectorType.GetField("SelectorOverlays", StaticFlags);
        _selectorOwnerField = _selectorType.GetField("playerFarming", InstanceFlags);
        _selectorParamsField = _selectorType.GetField("_params", InstanceFlags);
        _selectorIsHidingProperty = FindPropertyInHierarchy(_selectorType, "IsHiding");
        _activeMenusField = menuBaseType.GetField("ActiveMenus", StaticFlags);
        _canvasField = FindFieldInHierarchy(menuBaseType, "_canvas");
        _canvasGroupField = FindFieldInHierarchy(menuBaseType, "_canvasGroup");
        _onHideField = menuBaseType.GetField("OnHide", InstanceFlags);
        _onHiddenField = menuBaseType.GetField("OnHidden", InstanceFlags);
        _onFinalMenuHideField = menuBaseType.GetField("OnFinalMenuHide", StaticFlags);
        _onFinalMenuHiddenField = menuBaseType.GetField("OnFinalMenuHidden", StaticFlags);
        _onHideStartedMethod = FindMethodInHierarchy(_selectorType, "OnHideStarted", 0);
        _onHideCompletedMethod = FindMethodInHierarchy(_selectorType, "OnHideCompleted", 0);

        Type? navigatorType = AccessTools.TypeByName(NavigatorTypeName);
        if (navigatorType != null)
        {
            _navigatorInstanceProperty = FindStaticPropertyInHierarchy(navigatorType, "Instance");
            _navigatorClearMethod = navigatorType.GetMethod("Clear", InstanceFlags);
        }

        MethodInfo? hideMethod = menuBaseType
            .GetMethods(InstanceFlags)
            .FirstOrDefault(method =>
                string.Equals(method.Name, "Hide", StringComparison.Ordinal) &&
                method.GetParameters().Length == 1 &&
                method.GetParameters()[0].ParameterType == typeof(bool));

        MethodInfo? destroyMethod = _selectorType
            .GetMethods(InstanceFlags)
            .FirstOrDefault(method =>
                string.Equals(method.Name, "OnDestroy", StringComparison.Ordinal) &&
                method.GetParameters().Length == 0);

        if (_selectorOverlaysField == null ||
            _selectorOwnerField == null ||
            _selectorParamsField == null ||
            _selectorIsHidingProperty == null ||
            _activeMenusField == null ||
            _canvasGroupField == null ||
            _onHideField == null ||
            _onHiddenField == null ||
            _onHideStartedMethod == null ||
            _onHideCompletedMethod == null ||
            hideMethod == null)
        {
            _log.LogWarning(
                "[BF-PLANT-CLOSE] O contrato refletido do fechamento mudou. " +
                "O fechamento original será preservado.");
            return;
        }

        try
        {
            _active = this;
            _harmony.Patch(
                hideMethod,
                prefix: new HarmonyMethod(
                    typeof(IndependentPlantingFastHideController),
                    nameof(HidePrefix)));

            if (destroyMethod != null)
            {
                _harmony.Patch(
                    destroyMethod,
                    prefix: new HarmonyMethod(
                        typeof(IndependentPlantingFastHideController),
                        nameof(SelectorDestroyPrefix)));
            }

            _started = true;
            _log.LogInfo(
                "[BF-PLANT-CLOSE] STARTED mode=direct-close-for-two-owner-session " +
                "skip=animator-and-generic-navigation-scan fallback=original-hide");
        }
        catch (Exception exception)
        {
            _active = null;
            _log.LogWarning(
                $"[BF-PLANT-CLOSE] PATCH_FAILED error={Sanitize(exception.Message)}");
        }
    }

    public void Dispose()
    {
        _twoOwnerSessionSelectors.Clear();
        _closingSelectors.Clear();
        _started = false;

        if (ReferenceEquals(_active, this))
        {
            _active = null;
        }

        _log.LogInfo("[BF-PLANT-CLOSE] STOPPED");
    }

    private static bool HidePrefix(object __instance)
    {
        IndependentPlantingFastHideController? active = _active;
        if (active == null || !active._started || !active._config.IndependentPlantingEnabled.Value)
        {
            return true;
        }

        return !active.TryDirectClose(__instance);
    }

    private static void SelectorDestroyPrefix(object __instance)
    {
        IndependentPlantingFastHideController? active = _active;
        if (active == null)
        {
            return;
        }

        int selectorId = GetObjectId(__instance);
        active._twoOwnerSessionSelectors.Remove(selectorId);
        active._closingSelectors.Remove(selectorId);
    }

    private bool TryDirectClose(object selector)
    {
        if (_selectorType == null ||
            !_selectorType.IsInstanceOfType(selector) ||
            !IsUnityObjectAlive(selector))
        {
            return false;
        }

        string context = ReadSelectorContext(selector);
        if (!IsPlantingContext(context))
        {
            return false;
        }

        EnrollCurrentTwoOwnerSession();

        int selectorId = GetObjectId(selector);
        if (!_twoOwnerSessionSelectors.Contains(selectorId) || !_closingSelectors.Add(selectorId))
        {
            return false;
        }

        long totalStartedAt = Stopwatch.GetTimestamp();
        double hideStartedMs = 0;
        double activeMenusMs = 0;
        double stopCoroutinesMs = 0;
        double visualMs = 0;
        double onHideMs = 0;
        double onHiddenMs = 0;
        double completedMs = 0;
        bool finalMenu = false;

        try
        {
            SetIsHiding(selector, true);

            hideStartedMs = Measure(() => _onHideStartedMethod!.Invoke(selector, null));

            activeMenusMs = Measure(() =>
            {
                if (_activeMenusField?.GetValue(null) is not IList activeMenus)
                {
                    return;
                }

                object? canvas = _canvasField?.GetValue(selector);
                if (IsUnityObjectAlive(canvas) && activeMenus.Contains(selector))
                {
                    activeMenus.Remove(selector);
                }

                finalMenu = IsUnityObjectAlive(canvas) && activeMenus.Count == 0;
                if (finalMenu)
                {
                    TryClearNavigator();
                }
            });

            stopCoroutinesMs = Measure(() =>
            {
                selector.GetType().GetMethod("StopAllCoroutines", InstanceFlags)?.Invoke(selector, null);
            });

            visualMs = Measure(() =>
            {
                object? canvasGroup = _canvasGroupField?.GetValue(selector);
                if (canvasGroup == null)
                {
                    return;
                }

                SetMemberValue(canvasGroup, "alpha", 0f);
                SetMemberValue(canvasGroup, "interactable", false);
                SetMemberValue(canvasGroup, "blocksRaycasts", false);
            });

            if (finalMenu)
            {
                InvokeActionField(_onFinalMenuHideField, null);
            }

            onHideMs = Measure(() => InvokeActionField(_onHideField, selector));

            if (finalMenu)
            {
                InvokeActionField(_onFinalMenuHiddenField, null);
            }

            onHiddenMs = Measure(() => InvokeActionField(_onHiddenField, selector));
            completedMs = Measure(() => _onHideCompletedMethod!.Invoke(selector, null));

            double totalMs = GetElapsedMilliseconds(totalStartedAt);
            _log.LogInfo(
                $"[BF-PLANT-CLOSE] DIRECT_CLOSE selector={FormatUnityObject(selector)} " +
                $"context={Sanitize(context)} totalMs={FormatMilliseconds(totalMs)} " +
                $"hideStartedMs={FormatMilliseconds(hideStartedMs)} " +
                $"activeMenusMs={FormatMilliseconds(activeMenusMs)} " +
                $"stopCoroutinesMs={FormatMilliseconds(stopCoroutinesMs)} " +
                $"visualMs={FormatMilliseconds(visualMs)} " +
                $"onHideMs={FormatMilliseconds(onHideMs)} " +
                $"onHiddenMs={FormatMilliseconds(onHiddenMs)} " +
                $"completedMs={FormatMilliseconds(completedMs)} " +
                $"finalMenu={(finalMenu ? "true" : "false")}");

            return true;
        }
        catch (Exception exception)
        {
            _closingSelectors.Remove(selectorId);
            SetIsHiding(selector, false);
            _log.LogWarning(
                $"[BF-PLANT-CLOSE] DIRECT_CLOSE_FAILED selector={FormatUnityObject(selector)} " +
                $"context={Sanitize(context)} error={Sanitize(Unwrap(exception).Message)} " +
                "fallback=original-hide");
            return false;
        }
    }

    private void EnrollCurrentTwoOwnerSession()
    {
        if (_selectorOverlaysField?.GetValue(null) is not IList overlays)
        {
            return;
        }

        var ownerIds = new HashSet<int>();
        var eligibleSelectorIds = new List<int>();

        for (int index = 0; index < overlays.Count; index++)
        {
            object? candidate = overlays[index];
            if (candidate == null || !IsSelectorActive(candidate))
            {
                continue;
            }

            if (!IsPlantingContext(ReadSelectorContext(candidate)))
            {
                continue;
            }

            object? owner = _selectorOwnerField?.GetValue(candidate);
            if (!IsUnityObjectAlive(owner))
            {
                continue;
            }

            ownerIds.Add(GetObjectId(owner!));
            eligibleSelectorIds.Add(GetObjectId(candidate));
        }

        if (ownerIds.Count < 2)
        {
            return;
        }

        foreach (int eligibleSelectorId in eligibleSelectorIds)
        {
            _twoOwnerSessionSelectors.Add(eligibleSelectorId);
        }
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

    private string ReadSelectorContext(object selector)
    {
        try
        {
            object? parameters = _selectorParamsField?.GetValue(selector);
            if (parameters == null)
            {
                return string.Empty;
            }

            Type parameterType = parameters.GetType();
            object? value = parameterType.GetField("Context", InstanceFlags)?.GetValue(parameters) ??
                parameterType.GetProperty("Context", InstanceFlags)?.GetValue(parameters);

            return value?.ToString() ?? string.Empty;
        }
        catch
        {
            return string.Empty;
        }
    }

    private void SetIsHiding(object selector, bool value)
    {
        try
        {
            _selectorIsHidingProperty?.SetValue(selector, value);
        }
        catch
        {
        }
    }

    private void TryClearNavigator()
    {
        try
        {
            object? navigator = _navigatorInstanceProperty?.GetValue(null);
            if (navigator != null)
            {
                _navigatorClearMethod?.Invoke(navigator, null);
            }
        }
        catch (Exception exception)
        {
            _log.LogWarning(
                $"[BF-PLANT-CLOSE] NAVIGATOR_CLEAR_FAILED error={Sanitize(Unwrap(exception).Message)}");
        }
    }

    private static void InvokeActionField(FieldInfo? field, object? instance)
    {
        if (field?.GetValue(instance) is Action action)
        {
            action.Invoke();
        }
    }

    private static void SetMemberValue(object instance, string memberName, object value)
    {
        Type type = instance.GetType();
        PropertyInfo? property = type.GetProperty(memberName, InstanceFlags);
        if (property?.CanWrite == true)
        {
            property.SetValue(instance, value);
            return;
        }

        type.GetField(memberName, InstanceFlags)?.SetValue(instance, value);
    }

    private static bool IsPlantingContext(string context)
    {
        return string.Equals(context, "Plant", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(context, "AddFertiliser", StringComparison.OrdinalIgnoreCase);
    }

    private static FieldInfo? FindFieldInHierarchy(Type type, string fieldName)
    {
        for (Type? current = type; current != null; current = current.BaseType)
        {
            FieldInfo? field = current.GetField(fieldName, InstanceFlags | BindingFlags.DeclaredOnly);
            if (field != null)
            {
                return field;
            }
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

    private static double Measure(Action action)
    {
        long startedAt = Stopwatch.GetTimestamp();
        action();
        return GetElapsedMilliseconds(startedAt);
    }

    private static double GetElapsedMilliseconds(long startedAt)
    {
        return (Stopwatch.GetTimestamp() - startedAt) * 1000.0 / Stopwatch.Frequency;
    }

    private static string FormatMilliseconds(double value)
    {
        return value.ToString("0.###", CultureInfo.InvariantCulture);
    }

    private static Exception Unwrap(Exception exception)
    {
        return exception is TargetInvocationException { InnerException: not null } invocationException
            ? invocationException.InnerException
            : exception;
    }

    private static string FormatUnityObject(object? instance)
    {
        if (instance is UnityEngine.Object unityObject)
        {
            return $"{instance.GetType().FullName}:{unityObject.name}#{unityObject.GetInstanceID()}";
        }

        return instance?.GetType().FullName ?? "<null>";
    }

    private static string Sanitize(string? value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? "<empty>"
            : value.Replace('\r', ' ').Replace('\n', ' ').Replace('|', '/');
    }
}
