using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace COTLMP.BaseFreedom.Followers;

/// <summary>
/// Shared, strongly typed runtime contracts for the follower interaction controllers.
///
/// Before 0.14.0 the controllers reached into each other through private fields resolved by name.
/// That produced silent runtime degradation whenever a member was renamed and forced reflection into
/// per-frame paths. Everything in this file is plain internal API inside the same assembly, so the
/// compiler now validates the contracts and no reflection is required between Base Freedom types.
/// Reflection remains only where the game's own assemblies must be reached.
/// </summary>
internal static class FollowerSceneGeneration
{
    private static int _generation = 1;

    /// <summary>
    /// Monotonic counter bumped on every scene boundary. Sessions, wheels, navigator captures and
    /// delayed callbacks all record the generation they were created in. Anything produced by an
    /// older generation is ignored instead of being applied to freshly loaded objects.
    /// </summary>
    internal static int Current => _generation;

    internal static int Advance()
    {
        unchecked
        {
            _generation++;
        }

        if (_generation <= 0)
        {
            _generation = 1;
        }

        return _generation;
    }

    internal static bool IsCurrent(int generation)
    {
        return generation == _generation;
    }
}

internal enum FollowerSessionEndReason
{
    Unknown,
    CloseGrace,
    DestroyedObject,
    LevelUpFallback,
    SceneTransition,
    PluginDispose
}

/// <summary>
/// One local follower interaction. Only the owning <see cref="IndependentFollowerInteractionController"/>
/// creates or removes sessions; every other controller observes them through internal members.
/// </summary>
internal sealed class FollowerLocalSession
{
    internal FollowerLocalSession(
        int interactionId,
        object interaction,
        int ownerId,
        object owner,
        int followerId,
        object follower,
        string taskType,
        float startedAt)
    {
        InteractionId = interactionId;
        Interaction = interaction;
        OwnerId = ownerId;
        Owner = owner;
        FollowerId = followerId;
        Follower = follower;
        TaskType = taskType;
        StartedAt = startedAt;
        LastActivityAt = startedAt;
        Generation = FollowerSceneGeneration.Current;
    }

    internal int InteractionId { get; }
    internal object Interaction { get; }
    internal int OwnerId { get; }
    internal object Owner { get; }
    internal int FollowerId { get; }
    internal object Follower { get; }
    internal string TaskType { get; }
    internal float StartedAt { get; }

    /// <summary>Scene generation the session was created in. Never changes.</summary>
    internal int Generation { get; }

    internal float LastActivityAt { get; set; }
    internal float ClosingSince { get; set; }
    internal bool LocalConversation { get; set; }
    internal bool GlobalFallback { get; set; }
    internal object? Wheel { get; set; }

    /// <summary>
    /// Set once the session has been finalized. Every exit path checks this first, which is what
    /// makes cancel / command / conversation / modal / timeout / scene-change cleanup idempotent.
    /// </summary>
    internal bool Ended { get; set; }

    /// <summary>A session from a previous scene must never influence the current one.</summary>
    internal bool IsStale => Ended || !FollowerSceneGeneration.IsCurrent(Generation);

    /// <summary>
    /// A session only consumes one of the two local slots while it is opening, showing a wheel or
    /// running a local conversation. A session that already lost both and is merely waiting for the
    /// close grace period does not block a new interaction.
    /// </summary>
    internal bool IsBlocking
    {
        get
        {
            if (IsStale || GlobalFallback)
            {
                return false;
            }

            return UnityLiveness.IsActiveComponent(Wheel) ||
                LocalConversation ||
                ClosingSince <= 0.0f;
        }
    }
}

/// <summary>
/// Liveness helpers shared by every controller. Unity objects compare against null through an
/// overloaded operator, so a destroyed object is neither <c>null</c> nor safe to touch.
/// </summary>
internal static class UnityLiveness
{
    internal static bool IsAlive(object? value)
    {
        if (value == null)
        {
            return false;
        }

        return value is not UnityEngine.Object unityObject || unityObject != null;
    }

    /// <summary>Alive and, when it is a component, attached to an active GameObject.</summary>
    internal static bool IsActiveComponent(object? value)
    {
        if (!IsAlive(value))
        {
            return false;
        }

        if (value is not Component component)
        {
            return true;
        }

        GameObject gameObject = component.gameObject;
        return gameObject != null && gameObject.activeInHierarchy;
    }

