using System;
using System.Globalization;
using BepInEx.Logging;
using COTLMP.BaseFreedom.Followers;
using UnityEngine;

namespace COTLMP.BaseFreedom.Coop;

/// <summary>
/// A global UI surface that exists once in the game regardless of which object opened it.
///
/// Reserving by target id is not enough for these: two different refineries are different objects
/// but share one station menu, so both players "reserving" their own refinery would still end up
/// fighting over the same singleton interface.
/// </summary>
internal enum CoopGlobalSurface
{
    None = 0,
    StationMenu = 1,
    ContainerMenu = 2,
    JobAssignmentMenu = 3,
    BuildCatalog = 4,
    OtherGlobalModal = 5
}

/// <summary>
/// Owns the singleton UI surfaces, one player at a time.
///
/// Blocking happens per <b>surface</b>, not per object, so P2 opening a different chest is refused
/// while P1 has the container menu open. The refused player keeps moving and keeps their own
/// prompt; they are simply not taken into the menu, and they are told who holds it.
///
/// Ownership is released when the surface's own menu instance goes away, on scene transition, and
/// as a last resort by lease expiry. The lease is a recovery net, not the lifecycle.
/// </summary>
internal sealed class CoopGlobalSurfaceCoordinator
{
    private const float FallbackLeaseSeconds = 90.0f;

    private readonly ManualLogSource _log;
    private readonly SurfaceOwner[] _owners;

    internal CoopGlobalSurfaceCoordinator(ManualLogSource log)
    {
        _log = log;
        // Indexed by CoopGlobalSurface; slot 0 (None) is never used.
        _owners = new SurfaceOwner[(int)CoopGlobalSurface.OtherGlobalModal + 1];
    }

    /// <summary>
    /// Claims the surface. Succeeds when it is free, when the same player already holds it, or when
    /// the current holder has become stale. Fails closed on an unknown slot.
    /// </summary>
    internal bool TryAcquire(
        CoopGlobalSurface surface,
        object? owner,
        CoopPlayerSlot slot,
        object? target)
    {
        if (surface == CoopGlobalSurface.None ||
            slot == CoopPlayerSlot.None ||
            !UnityLiveness.IsAlive(owner))
        {
            return false;
        }

        int index = (int)surface;
        SurfaceOwner current = _owners[index];
        float now = Time.unscaledTime;

        if (current.Active)
        {
            if (IsStale(current, now))
            {
                Release(surface, current.Slot, "stale-holder");
            }
            else if (current.Slot == slot)
            {
                // Re-entry by the holder refreshes the fallback lease.
                _owners[index] = current.WithExpiry(now + FallbackLeaseSeconds);
                return true;
            }
            else
            {
                return false;
            }
        }

        _owners[index] = new SurfaceOwner(
            owner!,
            slot,
            target,
            FollowerSceneGeneration.Current,
            now,
            now + FallbackLeaseSeconds);

        _log.LogInfo(
            "[BF-SURFACE] ACQUIRED surface=" + surface +
            " owner=" + CoopPlayerRegistry.DescribeSlot(slot) +
            " target=" + UnityLiveness.Describe(target));

        return true;
    }

    /// <summary>Binds the menu instance whose lifetime now governs the surface.</summary>
    internal void AttachMenu(CoopGlobalSurface surface, CoopPlayerSlot slot, object? menu)
    {
        if (surface == CoopGlobalSurface.None || !UnityLiveness.IsAlive(menu))
        {
            return;
        }

        int index = (int)surface;
        SurfaceOwner current = _owners[index];

        if (!current.Active || current.Slot != slot)
        {
            return;
        }

        _owners[index] = current.WithMenu(menu!);

        OperationalLog.Detail(
            _log,
            "[BF-SURFACE] MENU_ATTACHED surface=" + surface +
            " owner=" + CoopPlayerRegistry.DescribeSlot(slot) +
            " menu=" + UnityLiveness.Describe(menu));
    }

    internal bool Release(CoopGlobalSurface surface, CoopPlayerSlot slot, string reason)
    {
        if (surface == CoopGlobalSurface.None)
        {
            return false;
        }

        int index = (int)surface;
        SurfaceOwner current = _owners[index];

        if (!current.Active || current.Slot != slot)
        {
            return false;
        }

        _owners[index] = default;

        _log.LogInfo(
            "[BF-SURFACE] RELEASED surface=" + surface +
            " owner=" + CoopPlayerRegistry.DescribeSlot(slot) +
            " reason=" + Text.Sanitize(reason));

        return true;
    }

    internal bool IsHeldByOther(CoopGlobalSurface surface, CoopPlayerSlot slot)
    {
        if (surface == CoopGlobalSurface.None)
        {
            return false;
        }

        SurfaceOwner current = _owners[(int)surface];
        return current.Active &&
            current.Slot != slot &&
            !IsStale(current, Time.unscaledTime);
    }

