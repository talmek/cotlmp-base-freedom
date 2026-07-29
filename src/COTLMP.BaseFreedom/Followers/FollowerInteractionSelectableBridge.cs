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

internal static class FollowerInteractionSelectableBridge
{
    private static readonly BindingFlags InstanceFlags =
        BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

    private static readonly BindingFlags StaticFlags =
        BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

    private static readonly HashSet<string> ReportedBindings = new(StringComparer.Ordinal);
    private static readonly HashSet<int> ReportedFailures = new();

    private static ManualLogSource? _log;
    private static Type? _selectableType;

    internal static void Install(Harmony harmony, ManualLogSource log)
    {
        MethodInfo? target = typeof(FollowerInteractionConcurrencyController).GetMethod(
            "FindDefaultWheelSelectable",
            StaticFlags);

        _selectableType = AccessTools.TypeByName("src.UINavigator.IMMSelectable");
        if (target == null || _selectableType == null)
        {
            log.LogWarning(
                "[BF-FOLLOWER-SELECTABLE] START_FAILED reason=target-or-interface-missing");
            return;
        }

        try
        {
            harmony.Patch(
                target,
                prefix: new HarmonyMethod(
                    typeof(FollowerInteractionSelectableBridge),
                    nameof(Prefix)));

            _log = log;
            log.LogInfo(
                "[BF-FOLLOWER-SELECTABLE] STARTED mode=wheel-item-to-immselectable-bridge");
        }
        catch (Exception exception)
        {
            log.LogWarning(
                "[BF-FOLLOWER-SELECTABLE] START_FAILED error=" +
                Sanitize(Unwrap(exception).Message));
        }
    }

    private static bool Prefix(object __0, ref object? __result)
    {
        object wheel = __0;
        Type? selectableType = _selectableType;
        if (selectableType == null)
        {
            __result = null;
            return false;
        }

        object? wheelItems = ReadMemberValue(wheel, "_wheelItems");
        if (wheelItems is not IEnumerable items)
        {
            LogFailureOnce(wheel, "wheel-items-missing");
            __result = null;
            return false;
        }

        foreach (object? item in items)
        {
            if (item == null || !HasCommandItem(item))
            {
                continue;
            }

            if (TryResolveSelectable(item, selectableType, out object? selectable, out string source))
            {
                __result = selectable;
                LogBindingOnce(item.GetType(), selectable!.GetType(), source);
                return false;
            }
        }

        LogFailureOnce(wheel, "configured-wheel-item-has-no-immselectable");
        __result = null;
        return false;
    }

    private static bool HasCommandItem(object item)
    {
        return ReadMemberValue(item, "CommandItem") != null ||
            ReadMemberValue(item, "_commandItem") != null;
    }

    private static bool TryResolveSelectable(
        object item,
        Type selectableType,
        out object? selectable,
        out string source)
    {
        if (selectableType.IsInstanceOfType(item))
        {
            selectable = item;
            source = "wheel-item";
            return true;
        }

        for (Type? current = item.GetType(); current != null; current = current.BaseType)
        {
            foreach (FieldInfo field in current.GetFields(
                         InstanceFlags | BindingFlags.DeclaredOnly))
            {
                if (field.IsStatic)
                {
                    continue;
                }

                object? value;
                try
                {
                    value = field.GetValue(item);
                }
                catch
                {
                    continue;
                }

                if (TryResolveCandidate(
                        value,
                        selectableType,
                        out selectable,
                        out string candidateSource))
                {
                    source = "field:" + field.Name + "/" + candidateSource;
                    return true;
                }
            }

            foreach (PropertyInfo property in current.GetProperties(
                         InstanceFlags | BindingFlags.DeclaredOnly))
            {
                if (property.GetIndexParameters().Length != 0 ||
                    property.GetMethod == null ||
                    (!selectableType.IsAssignableFrom(property.PropertyType) &&
                     !typeof(Component).IsAssignableFrom(property.PropertyType)))
                {
                    continue;
                }

                object? value;
                try
                {
                    value = property.GetValue(item);
                }
                catch
                {
                    continue;
                }

                if (TryResolveCandidate(
                        value,
                        selectableType,
                        out selectable,
                        out string candidateSource))
                {
                    source = "property:" + property.Name + "/" + candidateSource;
                    return true;
                }
            }
        }

        if (item is Component component &&
            TryFindAssignableComponent(
                component,
                selectableType,
                out selectable))
        {
            source = "component-hierarchy";
            return true;
        }

        selectable = null;
        source = string.Empty;
        return false;
    }

