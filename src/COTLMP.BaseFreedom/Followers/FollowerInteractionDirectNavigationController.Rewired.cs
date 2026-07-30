using System;
using System.Globalization;
using System.Reflection;

namespace COTLMP.BaseFreedom.Followers;

internal sealed partial class FollowerInteractionDirectNavigationController
{
    private bool _duplicateInputChannelLogged;

    private void RefreshInputCandidates(OwnerNavigationState state)
    {
        state.OwnerPlayerId = ConvertToInt32(
            ReadMemberValue(state.Owner, "playerID"),
            -1);
        state.AssignedRewiredPlayer = NormalizeRewiredPlayer(
            ReadMemberValue(state.Owner, "rewiredPlayer"));
        state.IndexedRewiredPlayer = ResolveIndexedRewiredPlayer(state.OwnerPlayerId);
    }

    private bool ResolveDistinctInputChannels()
    {
        if (_sessionBuffer.Count < 2)
        {
            return false;
        }

        OwnerNavigationState first = _states[_sessionBuffer[0].WheelId];
        OwnerNavigationState second = _states[_sessionBuffer[1].WheelId];

        if (TryApplyInputPair(
                first,
                first.AssignedRewiredPlayer,
                "owner-field",
                second,
                second.AssignedRewiredPlayer,
                "owner-field") ||
            TryApplyInputPair(
                first,
                first.AssignedRewiredPlayer,
                "owner-field",
                second,
                second.IndexedRewiredPlayer,
                "playerID") ||
            TryApplyInputPair(
                first,
                first.IndexedRewiredPlayer,
                "playerID",
                second,
                second.AssignedRewiredPlayer,
                "owner-field") ||
            TryApplyInputPair(
                first,
                first.IndexedRewiredPlayer,
                "playerID",
                second,
                second.IndexedRewiredPlayer,
                "playerID"))
        {
            _duplicateInputChannelLogged = false;
            return true;
        }

        first.RewiredPlayer = null;
        second.RewiredPlayer = null;

        if (!_duplicateInputChannelLogged)
        {
            _duplicateInputChannelLogged = true;
            _log.LogWarning(
                "[BF-FOLLOWER-DIRECT-NAV] INPUT_CHANNEL_CONFLICT " +
                "firstOwner=" + FormatUnityObject(first.Owner) +
                " firstPlayerID=" + first.OwnerPlayerId.ToString(CultureInfo.InvariantCulture) +
                " firstAssigned=" + FormatRewiredPlayer(first.AssignedRewiredPlayer) +
                " firstIndexed=" + FormatRewiredPlayer(first.IndexedRewiredPlayer) +
                " secondOwner=" + FormatUnityObject(second.Owner) +
                " secondPlayerID=" + second.OwnerPlayerId.ToString(CultureInfo.InvariantCulture) +
                " secondAssigned=" + FormatRewiredPlayer(second.AssignedRewiredPlayer) +
                " secondIndexed=" + FormatRewiredPlayer(second.IndexedRewiredPlayer) +
                " behavior=both-radial-inputs-suspended");
        }

        return false;
    }

    private bool TryApplyInputPair(
        OwnerNavigationState first,
        object? firstPlayer,
        string firstSource,
        OwnerNavigationState second,
        object? secondPlayer,
        string secondSource)
    {
        if (!IsValidRewiredPlayer(firstPlayer) ||
            !IsValidRewiredPlayer(secondPlayer) ||
            SameRewiredPlayer(firstPlayer, secondPlayer))
        {
            return false;
        }

        ApplyInputChannel(first, firstPlayer!, firstSource);
        ApplyInputChannel(second, secondPlayer!, secondSource);
        return true;
    }

