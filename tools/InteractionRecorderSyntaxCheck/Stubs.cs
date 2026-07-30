using System;
using System.Reflection;

namespace BepInEx.Logging
{
    public sealed class ManualLogSource
    {
        public void LogInfo(object data)
        {
        }

        public void LogWarning(object data)
        {
        }
    }
}

namespace HarmonyLib
{
    public sealed class Harmony
    {
        public MethodInfo? Patch(
            MethodBase original,
            HarmonyMethod? prefix = null,
            HarmonyMethod? postfix = null,
            HarmonyMethod? transpiler = null,
            HarmonyMethod? finalizer = null)
        {
            return null;
        }
    }

    public sealed class HarmonyMethod
    {
        public HarmonyMethod(Type type, string name)
        {
        }

        public int priority { get; set; }
    }

    public static class AccessTools
    {
        public static Type? TypeByName(string name)
        {
            return null;
        }

        public static MethodInfo? EnumeratorMoveNext(MethodBase method)
        {
            return null;
        }
    }
}

namespace COTLMP.BaseFreedom
{
    internal sealed class StubConfigEntry<T>
    {
        internal T Value { get; set; } = default!;
    }

    internal sealed class PluginConfig
    {
        internal StubConfigEntry<bool> InteractionRecorderEnabled { get; } = new();
        internal StubConfigEntry<float> InteractionRecorderIntervalSeconds { get; } = new();
        internal StubConfigEntry<string> InteractionRecorderKeywords { get; } = new();
        internal StubConfigEntry<int> InteractionRecorderMaximumObjects { get; } = new();
        internal StubConfigEntry<bool> InteractionRecorderLogMemberValues { get; } = new();
        internal StubConfigEntry<bool> IndependentPlantingEnabled { get; } = new();
        internal StubConfigEntry<bool> IndependentFollowerInteractionsEnabled { get; } = new();
    }
}

namespace UnityEngine
{
    public class Object
    {
        public string name { get; set; } = string.Empty;

        public int GetInstanceID()
        {
            return 0;
        }
    }

    public class Component : Object
    {
        public GameObject gameObject { get; } = new();
        public Transform transform { get; } = new();

        public T? GetComponentInParent<T>() where T : class
        {
            return null;
        }
    }

    public class MonoBehaviour : Component
    {
        public bool enabled { get; set; }
    }

    public class GameObject : Object
    {
        public SceneManagement.Scene scene { get; set; }
        public bool activeInHierarchy { get; set; }
    }

    public class Transform : Object
    {
        public Transform? parent { get; set; }
        public Vector3 position { get; set; }
        public Vector3 localPosition { get; set; }
        public Vector3 localScale { get; set; }

        public T? GetComponentInParent<T>() where T : class
        {
            return null;
        }

        public Vector3 TransformPoint(Vector3 point)
        {
            return point;
        }

        public bool IsChildOf(Transform parentTransform)
        {
            return false;
        }
    }

    public class RectTransform : Transform
    {
        public Rect rect { get; set; }
        public Vector2 anchoredPosition { get; set; }
    }

    public class Camera : Component
    {
        public static Camera? main { get; set; }

        public Vector3 WorldToScreenPoint(Vector3 position)
        {
            return position;
        }
    }

    public class Canvas : Component
    {
        public static event Action? willRenderCanvases;

        public RenderMode renderMode { get; set; }
        public Camera? worldCamera { get; set; }
        public float scaleFactor { get; set; } = 1.0f;

        public static void RaiseWillRenderCanvases()
        {
            willRenderCanvases?.Invoke();
        }
    }

    public enum RenderMode
    {
        ScreenSpaceOverlay,
        ScreenSpaceCamera,
        WorldSpace
    }

    public static class RectTransformUtility
    {
        public static bool ScreenPointToLocalPointInRectangle(
            RectTransform rect,
            Vector2 screenPoint,
            Camera? camera,
            out Vector2 localPoint)
        {
            localPoint = screenPoint;
            return true;
        }
    }

    public static class Resources
    {
        public static Object? Load(string path)
        {
            return null;
        }

        public static T[] FindObjectsOfTypeAll<T>()
        {
            return Array.Empty<T>();
        }
    }

    public static class Time
    {
        public static float unscaledTime { get; set; }
        public static float unscaledDeltaTime { get; set; }
    }

    public static class Mathf
    {
        public static float Max(float left, float right)
        {
            return Math.Max(left, right);
        }

        public static float Clamp(float value, float minimum, float maximum)
        {
            return Math.Max(minimum, Math.Min(maximum, value));
        }
    }

    public struct Rect
    {
        public float xMin;
        public float xMax;
        public float yMin;
        public float yMax;
        public float width;
        public float height;
    }

    public struct Vector2
    {
        public Vector2(float x, float y)
        {
            this.x = x;
            this.y = y;
        }

        public float x;
        public float y;
    }

    public struct Vector3
    {
        public Vector3(float x, float y, float z)
        {
            this.x = x;
            this.y = y;
            this.z = z;
        }

        public float x;
        public float y;
        public float z;
    }

    public struct Quaternion
    {
        public float x;
        public float y;
        public float z;
        public float w;
    }
}

namespace UnityEngine.SceneManagement
{
    public struct Scene : IEquatable<Scene>
    {
        public bool isLoaded { get; set; }
        public string name { get; set; }
        public int handle { get; set; }

        public bool IsValid()
        {
            return true;
        }

        public bool Equals(Scene other)
        {
            return handle == other.handle;
        }

        public override bool Equals(object? obj)
        {
            return obj is Scene other && Equals(other);
        }

        public override int GetHashCode()
        {
            return handle;
        }

        public static bool operator ==(Scene left, Scene right)
        {
            return left.Equals(right);
        }

        public static bool operator !=(Scene left, Scene right)
        {
            return !left.Equals(right);
        }
    }

    public static class SceneManager
    {
        public static event Action<Scene, Scene>? activeSceneChanged;

        public static Scene GetActiveScene()
        {
            return default;
        }

        public static void RaiseActiveSceneChanged(Scene previous, Scene next)
        {
            activeSceneChanged?.Invoke(previous, next);
        }
    }
}
