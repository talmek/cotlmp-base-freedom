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
    private void CollectSessions(object concurrencyController)
    {
        _sessionBuffer.Clear();
        object? sessions = _activeSessionsField?.GetValue(concurrencyController);
        if (sessions is not IEnumerable values)
        {
            return;
        }

        foreach (object? boxedSession in values)
        {
            if (boxedSession == null ||
                !TryReadSessionSnapshot(boxedSession, out SessionSnapshot session) ||
                !IsUnityObjectAlive(session.Owner) ||
                !IsUnityObjectAlive(session.Wheel))
            {
                continue;
            }

            if (session.Wheel is Component wheelComponent &&
                !wheelComponent.gameObject.activeInHierarchy)
            {
                continue;
            }

            _sessionBuffer.Add(session);
            if (_sessionBuffer.Count >= 2)
            {
                break;
            }
        }
    }

    private static bool TryReadSessionSnapshot(
        object boxedSession,
        out SessionSnapshot session)
    {
        object? sessionValue = ReadMemberValue(boxedSession, "Session");
        object? owner = ReadMemberValue(boxedSession, "Owner");
        object? wheel = ReadMemberValue(boxedSession, "Wheel");

        if (sessionValue == null || owner == null || wheel == null)
        {
            session = default;
            return false;
        }

        int ownerId = ConvertToInt32(
            ReadMemberValue(boxedSession, "OwnerId"),
            GetObjectId(owner));
        int wheelId = ConvertToInt32(
            ReadMemberValue(boxedSession, "WheelId"),
            GetObjectId(wheel));

        session = new SessionSnapshot(
            sessionValue,
            owner,
            wheel,
            ownerId,
            wheelId);
        return wheelId != 0 && ownerId != 0;
    }

    private OwnerNavigationState GetOrCreateState(SessionSnapshot session)
    {
        if (_states.TryGetValue(session.WheelId, out OwnerNavigationState? state))
        {
            state.Session = session.Session;
            state.Owner = session.Owner;
            state.OwnerId = session.OwnerId;
            state.Wheel = session.Wheel;
            state.InputArguments[0] = session.Owner;
            return state;
        }

        state = new OwnerNavigationState(session);
        _states.Add(session.WheelId, state);
        _log.LogInfo(
            "[BF-FOLLOWER-DIRECT-NAV] OWNER_REGISTERED wheelId=" +
            session.WheelId.ToString(CultureInfo.InvariantCulture) +
            " owner=" + FormatUnityObject(session.Owner));
        return state;
    }

    private void RefreshButtons(
        OwnerNavigationState state,
        SessionSnapshot session)
    {
        List<object> discovered = state.DiscoveredButtons;
        discovered.Clear();

        object? wheelItems = ReadMemberValue(session.Wheel, "_wheelItems");
        if (wheelItems is IEnumerable items)
        {
            foreach (object? item in items)
            {
                if (item == null ||
                    !IsWheelItemConfigured(item) ||
                    !TryResolveButton(item, out object? button) ||
                    button == null ||
                    !IsSelectableActive(button) ||
                    !IsSelectableInteractable(button))
                {
                    continue;
                }

                SetSelectableOwner(button, session.Owner);
                PreventMouseSelection(state, button);
                discovered.Add(button);
            }
        }

        bool changed = !SameButtonSequence(state.Buttons, discovered);
        if (!changed)
        {
            if (state.SelectedButton == null && state.Buttons.Count > 0)
            {
                SelectButton(state, 0);
            }
            return;
        }

        object? previousSelection = state.SelectedButton;
        int previousIndex = previousSelection == null
            ? -1
            : IndexOfSameObject(discovered, previousSelection);

        state.Buttons.Clear();
        state.Buttons.AddRange(discovered);

        if (state.Buttons.Count == 0)
        {
            state.SelectedIndex = -1;
            state.SelectedButton = null;
            if (!state.WaitingForButtonsLogged)
            {
                state.WaitingForButtonsLogged = true;
                _log.LogInfo(
                    "[BF-FOLLOWER-DIRECT-NAV] WAIT_ITEMS wheelId=" +
                    state.WheelId.ToString(CultureInfo.InvariantCulture) +
                    " owner=" + FormatUnityObject(state.Owner) +
                    " behavior=owner-input-suspended");
            }
            return;
        }

        state.WaitingForButtonsLogged = false;
        SelectButton(state, previousIndex >= 0 ? previousIndex : 0);

        _log.LogInfo(
            "[BF-FOLLOWER-DIRECT-NAV] ITEMS_READY wheelId=" +
            state.WheelId.ToString(CultureInfo.InvariantCulture) +
            " owner=" + FormatUnityObject(state.Owner) +
            " configured=" +
            state.Buttons.Count.ToString(CultureInfo.InvariantCulture));
    }

    private void ProcessOwnerInput(
        OwnerNavigationState state,
        object navigator,
        float deltaTime)
    {
        state.ButtonDelay = Math.Max(0.0f, state.ButtonDelay - deltaTime);
        state.SelectionDelay = Math.Max(0.0f, state.SelectionDelay - deltaTime);

        if (state.Buttons.Count == 0 || state.SelectedButton == null)
        {
            return;
        }

        bool accept = InvokeRewiredBoolean(
            _rewiredGetButtonDownMethod,
            state,
            AcceptActionId);
        bool cancel = InvokeRewiredBoolean(
            _rewiredGetButtonDownMethod,
            state,
            CancelActionId);

        if (accept && state.ButtonDelay <= 0.0f)
        {
            Confirm(state, navigator);
            state.ButtonDelay = ButtonDelay;
            return;
        }

        if (cancel && state.ButtonDelay <= 0.0f)
        {
            Cancel(state, navigator);
            state.ButtonDelay = ButtonDelay;
            return;
        }

        float horizontal = InvokeRewiredFloat(
            _rewiredGetAxisMethod,
            state,
            HorizontalActionId);
        float vertical = InvokeRewiredFloat(
            _rewiredGetAxisMethod,
            state,
            VerticalActionId);
        bool neutral = Math.Abs(horizontal) < AxisThreshold &&
            Math.Abs(vertical) < AxisThreshold;

        if (neutral)
        {
            state.AxisHeld = false;
            state.RepeatCount = 0;
            state.SelectionDelay = 0.0f;
            return;
        }

        if (state.AxisHeld && state.SelectionDelay > 0.0f)
        {
            return;
        }

        Navigate(state, horizontal, vertical);
        state.AxisHeld = true;
        state.SelectionDelay = state.RepeatCount == 0
            ? InitialRepeatDelay
            : RepeatDelay;
        state.RepeatCount++;
    }

    private void Navigate(
        OwnerNavigationState state,
        float horizontal,
        float vertical)
    {
        object? current = state.SelectedButton;
        if (current == null)
        {
            return;
        }

        string methodName;
        Vector2 direction;
        if (Math.Abs(horizontal) >= Math.Abs(vertical))
        {
            methodName = horizontal >= 0.0f
                ? "TryNavigateRight"
                : "TryNavigateLeft";
            direction = new Vector2(horizontal >= 0.0f ? 1.0f : -1.0f, 0.0f);
        }
        else
        {
            methodName = vertical >= 0.0f
                ? "TryNavigateUp"
                : "TryNavigateDown";
            direction = new Vector2(0.0f, vertical >= 0.0f ? 1.0f : -1.0f);
        }

        object? candidate = InvokeNoArgument(current, methodName);
        int nextIndex = candidate == null
            ? -1
            : IndexOfSameObject(state.Buttons, candidate);

        if (nextIndex < 0)
        {
            nextIndex = FindDirectionalButtonIndex(
                state.Buttons,
                state.SelectedIndex,
                direction);
        }

        if (nextIndex < 0 || nextIndex == state.SelectedIndex)
        {
            return;
        }

        SelectButton(state, nextIndex);
        _log.LogInfo(
            "[BF-FOLLOWER-DIRECT-NAV] SELECT owner=" +
            FormatUnityObject(state.Owner) +
            " wheelId=" + state.WheelId.ToString(CultureInfo.InvariantCulture) +
            " rewired=" + FormatRewiredPlayer(state.RewiredPlayer) +
            " index=" + nextIndex.ToString(CultureInfo.InvariantCulture) +
            " horizontal=" + horizontal.ToString("0.###", CultureInfo.InvariantCulture) +
            " vertical=" + vertical.ToString("0.###", CultureInfo.InvariantCulture));
    }

    private void Confirm(
        OwnerNavigationState state,
        object navigator)
    {
        object? button = state.SelectedButton;
        if (button == null)
        {
            return;
        }

        SetSelectableOwner(button, state.Owner);
        SetNavigatorOwnerDirect(navigator, state.Owner);
        _navigatorCurrentSelectableField?.SetValue(navigator, button);
        _currentNavigationSessionField?.SetValue(null, state.Session);

        try
        {
            InvokeNoArgument(button, "TryPerformConfirmAction");
            _log.LogInfo(
                "[BF-FOLLOWER-DIRECT-NAV] CONFIRM owner=" +
                FormatUnityObject(state.Owner) +
                " wheelId=" +
                state.WheelId.ToString(CultureInfo.InvariantCulture) +
                " index=" +
                state.SelectedIndex.ToString(CultureInfo.InvariantCulture));
        }
        catch (Exception exception)
        {
            _log.LogWarning(
                "[BF-FOLLOWER-DIRECT-NAV] CONFIRM_FAILED owner=" +
                FormatUnityObject(state.Owner) +
                " error=" + Sanitize(Unwrap(exception).Message));
        }
        finally
        {
            _currentNavigationSessionField?.SetValue(null, null);
            _navigatorCurrentSelectableField?.SetValue(navigator, null);
            SetNavigatorOwnerDirect(navigator, null);
        }
    }

    private void Cancel(
        OwnerNavigationState state,
        object navigator)
    {
        SetNavigatorOwnerDirect(navigator, state.Owner);
        _currentNavigationSessionField?.SetValue(null, state.Session);

        try
        {
            MethodInfo? cancel = FindMethodInHierarchy(
                state.Wheel.GetType(),
                "OnCancelButtonInput",
                0);
            cancel?.Invoke(state.Wheel, null);

            _log.LogInfo(
                "[BF-FOLLOWER-DIRECT-NAV] CANCEL owner=" +
                FormatUnityObject(state.Owner) +
                " wheelId=" +
                state.WheelId.ToString(CultureInfo.InvariantCulture));
        }
        catch (Exception exception)
        {
            _log.LogWarning(
                "[BF-FOLLOWER-DIRECT-NAV] CANCEL_FAILED owner=" +
                FormatUnityObject(state.Owner) +
                " error=" + Sanitize(Unwrap(exception).Message));
        }
        finally
        {
            _currentNavigationSessionField?.SetValue(null, null);
            _navigatorCurrentSelectableField?.SetValue(navigator, null);
            SetNavigatorOwnerDirect(navigator, null);
        }
    }
}
