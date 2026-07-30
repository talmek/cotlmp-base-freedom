using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using UnityEngine;

namespace COTLMP.BaseFreedom.Followers;

internal sealed partial class FollowerInteractionDirectNavigationController
{
    private static bool SameButtonSequence(
        IReadOnlyList<object> left,
        IReadOnlyList<object> right)
    {
        if (left.Count != right.Count)
        {
            return false;
        }

        for (int index = 0; index < left.Count; index++)
        {
            if (!SameUnityObject(left[index], right[index]))
            {
                return false;
            }
        }

        return true;
    }

    private static int IndexOfSameObject(
        IReadOnlyList<object> values,
        object target)
    {
        for (int index = 0; index < values.Count; index++)
        {
            if (SameUnityObject(values[index], target))
            {
                return index;
            }
        }

        return -1;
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
            GetObjectId(left) == GetObjectId(right);
    }

    private static bool IsUnityObjectAlive(object? value)
    {
        if (value == null)
        {
            return false;
        }

        return value is not UnityEngine.Object unityObject || unityObject != null;
    }

    private static int GetObjectId(object? value)
    {
        return value is UnityEngine.Object unityObject && unityObject != null
            ? unityObject.GetInstanceID()
            : value?.GetHashCode() ?? 0;
    }

    private static int ConvertToInt32(
        object? value,
        int fallback)
    {
        try
        {
            return value == null
                ? fallback
                : Convert.ToInt32(value, CultureInfo.InvariantCulture);
        }
        catch
        {
            return fallback;
        }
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
                PropertyInfo? property = current.GetProperty(
                    memberName,
                    InstanceFlags | BindingFlags.DeclaredOnly);
                if (property != null && property.GetIndexParameters().Length == 0)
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

                FieldInfo? backingField = current.GetField(
                    "<" + memberName + ">k__BackingField",
                    InstanceFlags | BindingFlags.DeclaredOnly);
                if (backingField != null)
                {
                    return backingField.GetValue(instance);
                }
            }
            catch
            {
                return null;
            }
        }

        return null;
    }

    private static void SetMemberValue(
        object instance,
        string memberName,
        object value)
    {
        for (Type? current = instance.GetType();
             current != null;
             current = current.BaseType)
        {
            try
            {
                PropertyInfo? property = current.GetProperty(
                    memberName,
                    InstanceFlags | BindingFlags.DeclaredOnly);
                if (property?.CanWrite == true)
                {
                    property.SetValue(instance, value);
                    return;
                }

                FieldInfo? field = current.GetField(
                    memberName,
                    InstanceFlags | BindingFlags.DeclaredOnly);
                if (field != null)
                {
                    field.SetValue(instance, value);
                    return;
                }
            }
            catch
            {
                return;
            }
        }
    }

    private static Transform? ResolveTransform(object? value)
    {
        if (value is Component component && component != null)
        {
            return component.transform;
        }

        return ReadMemberValue(value, "transform") as Transform;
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
                InstanceFlags | StaticFlags | BindingFlags.DeclaredOnly);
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
            PropertyInfo? property = current.GetProperty(
                name,
                InstanceFlags | BindingFlags.DeclaredOnly);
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
            PropertyInfo? property = current.GetProperty(
                name,
                StaticFlags | BindingFlags.DeclaredOnly);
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
            MethodInfo? method = current.GetMethods(
                    InstanceFlags | StaticFlags | BindingFlags.DeclaredOnly)
                .FirstOrDefault(candidate =>
                    string.Equals(candidate.Name, name, StringComparison.Ordinal) &&
                    candidate.GetParameters().Length == parameterCount);
            if (method != null)
            {
                return method;
            }
        }

        return null;
    }

    private static Exception Unwrap(Exception exception)
    {
        return exception is TargetInvocationException { InnerException: not null } invocation
            ? invocation.InnerException
            : exception;
    }

    private static string FormatUnityObject(object? value)
    {
        if (!IsUnityObjectAlive(value) || value == null)
        {
            return "<null-or-destroyed>";
        }

        return Sanitize(value.GetType().FullName) + ":" +
            Sanitize((value as UnityEngine.Object)?.name) + "#" +
            GetObjectId(value).ToString(CultureInfo.InvariantCulture);
    }

    private static string Sanitize(string? value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? "<empty>"
            : value.Replace('\r', ' ').Replace('\n', ' ').Replace('|', '/');
    }

    private readonly struct SessionSnapshot
    {
        internal SessionSnapshot(
            object session,
            object owner,
            object wheel,
            int ownerId,
            int wheelId)
        {
            Session = session;
            Owner = owner;
            Wheel = wheel;
            OwnerId = ownerId;
            WheelId = wheelId;
        }

        internal object Session { get; }
        internal object Owner { get; }
        internal object Wheel { get; }
        internal int OwnerId { get; }
        internal int WheelId { get; }
    }

    private sealed class OwnerNavigationState
    {
        internal OwnerNavigationState(SessionSnapshot session)
        {
            Session = session.Session;
            Owner = session.Owner;
            Wheel = session.Wheel;
            OwnerId = session.OwnerId;
            WheelId = session.WheelId;
            InputArguments = new[] { session.Owner };
            RewiredActionArguments = new object[] { 0 };
        }

        internal object Session { get; set; }
        internal object Owner { get; set; }
        internal object Wheel { get; set; }
        internal int OwnerId { get; set; }
        internal int WheelId { get; }
        internal object[] InputArguments { get; }
        internal object[] RewiredActionArguments { get; }
        internal object? AssignedRewiredPlayer { get; set; }
        internal object? IndexedRewiredPlayer { get; set; }
        internal object? RewiredPlayer { get; set; }
        internal int OwnerPlayerId { get; set; } = -1;
        internal string InputSource { get; set; } = string.Empty;
        internal bool InputChannelLogged { get; set; }
        internal bool InputFailureLogged { get; set; }
        internal List<object> Buttons { get; } = new(8);
        internal List<object> DiscoveredButtons { get; } = new(8);
        internal Dictionary<int, bool> MouseSelectionOriginals { get; } = new();
        internal object? SelectedButton { get; set; }
        internal int SelectedIndex { get; set; } = -1;
        internal float SelectionDelay { get; set; }
        internal float ButtonDelay { get; set; }
        internal bool AxisHeld { get; set; }
        internal int RepeatCount { get; set; }
        internal bool WaitingForButtonsLogged { get; set; }
    }
}
