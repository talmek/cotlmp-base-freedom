using System;
using System.Reflection;
using HarmonyLib;

namespace COTLMP.BaseFreedom.Coop;

/// <summary>
/// Cached access to <c>UnityEngine.Input.GetKeyDown</c>.
///
/// <c>Input</c> lives in UnityEngine.InputLegacyModule, which this project deliberately does not
/// reference: tools/setup-references.ps1 copies a fixed set of assemblies, and adding a new
/// required reference would break every existing local checkout until it is re-run.
///
/// The delegate is resolved once on first use and cached. If the type or the method is missing the
/// helper reports false forever, which disables the optional hotkeys without affecting anything
/// else. Nothing here is reflected per frame.
/// </summary>
internal static class LegacyKeyInput
{
    private static Func<int, bool>? _getKeyDown;
    private static bool _resolved;
    private static bool _available;

    internal static bool IsAvailable
    {
        get
        {
            EnsureResolved();
            return _available;
        }
    }

    internal static bool GetKeyDown(int keyCode)
    {
        EnsureResolved();

        if (_getKeyDown == null)
        {
            return false;
        }

        try
        {
            return _getKeyDown(keyCode);
        }
        catch
        {
            // A single failure disables the hotkey path rather than throwing every frame.
            _getKeyDown = null;
            _available = false;
            return false;
        }
    }

    private static void EnsureResolved()
    {
        if (_resolved)
        {
            return;
        }

        _resolved = true;

        try
        {
            Type? inputType = AccessTools.TypeByName("UnityEngine.Input");
            Type? keyCodeType = AccessTools.TypeByName("UnityEngine.KeyCode");
            if (inputType == null || keyCodeType == null)
            {
                return;
            }

            MethodInfo? method = inputType.GetMethod(
                "GetKeyDown",
                BindingFlags.Static | BindingFlags.Public,
                binder: null,
                types: new[] { keyCodeType },
                modifiers: null);

            if (method == null)
            {
                return;
            }

            // Closed over nothing; the boxed enum is created per call but only while a hotkey
            // feature is enabled, which is off by default.
            _getKeyDown = keyCode =>
                method.Invoke(null, new[] { Enum.ToObject(keyCodeType, keyCode) }) is true;

            _available = true;
        }
        catch
        {
            _getKeyDown = null;
            _available = false;
        }
    }
}

/// <summary>
/// Key codes used by the optional hotkeys, kept as plain integers so the project does not need a
/// reference to UnityEngine.InputLegacyModule. Values match UnityEngine.KeyCode.
/// </summary>
internal static class CoopKeyCodes
{
    internal const int F6 = 289;
    internal const int F7 = 290;
    internal const int F10 = 293;
}
