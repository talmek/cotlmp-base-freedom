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

        public object? StartCoroutine(System.Collections.IEnumerator routine)
        {
            return routine;
        }

        public void StopCoroutine(object routine)
        {
        }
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

        public static GameObject? FindGameObjectWithTag(string tag)
        {
            return null;
        }

        public Component? GetComponent(System.Type componentType)
        {
            return null;
        }

        public void SetActive(bool value)
        {
            activeSelf = value;
        }

        public T AddComponent<T>()
            where T : Object, new()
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
        public Vector3 right { get; set; }
        public Quaternion localRotation { get; set; }

        public void SetParent(Transform? parentTransform, bool worldPositionStays)
        {
            parent = parentTransform;
        }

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
        public Vector2 sizeDelta { get; set; }

        // Defaults deliberately match Unity's, so a test can tell "explicitly set" from "inherited".
        public Vector2 anchorMin { get; set; } = new Vector2(0.5f, 0.5f);
        public Vector2 anchorMax { get; set; } = new Vector2(0.5f, 0.5f);
        public Vector2 pivot { get; set; } = new Vector2(0.5f, 0.5f);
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
        public int sortingOrder { get; set; }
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

        public static T GetBuiltinResource<T>(string path) where T : Object, new() => new();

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
        public static int frameCount { get; set; }
        public static float timeScale { get; set; } = 1.0f;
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

        public const float PI = 3.14159265f;
        public const float Rad2Deg = 57.29578f;

        public static float Sin(float value) => (float)Math.Sin(value);
        public static float Cos(float value) => (float)Math.Cos(value);
        public static float Sqrt(float value) => (float)Math.Sqrt(value);
        public static float Atan2(float y, float x) => (float)Math.Atan2(y, x);
        public static int RoundToInt(float value) => (int)Math.Round(value);
    }

    public struct Rect
    {
        public Rect(float x, float y, float width, float height)
        {
            xMin = x;
            yMin = y;
            this.width = width;
            this.height = height;
            xMax = x + width;
            yMax = y + height;
        }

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

        public static Vector2 zero => default;
        public static Vector2 down => new(0.0f, -1.0f);

        public static float Dot(Vector2 a, Vector2 b) => (a.x * b.x) + (a.y * b.y);

        public static Vector2 operator *(Vector2 v, float s) => new(v.x * s, v.y * s);
        public static Vector2 operator -(Vector2 a, Vector2 b) => new(a.x - b.x, a.y - b.y);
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

        public static Vector3 zero => default;

        public float sqrMagnitude => (x * x) + (y * y) + (z * z);
        public Vector3 normalized => this;

        public static float Distance(Vector3 a, Vector3 b)
        {
            float dx = a.x - b.x;
            float dy = a.y - b.y;
            float dz = a.z - b.z;
            return (float)Math.Sqrt((dx * dx) + (dy * dy) + (dz * dz));
        }

        public static Vector3 operator +(Vector3 a, Vector3 b) => new(a.x + b.x, a.y + b.y, a.z + b.z);
        public static Vector3 operator -(Vector3 a, Vector3 b) => new(a.x - b.x, a.y - b.y, a.z - b.z);
        public static Vector3 operator *(Vector3 v, float s) => new(v.x * s, v.y * s, v.z * s);
    }

    // ---- Minimal uGUI / rendering surface used by the cooperative overlays -------------------
    // Only the members the overlays actually touch. This is not a replica of Unity.

    public enum TextureFormat { RGBA32 }

    public enum FilterMode { Bilinear }

    public enum TextureWrapMode { Clamp }

    public enum TextAnchor { MiddleCenter }

    public enum HorizontalWrapMode { Overflow }

    public enum VerticalWrapMode { Overflow }

    public class Texture2D : Object
    {
        public Texture2D(int width, int height, TextureFormat format, bool mipChain)
        {
        }

        public FilterMode filterMode { get; set; }
        public TextureWrapMode wrapMode { get; set; }

        public void SetPixel(int x, int y, Color color)
        {
        }

        public void Apply(bool updateMipmaps)
        {
        }
    }

    public class Sprite : Object
    {
        public static Sprite Create(Texture2D texture, Rect rect, Vector2 pivot)
        {
            return new Sprite();
        }
    }

    public class Font : Object
    {
    }

    public static class LayerMask
    {
        public static int NameToLayer(string name)
        {
            return -1;
        }
    }

    public static class Screen
    {
        public static int width { get; set; } = 1920;
        public static int height { get; set; } = 1080;
    }

    public class Collider2D : Component
    {
        public bool isTrigger { get; set; }
    }

    public class Rigidbody2D : Component
    {
        public Vector2 velocity { get; set; }
    }

    public struct RaycastHit2D
    {
        public Collider2D? collider;
    }

    public static class Physics2D
    {
        public static Collider2D? OverlapCircle(Vector2 point, float radius)
        {
            return null;
        }

        public static Collider2D? OverlapCircle(Vector2 point, float radius, int layerMask)
        {
            return null;
        }

        public static RaycastHit2D Raycast(Vector2 origin, Vector2 direction, float distance)
        {
            return default;
        }

        public static RaycastHit2D Raycast(Vector2 origin, Vector2 direction, float distance, int layerMask)
        {
            return default;
        }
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
        public static Quaternion Euler(float x, float y, float z) => default;
        public static Quaternion identity => default;

        public float x;
        public float y;
        public float z;
        public float w;
    }
}

namespace UnityEngine.UI
{
    public class Image : Component
    {
        public Sprite? sprite { get; set; }
        public Color color { get; set; }
        public bool raycastTarget { get; set; }
        public RectTransform rectTransform { get; } = new();
    }

    public class Text : Component
    {
        public string text { get; set; } = string.Empty;
        public Color color { get; set; }
        public TextAnchor alignment { get; set; }
        public int fontSize { get; set; }
        public bool raycastTarget { get; set; }
        public HorizontalWrapMode horizontalOverflow { get; set; }
        public VerticalWrapMode verticalOverflow { get; set; }
        public Font? font { get; set; }
        public RectTransform rectTransform { get; } = new();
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
