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

internal sealed class IndependentPlantingFastHideController : IDisposable
{
    private const string SelectorTypeName = "Lamb.UI.UIItemSelectorOverlayController";
    private const string MenuBaseTypeName = "Lamb.UI.UIMenuBase";

    private static readonly BindingFlags InstanceFlags =
        BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

    private static readonly BindingFlags StaticFlags =
        BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

    private static IndependentPlantingFastHideController? _active;

    private readonly Harmony _harmony;
    private readonly ManualLogSource _log;
    private readonly PluginConfig _config;
    private readonly HashSet<int> _twoOwnerSessionSelectors = new();

    private Type? _selectorType;
    private FieldInfo? _selectorOverlaysField;
    private FieldInfo? _selectorOwnerField;
    private FieldInfo? _selectorParamsField;
    private PropertyInfo? _selectorIsHidingProperty;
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
                "[BF-PLANT-HIDE] Seletor ou UIMenuBase não encontrado. " +
                "O fechamento animado original será preservado.");
            return;
        }

        _selectorOverlaysField = _selectorType.GetField("SelectorOverlays", StaticFlags);
        _selectorOwnerField = _selectorType.GetField("playerFarming", InstanceFlags);
        _selectorParamsField = _selectorType.GetField("_params", InstanceFlags);
        _selectorIsHidingProperty = FindPropertyInHierarchy(_selectorType, "IsHiding");

        MethodInfo? hideMethod = menuBaseType
            .GetMethods(InstanceFlags)
            .FirstOrDefault(method =>
                string.Equals(method.Name, "Hide", StringComparison.Ordinal) &&
                method.GetParameters().Length == 1 &&
                method.GetParameters()[0].ParameterType == typeof(bool));

        MethodInfo? onDestroyMethod = _selectorType
            .GetMethods(InstanceFlags)
            .FirstOrDefault(method =>
                string.Equals(method.Name, "OnDestroy", StringComparison.Ordinal) &&
                method.GetParameters().Length == 0);

        if (_selectorOverlaysField == null ||
            _selectorOwnerField == null ||
            _selectorParamsField == null ||
            _selectorIsHidingProperty == null ||
            hideMethod == null ||
            onDestroyMethod == null)
        {
            _log.LogWarning(
                "[BF-PLANT-HIDE] O contrato refletido do fechamento mudou. " +
                "O fechamento animado original será preservado.");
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

            _harmony.Patch(
                onDestroyMethod,
                prefix: new HarmonyMethod(
                    typeof(IndependentPlantingFastHideController),
                    nameof(SelectorOnDestroyPrefix)));

            _started = true;
            _log.LogInfo(
                "[BF-PLANT-HIDE] STARTED mode=immediate-for-two-owner-session " +
                "cleanup=selector-destroy fallback=original-animation");
        }
        catch (Exception exception)
        {
            _active = null;
            _log.LogWarning(
                $"[BF-PLANT-HIDE] PATCH_FAILED error={Sanitize(exception.Message)}");
        }
    }

    public void Dispose()
    {
        _twoOwnerSessionSelectors.Clear();
        _started = false;

        if (ReferenceEquals(_active, this))
        {
            _active = null;
        }

        _log.LogInfo("[BF-PLANT-HIDE] STOPPED");
    }

    private static void HidePrefix(object __instance, ref bool immediate)
    {
        IndependentPlantingFastHideController? active = _active;
        if (active == null ||
            !active._started ||
            !active._config.IndependentPlantingEnabled.Value ||
            immediate)
        {
            return;
        }

        if (!active.ShouldUseImmediateHide(__instance, out int activeOwners, out string context))
        {
            return;
        }

        immediate = true;

        int selectorId = GetObjectId(__instance);
        active._twoOwnerSessionSelectors.Remove(selectorId);
        active._log.LogInfo(
            $"[BF-PLANT-HIDE] FORCE_IMMEDIATE selector={FormatUnityObject(__instance)} " +
            $"context={Sanitize(context)} activeOwners={activeOwners.ToString(CultureInfo.InvariantCulture)} " +
            "reason=selector-belonged-to-two-owner-session");
    }

    private static void SelectorOnDestroyPrefix(object __instance)
    {
        IndependentPlantingFastHideController? active = _active;
        if (active == null)
        {
            return;
        }

        active._twoOwnerSessionSelectors.Remove(GetObjectId(__instance));
    }

    private bool ShouldUseImmediateHide(
        object selector,
        out int activeOwners,
        out string context)
    {
        activeOwners = 0;
        context = string.Empty;

        if (_selectorType == null ||
            !_selectorType.IsInstanceOfType(selector) ||
            !IsUnityObjectAlive(selector))
        {
            return false;
        }

        context = ReadSelectorContext(selector);
        if (!IsPlantingContext(context) || _selectorOverlaysField?.GetValue(null) is not IList overlays)
        {
            return false;
        }

        int selectorId = GetObjectId(selector);
        if (_twoOwnerSessionSelectors.Contains(selectorId))
        {
            activeOwners = CountActiveOwners(overlays);
            return true;
        }

        var ownerIds = new HashSet<int>();
        var activeSelectorIds = new List<int>();

        for (int index = 0; index < overlays.Count; index++)
        {
            object? candidate = overlays[index];
            if (candidate == null || !IsSelectorActive(candidate))
            {
                continue;
            }

            string candidateContext = ReadSelectorContext(candidate);
            if (!IsPlantingContext(candidateContext))
            {
                continue;
            }

            object? owner = _selectorOwnerField?.GetValue(candidate);
            if (!IsUnityObjectAlive(owner))
            {
                continue;
            }

            ownerIds.Add(GetObjectId(owner!));
            activeSelectorIds.Add(GetObjectId(candidate));
        }

        activeOwners = ownerIds.Count;
        if (activeOwners < 2)
        {
            return false;
        }

        foreach (int activeSelectorId in activeSelectorIds)
        {
            _twoOwnerSessionSelectors.Add(activeSelectorId);
        }

        return _twoOwnerSessionSelectors.Contains(selectorId);
    }

    private int CountActiveOwners(IList overlays)
    {
        var ownerIds = new HashSet<int>();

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
            if (IsUnityObjectAlive(owner))
            {
                ownerIds.Add(GetObjectId(owner!));
            }
        }

        return ownerIds.Count;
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

    private static bool IsPlantingContext(string context)
    {
        return string.Equals(context, "Plant", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(context, "AddFertiliser", StringComparison.OrdinalIgnoreCase);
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