    internal static bool IsInLoadedScene(object? value)
    {
        if (!IsAlive(value))
        {
            return false;
        }

        if (value is not Component component)
        {
            return true;
        }

        GameObject gameObject = component.gameObject;
        return gameObject != null && gameObject.scene.IsValid() && gameObject.scene.isLoaded;
    }

    internal static int GetObjectId(object? value)
    {
        if (value == null)
        {
            return 0;
        }

        if (value is UnityEngine.Object unityObject)
        {
            return unityObject == null ? 0 : unityObject.GetInstanceID();
        }

        return value.GetHashCode();
    }

    internal static bool SameObject(object? left, object? right)
    {
        if (ReferenceEquals(left, right))
        {
            return left != null;
        }

        if (!IsAlive(left) || !IsAlive(right))
        {
            return false;
        }

        return GetObjectId(left) == GetObjectId(right);
    }

    internal static string Describe(object? value)
    {
        if (value is not UnityEngine.Object unityObject || unityObject == null)
        {
            return "<null-or-destroyed>";
        }

        return Text.Sanitize(value.GetType().FullName) + ":" +
            Text.Sanitize(unityObject.name) + "#" +
            unityObject.GetInstanceID().ToString(CultureInfo.InvariantCulture);
    }
}

internal static class Text
{
    internal static string Sanitize(string? value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? "<empty>"
            : value!.Replace('\r', ' ').Replace('\n', ' ').Replace('|', '/');
    }

    internal static Exception Unwrap(Exception exception)
    {
        if (exception is TargetInvocationException invocation)
        {
            Exception? inner = invocation.InnerException;
            if (inner != null)
            {
                return inner;
            }
        }

        return exception;
    }

    internal static string Bool(bool value)
    {
        return value ? "true" : "false";
    }
}

/// <summary>
/// Scope handle returned by <see cref="NavigatorOwnershipCoordinator.EnterScope"/>. It is a value
/// type so entering an owner scope around a stock radial Update / MoveNext allocates nothing.
/// </summary>
internal readonly struct NavigatorScope
{
    internal static NavigatorScope Inactive => default;

    internal NavigatorScope(object? previousOwner, int generation, bool active)
    {
        PreviousOwner = previousOwner;
        Generation = generation;
        Active = active;
    }

    internal object? PreviousOwner { get; }
    internal int Generation { get; }
    internal bool Active { get; }
}

/// <summary>
/// The single authority over every Base Freedom write to <c>src.UINavigator.UINavigatorNew</c>.
///
/// Before 0.14.0 five different controllers wrote the navigator owner and the current selectable
/// directly. Restores could therefore reinstate an owner captured before a scene change, a wheel
/// that had already been pooled, or a selectable belonging to a menu that was no longer showing.
/// <c>UINavigatorNew.NavigateToNew</c> dereferences <c>_currentSelectable.Selectable</c> without a
/// null guard, so a stale value there surfaces later as a NullReferenceException inside whichever
/// info card the stock navigation happens to open next.
///
/// Every write now passes through this type, which refuses to install a value that is destroyed,
/// inactive or produced by an earlier scene generation.
/// </summary>
internal static class NavigatorOwnershipCoordinator
{
    private static readonly BindingFlags InstanceFlags =
        BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

    private static readonly BindingFlags StaticFlags =
        BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

    private static ManualLogSource? _log;
    private static PropertyInfo? _instanceProperty;
    private static PropertyInfo? _ownerProperty;
    private static FieldInfo? _ownerField;
    private static FieldInfo? _currentSelectableField;
    private static PropertyInfo? _selectableProperty;

    private static object? _pinnedOwner;
    private static int _pinnedGeneration;
    private static bool _bound;
    private static bool _warnedContract;

    internal static bool IsBound => _bound;

    /// <summary>True when a modal owner is pinned; scopes must not fight the pin.</summary>
    internal static bool HasPinnedOwner => _pinnedOwner != null;

    internal static bool Bind(ManualLogSource log)
    {
        if (_bound)
        {
            return true;
        }

        _log = log;

        Type? navigatorType = AccessTools.TypeByName("src.UINavigator.UINavigatorNew");
        if (navigatorType == null)
        {
            WarnContractOnce("navigator-type-missing");
            return false;
        }

        _instanceProperty = FindStaticProperty(navigatorType, "Instance");
        _ownerProperty = FindProperty(navigatorType, "AllowInputOnlyFromPlayer");
        _ownerField = FindField(navigatorType, "_allowInputOnlyFromPlayer");
        _currentSelectableField = FindField(navigatorType, "_currentSelectable");

        if (_instanceProperty == null || (_ownerProperty == null && _ownerField == null))
        {
            WarnContractOnce("navigator-owner-contract-missing");
            return false;
        }

        _bound = true;
        return true;
    }

