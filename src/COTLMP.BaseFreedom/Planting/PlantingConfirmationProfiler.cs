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

internal sealed class PlantingConfirmationProfiler : IDisposable
{
    private const string SelectorTypeName = "Lamb.UI.UIItemSelectorOverlayController";
    private const string ButtonTypeName = "MMButton";
    private const string PlayerFarmingTypeName = "PlayerFarming";
    private const double SlowStepThresholdMilliseconds = 4.0;

    private static readonly BindingFlags InstanceFlags =
        BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

    private static readonly BindingFlags StaticFlags =
        BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

    private static readonly BindingFlags AllMethodFlags =
        BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

    [ThreadStatic]
    private static int _confirmationDepth;

    private static PlantingConfirmationProfiler? _active;

    private readonly Harmony _harmony;
    private readonly ManualLogSource _log;
    private readonly PluginConfig _config;
    private readonly List<MethodBase> _patchedMethods = new();

    private Type? _selectorType;
    private FieldInfo? _selectorOverlaysField;
    private FieldInfo? _selectorOwnerField;
    private FieldInfo? _selectorParamsField;
    private PropertyInfo? _selectorIsHidingProperty;
    private bool _started;

    internal PlantingConfirmationProfiler(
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
        Type? buttonType = AccessTools.TypeByName(ButtonTypeName);

        if (_selectorType == null || buttonType == null)
        {
            _log.LogWarning(
                "[BF-PLANT-PERF] Seletor ou MMButton não encontrado. " +
                "O perfil detalhado da confirmação permanecerá inativo.");
            return;
        }

        _selectorOverlaysField = _selectorType.GetField("SelectorOverlays", StaticFlags);
        _selectorOwnerField = _selectorType.GetField("playerFarming", InstanceFlags);
        _selectorParamsField = _selectorType.GetField("_params", InstanceFlags);
        _selectorIsHidingProperty = FindPropertyInHierarchy(_selectorType, "IsHiding");

        if (_selectorOverlaysField == null ||
            _selectorOwnerField == null ||
            _selectorParamsField == null ||
            _selectorIsHidingProperty == null)
        {
            _log.LogWarning(
                "[BF-PLANT-PERF] O contrato refletido do seletor mudou. " +
                "O perfil detalhado da confirmação permanecerá inativo.");
            return;
        }

        MethodInfo? confirmMethod = FindMethodInHierarchy(buttonType, "TryPerformConfirmAction", 0);
        if (confirmMethod == null)
        {
            _log.LogWarning("[BF-PLANT-PERF] MMButton.TryPerformConfirmAction não encontrado.");
            return;
        }

        _active = this;
        PatchConfirmationBoundary(confirmMethod);

        PatchNamedMethods("Lamb.UI.UIItemSelectorOverlayController", "OnItemClicked");
        PatchNamedMethods("Lamb.UI.UIItemSelectorOverlayController", "OnHideStarted");
        PatchNamedMethods("Lamb.UI.UIMenuBase", "Hide");
        PatchNamedMethods("InventoryItem", "Init");
        PatchNamedMethods("AudioManager", "PlayOneShot");
        PatchNamedMethods("ResourceCustomTarget", "Create");
        PatchNamedMethods("Inventory", "ChangeItemQuantity");
        PatchNamedMethods("FarmPlot", "UpdateCropImage");
        PatchNamedMethods("FarmPlot", "UpdateWatered");
        PatchNamedMethods("FarmPlot", "PlantSeed");
        PatchNamedMethods("Structures_FarmerPlot", "PlantSeed");
        PatchNamedMethods("ObjectiveManager", "CompleteCustomObjective");

        _started = _patchedMethods.Count > 0;
        _log.LogInfo(
            $"[BF-PLANT-PERF] STARTED patched={_patchedMethods.Count.ToString(CultureInfo.InvariantCulture)} " +
            "scope=two-owner-plant-confirmation");
    }

    public void Dispose()
    {
        _patchedMethods.Clear();
        _started = false;
        _confirmationDepth = 0;

        if (ReferenceEquals(_active, this))
        {
            _active = null;
        }

        _log.LogInfo("[BF-PLANT-PERF] STOPPED");
    }