    internal CoopPlayerSlot GetHolder(CoopGlobalSurface surface)
    {
        if (surface == CoopGlobalSurface.None)
        {
            return CoopPlayerSlot.None;
        }

        SurfaceOwner current = _owners[(int)surface];
        return current.Active && !IsStale(current, Time.unscaledTime)
            ? current.Slot
            : CoopPlayerSlot.None;
    }

    /// <summary>
    /// Drops any surface whose bound menu was destroyed or deactivated. This is the real release
    /// path; the lease below it only exists so a missed signal cannot lock a surface forever.
    /// </summary>
    internal int Tick()
    {
        return ReleaseExpired();
    }

    /// <summary>
    /// Same sweep as <see cref="Tick"/>, named for the recovery path so a source-level gate can
    /// tell "the runtime context ticks me every frame" from "recovery asked me to sweep once".
    /// </summary>
    internal int ReleaseExpired()
    {
        int released = 0;
        float now = Time.unscaledTime;

        for (int index = 1; index < _owners.Length; index++)
        {
            SurfaceOwner current = _owners[index];
            if (!current.Active)
            {
                continue;
            }

            if (current.Menu != null && !UnityLiveness.IsActiveComponent(current.Menu))
            {
                Release((CoopGlobalSurface)index, current.Slot, "menu-closed");
                released++;
                continue;
            }

            if (IsStale(current, now))
            {
                Release((CoopGlobalSurface)index, current.Slot, "lease-expired-fallback");
                released++;
            }
        }

        return released;
    }

    internal int ReleaseAll(string reason)
    {
        int released = 0;

        for (int index = 1; index < _owners.Length; index++)
        {
            if (_owners[index].Active)
            {
                _owners[index] = default;
                released++;
            }
        }

        if (released > 0)
        {
            _log.LogInfo(
                "[BF-SURFACE] RELEASED_ALL count=" +
                released.ToString(CultureInfo.InvariantCulture) +
                " reason=" + Text.Sanitize(reason));
        }

        return released;
    }

    internal int ReleaseAllForOwner(CoopPlayerSlot slot, string reason)
    {
        int released = 0;

        for (int index = 1; index < _owners.Length; index++)
        {
            if (_owners[index].Active && _owners[index].Slot == slot)
            {
                Release((CoopGlobalSurface)index, slot, reason);
                released++;
            }
        }

        return released;
    }

    /// <summary>Recovery hook: surfaces held by a destroyed owner or an old generation.</summary>
    internal int CountInvalid()
    {
        int invalid = 0;
        float now = Time.unscaledTime;

        for (int index = 1; index < _owners.Length; index++)
        {
            SurfaceOwner current = _owners[index];
            if (current.Active && IsStale(current, now))
            {
                invalid++;
            }
        }

        return invalid;
    }

    internal int ActiveCount
    {
        get
        {
            int count = 0;
            for (int index = 1; index < _owners.Length; index++)
            {
                if (_owners[index].Active)
                {
                    count++;
                }
            }

            return count;
        }
    }

    private static bool IsStale(SurfaceOwner owner, float now)
    {
        return !UnityLiveness.IsAlive(owner.Owner) ||
            !FollowerSceneGeneration.IsCurrent(owner.Generation) ||
            now >= owner.ExpiresAt;
    }

    private readonly struct SurfaceOwner
    {
        internal SurfaceOwner(
            object owner,
            CoopPlayerSlot slot,
            object? target,
            int generation,
            float acquiredAt,
            float expiresAt)
            : this(owner, slot, target, null, generation, acquiredAt, expiresAt)
        {
        }

        private SurfaceOwner(
            object owner,
            CoopPlayerSlot slot,
            object? target,
            object? menu,
            int generation,
            float acquiredAt,
            float expiresAt)
        {
            Owner = owner;
            Slot = slot;
            Target = target;
            Menu = menu;
            Generation = generation;
            AcquiredAt = acquiredAt;
            ExpiresAt = expiresAt;
            Active = true;
        }

        internal object? Owner { get; }
        internal CoopPlayerSlot Slot { get; }
        internal object? Target { get; }
        internal object? Menu { get; }
        internal int Generation { get; }
        internal float AcquiredAt { get; }
        internal float ExpiresAt { get; }
        internal bool Active { get; }

        internal SurfaceOwner WithMenu(object menu)
        {
            return new SurfaceOwner(Owner!, Slot, Target, menu, Generation, AcquiredAt, ExpiresAt);
        }

        internal SurfaceOwner WithExpiry(float expiresAt)
        {
            return new SurfaceOwner(Owner!, Slot, Target, Menu, Generation, AcquiredAt, expiresAt);
        }
    }
}
