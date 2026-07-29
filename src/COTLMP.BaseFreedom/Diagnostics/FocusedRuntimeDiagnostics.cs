using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using BepInEx.Logging;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityCamera = UnityEngine.Camera;

namespace COTLMP.BaseFreedom.Diagnostics;

internal static class FocusedRuntimeDiagnostics
{
    private static readonly string[] InterestingMemberTerms =
    {
        "player",
        "controller",
        "input",
        "device",
        "slot",
        "index",
        "assigned",
        "selected",
        "keyboard",
        "mouse",
        "gamepad",
        "joystick",
        "target",
        "follow",
        "distance",
        "zoom",
        "offset",
        "center",
        "bound",
        "camera"
    };

    internal static void LogSnapshot(ManualLogSource log, bool includeMemberInventory)
    {
        LogPlayerRoots(log);
        LogCoopAssignOptions(log);
        LogRewiredState(log, includeMemberInventory);
        LogCoopManagerState(log, includeMemberInventory);
        LogCotlmpState(log, includeMemberInventory);
        LogPrimaryCameraControllerState(log, includeMemberInventory);
    }

    private static void LogPlayerRoots(ManualLogSource log)
    {
        GameObject[] roots = Resources.FindObjectsOfTypeAll<MonoBehaviour>()
            .Where(behaviour => behaviour != null)
            .Select(behaviour => behaviour.gameObject)
            .Where(gameObject => IsLoadedRuntimeObject(gameObject) && IsPlayerRootName(gameObject.name))
            .GroupBy(gameObject => gameObject.GetInstanceID())
            .Select(group => group.First())
            .OrderBy(gameObject => gameObject.name, StringComparer.OrdinalIgnoreCase)
            .ToArray();

        log.LogInfo($"[BF-FOCUS] PLAYER_ROOTS count={roots.Length}");

        foreach (GameObject root in roots)
        {
            string components = string.Join(
                ",",
                root.GetComponents<Component>()
                    .Where(component => component != null && component is not Transform)
                    .Select(component => component.GetType().FullName ?? component.GetType().Name)
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .OrderBy(name => name, StringComparer.OrdinalIgnoreCase)
                    .Select(Sanitize));

            log.LogInfo(
                $"[BF-FOCUS] PLAYER_ROOT id={root.GetInstanceID()} name={Sanitize(root.name)} " +
                $"scene={Sanitize(root.scene.name)} active={root.activeInHierarchy} " +
                $"position={FormatVector(root.transform.position)} path={Sanitize(GetHierarchyPath(root.transform))} " +
                $"components={components}");
        }
    }

    private static void LogCoopAssignOptions(ManualLogSource log)
    {
        MonoBehaviour[] options = Resources.FindObjectsOfTypeAll<MonoBehaviour>()
            .Where(behaviour => behaviour != null)
            .Where(behaviour => string.Equals(
                behaviour.GetType().Name,
                "CoopAssignInputOption",
                StringComparison.OrdinalIgnoreCase))
            .Where(behaviour => IsLoadedRuntimeObject(behaviour.gameObject))
            .OrderBy(behaviour => GetHierarchyPath(behaviour.transform), StringComparer.OrdinalIgnoreCase)
            .ToArray();

        log.LogInfo($"[BF-INPUT] ASSIGN_OPTIONS count={options.Length}");

        foreach (MonoBehaviour option in options)
        {
            string state = DescribeInterestingMembers(option, option.GetType(), staticOnly: false, includeInventory: false);
            log.LogInfo(
                $"[BF-INPUT] ASSIGN_OPTION id={option.GetInstanceID()} active={option.gameObject.activeInHierarchy} " +
                $"enabled={option.enabled} path={Sanitize(GetHierarchyPath(option.transform))} state={state}");
        }
    }