    internal static void Reset()
    {
        _pinnedOwner = null;
        _pinnedGeneration = 0;
    }

    internal static void Unbind()
    {
        Reset();
        _bound = false;
        _instanceProperty = null;
        _ownerProperty = null;
        _ownerField = null;
        _currentSelectableField = null;
        _selectableProperty = null;
        _log = null;
    }

    private static object? ResolveNavigator()
    {
        if (!_bound)
        {
            return null;
        }

        try
        {
            object? navigator = _instanceProperty?.GetValue(null);
            return UnityLiveness.IsAlive(navigator) ? navigator : null;
        }
        catch
        {
            return null;
        }
    }

    internal static object? ReadOwner()
    {
        object? navigator = ResolveNavigator();
        if (navigator == null)
        {
            return null;
        }

        try
        {
            object? owner = _ownerField != null
                ? _ownerField.GetValue(navigator)
                : _ownerProperty?.GetValue(navigator);

            return UnityLiveness.IsAlive(owner) ? owner : null;
        }
        catch
        {
            return null;
        }
    }

    private static bool WriteOwner(object navigator, object? owner)
    {
        try
        {
            if (_ownerField != null)
            {
                _ownerField.SetValue(navigator, owner);
                return true;
            }

            if (_ownerProperty?.CanWrite == true)
            {
                _ownerProperty.SetValue(navigator, owner);
                return true;
            }
        }
        catch (Exception exception)
        {
            WarnContractOnce("owner-write-failed:" + Text.Sanitize(Text.Unwrap(exception).Message));
        }

        return false;
    }

    /// <summary>
    /// An owner may only be installed when it is a live, active component belonging to the current
    /// scene generation. Anything else is refused and the caller falls back to the stock owner.
    /// </summary>
    private static bool IsInstallableOwner(object? owner)
    {
        return owner == null || (UnityLiveness.IsActiveComponent(owner) && UnityLiveness.IsInLoadedScene(owner));
    }

    /// <summary>
    /// Temporarily scopes the navigator to <paramref name="owner"/> for the duration of one stock
    /// call. Returns an inactive scope when the owner cannot be validated, in which case the caller
    /// must leave the stock global owner untouched (fail-closed).
    /// </summary>
    internal static NavigatorScope EnterScope(object? owner)
    {
        if (!_bound || !UnityLiveness.IsActiveComponent(owner))
        {
            return NavigatorScope.Inactive;
        }

        object? navigator = ResolveNavigator();
        if (navigator == null)
        {
            return NavigatorScope.Inactive;
        }

        object? previousOwner = ReadOwner();
        if (!WriteOwner(navigator, owner))
        {
            return NavigatorScope.Inactive;
        }

        return new NavigatorScope(previousOwner, FollowerSceneGeneration.Current, active: true);
    }

    /// <summary>
    /// Closes a scope **without** restoring the previous owner.
    ///
    /// Used where the stock code itself assigns the navigator and deliberately leaves it assigned.
    /// <c>Interactor.Interact</c> is exactly that case:
    ///
    /// <code>
    /// MonoSingleton&lt;UINavigatorNew&gt;.Instance.AllowInputOnlyFromPlayer = playerFarming;
    /// if (PlayerFarming.playersCount &lt;= 1) { interaction.OnInteract(state); return; }
    /// GameManager.GetInstance().WaitForSeconds(0.05f, delegate { ... interaction.OnInteract(state); });
    /// </code>
    ///
    /// With two players the body returns immediately and <c>OnInteract</c> runs 0.05 s later. A
    /// finalizer that restores the previous owner therefore hands input back to the *other* player
    /// before the interaction has even started, and every menu or cursor it opens is then driven by
    /// the wrong controller.
    /// </summary>
    internal static void CommitScope(NavigatorScope scope)
    {
        // Nothing to write: the owner installed by EnterScope is the one that must survive.
        _ = scope;
    }

    /// <summary>Current navigator owner, for diagnostics.</summary>
    internal static object? CurrentInputOwner()
    {
        return _bound ? ReadOwner() : null;
    }

