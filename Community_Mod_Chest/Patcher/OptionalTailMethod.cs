using System;
using System.Reflection;

namespace CommunityModChest.Patcher
{
    /// <summary>
    /// Finds a game method by name and its LEADING parameter types, accepting any further parameters that are
    /// optional, and pads an Invoke argument list with their defaults. EA 0.70b appended defaulted parameters to
    /// members CMC reaches by name: <c>InGameNPC.GetStatValue(NPCStat _Stat, bool? _NotInBase = null)</c> and
    /// <c>GeneralCondition.ConditionsValid(..., bool _Debug = false, EnvID _Environment = default)</c>
    /// (<c>.decomp/</c>, EA 0.70b). An exact-types <c>GetMethod</c> then returns null, and
    /// <c>MethodInfo.Invoke</c> never fills optional parameters itself (a short array throws
    /// <c>TargetParameterCountException</c>), so every resident Trust read, guard marker read and the warden gate
    /// went silent or fell back. A leading type matches when the parameter accepts it, as the default binder did.
    /// </summary>
    internal static class OptionalTailMethod
    {
        internal static MethodInfo Find(Type type, string name, BindingFlags flags, params Type[] leading)
        {
            if (type == null || string.IsNullOrEmpty(name)) return null;
            leading = leading ?? Type.EmptyTypes;
            MethodInfo exact = null, tailed = null;
            foreach (var m in type.GetMethods(flags))
            {
                if (m.Name != name) continue;
                var ps = m.GetParameters();
                if (ps.Length < leading.Length) continue;
                bool match = true;
                for (int i = 0; i < leading.Length && match; i++)
                    match = leading[i] != null && ps[i].ParameterType.IsAssignableFrom(leading[i]);
                for (int i = leading.Length; i < ps.Length && match; i++) match = ps[i].IsOptional;
                if (!match) continue;
                if (ps.Length == leading.Length) { if (exact == null) exact = m; }
                else if (tailed == null) tailed = m;
            }
            return exact ?? tailed;
        }

        /// <summary><paramref name="leading"/> plus the default of every further parameter of <paramref name="method"/>
        /// (null where none is recorded, which Invoke turns into the type default for a value type).</summary>
        internal static object[] Args(MethodInfo method, params object[] leading)
        {
            leading = leading ?? new object[0];
            var ps = method.GetParameters();
            if (ps.Length <= leading.Length) return leading;
            var args = new object[ps.Length];
            Array.Copy(leading, args, leading.Length);
            for (int i = leading.Length; i < ps.Length; i++)
            {
                var d = ps[i].DefaultValue;
                args[i] = d == null || d is DBNull || d == Type.Missing ? null : d;
            }
            return args;
        }
    }
}