    private static void LogRewiredState(ManualLogSource log, bool includeMemberInventory)
    {
        Type? reInputType = FindLoadedType("Rewired.ReInput");
        if (reInputType == null)
        {
            log.LogInfo("[BF-INPUT] REWIRED unavailable=true");
            return;
        }

        object? ready = ReadMember(null, reInputType, "isReady", staticOnly: true);
        object? playersHelper = ReadMember(null, reInputType, "players", staticOnly: true);

        if (playersHelper == null)
        {
            log.LogInfo($"[BF-INPUT] REWIRED ready={DescribeValue(ready)} playersHelper=<unavailable>");
            return;
        }

        List<object> players = GetEnumerableMember(playersHelper, "Players")
            ?? InvokeEnumerableMethod(playersHelper, "GetPlayers")
            ?? new List<object>();

        log.LogInfo(
            $"[BF-INPUT] REWIRED ready={DescribeValue(ready)} playerCount={players.Count} " +
            $"helperType={Sanitize(playersHelper.GetType().FullName)}");

        foreach (object player in players.OrderBy(GetPlayerSortKey))
        {
            object? id = ReadMember(player, player.GetType(), "id", staticOnly: false);
            object? name = ReadMember(player, player.GetType(), "name", staticOnly: false);
            object? isPlaying = ReadMember(player, player.GetType(), "isPlaying", staticOnly: false);
            object? controllers = ReadMember(player, player.GetType(), "controllers", staticOnly: false);

            string controllerState = controllers == null
                ? "<unavailable>"
                : DescribeInterestingMembers(controllers, controllers.GetType(), staticOnly: false, includeInventory: false);

            log.LogInfo(
                $"[BF-INPUT] REWIRED_PLAYER id={DescribeValue(id)} name={DescribeValue(name)} " +
                $"isPlaying={DescribeValue(isPlaying)} controllers={controllerState}");
        }

        if (includeMemberInventory)
        {
            log.LogInfo(
                $"[BF-INPUT] REWIRED_HELPER_MEMBERS " +
                DescribeInterestingMembers(playersHelper, playersHelper.GetType(), staticOnly: false, includeInventory: true));
        }
    }

    private static void LogCoopManagerState(ManualLogSource log, bool includeMemberInventory)
    {
        MonoBehaviour[] managers = Resources.FindObjectsOfTypeAll<MonoBehaviour>()
            .Where(behaviour => behaviour != null)
            .Where(behaviour => string.Equals(behaviour.GetType().Name, "CoopManager", StringComparison.OrdinalIgnoreCase))
            .Where(behaviour => IsLoadedRuntimeObject(behaviour.gameObject))
            .ToArray();

        log.LogInfo($"[BF-INPUT] COOP_MANAGERS count={managers.Length}");

        foreach (MonoBehaviour manager in managers)
        {
            string state = DescribeInterestingMembers(
                manager,
                manager.GetType(),
                staticOnly: false,
                includeInventory: includeMemberInventory);

            log.LogInfo(
                $"[BF-INPUT] COOP_MANAGER id={manager.GetInstanceID()} active={manager.gameObject.activeInHierarchy} " +
                $"path={Sanitize(GetHierarchyPath(manager.transform))} state={state}");
        }
    }

    private static void LogCotlmpState(ManualLogSource log, bool includeMemberInventory)
    {
        Type? patchesType = FindLoadedType("COTLMultiplayerExpansion.Patches");
        if (patchesType == null)
        {
            log.LogInfo("[BF-INPUT] COTLMP_PATCH_STATE unavailable=true");
            return;
        }

        string state = DescribeInterestingMembers(
            null,
            patchesType,
            staticOnly: true,
            includeInventory: includeMemberInventory);

        log.LogInfo($"[BF-INPUT] COTLMP_PATCH_STATE type={Sanitize(patchesType.FullName)} state={state}");
    }

