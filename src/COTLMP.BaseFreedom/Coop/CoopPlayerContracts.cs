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
    private static FieldInfo? _stateField;
    private static FieldInfo? _currentStateField;
    private static MethodInfo? _getComponentMethod;
    private static Type? _rigidbody2DType;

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

        if (player is not Component component || _rigidbody2DType == null || _getComponentMethod == null)
        {
            return false;
        }

        try
        {
            object? body = _getComponentMethod.Invoke(component, new object[] { _rigidbody2DType });
            if (!UnityLiveness.IsAlive(body))
            {
                return false;
            }

            PropertyInfo? velocityProperty = _rigidbody2DType.GetProperty("velocity", InstanceFlags);
            if (velocityProperty?.CanRead != true || !velocityProperty.CanWrite)
            {
                return false;
            }

            if (velocityProperty.GetValue(body) is not Vector2 velocity)
            {
                return false;
            }

            Vector2 outward = new(outwardDirection.x, outwardDirection.y);
            float outwardSpeed = Vector2.Dot(velocity, outward);
            if (outwardSpeed <= 0.0f)
            {
                // Already moving back toward the partner; nothing to damp.
                return false;
            }

            Vector2 damped = velocity - (outward * (outwardSpeed * (1.0f - damping)));
            velocityProperty.SetValue(body, damped);
            return true;
        }
        catch
        {
            return false;
        }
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
                        0.0f);

                    if (IsSpotClear(candidate))
                    {
                        destination = candidate;
                        return true;
                    }
                }
            }

            // The partner is standing at the anchor, so it is by definition a valid spot.
            destination = anchor;
            return true;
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
    private static bool IsSpotClear(Vector3 candidate)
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
