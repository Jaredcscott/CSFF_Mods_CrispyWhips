using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;

namespace Advanced_Copper_Tools.Patcher
{
    /// <summary>
    /// Runs this mod's run-start hooks when <c>GameManager.InitializeStatsAndActions</c> FINISHES, on every run
    /// start (a new game, a load, every save-reload).
    ///
    /// <para>EA 0.70b made <c>InitializeStatsAndActions</c> a coroutine (<c>private IEnumerator</c>, started by
    /// <c>InitializeGame</c> through <c>StartCoroutineEx</c> and awaited before the NPCAgent spawn loop,
    /// <c>.decomp/GameManager.cs</c>); through EA 0.69e it was a <c>private void</c>. A Harmony postfix on an
    /// iterator method runs when the enumerator is BUILT, before any of its body (the AllData sweep, the stat
    /// init, the perk application), so every postfix written for the void method would now run too early. This
    /// patches the compiled <c>MoveNext</c> instead (<c>AccessTools.EnumeratorMoveNext</c>: reached only through
    /// <c>IEnumerator</c> dispatch, so it is never inlined into a caller; root CLAUDE.md "Harmony Patching
    /// Pitfalls") and fires once, on the call that returns false, when the body has run to its end. That is the
    /// point the void method's postfix ran at, and it is still before <c>InitializeGame</c> resumes into the
    /// NPCAgent loop. On a build where the method is still void, it patches the method itself.</para>
    ///
    /// <para>Each hook runs in its own try/catch, so one failing hook neither skips the others nor throws into
    /// the game's coroutine. A copy of this class lives in each mod that needs it, on purpose: a framework API
    /// for it would raise every such mod's framework floor on Nexus. The shape is gated by
    /// <c>Development_Tools/Tests/Framework-IteratorBuilderPostfix.Tests.ps1</c>.</para>
    /// </summary>
    internal static class InitStatsHook
    {
        private static readonly List<KeyValuePair<string, Action<object>>> _hooks = new List<KeyValuePair<string, Action<object>>>();
        private static readonly HashSet<string> _warned = new HashSet<string>();
        private static bool _patched;
        private static bool _failed;
        private static FieldInfo _thisField;
        private static object _lastFinished;

        /// <summary>
        /// Adds <paramref name="hook"/> (handed the initialising GameManager, or null if it could not be read) to
        /// the hooks run when <paramref name="initStats"/> finishes, patching it on the first call. Returns false
        /// when the method could not be patched, after one warning.
        /// </summary>
        internal static bool Register(Harmony harmony, MethodInfo initStats, string name, Action<object> hook)
        {
            if (hook == null) return false;
            if (!_patched && !_failed)
            {
                try
                {
                    var moveNext = initStats == null ? null : AccessTools.EnumeratorMoveNext(initStats);
                    if (moveNext != null)
                    {
                        _thisField = FindThisField(moveNext.DeclaringType, initStats.DeclaringType);
                        harmony.Patch(moveNext, postfix: new HarmonyMethod(typeof(InitStatsHook), nameof(MoveNext_Postfix)));
                        _patched = true;
                    }
                    else if (initStats != null && initStats.ReturnType == typeof(void))
                    {
                        harmony.Patch(initStats, postfix: new HarmonyMethod(typeof(InitStatsHook), nameof(Void_Postfix)));
                        _patched = true;
                    }
                    else
                    {
                        _failed = true;
                        Plugin.Logger.LogWarning("[InitStatsHook] GameManager.InitializeStatsAndActions is neither a coroutine nor a void method, so this mod's run-start hooks do not run. The game has probably changed it: re-read .decomp/GameManager.cs.");
                    }
                }
                catch (Exception ex)
                {
                    _failed = true;
                    Plugin.Logger.LogWarning("[InitStatsHook] patching GameManager.InitializeStatsAndActions failed, so this mod's run-start hooks do not run: " + (ex.InnerException?.ToString() ?? ex.ToString()));
                }
            }
            if (!_patched) return false;
            _hooks.Add(new KeyValuePair<string, Action<object>>(name, hook));
            return true;
        }

        // The compiler stores the iterator's "this" in a field named <>4__this; fall back to the first field of
        // the declaring type's own type, so a renamed field still finds it.
        private static FieldInfo FindThisField(Type stateMachine, Type owner)
        {
            if (stateMachine == null) return null;
            var named = AccessTools.Field(stateMachine, "<>4__this");
            if (named != null) return named;
            foreach (var field in stateMachine.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
            {
                if (owner != null && field.FieldType == owner) return field;
            }
            return null;
        }

        private static void MoveNext_Postfix(object __instance, bool __result)
        {
            // true: the body yielded and will resume; false: it has run to its end. A finished enumerator answers
            // false again if it is ever asked again, so the instance is remembered and fires once.
            if (__result || ReferenceEquals(__instance, _lastFinished)) return;
            _lastFinished = __instance;
            object gm = null;
            try { gm = _thisField?.GetValue(__instance); }
            catch (Exception ex) { WarnOnce("this", "the initialising GameManager could not be read from the coroutine (" + ex.GetType().Name + "); hooks get null"); }
            if (gm == null && _thisField == null) WarnOnce("this-field", "the coroutine has no GameManager field; hooks get null");
            RunHooks(gm);
        }

        private static void Void_Postfix(object __instance) => RunHooks(__instance);

        private static void RunHooks(object gm)
        {
            for (int i = 0; i < _hooks.Count; i++)
            {
                try { _hooks[i].Value(gm); }
                catch (Exception ex) { WarnOnce("hook:" + _hooks[i].Key, _hooks[i].Key + " threw at run start: " + (ex.InnerException?.ToString() ?? ex.ToString())); }
            }
        }

        private static void WarnOnce(string cause, string message)
        {
            if (_warned.Add(cause)) Plugin.Logger.LogWarning("[InitStatsHook] " + message);
        }
    }
}