    private static void LogPrimaryCameraControllerState(ManualLogSource log, bool includeMemberInventory)
    {
        UnityCamera? camera = Resources.FindObjectsOfTypeAll<UnityCamera>()
            .Where(cameraCandidate => cameraCandidate != null)
            .Where(cameraCandidate => IsLoadedRuntimeObject(cameraCandidate.gameObject))
            .Where(cameraCandidate => cameraCandidate.gameObject.activeInHierarchy && cameraCandidate.enabled)
            .OrderByDescending(cameraCandidate => cameraCandidate.GetComponents<Component>()
                .Any(component => component != null && string.Equals(
                    component.GetType().Name,
                    "CameraFollowTarget",
                    StringComparison.OrdinalIgnoreCase)))
            .ThenBy(cameraCandidate => cameraCandidate.depth)
            .FirstOrDefault();

        if (camera == null)
        {
            log.LogInfo("[BF-CAMERA] PRIMARY unavailable=true");
            return;
        }

        log.LogInfo(
            $"[BF-CAMERA] PRIMARY id={camera.GetInstanceID()} path={Sanitize(GetHierarchyPath(camera.transform))} " +
            $"position={FormatVector(camera.transform.position)} rotation={FormatVector(camera.transform.eulerAngles)} " +
            $"orthographic={camera.orthographic} orthoSize={Format(camera.orthographicSize)} fov={Format(camera.fieldOfView)}");

        IEnumerable<Component> components = camera.GetComponents<Component>()
            .Concat(camera.transform.parent == null
                ? Array.Empty<Component>()
                : camera.transform.parent.GetComponents<Component>())
            .Where(component => component != null)
            .Where(component => IsCameraControllerType(component.GetType()));

        foreach (Component component in components
                     .GroupBy(item => item.GetInstanceID())
                     .Select(group => group.First())
                     .OrderBy(item => item.GetType().FullName, StringComparer.OrdinalIgnoreCase))
        {
            string state = DescribeInterestingMembers(
                component,
                component.GetType(),
                staticOnly: false,
                includeInventory: includeMemberInventory);

            log.LogInfo(
                $"[BF-CAMERA] CONTROLLER type={Sanitize(component.GetType().FullName)} " +
                $"object={Sanitize(component.gameObject.name)} state={state}");
        }
    }

    private static bool IsCameraControllerType(Type type)
    {
        string name = type.FullName ?? type.Name;
        return name.IndexOf("CameraFollowTarget", StringComparison.OrdinalIgnoreCase) >= 0
               || name.IndexOf("CameraManager", StringComparison.OrdinalIgnoreCase) >= 0
               || name.IndexOf("CameraControls", StringComparison.OrdinalIgnoreCase) >= 0;
    }

    private static bool IsPlayerRootName(string name)
    {
        return string.Equals(name, "PlayerPrefab(Clone)", StringComparison.OrdinalIgnoreCase)
               || name.StartsWith("COOP PLAYER", StringComparison.OrdinalIgnoreCase)
               || name.StartsWith("COTLMP PLAYER", StringComparison.OrdinalIgnoreCase);
    }

    private static bool IsLoadedRuntimeObject(GameObject gameObject)
    {
        Scene scene = gameObject.scene;
        return scene.IsValid() && scene.isLoaded;
    }

    private static Type? FindLoadedType(string fullName)
    {
        foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
        {
            try
            {
                Type? type = assembly.GetType(fullName, throwOnError: false, ignoreCase: false);
                if (type != null)
                {
                    return type;
                }
            }
            catch
            {
                // Some optional assemblies can reject reflection while loading. They are skipped.
            }
        }

        return null;
    }

    private static string DescribeInterestingMembers(
        object? instance,
        Type type,
        bool staticOnly,
        bool includeInventory)
    {
        BindingFlags flags = BindingFlags.Public | BindingFlags.NonPublic |
                             (staticOnly ? BindingFlags.Static : BindingFlags.Instance);

        var values = new List<string>();
        var inventory = new List<string>();

        foreach (FieldInfo field in type.GetFields(flags).OrderBy(field => field.Name, StringComparer.OrdinalIgnoreCase))
        {
            if (!MatchesInterestingTerm(field.Name))
            {
                continue;
            }

            inventory.Add($"field:{field.Name}");
            try
            {
                values.Add($"{field.Name}={DescribeValue(field.GetValue(staticOnly ? null : instance))}");
            }
            catch (Exception exception)
            {
                values.Add($"{field.Name}=<error:{Sanitize(exception.GetType().Name)}>");
            }
        }

        foreach (PropertyInfo property in type.GetProperties(flags)
                     .Where(property => property.GetIndexParameters().Length == 0)
                     .OrderBy(property => property.Name, StringComparer.OrdinalIgnoreCase))
        {
            MethodInfo? getter = property.GetGetMethod(nonPublic: true);
            if (getter == null || getter.IsStatic != staticOnly || !MatchesInterestingTerm(property.Name))
            {
                continue;
            }

            inventory.Add($"property:{property.Name}");
            try
            {
                values.Add($"{property.Name}={DescribeValue(property.GetValue(staticOnly ? null : instance, null))}");
            }
            catch (Exception exception)
            {
                values.Add($"{property.Name}=<error:{Sanitize(exception.GetType().Name)}>");
            }
        }

        string valueText = values.Count == 0 ? "<no-matching-values>" : string.Join(";", values);
        if (!includeInventory)
        {
            return valueText;
        }

        string inventoryText = inventory.Count == 0 ? "<none>" : string.Join(",", inventory);
        return $"values=[{valueText}] members=[{inventoryText}]";
    }

