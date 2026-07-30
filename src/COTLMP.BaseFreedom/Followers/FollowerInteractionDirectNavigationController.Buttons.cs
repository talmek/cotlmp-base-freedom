using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace COTLMP.BaseFreedom.Followers;

internal sealed partial class FollowerInteractionDirectNavigationController
{
    private static int FindDirectionalButtonIndex(
        IReadOnlyList<object> buttons,
        int currentIndex,
        Vector2 direction)
    {
        if (currentIndex < 0 || currentIndex >= buttons.Count)
        {
            return buttons.Count > 0 ? 0 : -1;
        }

        Transform? currentTransform = ResolveTransform(buttons[currentIndex]);
        if (currentTransform == null)
        {
            return WrapIndex(
                currentIndex + (direction.x + direction.y >= 0.0f ? 1 : -1),
                buttons.Count);
        }

        Vector3 currentPosition = currentTransform.position;
        int bestIndex = -1;
        double bestScore = double.NegativeInfinity;

        for (int index = 0; index < buttons.Count; index++)
        {
            if (index == currentIndex)
            {
                continue;
            }

            Transform? candidateTransform = ResolveTransform(buttons[index]);
            if (candidateTransform == null)
            {
                continue;
            }

            Vector3 candidatePosition = candidateTransform.position;
            double dx = candidatePosition.x - currentPosition.x;
            double dy = candidatePosition.y - currentPosition.y;
            double distanceSquared = dx * dx + dy * dy;
            if (distanceSquared <= 0.000001)
            {
                continue;
            }

            double dot = dx * direction.x + dy * direction.y;
            if (dot <= 0.0)
            {
                continue;
            }

            double score = dot / Math.Sqrt(distanceSquared) -
                distanceSquared * 0.000001;
            if (score > bestScore)
            {
                bestScore = score;
                bestIndex = index;
            }
        }

        return bestIndex >= 0
            ? bestIndex
            : WrapIndex(
                currentIndex + (direction.x + direction.y >= 0.0f ? 1 : -1),
                buttons.Count);
    }

    private static int WrapIndex(int index, int count)
    {
        if (count <= 0)
        {
            return -1;
        }

        int result = index % count;
        return result < 0 ? result + count : result;
    }

    private static void SelectButton(
        OwnerNavigationState state,
        int newIndex)
    {
        if (newIndex < 0 || newIndex >= state.Buttons.Count)
        {
            return;
        }

        object? previous = state.SelectedButton;
        object next = state.Buttons[newIndex];

        if (previous != null && !SameUnityObject(previous, next))
        {
            InvokeOneArgument(previous, "OnDeselect", null);
            InvokeNoArgument(previous, "SetNormalTransitionState");
        }

        for (int index = 0; index < state.Buttons.Count; index++)
        {
            if (index != newIndex)
            {
                InvokeNoArgument(state.Buttons[index], "SetNormalTransitionState");
            }
        }

        state.SelectedIndex = newIndex;
        state.SelectedButton = next;
        InvokeOneArgument(next, "OnSelect", null);
    }

    private static void ClearVisualSelection(OwnerNavigationState state)
    {
        if (state.SelectedButton != null)
        {
            InvokeOneArgument(state.SelectedButton, "OnDeselect", null);
        }

        for (int index = 0; index < state.Buttons.Count; index++)
        {
            InvokeNoArgument(state.Buttons[index], "SetNormalTransitionState");
        }

        state.SelectedButton = null;
        state.SelectedIndex = -1;
    }

    private void PreventMouseSelection(
        OwnerNavigationState state,
        object button)
    {
        int buttonId = GetObjectId(button);
        if (!state.MouseSelectionOriginals.ContainsKey(buttonId))
        {
            object? original = ReadMemberValue(button, "PreventMouseSelection");
            state.MouseSelectionOriginals[buttonId] = original is true;
        }

        SetMemberValue(button, "PreventMouseSelection", true);
    }

    private static void RestoreMouseSelection(OwnerNavigationState state)
    {
        foreach (object button in state.Buttons)
        {
            int buttonId = GetObjectId(button);
            if (state.MouseSelectionOriginals.TryGetValue(buttonId, out bool original))
            {
                SetMemberValue(button, "PreventMouseSelection", original);
            }
        }

        state.MouseSelectionOriginals.Clear();
    }

