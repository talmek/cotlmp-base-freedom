using System;
using System.Collections;
using System.Globalization;
using System.Reflection;
using BepInEx.Logging;
using COTLMP.BaseFreedom.Followers;
using HarmonyLib;
using UnityEngine;

namespace COTLMP.BaseFreedom.Coop;

/// <summary>
/// Logical identity of a local player. This project targets exactly two players; nothing here
/// should ever be widened to three or four.
/// </summary>
internal enum CoopPlayerSlot
{
    None = 0,
    Player1 = 1,
    Player2 = 2
}

/// <summary>
/// Resolves and tracks the two local players.
///
/// A Unity instance id is not a stable logical identity: the game replaces the player objects on a
/// scene change, so an id captured before a transition names a destroyed object afterwards. The
/// registry therefore keys on the slot and rebinds the underlying object whenever the current one
/// stops being usable, recording the scene generation the binding was made in.
///
/// Slot resolution uses the same naming contract the camera controller already relies on and that
/// the game's own log confirms: the host is "PlayerPrefab(Clone)" and the cooperative player is
/// named with the "COOP PLAYER" prefix.
/// </summary>
internal sealed class CoopPlayerRegistry
{
    private const string PlayerFarmingTypeName = "PlayerFarming";
    private const string MainPlayerObjectName = "PlayerPrefab(Clone)";
    private const string CoopPlayerObjectNamePrefix = "COOP PLAYER";
    private const float RebindIntervalSeconds = 0.5f;
    private const int MaximumFallbackScans = 20;

    private static readonly BindingFlags StaticFlags =
        BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

    private readonly ManualLogSource _log;

    private Type? _playerFarmingType;
    private PropertyInfo? _instanceProperty;
    private FieldInfo? _instanceField;

    private PlayerBinding _player1;
    private PlayerBinding _player2;
    private FieldInfo? _playersListField;
    private bool _playersListResolved;

    /// <summary>Budget for the object-graph fallback, so a missing contract cannot stall forever.</summary>
    private int _scansRemaining = MaximumFallbackScans;

    private float _nextRebindAt;
    private bool _warnedContract;
    private bool _reportedPair;

    internal CoopPlayerRegistry(ManualLogSource log)
    {
        _log = log;
    }

    internal bool IsBound => _playerFarmingType != null;

    internal bool Bind()
    {
        if (_playerFarmingType != null)
        {
            return true;
        }

        _playerFarmingType = AccessTools.TypeByName(PlayerFarmingTypeName);
        if (_playerFarmingType == null)
        {
            if (!_warnedContract)
            {
                _warnedContract = true;
                _log.LogWarning(
                    "[BF-COOP] REGISTRY_UNAVAILABLE reason=player-farming-type-missing " +
                    "behavior=single-player-assumptions");
            }

            return false;
        }

        _instanceProperty = _playerFarmingType.GetProperty("Instance", StaticFlags);
        _instanceField = _playerFarmingType.GetField("Instance", StaticFlags);
        return true;
    }

    internal void Reset(string reason)
    {
        _player1 = default;
        _player2 = default;
        _nextRebindAt = 0.0f;
        _reportedPair = false;

        OperationalLog.Detail(_log, "[BF-COOP] REGISTRY_RESET reason=" + Text.Sanitize(reason));
    }

    /// <summary>
    /// Refreshes both bindings when needed. Called from the plugin's Update at a fixed low rate;
    /// the scan itself only runs when a slot is unbound or its object stopped being usable, so the
    /// steady state is two liveness checks.
    /// </summary>
    internal void Tick()
    {
        if (_playerFarmingType == null)
        {
            return;
        }

        bool player1Usable = IsBindingUsable(_player1);
        bool player2Usable = IsBindingUsable(_player2);

        if (player1Usable && player2Usable)
        {
            return;
        }

        float now = Time.unscaledTime;
        if (now < _nextRebindAt)
        {
            return;
        }

        _nextRebindAt = now + RebindIntervalSeconds;
        Rebind(player1Usable, player2Usable);
    }