    private static object? ReadMember(object? instance, Type type, string name, bool staticOnly)
    {
        BindingFlags flags = BindingFlags.Public | BindingFlags.NonPublic |
                             (staticOnly ? BindingFlags.Static : BindingFlags.Instance) |
                             BindingFlags.IgnoreCase;

        try
        {
            PropertyInfo? property = type.GetProperty(name, flags);
            if (property != null && property.GetIndexParameters().Length == 0)
            {
                return property.GetValue(staticOnly ? null : instance, null);
            }

            FieldInfo? field = type.GetField(name, flags);
            return field?.GetValue(staticOnly ? null : instance);
        }
        catch
        {
            return null;
        }
    }

    private static List<object>? GetEnumerableMember(object instance, string memberName)
    {
        object? value = ReadMember(instance, instance.GetType(), memberName, staticOnly: false);
        return ToObjectList(value);
    }

    private static List<object>? InvokeEnumerableMethod(object instance, string methodName)
    {
        try
        {
            MethodInfo? method = instance.GetType().GetMethod(
                methodName,
                BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance,
                binder: null,
                types: Type.EmptyTypes,
                modifiers: null);

            return method == null ? null : ToObjectList(method.Invoke(instance, null));
        }
        catch
        {
            return null;
        }
    }

    private static List<object>? ToObjectList(object? value)
    {
        if (value is not IEnumerable enumerable || value is string)
        {
            return null;
        }

        var result = new List<object>();
        foreach (object? item in enumerable)
        {
            if (item != null)
            {
                result.Add(item);
            }
        }

        return result;
    }

    private static int GetPlayerSortKey(object player)
    {
        object? id = ReadMember(player, player.GetType(), "id", staticOnly: false);
        return id is int integer ? integer : int.MaxValue;
    }

    private static bool MatchesInterestingTerm(string name)
    {
        return InterestingMemberTerms.Any(term =>
            name.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0);
    }

    private static string DescribeValue(object? value)
    {
        if (value == null)
        {
            return "<null>";
        }

        if (value is string text)
        {
            return Sanitize(text);
        }

        Type valueType = value.GetType();
        if (valueType.IsPrimitive || valueType.IsEnum || value is decimal)
        {
            return Convert.ToString(value, CultureInfo.InvariantCulture) ?? "<null>";
        }

        if (value is UnityEngine.Object unityObject)
        {
            return unityObject == null
                ? "<destroyed>"
                : $"{Sanitize(unityObject.GetType().Name)}:{Sanitize(unityObject.name)}#{unityObject.GetInstanceID()}";
        }

        if (value is IEnumerable enumerable)
        {
            var items = new List<string>();
            foreach (object? item in enumerable)
            {
                if (items.Count >= 8)
                {
                    items.Add("...");
                    break;
                }

                items.Add(DescribeValue(item));
            }

            return $"[{string.Join(",", items)}]";
        }

        return $"<{Sanitize(valueType.FullName ?? valueType.Name)}>";
    }

    private static string GetHierarchyPath(Transform transform)
    {
        var names = new Stack<string>();
        Transform? current = transform;

        while (current != null)
        {
            names.Push(current.name);
            current = current.parent;
        }

        return string.Join("/", names);
    }

    private static string FormatVector(Vector3 value)
    {
        return $"({Format(value.x)},{Format(value.y)},{Format(value.z)})";
    }

    private static string Format(float value)
    {
        return value.ToString("0.###", CultureInfo.InvariantCulture);
    }

    private static string Sanitize(string? value)
    {
        return string.IsNullOrEmpty(value)
            ? "<empty>"
            : value.Replace('\r', ' ').Replace('\n', ' ').Replace('|', '/');
    }
}
