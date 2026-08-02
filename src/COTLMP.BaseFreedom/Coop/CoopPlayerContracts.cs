using System;
using System.Reflection;
using COTLMP.BaseFreedom.Followers;
using HarmonyLib;
using UnityEngine;

namespace COTLMP.BaseFreedom.Coop;

/// <summary>
/// Cached access to the player movement and state contract used by the camera assist.
///
/// Mapped from the decompiled game:
/// <list type="bullet">
/// <item><c>PlayerFarming</c> holds the player component and its <c>StateMachine state</c>.</item>
/// <item><c>StateMachine.CURRENT_STATE</c> reports what owns the player right now. The stock
///   <c>Interactor.IsInStateToInteract</c> enumerates exactly the states in which the player is not
///   free — Dodging, Teleporting, Casting, Aiming, CustomAnimation, Meditate, Heal, Grapple, Map,
///   TimedAction, InActive and the carrying/thrown states — so the same set is used here to decide
///   when the mod may influence movement at all.</item>
/// </list>
///
/// Everything is resolved once and cached. No member is discovered per frame.
/// </summary>
internal static class CoopPlayerContracts
{
    private static readonly BindingFlags InstanceFlags =
        BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

    /// <summary>
    /// States in which the game owns the player's movement. Taken from the branch list in
    /// <c>Interactor.IsInStateToInteract</c>, which is the game's own definition of "busy".
    /// </summary>
    private static readonly string[] BusyStateNames =
    {
        "InActive",
        "CustomAnimation",
        "Heal",
        "Meditate",
        "Dodging",
        "Map",
        "Teleporting",
        "Grapple",
        "CustomAction0",
        "TimedAction",
        "Idle_CarryingBody",
        "Moving_CarryingBody",
        "Aiming",
        "Casting",
        "HitThrown"
    };

    private static bool _resolved;
    private static int _cachedBodyOwnerId;
    private static Rigidbody2D? _cachedBody;
    private static FieldInfo? _stateField;
    private static FieldInfo? _currentStateField;
    private static MethodInfo? _getComponentMethod;
    private static Type? _rigidbody2DType;
    private static Type? _playerFarmingType;

    private static void EnsureResolved()
    {
        if (_resolved)
        {
            return;
        }

        _resolved = true;

        try
        {
            Type? playerType = AccessTools.TypeByName("PlayerFarming");
            _playerFarmingType = playerType;
            Type? stateMachineType = AccessTools.TypeByName("StateMachine");

            if (playerType != null)
            {
                _stateField = FindField(playerType, "state");
            }

            if (stateMachineType != null)
            {
                _currentStateField = stateMachineType.GetField("CURRENT_STATE", InstanceFlags);
            }

            _rigidbody2DType = AccessTools.TypeByName("UnityEngine.Rigidbody2D");
            _getComponentMethod = typeof(Component).GetMethod("GetComponent", new[] { typeof(Type) });
        }
        catch
        {
        }
    }

    private static FieldInfo? FindField(Type type, string name)
    {
        for (Type? current = type; current != null; current = current.BaseType)
        {
            FieldInfo? field = current.GetField(name, InstanceFlags | BindingFlags.DeclaredOnly);
            if (field != null)
            {
                return field;
            }
        }

        return null;
    }

