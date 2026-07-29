using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace COTLMP.BaseFreedom.Planting;

internal sealed class IndependentPlantingLayoutController : IDisposable
{
    private const string SelectorTypeName = "Lamb.UI.UIItemSelectorOverlayController";
    private const float HorizontalMargin = 24.0f;
    private const float CanvasEdgeMargin = 16.0f;
    private const float MinimumLaneFraction = 0.20f;

    private static readonly BindingFlags InstanceFlags =
        BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

    private static readonly BindingFlags StaticFlags =
        BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

    private readonly ManualLogSource _log;
    private readonly PluginConfig _config;
    private readonly List<SelectorLayoutSnapshot> _selectors = new(4);

    private Type? _selectorType;
    private FieldInfo? _selectorOverlaysField;
    private FieldInfo? _selectorOwnerField;
    private FieldInfo? _selectorParamsField;
    private FieldInfo? _selectorRectTransformField;
    private FieldInfo? _canvasRectField;
    private PropertyInfo? _selectorIsHidingProperty;
    private bool _started;
    private string _lastLayoutKey = string.Empty;

    internal IndependentPlantingLayoutController(ManualLogSource log, PluginConfig config)
    {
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
        if (_selectorType == null)
        {
            _log.LogWarning(
                "[BF-PLANT-LAYOUT] UIItemSelectorOverlayController não encontrado. " +
                "O posicionamento original será preservado.");
            return;
        }

        _selectorOverlaysField = _selectorType.GetField("SelectorOverlays", StaticFlags);
        _selectorOwnerField = _selectorType.GetField("playerFarming", InstanceFlags);
        _selectorParamsField = _selectorType.GetField("_params", InstanceFlags);
        _selectorRectTransformField = _selectorType.GetField("_itemSelectorRectTransform", InstanceFlags);
        _canvasRectField = _selectorType.GetField("canvasRect", InstanceFlags);
        _selectorIsHidingProperty = FindPropertyInHierarchy(_selectorType, "IsHiding");

        if (_selectorOverlaysField == null ||
            _selectorOwnerField == null ||
            _selectorParamsField == null ||
            _selectorRectTransformField == null ||
            _canvasRectField == null ||
            _selectorIsHidingProperty == null)
        {
            _log.LogWarning(
                "[BF-PLANT-LAYOUT] O contrato refletido do layout mudou. " +
                "O posicionamento original será preservado.");
            return;
        }

        _started = true;
        _log.LogInfo(
            "[BF-PLANT-LAYOUT] STARTED mode=two-owner-side-lanes fallback=original-position");
    }

    internal void Tick()
    {
        if (!_started || !_config.IndependentPlantingEnabled.Value)
        {
            return;
        }

        CollectActiveSelectors();
        if (_selectors.Count < 2)
        {
            _lastLayoutKey = string.Empty;
            return;
        }

        _selectors.Sort(CompareSelectors);
        ApplyTwoOwnerLayout(_selectors[0], _selectors[1]);
    }

    public void Dispose()
    {
        _selectors.Clear();
        _lastLayoutKey = string.Empty;
        _started = false;
        _log.LogInfo("[BF-PLANT-LAYOUT] STOPPED");
    }

    private void CollectActiveSelectors()
    {
        _selectors.Clear();

        if (_selectorOverlaysField?.GetValue(null) is not IList overlays)
        {
            return;
        }

        for (int index = 0; index < overlays.Count; index++)
        {
            object? selector = overlays[index];
            if (selector == null || !IsSelectorActive(selector))
            {
                continue;
            }

            object? owner = _selectorOwnerField?.GetValue(selector);
            object? rectTransform = _selectorRectTransformField?.GetValue(selector);
            object? canvasRect = _canvasRectField?.GetValue(selector);
            if (!IsUnityObjectAlive(owner) ||
                !IsUnityObjectAlive(rectTransform) ||
                !IsUnityObjectAlive(canvasRect))
            {
                continue;
            }

            string context = ReadSelectorContext(selector);
            if (!IsPlantingContext(context))
            {
                continue;
            }

            _selectors.Add(new SelectorLayoutSnapshot(
                selector,
                GetObjectId(selector),
                owner!,
                GetObjectId(owner!),
                ReadOwnerIsLamb(owner!),
                rectTransform!,
                canvasRect!,
                context));
        }
    }