    private void PatchConfirmationBoundary(MethodBase method)
    {
        try
        {
            _harmony.Patch(
                method,
                prefix: new HarmonyMethod(typeof(PlantingConfirmationProfiler), nameof(ConfirmationPrefix)),
                postfix: new HarmonyMethod(typeof(PlantingConfirmationProfiler), nameof(ConfirmationPostfix)),
                finalizer: new HarmonyMethod(typeof(PlantingConfirmationProfiler), nameof(ConfirmationFinalizer)));

            _patchedMethods.Add(method);
        }
        catch (Exception exception)
        {
            _log.LogWarning(
                $"[BF-PLANT-PERF] PATCH_FAILED method={FormatMethod(method)} " +
                $"error={Sanitize(exception.Message)}");
        }
    }

    private void PatchNamedMethods(string typeName, string methodName)
    {
        Type? type = AccessTools.TypeByName(typeName);
        if (type == null)
        {
            return;
        }

        MethodInfo[] methods = type
            .GetMethods(AllMethodFlags)
            .Where(method => string.Equals(method.Name, methodName, StringComparison.Ordinal))
            .ToArray();

        foreach (MethodInfo method in methods)
        {
            try
            {
                _harmony.Patch(
                    method,
                    prefix: new HarmonyMethod(typeof(PlantingConfirmationProfiler), nameof(StepPrefix)),
                    postfix: new HarmonyMethod(typeof(PlantingConfirmationProfiler), nameof(StepPostfix)),
                    finalizer: new HarmonyMethod(typeof(PlantingConfirmationProfiler), nameof(StepFinalizer)));

                _patchedMethods.Add(method);
            }
            catch (Exception exception)
            {
                _log.LogWarning(
                    $"[BF-PLANT-PERF] PATCH_FAILED method={FormatMethod(method)} " +
                    $"error={Sanitize(exception.Message)}");
            }
        }
    }

    private static void ConfirmationPrefix(object __instance, out ConfirmationTimingState __state)
    {
        PlantingConfirmationProfiler? active = _active;
        if (active == null || !active.TryResolveTwoOwnerPlantingConfirmation(__instance, out object? owner))
        {
            __state = ConfirmationTimingState.Empty;
            return;
        }

        _confirmationDepth++;
        __state = new ConfirmationTimingState(owner, Stopwatch.GetTimestamp());

        active._log.LogInfo(
            $"[BF-PLANT-PERF] CONFIRM_BEGIN owner={FormatUnityObject(owner)} depth={_confirmationDepth}");
    }

    private static void ConfirmationPostfix(ConfirmationTimingState __state)
    {
        CompleteConfirmation(__state, exception: null);
    }

    private static Exception? ConfirmationFinalizer(Exception? __exception, ConfirmationTimingState __state)
    {
        CompleteConfirmation(__state, __exception);
        return __exception;
    }

    private static void CompleteConfirmation(ConfirmationTimingState state, Exception? exception)
    {
        if (!state.Active || state.Completed)
        {
            return;
        }

        state.Completed = true;
        double durationMilliseconds = GetElapsedMilliseconds(state.StartedAt);
        _confirmationDepth = Math.Max(0, _confirmationDepth - 1);

        _active?._log.LogInfo(
            $"[BF-PLANT-PERF] CONFIRM_END owner={FormatUnityObject(state.Owner)} " +
            $"durationMs={durationMilliseconds.ToString("0.###", CultureInfo.InvariantCulture)} " +
            $"exception={(exception == null ? "none" : Sanitize(exception.GetType().Name))}");
    }

    private static void StepPrefix(MethodBase __originalMethod, out StepTimingState __state)
    {
        __state = _confirmationDepth > 0
            ? new StepTimingState(__originalMethod, Stopwatch.GetTimestamp())
            : StepTimingState.Empty;
    }

    private static void StepPostfix(StepTimingState __state)
    {
        CompleteStep(__state, exception: null);
    }

