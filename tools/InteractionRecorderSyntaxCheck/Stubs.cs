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

        public void LogError(object data)
        {
        }

        public void LogDebug(object data)
        {
        }
    }
}

namespace HarmonyLib
{
    public sealed class Harmony
    {
        public Harmony(string id)
        {
        }

        public void UnpatchSelf()
        {
        }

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

// The real PluginConfig is compiled from src now, so the stub copy was removed. Only the BepInEx
// configuration and plugin-host surface it depends on is faked here.
namespace BepInEx.Configuration
{
    public sealed class ConfigEntry<T>
    {
        public ConfigEntry(T value)
        {
            Value = value;
        }

        public T Value { get; set; }
    }

    public sealed class ConfigFile
    {
        public ConfigEntry<T> Bind<T>(string section, string key, T defaultValue, string description)
        {
            return new ConfigEntry<T>(defaultValue);
        }
    }
}

namespace BepInEx
{
    [AttributeUsage(AttributeTargets.Class)]
    public sealed class BepInPluginAttribute : Attribute
    {
        public BepInPluginAttribute(string guid, string name, string version)
        {
        }
    }

    public abstract class BaseUnityPlugin : UnityEngine.MonoBehaviour
    {
        protected Logging.ManualLogSource Logger { get; } = new();
        protected Configuration.ConfigFile Config { get; } = new();
    }
}

namespace COTLMP.BaseFreedom.Diagnostics
{
    /// <summary>
    /// Minimal shim so Plugin.cs can be compiled and its controller wiring verified without also
    /// pulling the heavy Camera / Rewired surface that the real RuntimeDiagnostics needs. The shape
    /// mirrors the real type's constructor and lifecycle, so a change to either is still caught.
    /// </summary>
    internal sealed class RuntimeDiagnostics : IDisposable
    {
        internal RuntimeDiagnostics(BepInEx.Logging.ManualLogSource log, PluginConfig config)
        {
        }

        internal void Start()
        {
        }

        internal void Tick()
        {
        }

        public void Dispose()
        {
        }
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

        public static void Destroy(Object target)
        {
        }

        public static void DontDestroyOnLoad(Object target)
        {
        }
    }

    public class Component : Object
    {
        public GameObject gameObject { get; } = new();
        public Transform transform { get; } = new();

        public T? GetComponent<T>()
            where T : class
        {
            return null;
        }

        public T? GetComponentInParent<T>()
            where T : class
        {
            return null;
        }
    }

    public class MonoBehaviour : Component
    {
        public bool enabled { get; set; }
    }

    public class CanvasGroup : Component
    {
        public float alpha { get; set; } = 1.0f;
        public bool interactable { get; set; } = true;
        public bool blocksRaycasts { get; set; } = true;
    }

    public class GameObject : Object
    {
        public GameObject()
        {
        }

        public GameObject(string objectName)
        {
            name = objectName;
        }

        public SceneManagement.Scene scene { get; set; }
        public bool activeInHierarchy { get; set; }
        public bool activeSelf { get; set; }
        public Transform transform { get; } = new();

        public static GameObject? Find(string name)
        {
            return null;
        }

        public void SetActive(bool value)
        {
            activeSelf = value;
        }

        public T AddComponent<T>()
            where T : Component, new()
        {
            return new T();
        }

        public T[] GetComponents<T>()
        {
            return Array.Empty<T>();
        }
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

        public Vector3 WorldToViewportPoint(Vector3 position)
        {
            return position;
        }

        public Vector3 WorldToScreenPoint(Vector3 position)
        {
            return position;
        }
    }

    public class Canvas : Component
    {
        public static event Action? willRenderCanvases;

        public bool enabled { get; set; } = true;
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

        public static Object[] FindObjectsOfTypeAll(Type type)
        {
            return Array.Empty<Object>();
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

        public static float Min(float left, float right)
        {
            return Math.Min(left, right);
        }

        public static float Abs(float value)
        {
            return Math.Abs(value);
        }

        public static float MoveTowards(float current, float target, float maxDelta)
        {
            return Math.Abs(target - current) <= maxDelta ? target : current;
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

    public struct Color
    {
        public Color(float r, float g, float b, float a)
        {
            this.r = r;
            this.g = g;
            this.b = b;
            this.a = a;
        }

        public float r;
        public float g;
        public float b;
        public float a;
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

    public enum LoadSceneMode
    {
        Single = 0,
        Additive = 1
    }

    public static class SceneManager
    {
        public static event Action<Scene, Scene>? activeSceneChanged;
        public static event Action<Scene>? sceneUnloaded;
        public static event Action<Scene, LoadSceneMode>? sceneLoaded;

        public static Scene GetActiveScene()
        {
            return default;
        }

        public static void RaiseActiveSceneChanged(Scene previous, Scene next)
        {
            activeSceneChanged?.Invoke(previous, next);
        }

        public static void RaiseSceneUnloaded(Scene scene)
        {
            sceneUnloaded?.Invoke(scene);
        }

        public static void RaiseSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            sceneLoaded?.Invoke(scene, mode);
        }
    }
}
