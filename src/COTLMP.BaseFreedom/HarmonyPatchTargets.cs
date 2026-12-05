using System;
using System.Collections.Generic;
using System.Reflection;

namespace COTLMP.BaseFreedom;

/// <summary>
/// Validates a Harmony target before it is patched.
///
/// Two mistakes produced every "You should only patch implemented methods/constructors" warning this
/// plugin emitted:
///
/// <list type="number">
/// <item><c>type.GetMethods(...)</c> without <c>DeclaredOnly</c> returns methods a concrete type
///   only <em>inherits</em>. The <c>MethodInfo</c> then has the derived type as its
///   <c>ReflectedType</c> while its body lives on the base, and Harmony asks for the declared one.
///   Worse than the warning: patching it installs on the base method, so the patch fires for
///   <em>every</em> subclass — <c>UIMenuBase.Show(bool)</c> reached every menu in the game.</item>
/// <item>a method with no body — abstract, or an interface slot — cannot be patched at all.</item>
/// </list>
///
/// Everything here runs once, at startup.
/// </summary>
internal static class HarmonyPatchTargets
{
    /// <summary>Targets this plugin has already patched, so no method is instrumented twice.</summary>
    private static readonly HashSet<string> Registered = new(StringComparer.Ordinal);

    internal enum TargetRejection
    {
        None = 0,

        /// <summary>The method is inherited, not declared by the type we asked about.</summary>
        Inherited = 1,

        /// <summary>Abstract, extern or otherwise without IL to patch.</summary>
        NoBody = 2,

        /// <summary>Already patched by this plugin.</summary>
        Duplicate = 3
    }

    /// <summary>
    /// True when <paramref name="candidate"/> is declared by <paramref name="expectedType"/> and has
    /// a real implementation. Inherited members are rejected rather than silently promoted, because
    /// promoting them is exactly what turns a targeted patch into a global one.
    /// </summary>
    internal static bool IsDeclaredImplementation(MethodBase? candidate, Type expectedType)
    {
        return candidate != null &&
            candidate.DeclaringType == expectedType &&
            HasBody(candidate);
    }

    /// <summary>
    /// Validates a target and records it. <paramref name="rejection"/> says why a target was
    /// refused so the caller can log a concrete reason instead of swallowing it.
    /// </summary>
    internal static bool TryRegister(
        MethodBase? candidate,
        Type expectedType,
        out TargetRejection rejection)
    {
        rejection = TargetRejection.None;

        if (candidate == null || candidate.DeclaringType != expectedType)
        {
            rejection = TargetRejection.Inherited;
            return false;
        }

        if (!HasBody(candidate))
        {
            rejection = TargetRejection.NoBody;
            return false;
        }

        if (!Registered.Add(Describe(candidate)))
        {
            rejection = TargetRejection.Duplicate;
            return false;
        }

        return true;
    }

    /// <summary>Records a target that the caller resolved and validated itself.</summary>
    internal static bool TryRegister(MethodBase? candidate, out TargetRejection rejection)
    {
        rejection = TargetRejection.None;

        if (candidate == null || !HasBody(candidate))
        {
            rejection = TargetRejection.NoBody;
            return false;
        }

        if (!Registered.Add(Describe(candidate)))
        {
            rejection = TargetRejection.Duplicate;
            return false;
        }

        return true;
    }

    internal static bool HasBody(MethodBase method)
    {
        if (method.IsAbstract)
        {
            return false;
        }

        try
        {
            return method.GetMethodBody() != null;
        }
        catch
        {
            // A method whose body cannot even be read is not a safe target.
            return false;
        }
    }

    /// <summary>Stable identity used for duplicate detection and for logs.</summary>
    internal static string Describe(MethodBase method)
    {
        ParameterInfo[] parameters = method.GetParameters();
        return (method.DeclaringType?.FullName ?? "<unknown>") + "." + method.Name +
            "/" + parameters.Length.ToString(System.Globalization.CultureInfo.InvariantCulture);
    }

    /// <summary>Teardown, so a reload starts from a clean registry.</summary>
    internal static void Reset()
    {
        Registered.Clear();
    }

    internal static int RegisteredCount => Registered.Count;
}