    /// <summary>
    /// Re-asserts the navigator owner. Returns false when the owner cannot be validated, in which
    /// case the stock global owner is left exactly as it was.
    /// </summary>
    internal static bool AssertOwner(object? owner)
    {
        if (!_bound || !UnityLiveness.IsActiveComponent(owner))
        {
            return false;
        }

        object? navigator = ResolveNavigator();
        return navigator != null && WriteOwner(navigator, owner);
    }

    /// <summary>
    /// Restores what the scope captured, but only when the captured value is still legitimate. A
    /// previous owner from an older generation, or one that has since been destroyed, is dropped
    /// and the navigator is handed back to the stock global owner instead.
    /// </summary>
    internal static void RestoreScope(NavigatorScope scope)
    {
        if (!scope.Active || !_bound)
        {
            return;
        }

        object? navigator = ResolveNavigator();
        if (navigator == null)
        {
            return;
        }

        if (!FollowerSceneGeneration.IsCurrent(scope.Generation))
        {
            WriteOwner(navigator, null);
            return;
        }

        if (_pinnedOwner != null && FollowerSceneGeneration.IsCurrent(_pinnedGeneration))
        {
            // A global modal took ownership while the scope was open. The pin is more recent than
            // the captured value, so it wins.
            if (IsInstallableOwner(_pinnedOwner))
            {
                WriteOwner(navigator, _pinnedOwner);
                return;
            }
        }

        object? previousOwner = scope.PreviousOwner;
        WriteOwner(navigator, IsInstallableOwner(previousOwner) ? previousOwner : null);
    }

    /// <summary>
    /// Validated owner write with no pin. Used for per-session upkeep. Refuses to install an owner
    /// that is destroyed, inactive or not part of a loaded scene, and never overrides an active pin.
    /// </summary>
    internal static bool SetOwner(object? owner)
    {
        if (!_bound || _pinnedOwner != null || !UnityLiveness.IsActiveComponent(owner))
        {
            return false;
        }

        object? navigator = ResolveNavigator();
        return navigator != null && WriteOwner(navigator, owner);
    }

    /// <summary>Pins a modal owner. Only one pin exists at a time.</summary>
    internal static bool Pin(object? owner)
    {
        if (!_bound || !UnityLiveness.IsActiveComponent(owner))
        {
            return false;
        }

        object? navigator = ResolveNavigator();
        if (navigator == null)
        {
            return false;
        }

        _pinnedOwner = owner;
        _pinnedGeneration = FollowerSceneGeneration.Current;
        return WriteOwner(navigator, owner);
    }

    /// <summary>
    /// Releases the pin and hands the navigator back. When <paramref name="handoffOwner"/> is still
    /// valid it becomes the owner; otherwise the navigator returns to the stock global owner rather
    /// than being left pointing at a destroyed player.
    /// </summary>
    internal static void ReleasePin(object? handoffOwner)
    {
        _pinnedOwner = null;
        _pinnedGeneration = 0;

        if (!_bound)
        {
            return;
        }

        object? navigator = ResolveNavigator();
        if (navigator == null)
        {
            return;
        }

        WriteOwner(navigator, IsInstallableOwner(handoffOwner) ? handoffOwner : null);
    }