    private void Rebind(bool player1Usable, bool player2Usable)
    {
        if (!player1Usable)
        {
            _player1 = default;
        }

        if (!player2Usable)
        {
            _player2 = default;
            _reportedPair = false;
        }

        // The game keeps its own list of live players (PlayerFarming.players), so reading it is a
        // field access over at most two entries. Resources.FindObjectsOfTypeAll walks the entire
        // loaded object graph — assets and inactive objects included — and this method runs twice a
        // second for as long as either slot is missing, which is most of a loading screen and all of
        // the main menu. That scan was a periodic stall, not a one-off cost.
        IList? candidates = ReadPlayerList();
        if (candidates == null)
        {
            // No list contract: fall back to the scan, but only once per rebind interval and only
            // while the contract is genuinely unavailable.
            RebindByScan();
            return;
        }

        for (int index = 0; index < candidates.Count; index++)
        {
            if (candidates[index] is not Component component)
            {
                continue;
            }

            GameObject gameObject = component.gameObject;
            if (gameObject == null || !gameObject.activeInHierarchy)
            {
                continue;
            }

            CoopPlayerSlot slot = ClassifySlot(gameObject.name);
            if (slot == CoopPlayerSlot.None)
            {
                continue;
            }

            if (slot == CoopPlayerSlot.Player1 && !IsBindingUsable(_player1))
            {
                _player1 = new PlayerBinding(component, FollowerSceneGeneration.Current);
            }
            else if (slot == CoopPlayerSlot.Player2 && !IsBindingUsable(_player2))
            {
                _player2 = new PlayerBinding(component, FollowerSceneGeneration.Current);
            }

            if (IsBindingUsable(_player1) && IsBindingUsable(_player2))
            {
                break;
            }
        }

        if (!_reportedPair && IsBindingUsable(_player1) && IsBindingUsable(_player2))
        {
            _reportedPair = true;
            _log.LogInfo(
                "[BF-COOP] PLAYERS_BOUND p1=" + UnityLiveness.Describe(_player1.Player) +
                " p2=" + UnityLiveness.Describe(_player2.Player) +
                " generation=" + FollowerSceneGeneration.Current.ToString(CultureInfo.InvariantCulture));
        }
    }

    /// <summary>
    /// Reads the game's own <c>PlayerFarming.players</c> list. Returns null when the contract is
    /// unavailable, which is the only case that still justifies a scan.
    /// </summary>
    private IList? ReadPlayerList()
    {
        if (_playersListResolved)
        {
            return _playersListField?.GetValue(null) as IList;
        }

        _playersListResolved = true;

        try
        {
            _playersListField = _playerFarmingType?.GetField("players", StaticFlags);
        }
        catch
        {
            _playersListField = null;
        }

        if (_playersListField == null)
        {
            _log.LogWarning(
                "[BF-COOP] PLAYER_LIST_UNAVAILABLE contract=PlayerFarming.players " +
                "behavior=falling-back-to-object-scan");
        }

        return _playersListField?.GetValue(null) as IList;
    }

    /// <summary>
    /// Last-resort binding when the game exposes no player list. Kept behind the same rebind
    /// interval, and behind a scan budget so a build without the contract cannot stall forever.
    /// </summary>
    private void RebindByScan()
    {
        if (_playerFarmingType == null || _scansRemaining <= 0)
        {
            return;
        }

        _scansRemaining--;

        UnityEngine.Object[] candidates;
        try
        {
            candidates = Resources.FindObjectsOfTypeAll(_playerFarmingType);
        }
        catch
        {
            return;
        }

        for (int index = 0; index < candidates.Length; index++)
        {
            if (candidates[index] is not Component component)
            {
                continue;
            }

            GameObject gameObject = component.gameObject;
            if (gameObject == null || !gameObject.activeInHierarchy)
            {
                continue;
            }

            CoopPlayerSlot slot = ClassifySlot(gameObject.name);
            if (slot == CoopPlayerSlot.Player1 && !IsBindingUsable(_player1))
            {
                _player1 = new PlayerBinding(component, FollowerSceneGeneration.Current);
            }
            else if (slot == CoopPlayerSlot.Player2 && !IsBindingUsable(_player2))
            {
                _player2 = new PlayerBinding(component, FollowerSceneGeneration.Current);
            }
        }
    }

