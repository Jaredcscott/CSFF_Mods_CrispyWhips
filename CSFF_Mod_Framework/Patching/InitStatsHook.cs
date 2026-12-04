namespace CSFFModFramework.Patching;

/// <summary>
/// Runs the framework's run-start hooks when <c>GameManager.InitializeStatsAndActions</c> FINISHES, on every
/// run start (a new game, a load, every save-reload). Internal on purpose: content mods carry their own copy
/// (<c>Patcher/InitStatsHook.cs</c>) rather than a framework API that would raise their framework floor.
///
/// <para>EA 0.70b made <c>InitializeStatsAndActions</c> a coroutine (<c>private IEnumerator</c>, started by
/// <c>InitializeGame</c> through <c>StartCoroutineEx</c> and awaited before the NPCAgent spawn loop,
/// <c>.decomp/GameManager.cs</c>); through EA 0.69e it was a <c>private void</c>. A Harmony postfix on an
/// iterator method runs when the enumerator is BUILT, before any of its body (the AllData sweep, the stat
/// init, the perk application), so a postfix written for the void method would now run too early. This
/// patches the compiled <c>MoveNext</c> instead (<c>AccessTools.EnumeratorMoveNext</c>: reached only through
/// <c>IEnumerator</c> dispatch, so it is never inlined into a caller; root CLAUDE.md "Harmony Patching
/// Pitfalls") and fires once, on the call that returns false, when the body has run to its end. That is the
/// point the void method's postfix ran at, and it is still before <c>InitializeGame</c> resumes into the
/// NPCAgent loop, which <see cref="Animals.SpawnRegistrar"/> must precede. On a build where the method is
/// still void, it patches the method itself.</para>
///
/// <para>Each hook runs in its own try/catch, so one failing hook neither skips the others nor throws into
/// the game's coroutine. Gated by <c>Development_Tools/Tests/Framework-IteratorBuilderPostfix.Tests.ps1</c>.</para>
/// </summary>
internal static class InitStatsHook
{
    private static readonly List<KeyValuePair<string, Action<GameManager>>> _hooks = new();
    private static readonly HashSet<string> _warned = new();
    private static bool _patched;
    private static bool _failed;
    private static FieldInfo _thisField;
    private static object _lastFinished;

    /// <summary>
    /// Adds <paramref name="hook"/> (handed the initialising GameManager, or null if it could not be read) to
    /// the hooks run when InitializeStatsAndActions finishes, patching it on the first call. Returns false when
    /// the method could not be patched, after one warning.
    /// </summary>
    internal static bool Register(Harmony harmony, string name, Action<GameManager> hook)
    {
        if (hook == null) return false;
        if (!_patched && !_failed)
        {
            try
            {
                var initStats = AccessTools.Method(typeof(GameManager), "InitializeStatsAndActions");
                var moveNext = initStats == null ? null : AccessTools.EnumeratorMoveNext(initStats);
                if (moveNext != null)
                {
                    _thisField = FindThisField(moveNext.DeclaringType);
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
                    Util.Log.Warn(initStats == null
                        ? "InitStatsHook: GameManager.InitializeStatsAndActions not found, so the framework's run-start hooks (mod NPCAgent spawn registration, flavour synergy pairs) do not run."
                        : "InitStatsHook: GameManager.InitializeStatsAndActions is neither a coroutine nor a void method, so the framework's run-start hooks do not run. The game has probably changed it: re-read .decomp/GameManager.cs.");
                }
            }
            catch (Exception ex)
            {
                _failed = true;
                Util.Log.Warn($"InitStatsHook: patching GameManager.InitializeStatsAndActions failed, so the framework's run-start hooks do not run: {Util.Log.ExceptionText(ex)}");
            }
        }
        if (!_patched) return false;
        _hooks.Add(new KeyValuePair<string, Action<GameManager>>(name, hook));
        return true;
    }

    // The compiler stores the iterator's "this" in a field named <>4__this; fall back to the first
    // GameManager-typed field, so a renamed field still finds it.
    private static FieldInfo FindThisField(Type stateMachine)
    {
        if (stateMachine == null) return null;
        var named = AccessTools.Field(stateMachine, "<>4__this");
        if (named != null) return named;
        return stateMachine.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
            .FirstOrDefault(f => f.FieldType == typeof(GameManager));
    }

    private static void MoveNext_Postfix(object __instance, bool __result)
    {
        // true: the body yielded and will resume; false: it has run to its end. A finished enumerator answers
        // false again if it is ever asked again, so the instance is remembered and fires once.
        if (__result || ReferenceEquals(__instance, _lastFinished)) return;
        _lastFinished = __instance;
        GameManager gm = null;
        try { gm = _thisField?.GetValue(__instance) as GameManager; }
        catch (Exception ex) { WarnOnce("this", $"the initialising GameManager could not be read from the coroutine ({ex.GetType().Name}); hooks get null"); }
        if (_thisField == null) WarnOnce("this-field", "the coroutine has no GameManager field; hooks get null");
        RunHooks(gm);
    }

    private static void Void_Postfix(GameManager __instance) => RunHooks(__instance);

    private static void RunHooks(GameManager gm)
    {
        for (int i = 0; i < _hooks.Count; i++)
        {
            try { _hooks[i].Value(gm); }
            catch (Exception ex) { WarnOnce("hook:" + _hooks[i].Key, $"{_hooks[i].Key} threw at run start: {Util.Log.ExceptionText(ex)}"); }
        }
    }

    private static void WarnOnce(string cause, string message)
    {
        if (_warned.Add(cause)) Util.Log.Warn("InitStatsHook: " + message);
    }
}