    /// <summary>
    /// True when the navigator holds a selectable the stock navigation could not safely
    /// dereference. Read-only; used by the recovery controller to observe without mutating.
    /// </summary>
    internal static bool HasInvalidSelectable()
    {
        if (!_bound || _currentSelectableField == null)
        {
            return false;
        }

        object? navigator = ResolveNavigator();
        if (navigator == null)
        {
            return false;
        }

        try
        {
            object? selectable = _currentSelectableField.GetValue(navigator);
            return selectable != null && !IsSelectableUsable(selectable);
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// Clears <c>_currentSelectable</c> only when it no longer points at something the stock
    /// navigation can safely dereference. Leaving a destroyed or hidden selectable installed is what
    /// makes a later NavigateToNew raise a NullReferenceException inside an info card.
    /// </summary>
    internal static bool DropInvalidSelectable(string reason)
    {
        if (!_bound || _currentSelectableField == null)
        {
            return false;
        }

        object? navigator = ResolveNavigator();
        if (navigator == null)
        {
            return false;
        }

        object? selectable;
        try
        {
            selectable = _currentSelectableField.GetValue(navigator);
        }
        catch
        {
            return false;
        }

        if (selectable == null || IsSelectableUsable(selectable))
        {
            return false;
        }

        try
        {
            _currentSelectableField.SetValue(navigator, null);
        }
        catch
        {
            return false;
        }

        _log?.LogInfo("[BF-FOLLOWER-NAVIGATOR] SELECTABLE_DROPPED reason=" + Text.Sanitize(reason));
        return true;
    }

    /// <summary>
    /// A selectable is usable when the wrapper itself is alive and its backing Selectable is alive
    /// and active in the hierarchy. <c>UINavigatorNew</c> reads
    /// <c>_currentSelectable.Selectable.transform</c> without guarding either hop.
    /// </summary>
    internal static bool IsSelectableUsable(object? selectable)
    {
        if (!UnityLiveness.IsAlive(selectable))
        {
            return false;
        }

        try
        {
            _selectableProperty ??= selectable!.GetType().GetProperty("Selectable", InstanceFlags);
            object? backing = _selectableProperty?.GetValue(selectable);
            if (backing == null)
            {
                return false;
            }

            return UnityLiveness.IsActiveComponent(backing);
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// Full reset used at a scene boundary: drop the pin, clear a stale selectable and hand the
    /// navigator back to the stock owner. Nothing captured before the boundary survives it.
    /// </summary>
    internal static void ResetForSceneTransition()
    {
        Reset();

        if (!_bound)
        {
            return;
        }

        object? navigator = ResolveNavigator();
        if (navigator == null)
        {
            return;
        }

        WriteOwner(navigator, null);

        if (_currentSelectableField == null)
        {
            return;
        }

        try
        {
            object? selectable = _currentSelectableField.GetValue(navigator);
            if (selectable != null && !IsSelectableUsable(selectable))
            {
                _currentSelectableField.SetValue(navigator, null);
            }
        }
        catch
        {
        }
    }

    private static void WarnContractOnce(string reason)
    {
        if (_warnedContract)
        {
            return;
        }

        _warnedContract = true;
        _log?.LogWarning(
            "[BF-FOLLOWER-NAVIGATOR] CONTRACT_UNAVAILABLE reason=" + Text.Sanitize(reason) +
            " behavior=stock-navigator-ownership");
    }

    private static PropertyInfo? FindStaticProperty(Type type, string name)
    {
        for (Type? current = type; current != null; current = current.BaseType)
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

    private static PropertyInfo? FindProperty(Type type, string name)
    {
        for (Type? current = type; current != null; current = current.BaseType)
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

    private static FieldInfo? FindField(Type type, string name)
    {
        for (Type? current = type; current != null; current = current.BaseType)
        {
            FieldInfo? field = current.GetField(
                name,
                InstanceFlags | BindingFlags.DeclaredOnly);
            if (field != null)
            {
                return field;
            }
        }

        return null;
    }
}

/// <summary>
/// Central verbosity gate. Startup, warnings, errors, transitions and session summaries always log.
/// Repetitive operational chatter is deduplicated unless the user opts in, which removes the
/// per-suppression log lines that previously scaled with interaction count.
/// </summary>
internal static class OperationalLog
{
    private static readonly Dictionary<string, float> LastEmittedAt = new(StringComparer.Ordinal);
    private const float RepeatWindowSeconds = 5.0f;

    private static PluginConfig? _config;

    internal static void Bind(PluginConfig config)
    {
        _config = config;
        LastEmittedAt.Clear();
    }

    internal static bool Verbose => _config?.VerboseOperationalLogging.Value == true;

    /// <summary>
    /// Emits at most one line per key per window when verbose logging is off. Used for high
    /// frequency operational markers such as global side-effect suppression.
    /// </summary>
    internal static void Throttled(ManualLogSource log, string key, string message)
    {
        if (Verbose)
        {
            log.LogInfo(message);
            return;
        }

        float now = Time.unscaledTime;
        if (LastEmittedAt.TryGetValue(key, out float last) && now - last < RepeatWindowSeconds)
        {
            return;
        }

        LastEmittedAt[key] = now;
        log.LogInfo(message);
    }

    /// <summary>Only written when the user explicitly enabled verbose operational logging.</summary>
    internal static void Detail(ManualLogSource log, string message)
    {
        if (Verbose)
        {
            log.LogInfo(message);
        }
    }

    internal static void Clear()
    {
        LastEmittedAt.Clear();
    }
}