    private static Exception? StepFinalizer(Exception? __exception, StepTimingState __state)
    {
        CompleteStep(__state, __exception);
        return __exception;
    }

    private static void CompleteStep(StepTimingState state, Exception? exception)
    {
        if (!state.Active || state.Completed)
        {
            return;
        }

        state.Completed = true;
        double durationMilliseconds = GetElapsedMilliseconds(state.StartedAt);

        _active?._log.LogInfo(
            $"[BF-PLANT-PERF] STEP method={FormatMethod(state.Method)} " +
            $"durationMs={durationMilliseconds.ToString("0.###", CultureInfo.InvariantCulture)} " +
            $"slow={(durationMilliseconds >= SlowStepThresholdMilliseconds ? "true" : "false")} " +
            $"exception={(exception == null ? "none" : Sanitize(exception.GetType().Name))}");
    }

    private bool TryResolveTwoOwnerPlantingConfirmation(object button, out object? owner)
    {
        owner = ReadMemberValue(button, "playerFarming");
        if (!IsUnityObjectAlive(owner) || _selectorOverlaysField?.GetValue(null) is not IList overlays)
        {
            return false;
        }

        int ownerId = GetObjectId(owner!);
        bool ownerHasSelector = false;
        var activeOwners = new HashSet<int>();

        for (int index = 0; index < overlays.Count; index++)
        {
            object? selector = overlays[index];
            if (selector == null || !IsSelectorActive(selector))
            {
                continue;
            }

            string context = ReadSelectorContext(selector);
            if (!IsPlantingContext(context))
            {
                continue;
            }

            object? selectorOwner = _selectorOwnerField?.GetValue(selector);
            if (!IsUnityObjectAlive(selectorOwner))
            {
                continue;
            }

            int selectorOwnerId = GetObjectId(selectorOwner!);
            activeOwners.Add(selectorOwnerId);
            ownerHasSelector |= selectorOwnerId == ownerId;
        }

        return ownerHasSelector && activeOwners.Count >= 2;
    }

    private bool IsSelectorActive(object selector)
    {
        try
        {
            if (!IsUnityObjectAlive(selector))
            {
                return false;
            }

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

            object? value = ReadMemberValue(parameters, "Context");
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

    private static object? ReadMemberValue(object instance, string memberName)
    {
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

        return $"{Sanitize(instance.GetType().FullName)}:{Sanitize(unityObject.name)}#" +
            unityObject.GetInstanceID().ToString(CultureInfo.InvariantCulture);
    }

    private static string FormatMethod(MethodBase? method)
    {
        if (method == null)
        {
            return "<unknown>";
        }

        return $"{Sanitize(method.DeclaringType?.FullName)}.{Sanitize(method.Name)}/" +
            method.GetParameters().Length.ToString(CultureInfo.InvariantCulture);
    }

    private static double GetElapsedMilliseconds(long startedAt)
    {
        return (Stopwatch.GetTimestamp() - startedAt) * 1000.0 / Stopwatch.Frequency;
    }

    private static string Sanitize(string? value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? "<empty>"
            : value.Replace('\r', ' ').Replace('\n', ' ').Replace('|', '/');
    }

    private sealed class ConfirmationTimingState
    {
        internal static readonly ConfirmationTimingState Empty = new(null, 0, active: false);

        internal ConfirmationTimingState(object? owner, long startedAt, bool active = true)
        {
            Owner = owner;
            StartedAt = startedAt;
            Active = active;
        }

        internal object? Owner { get; }
        internal long StartedAt { get; }
        internal bool Active { get; }
        internal bool Completed { get; set; }
    }

    private sealed class StepTimingState
    {
        internal static readonly StepTimingState Empty = new(null, 0, active: false);

        internal StepTimingState(MethodBase? method, long startedAt, bool active = true)
        {
            Method = method;
            StartedAt = startedAt;
            Active = active;
        }

        internal MethodBase? Method { get; }
        internal long StartedAt { get; }
        internal bool Active { get; }
        internal bool Completed { get; set; }
    }
}