    /// <summary>
    /// The host object is named "PlayerPrefab(Clone)" and the cooperative one carries the
    /// "COOP PLAYER" prefix. Anything else is not one of the two local players.
    /// </summary>
    private static CoopPlayerSlot ClassifySlot(string objectName)
    {
        if (string.IsNullOrEmpty(objectName))
        {
            return CoopPlayerSlot.None;
        }

        if (objectName.StartsWith(CoopPlayerObjectNamePrefix, StringComparison.OrdinalIgnoreCase))
        {
            return CoopPlayerSlot.Player2;
        }

        return string.Equals(objectName, MainPlayerObjectName, StringComparison.Ordinal)
            ? CoopPlayerSlot.Player1
            : CoopPlayerSlot.None;
    }

    private static bool IsBindingUsable(PlayerBinding binding)
    {
        return binding.Player != null &&
            UnityLiveness.IsActiveComponent(binding.Player) &&
            FollowerSceneGeneration.IsCurrent(binding.Generation);
    }

    /// <summary>
    /// Logical slot of a player object. Falls back to the name contract when the object is not one
    /// of the two currently bound instances, so a freshly spawned object is classified correctly
    /// before the next rebind tick.
    /// </summary>
    internal CoopPlayerSlot ResolveSlot(object? player)
    {
        if (!UnityLiveness.IsAlive(player))
        {
            return CoopPlayerSlot.None;
        }

        if (UnityLiveness.SameObject(player, _player1.Player))
        {
            return CoopPlayerSlot.Player1;
        }

        if (UnityLiveness.SameObject(player, _player2.Player))
        {
            return CoopPlayerSlot.Player2;
        }

        return player is Component component && component.gameObject != null
            ? ClassifySlot(component.gameObject.name)
            : CoopPlayerSlot.None;
    }

    internal object? GetPlayer(CoopPlayerSlot slot)
    {
        return slot switch
        {
            CoopPlayerSlot.Player1 => IsBindingUsable(_player1) ? _player1.Player : null,
            CoopPlayerSlot.Player2 => IsBindingUsable(_player2) ? _player2.Player : null,
            _ => null
        };
    }

    internal object? GetOther(object? player)
    {
        CoopPlayerSlot slot = ResolveSlot(player);
        return slot switch
        {
            CoopPlayerSlot.Player1 => GetPlayer(CoopPlayerSlot.Player2),
            CoopPlayerSlot.Player2 => GetPlayer(CoopPlayerSlot.Player1),
            _ => null
        };
    }

    /// <summary>Number of local players currently bound and usable. Never exceeds two.</summary>
    internal int BoundPlayerCount =>
        (IsBindingUsable(_player1) ? 1 : 0) + (IsBindingUsable(_player2) ? 1 : 0);

    internal bool HasBothPlayers => BoundPlayerCount == 2;

    internal bool TryGetPosition(CoopPlayerSlot slot, out Vector3 position)
    {
        position = default;

        object? player = GetPlayer(slot);
        if (player is not Component component)
        {
            return false;
        }

        Transform transform = component.transform;
        if (transform == null)
        {
            return false;
        }

        position = transform.position;
        return true;
    }

    internal bool AreInSameScene()
    {
        if (_player1.Player is not Component first || _player2.Player is not Component second)
        {
            return false;
        }

        GameObject firstObject = first.gameObject;
        GameObject secondObject = second.gameObject;
        if (firstObject == null || secondObject == null)
        {
            return false;
        }

        return firstObject.scene == secondObject.scene;
    }

    /// <summary>Short label used by ownership indicators, pings and diagnostics.</summary>
    internal static string DescribeSlot(CoopPlayerSlot slot)
    {
        return slot switch
        {
            CoopPlayerSlot.Player1 => "P1",
            CoopPlayerSlot.Player2 => "P2",
            _ => "P?"
        };
    }

    private readonly struct PlayerBinding
    {
        internal PlayerBinding(Component player, int generation)
        {
            Player = player;
            Generation = generation;
        }

        internal Component? Player { get; }
        internal int Generation { get; }
    }
}
