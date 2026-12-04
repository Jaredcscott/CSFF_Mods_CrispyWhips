using CSFFModFramework.Data;
using CSFFModFramework.Util;

namespace CSFFModFramework.Animals;

/// <summary>
/// The spawn-registration gap-filler: gets framework/mod NPCAgents into
/// `WorldSettings.NPCAgents` so `GameManager.Awake` creates a live InGameNPC for them
/// (saved runs route through LoadNPC with the same registry entry).
///
/// <para>Mechanism: a run-start hook at the END of `GameManager.InitializeStatsAndActions`
/// (`Patching/InitStatsHook`: since EA 0.70b the method is a coroutine, so the hook sits on its
/// compiled MoveNext; a postfix on the method itself would now run before its body) appends queued agents to `GameManager.CurrentGamemode.World.NPCAgents` — gamemode-correct,
/// pre-`CreateNPC`/`CreateDutiesDict`, and re-applied idempotently every run start. StartingEnv
/// is always Env_SpiritWorld; the agent's own lifecycle actions move it on-stage (vanilla
/// registry pattern: 28 of 29 entries start in the Spirit World).</para>
///
/// <para>Why `InitializeStatsAndActions` and not an `Awake` prefix: `CurrentGamemode` is assigned
/// PARTWAY THROUGH `GameManager.Awake` (decomp: from `CurrentGameData.CurrentGamemode`), and the
/// `World.NPCAgents` consumption loop runs LATER in that same Awake. `InitializeStatsAndActions()`
/// is the game's own call on the statement immediately before that loop — so a postfix on it runs
/// after `CurrentGamemode.World` is populated and before the game consumes it. An Awake *prefix*
/// runs before the gamemode is even resolved (CurrentGamemode == null → skip). OnGMInitialized is
/// far too late — consumption already happened inside Awake (research §2.6).</para>
///
/// <para>String-based `SafePatcher.TryPatch("GameManager", ...)` is documented to fail
/// (ModCore ships a shadowing GameManager type); the compile-time `typeof(GameManager)`
/// reference is the proven form (root CLAUDE.md §Harmony Patching Pitfalls).</para>
/// </summary>
internal static class SpawnRegistrar
{
    /// <summary>Env_SpiritWorld CT4 — the off-stage parking environment.</summary>
    public const string SpiritWorldUid = "db69b1711fb0190419ce0c5466591772";

    private static readonly List<NPCAgent> _pending = new();
    private static bool _patched;

    // EA 0.66: NPCAgentSpawnSettings.SpawnedAgent became a private field (public GetAgent
    // reads it but has no setter, and also falls back to a preset's TemplateAgent, which is
    // not what we want here). Reflection read/write on the boxed struct is the only way to
    // get/set our own queued agent through this now-private field.
    private static readonly FieldInfo _spawnedAgentField =
        AccessTools.Field(typeof(NPCAgentSpawnSettings), "SpawnedAgent");

    // One guard for every use of the field. Without it a rename made GetSpawnedAgent read null for every
    // entry (so the "already registered" test never matched) and MakeSpawnSettings write nothing: each run
    // start appended one more entry with no agent in it, and no queued agent ever spawned, in silence.
    private static bool SpawnedAgentFieldPresent()
        => ReflectedField.Present(_spawnedAgentField, "NPCAgentSpawnSettings.SpawnedAgent",
            "spawn registration is unavailable, so no generated or queued mod animal will appear in a run");

    // Both callers run only behind SpawnedAgentFieldPresent (InjectIntoCurrentWorld returns first).
    private static NPCAgent GetSpawnedAgent(NPCAgentSpawnSettings settings)
        => _spawnedAgentField.GetValue(settings) as NPCAgent;

    private static NPCAgentSpawnSettings MakeSpawnSettings(NPCAgent agent, CardData startingEnv)
    {
        object boxed = new NPCAgentSpawnSettings { StartingEnv = startingEnv };
        _spawnedAgentField.SetValue(boxed, agent);
        return (NPCAgentSpawnSettings)boxed;
    }

    public static void Queue(NPCAgent agent)
    {
        if (agent != null && !_pending.Contains(agent)) _pending.Add(agent);
    }

    public static void ApplyPatch(Harmony harmony)
    {
        if (_patched) return;
        // No point installing a postfix that could only append agent-less entries.
        if (!SpawnedAgentFieldPresent()) return;
        try
        {
            if (!Patching.InitStatsHook.Register(harmony, "Animals.SpawnRegistrar", _ => InitStatsPostfix()))
            {
                Log.Error("Animals: GameManager.InitializeStatsAndActions could not be hooked, so spawn registration is unavailable");
                return;
            }
            _patched = true;
            Log.Debug("Animals: GameManager.InitializeStatsAndActions spawn-registration postfix armed");
        }
        catch (Exception ex)
        {
            Log.Error($"Animals: failed to patch GameManager.InitializeStatsAndActions: {Log.ExceptionText(ex)}");
        }
    }

    private static void InitStatsPostfix()
    {
        try { InjectIntoCurrentWorld(); }
        catch (Exception ex) { Log.Error($"Animals: spawn registration failed: {Log.ExceptionText(ex)}"); }
    }

    private static void InjectIntoCurrentWorld()
    {
        if (_pending.Count == 0) return;
        if (!SpawnedAgentFieldPresent()) return;

        var world = GameManager.CurrentGamemode ? GameManager.CurrentGamemode.World : null;
        if (world == null)
        {
            Log.Warn("Animals: InitializeStatsAndActions ran with no CurrentGamemode.World — spawn registration skipped this run");
            return;
        }

        var spiritWorld = GameRegistry.GetByUid<CardData>(SpiritWorldUid);
        if (spiritWorld == null)
        {
            Log.Error($"Animals: Env_SpiritWorld ({SpiritWorldUid}) not in registry — spawn registration skipped");
            return;
        }

        var entries = world.NPCAgents ?? Array.Empty<NPCAgentSpawnSettings>();
        int appended = 0;
        foreach (var agent in _pending)
        {
            if (entries.Any(e => ReferenceEquals(GetSpawnedAgent(e), agent))) continue;

            var grown = new NPCAgentSpawnSettings[entries.Length + 1];
            Array.Copy(entries, grown, entries.Length);
            grown[entries.Length] = MakeSpawnSettings(agent, spiritWorld);
            entries = grown;
            appended++;
        }

        if (appended > 0)
        {
            world.NPCAgents = entries;
            Log.Debug($"Animals: registered {appended} agent(s) in WorldSettings '{world.name}' ({entries.Length} total) — GameManager.Awake will create them");
        }
    }
}