    private static bool TryResolveCandidate(
        object? candidate,
        Type selectableType,
        out object? selectable,
        out string source)
    {
        if (candidate != null && selectableType.IsInstanceOfType(candidate))
        {
            selectable = candidate;
            source = "direct";
            return true;
        }

        if (candidate is Component component &&
            TryFindAssignableComponent(component, selectableType, out selectable))
        {
            source = "component-hierarchy";
            return true;
        }

        selectable = null;
        source = string.Empty;
        return false;
    }

    private static bool TryFindAssignableComponent(
        Component root,
        Type selectableType,
        out object? selectable)
    {
        if (selectableType.IsInstanceOfType(root))
        {
            selectable = root;
            return true;
        }

        try
        {
            MethodInfo? getComponents = root.GetType()
                .GetMethods(InstanceFlags)
                .FirstOrDefault(method =>
                {
                    if (!string.Equals(
                            method.Name,
                            "GetComponentsInChildren",
                            StringComparison.Ordinal) ||
                        method.IsGenericMethod)
                    {
                        return false;
                    }

                    ParameterInfo[] parameters = method.GetParameters();
                    return parameters.Length == 2 &&
                        parameters[0].ParameterType == typeof(Type) &&
                        parameters[1].ParameterType == typeof(bool);
                });

            object? result = getComponents?.Invoke(
                root,
                new object[] { typeof(Component), true });

            if (result is IEnumerable components)
            {
                foreach (object? component in components)
                {
                    if (component != null && selectableType.IsInstanceOfType(component))
                    {
                        selectable = component;
                        return true;
                    }
                }
            }
        }
        catch
        {
        }

        selectable = null;
        return false;
    }

    private static object? ReadMemberValue(object instance, string memberName)
    {
        for (Type? current = instance.GetType(); current != null; current = current.BaseType)
        {
            try
            {
                FieldInfo? field = current.GetField(
                    memberName,
                    InstanceFlags | BindingFlags.DeclaredOnly);
                if (field != null)
                {
                    return field.GetValue(instance);
                }

                PropertyInfo? property = current.GetProperty(
                    memberName,
                    InstanceFlags | BindingFlags.DeclaredOnly);
                if (property != null && property.GetIndexParameters().Length == 0)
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

    private static void LogBindingOnce(
        Type itemType,
        Type selectableType,
        string source)
    {
        string key = itemType.FullName + "|" + selectableType.FullName + "|" + source;
        if (!ReportedBindings.Add(key))
        {
            return;
        }

        _log?.LogInfo(
            "[BF-FOLLOWER-SELECTABLE] BOUND itemType=" +
            Sanitize(itemType.FullName) +
            " selectableType=" + Sanitize(selectableType.FullName) +
            " source=" + Sanitize(source));
    }

    private static void LogFailureOnce(object wheel, string reason)
    {
        int wheelId = wheel is UnityEngine.Object unityObject && unityObject != null
            ? unityObject.GetInstanceID()
            : wheel.GetHashCode();

        if (!ReportedFailures.Add(wheelId))
        {
            return;
        }

        _log?.LogWarning(
            "[BF-FOLLOWER-SELECTABLE] RESOLVE_FAILED wheelId=" +
            wheelId.ToString(CultureInfo.InvariantCulture) +
            " wheelType=" + Sanitize(wheel.GetType().FullName) +
            " reason=" + Sanitize(reason));
    }

    private static Exception Unwrap(Exception exception)
    {
        return exception is TargetInvocationException { InnerException: not null } invocation
            ? invocation.InnerException
            : exception;
    }

    private static string Sanitize(string? value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? "<empty>"
            : value.Replace('\r', ' ').Replace('\n', ' ').Replace('|', '/');
    }
}