    private void ApplyInputChannel(
        OwnerNavigationState state,
        object rewiredPlayer,
        string source)
    {
        bool changed = !SameRewiredPlayer(state.RewiredPlayer, rewiredPlayer) ||
            !string.Equals(state.InputSource, source, StringComparison.Ordinal);

        state.RewiredPlayer = rewiredPlayer;
        state.InputSource = source;

        if (!changed && state.InputChannelLogged)
        {
            return;
        }

        state.InputChannelLogged = true;
        state.InputFailureLogged = false;

        _log.LogInfo(
            "[BF-FOLLOWER-DIRECT-NAV] INPUT_OWNER_BOUND owner=" +
            FormatUnityObject(state.Owner) +
            " wheelId=" + state.WheelId.ToString(CultureInfo.InvariantCulture) +
            " playerID=" + state.OwnerPlayerId.ToString(CultureInfo.InvariantCulture) +
            " rewired=" + FormatRewiredPlayer(rewiredPlayer) +
            " source=" + source +
            " assigned=" + FormatRewiredPlayer(state.AssignedRewiredPlayer) +
            " indexed=" + FormatRewiredPlayer(state.IndexedRewiredPlayer));
    }

    private object? ResolveIndexedRewiredPlayer(int playerId)
    {
        if (playerId < 0 || _rewiredGetPlayerMethod == null)
        {
            return null;
        }

        try
        {
            object? value = _rewiredGetPlayerMethod.Invoke(null, new object[] { playerId });
            return NormalizeRewiredPlayer(value);
        }
        catch
        {
            return null;
        }
    }

    private object? NormalizeRewiredPlayer(object? value)
    {
        return value != null && _rewiredPlayerType?.IsInstanceOfType(value) == true
            ? value
            : null;
    }

    private bool IsValidRewiredPlayer(object? value)
    {
        return NormalizeRewiredPlayer(value) != null;
    }

    private static bool SameRewiredPlayer(object? left, object? right)
    {
        if (left == null || right == null)
        {
            return false;
        }

        if (ReferenceEquals(left, right))
        {
            return true;
        }

        int leftId = GetRewiredPlayerId(left);
        int rightId = GetRewiredPlayerId(right);
        return leftId >= 0 && rightId >= 0 && leftId == rightId;
    }

    private static int GetRewiredPlayerId(object? rewiredPlayer)
    {
        return ConvertToInt32(
            ReadMemberValue(rewiredPlayer, "id"),
            -1);
    }

    private static string FormatRewiredPlayer(object? rewiredPlayer)
    {
        if (rewiredPlayer == null)
        {
            return "<null>";
        }

        return Sanitize(rewiredPlayer.GetType().FullName) +
            "#" + GetRewiredPlayerId(rewiredPlayer).ToString(CultureInfo.InvariantCulture);
    }

    private bool InvokeRewiredBoolean(
        MethodInfo? method,
        OwnerNavigationState state,
        int actionId)
    {
        if (method == null || state.RewiredPlayer == null)
        {
            return false;
        }

        try
        {
            state.RewiredActionArguments[0] = actionId;
            return method.Invoke(state.RewiredPlayer, state.RewiredActionArguments) is true;
        }
        catch (Exception exception)
        {
            LogOwnerInputFailureOnce(state, exception);
            return false;
        }
    }

    private float InvokeRewiredFloat(
        MethodInfo? method,
        OwnerNavigationState state,
        int actionId)
    {
        if (method == null || state.RewiredPlayer == null)
        {
            return 0.0f;
        }

        try
        {
            state.RewiredActionArguments[0] = actionId;
            object? value = method.Invoke(state.RewiredPlayer, state.RewiredActionArguments);
            return value == null
                ? 0.0f
                : Convert.ToSingle(value, CultureInfo.InvariantCulture);
        }
        catch (Exception exception)
        {
            LogOwnerInputFailureOnce(state, exception);
            return 0.0f;
        }
    }

    private void LogOwnerInputFailureOnce(
        OwnerNavigationState state,
        Exception exception)
    {
        if (state.InputFailureLogged)
        {
            return;
        }

        state.InputFailureLogged = true;
        _log.LogWarning(
            "[BF-FOLLOWER-DIRECT-NAV] OWNER_INPUT_FAILED owner=" +
            FormatUnityObject(state.Owner) +
            " rewired=" + FormatRewiredPlayer(state.RewiredPlayer) +
            " error=" + Sanitize(Unwrap(exception).Message) +
            " behavior=this-owner-input-suspended");
    }
}