    /// <summary>
    /// True when the player is in ordinary movement and the mod may influence them.
    ///
    /// Fail-closed: if the state cannot be read at all, the answer is false, so a cutscene, ritual,
    /// dodge, cast or carry sequence is never interfered with just because the contract moved.
    /// </summary>
    internal static bool IsInFreeMovementState(object? player)
    {
        EnsureResolved();

        if (!UnityLiveness.IsAlive(player) || _stateField == null || _currentStateField == null)
        {
            return false;
        }

        try
        {
            object? state = _stateField.GetValue(player);
            if (state == null)
            {
                return false;
            }

            object? current = _currentStateField.GetValue(state);
            if (current == null)
            {
                return false;
            }

            string name = current.ToString() ?? string.Empty;
            for (int index = 0; index < BusyStateNames.Length; index++)
            {
                if (string.Equals(name, BusyStateNames[index], StringComparison.Ordinal))
                {
                    return false;
                }
            }

            return true;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// Damps the component of the player's velocity that points away from
    /// <paramref name="outwardDirection"/>. Inward and lateral movement is untouched, so the leash
    /// reads as resistance to walking further apart rather than as a wall or a pull.
    /// </summary>
    internal static bool TryDampOutwardVelocity(
        object? player,
        Vector3 outwardDirection,
        float damping)
    {
        EnsureResolved();

        if (player is not Component component)
        {
            return false;
        }

        try
        {
            // The body and the velocity accessor are cached per player object and only re-resolved
            // when the player is replaced, which happens on a scene change. Nothing here reflects
            // per evaluation.
            Rigidbody2D? body = ResolveBody(component);
            if (body == null)
            {
                return false;
            }

            Vector2 velocity = body.velocity;

            Vector2 outward = new(outwardDirection.x, outwardDirection.y);
            float outwardSpeed = Vector2.Dot(velocity, outward);
            if (outwardSpeed <= 0.0f)
            {
                // Already moving back toward the partner; nothing to damp.
                return false;
            }

            body.velocity = velocity - (outward * (outwardSpeed * (1.0f - damping)));
            return true;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// Resolves the PlayerFarming that owns a component, walking up the transform chain when the
    /// component itself does not carry one. Used to attribute a stock callback to a player slot.
    /// </summary>
    internal static object? ResolvePlayerFromComponent(Component component)
    {
        EnsureResolved();

        if (component == null || _playerFarmingType == null || _getComponentMethod == null)
        {
            return null;
        }

        try
        {
            object? direct = _getComponentMethod.Invoke(component, new object[] { _playerFarmingType });
            if (UnityLiveness.IsAlive(direct))
            {
                return direct;
            }

            Transform? current = component.transform;
            while (current != null)
            {
                object? candidate = _getComponentMethod.Invoke(
                    current,
                    new object[] { _playerFarmingType });

                if (UnityLiveness.IsAlive(candidate))
                {
                    return candidate;
                }

                current = current.parent;
            }
        }
        catch
        {
        }

        return null;
    }

    /// <summary>
    /// Cached Rigidbody2D lookup. Re-resolved only when the player object changes, which is what
    /// happens on a scene transition; the steady state is a single integer comparison.
    /// </summary>
    private static Rigidbody2D? ResolveBody(Component player)
    {
        int ownerId = player.GetInstanceID();
        if (_cachedBody != null && _cachedBodyOwnerId == ownerId)
        {
            return _cachedBody;
        }

        Rigidbody2D? body = player.GetComponent<Rigidbody2D>();
        _cachedBody = body;
        _cachedBodyOwnerId = body != null ? ownerId : 0;
        return body;
    }

    /// <summary>
    /// Finds a spot near <paramref name="anchor"/> that is safe to stand on.
    ///
    /// Validation uses the same 2D physics the game itself uses: a candidate must have ground
    /// beneath it and no blocking collider at body height. Candidates are probed on a ring around
    /// the anchor, closest first, and the anchor's own position is the last resort because the
    /// partner is demonstrably standing there.
    /// </summary>
    internal static bool TryFindSafeSpotNear(Vector3 anchor, out Vector3 destination)
    {
        destination = anchor;

        try
        {
            // Eight directions at two radii: near enough to read as "next to your partner".
            for (int ring = 0; ring < 2; ring++)
            {
                float radius = 1.5f + (ring * 1.25f);

                for (int step = 0; step < 8; step++)
                {
                    float angle = step * Mathf.PI * 0.25f;
                    Vector3 candidate = anchor + new Vector3(
                        Mathf.Cos(angle) * radius,
                        Mathf.Sin(angle) * radius,
                        anchor.z - anchor.z);

                    candidate.z = anchor.z;

                    if (IsStandableSpot(candidate, anchor))
                    {
                        destination = candidate;
                        return true;
                    }
                }
            }

            // No candidate proved to have ground and clearance. The partner's exact position is
            // deliberately NOT accepted as a fallback: arriving inside them is a bug, and an
            // unvalidated spot risks a wall, water or the void. No teleport happens.
            return false;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// A spot is clear when no solid collider overlaps the body capsule there. Uses
    /// <c>Physics2D.OverlapCircle</c> against the default collision matrix, which is what the game's
    /// own movement collides with.
    /// </summary>
    internal static bool IsSpotClear(Vector3 candidate)
    {
        try
        {
            Collider2D blocking = Physics2D.OverlapCircle(
                new Vector2(candidate.x, candidate.y),
                0.45f);

            if (blocking == null)
            {
                return true;
            }

            // A trigger is not a physical obstruction.
            return blocking.isTrigger;
        }
        catch
        {
            // Without physics we cannot validate, so refuse rather than risk a wall or water.
            return false;
        }
    }

    /// <summary>
    /// Facing direction of a player, taken from the sprite flip the game already maintains on the
    /// renderer. Falls back to the transform's right vector when the flip cannot be read.
    /// </summary>
    internal static Vector3 GetFacingDirection(object? player, Transform transform)
    {
        try
        {
            if (player is Component component)
            {
                Transform visual = component.transform;
                if (visual != null)
                {
                    // A negative x scale is the game's own "facing left" convention.
                    float sign = visual.localScale.x < 0.0f ? -1.0f : 1.0f;
                    return new Vector3(sign, 0.0f, 0.0f);
                }
            }
        }
        catch
        {
        }

        return transform != null ? transform.right : new Vector3(1.0f, 0.0f, 0.0f);
    }

    /// <summary>
    /// A destination is only valid when there is ground under it and nothing blocking the body.
    ///
    /// "No collider" is explicitly not treated as ground: an empty overlap in this game means open
    /// space or water just as often as it means walkable floor. A candidate must positively hit a
    /// non-trigger collider on the ground probe below the feet.
    /// </summary>
    internal static bool IsStandableSpot(Vector3 candidate, Vector3 anchor)
    {
        // Must not overlap the partner: arriving inside them reads as a bug.
        if ((candidate - anchor).sqrMagnitude < 0.6f * 0.6f)
        {
            return false;
        }

        if (!IsSpotClear(candidate))
        {
            return false;
        }

        return HasGroundBeneath(candidate);
    }

    /// <summary>
    /// Positive ground test: casts a short ray downward and requires a solid, non-trigger hit.
    /// Returns false when physics is unavailable, so an unvalidatable spot is never accepted.
    /// </summary>
    private static bool HasGroundBeneath(Vector3 candidate)
    {
        try
        {
            RaycastHit2D hit = Physics2D.Raycast(
                new Vector2(candidate.x, candidate.y + 0.5f),
                Vector2.down,
                2.0f);

            return hit.collider != null && !hit.collider.isTrigger;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// Repositions a player and clears residual velocity so they do not slide after arriving.
    /// Returns false when the contract is unavailable, in which case no teleport happens at all.
    /// </summary>
    internal static bool TryReposition(object? player, Vector3 destination)
    {
        EnsureResolved();

        if (player is not Component component)
        {
            return false;
        }

        try
        {
            Transform transform = component.transform;
            if (transform == null)
            {
                return false;
            }

            transform.position = new Vector3(destination.x, destination.y, transform.position.z);

            if (_rigidbody2DType != null && _getComponentMethod != null)
            {
                object? body = _getComponentMethod.Invoke(component, new object[] { _rigidbody2DType });
                if (UnityLiveness.IsAlive(body))
                {
                    PropertyInfo? velocityProperty = _rigidbody2DType.GetProperty("velocity", InstanceFlags);
                    if (velocityProperty?.CanWrite == true)
                    {
                        velocityProperty.SetValue(body, Vector2.zero);
                    }
                }
            }

            return true;
        }
        catch
        {
            return false;
        }
    }
}