    private static bool TryResolveButton(
        object item,
        out object? button)
    {
        Type? buttonType = _active?._mmButtonType;
        if (buttonType == null)
        {
            button = null;
            return false;
        }

        string[] memberNames =
        {
            "_button",
            "Button",
            "button",
            "Selectable",
            "selectable"
        };

        for (int index = 0; index < memberNames.Length; index++)
        {
            object? candidate = ReadMemberValue(item, memberNames[index]);
            if (candidate != null && buttonType.IsInstanceOfType(candidate))
            {
                button = candidate;
                return true;
            }
        }

        button = null;
        return false;
    }

    private static bool IsWheelItemConfigured(object item)
    {
        return ReadMemberValue(item, "CommandItem") != null ||
            ReadMemberValue(item, "_commandItem") != null;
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
            object? value = ReadMemberValue(selectable, "Interactable");
            return value is not bool interactable || interactable;
        }
        catch
        {
            return true;
        }
    }

    private static void SetSelectableOwner(
        object selectable,
        object owner)
    {
        PropertyInfo? property = FindPropertyInHierarchy(
            selectable.GetType(),
            "playerFarming");
        if (property?.CanWrite == true)
        {
            property.SetValue(selectable, owner);
            return;
        }

        FindFieldInHierarchy(
            selectable.GetType(),
            "_playerFarming")?.SetValue(selectable, owner);
    }

    private void SetNavigatorOwnerDirect(
        object navigator,
        object? owner)
    {
        try
        {
            _navigatorOwnerField?.SetValue(navigator, owner);
        }
        catch
        {
        }
    }

    private void SetNavigatorOwnerForStock(
        object navigator,
        object owner)
    {
        if (_navigatorOwnerProperty?.CanWrite == true)
        {
            _navigatorOwnerProperty.SetValue(navigator, owner);
        }
        else
        {
            _navigatorOwnerField?.SetValue(navigator, owner);
        }
    }

    private void RemoveStaleStates()
    {
        _staleWheelIds.Clear();
        foreach (int wheelId in _states.Keys)
        {
            if (!_sessionBuffer.Any(session => session.WheelId == wheelId))
            {
                _staleWheelIds.Add(wheelId);
            }
        }

        for (int index = 0; index < _staleWheelIds.Count; index++)
        {
            int wheelId = _staleWheelIds[index];
            if (_states.TryGetValue(wheelId, out OwnerNavigationState? state))
            {
                RestoreMouseSelection(state);
                ClearVisualSelection(state);
            }
            _states.Remove(wheelId);
        }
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
                    typeof(FollowerInteractionDirectNavigationController),
                    prefixName));
            _patchedMethods.Add(original);
            return true;
        }
        catch (Exception exception)
        {
            _log.LogWarning(
                "[BF-FOLLOWER-DIRECT-NAV] PATCH_FAILED method=" +
                Sanitize(original.DeclaringType?.FullName) + "." +
                Sanitize(original.Name) +
                " error=" + Sanitize(Unwrap(exception).Message));
            return false;
        }
    }

    private static bool InvokeBooleanInput(
        MethodInfo? method,
        object[] arguments)
    {
        try
        {
            return method?.Invoke(_active?._inputUi, arguments) is true;
        }
        catch
        {
            return false;
        }
    }

    private static float InvokeFloatInput(
        MethodInfo? method,
        object[] arguments)
    {
        try
        {
            object? value = method?.Invoke(_active?._inputUi, arguments);
            return value == null
                ? 0.0f
                : Convert.ToSingle(value, CultureInfo.InvariantCulture);
        }
        catch
        {
            return 0.0f;
        }
    }

    private static object? InvokeNoArgument(
        object instance,
        string methodName)
    {
        MethodInfo? method = FindMethodInHierarchy(
            instance.GetType(),
            methodName,
            0);
        return method?.Invoke(instance, null);
    }

    private static object? InvokeOneArgument(
        object instance,
        string methodName,
        object? argument)
    {
        MethodInfo? method = FindMethodInHierarchy(
            instance.GetType(),
            methodName,
            1);
        return method?.Invoke(instance, new[] { argument });
    }
}