    private void ApplyTwoOwnerLayout(
        SelectorLayoutSnapshot first,
        SelectorLayoutSnapshot second)
    {
        if (!TryReadRectWidth(first.CanvasRect, out float canvasWidth) ||
            !TryReadRectWidth(first.RectTransform, out float firstWidth) ||
            !TryReadRectWidth(second.RectTransform, out float secondWidth) ||
            !TryReadAnchoredPosition(first.RectTransform, out Vector2 firstPosition) ||
            !TryReadAnchoredPosition(second.RectTransform, out Vector2 secondPosition))
        {
            return;
        }

        float selectorWidth = Math.Max(firstWidth, secondWidth);
        float desiredLane = Math.Max(
            selectorWidth * 0.5f + HorizontalMargin,
            canvasWidth * MinimumLaneFraction);
        float maximumLane = Math.Max(
            0.0f,
            canvasWidth * 0.5f - selectorWidth * 0.5f - CanvasEdgeMargin);
        float lane = Math.Min(desiredLane, maximumLane);

        if (lane <= 0.0f)
        {
            return;
        }

        Vector2 firstTarget = new(-lane, firstPosition.y);
        Vector2 secondTarget = new(lane, secondPosition.y);

        TryWriteAnchoredPosition(first.RectTransform, firstTarget);
        TryWriteAnchoredPosition(second.RectTransform, secondTarget);

        string layoutKey = string.Concat(
            first.SelectorId.ToString(CultureInfo.InvariantCulture),
            ":",
            second.SelectorId.ToString(CultureInfo.InvariantCulture),
            ":",
            lane.ToString("0.###", CultureInfo.InvariantCulture));

        if (!string.Equals(layoutKey, _lastLayoutKey, StringComparison.Ordinal))
        {
            _lastLayoutKey = layoutKey;
            _log.LogInfo(
                $"[BF-PLANT-LAYOUT] APPLIED firstOwner={FormatUnityObject(first.Owner)} " +
                $"secondOwner={FormatUnityObject(second.Owner)} lane={lane.ToString("0.###", CultureInfo.InvariantCulture)} " +
                $"canvasWidth={canvasWidth.ToString("0.###", CultureInfo.InvariantCulture)} " +
                $"selectorWidth={selectorWidth.ToString("0.###", CultureInfo.InvariantCulture)}");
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

            FieldInfo? field = parameters.GetType().GetField("Context", InstanceFlags);
            PropertyInfo? property = parameters.GetType().GetProperty("Context", InstanceFlags);
            return (field?.GetValue(parameters) ?? property?.GetValue(parameters))?.ToString() ?? string.Empty;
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

    private static bool ReadOwnerIsLamb(object owner)
    {
        try
        {
            PropertyInfo? property = FindPropertyInHierarchy(owner.GetType(), "isLamb");
            if (property?.GetValue(owner) is bool propertyValue)
            {
                return propertyValue;
            }

            FieldInfo? field = FindFieldInHierarchy(owner.GetType(), "isLamb");
            return field?.GetValue(owner) is bool fieldValue && fieldValue;
        }
        catch
        {
            return false;
        }
    }

    private static int CompareSelectors(SelectorLayoutSnapshot left, SelectorLayoutSnapshot right)
    {
        if (left.IsLamb != right.IsLamb)
        {
            return left.IsLamb ? -1 : 1;
        }

        return left.OwnerId.CompareTo(right.OwnerId);
    }

    private static bool TryReadAnchoredPosition(object rectTransform, out Vector2 value)
    {
        value = default;

        try
        {
            PropertyInfo? property = rectTransform.GetType().GetProperty("anchoredPosition", InstanceFlags);
            if (property?.GetValue(rectTransform) is Vector2 position)
            {
                value = position;
                return true;
            }
        }
        catch
        {
        }

        return false;
    }

    private static bool TryWriteAnchoredPosition(object rectTransform, Vector2 value)
    {
        try
        {
            PropertyInfo? property = rectTransform.GetType().GetProperty("anchoredPosition", InstanceFlags);
            if (property?.CanWrite != true)
            {
                return false;
            }

            property.SetValue(rectTransform, value);
            return true;
        }
        catch
        {
            return false;
        }
    }

    private static bool TryReadRectWidth(object rectTransform, out float width)
    {
        width = 0.0f;

        try
        {
            PropertyInfo? rectProperty = rectTransform.GetType().GetProperty("rect", InstanceFlags);
            object? rect = rectProperty?.GetValue(rectTransform);
            if (rect == null)
            {
                return false;
            }

            PropertyInfo? widthProperty = rect.GetType().GetProperty("width", InstanceFlags);
            FieldInfo? widthField = rect.GetType().GetField("width", InstanceFlags);
            object? rawValue = widthProperty?.GetValue(rect) ?? widthField?.GetValue(rect);
            if (rawValue == null)
            {
                return false;
            }

            width = Convert.ToSingle(rawValue, CultureInfo.InvariantCulture);
            return width > 0.0f;
        }
        catch
        {
            return false;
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

    private readonly struct SelectorLayoutSnapshot
    {
        internal SelectorLayoutSnapshot(
            object selector,
            int selectorId,
            object owner,
            int ownerId,
            bool isLamb,
            object rectTransform,
            object canvasRect,
            string context)
        {
            Selector = selector;
            SelectorId = selectorId;
            Owner = owner;
            OwnerId = ownerId;
            IsLamb = isLamb;
            RectTransform = rectTransform;
            CanvasRect = canvasRect;
            Context = context;
        }

        internal object Selector { get; }
        internal int SelectorId { get; }
        internal object Owner { get; }
        internal int OwnerId { get; }
        internal bool IsLamb { get; }
        internal object RectTransform { get; }
        internal object CanvasRect { get; }
        internal string Context { get; }
    }
}
