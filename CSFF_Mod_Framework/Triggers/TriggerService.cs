using CSFFModFramework.Data;
using CSFFModFramework.Util;

namespace CSFFModFramework.Triggers;

/// <summary>
/// Runtime service that evaluates mod-defined spawn triggers on each in-game day rollover.
/// Each trigger specifies a card UID, spawn chance, frequency (in DTP units), and a MaxOnBoard cap.
/// When the frequency elapses, rolls the chance, checks the board count, and calls GiveCard if all pass.
///
/// <para>Polled via <c>Plugin.Update()</c>. Mirrors the pattern of <see cref="Wildlife.WildlifeRaidService"/>.</para>
/// </summary>
internal static class TriggerService
{
    private const BindingFlags Flags =
        BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

    private static bool _ready;
    private static bool _setupAttempted;
    private static int _lastDay = int.MinValue;
    private static bool _wasInstanced;
    private static readonly List<TriggerDefinition> _pendingSpawns = new();

    private static Type _gameManagerType;
    private static PropertyInfo _gmInstanceProp;
    private static MethodInfo _giveCardMethod;
    private static MethodInfo _getFromIdGeneric;
    private static Type _cardDataType;

    private static readonly Dictionary<(Type, string), MemberInfo> _memberCache = new();

    // (type, member name) pairs GetMemberValue could not resolve, each warned about once per process. Not cleared
    // by Init: a reload would only repeat the same line.
    private static readonly HashSet<(Type, string)> _missingMemberWarned = new();
    private static bool _allCardsShapeWarned;

    public static void Init()
    {
        _ready = false;
        _setupAttempted = false;
        _lastDay = int.MinValue;
        _wasInstanced = false;
        _pendingSpawns.Clear();
        _memberCache.Clear();
    }

    /// <summary>Called from Plugin.Update(). No-op until the game is fully initialized.</summary>
    public static void PollUpdate()
    {
        if (TriggerLoader.LoadedTriggers.Count == 0) return;

        if (!_ready)
        {
            if (!TryCompleteOneTimeSetup()) return;
        }

        // No run is live (the main menu, a load): a deferred spawn belongs to the run that ended, so drop it here with no line and
        // no spawn attempt. The signal is the one Gate.DaysRolledOver reads below (GameQuery.DayTimePoints is -1 with no
        // GameManager). Without this the menu reads as outdoors (GameQuery.IsOutdoors is true with no GameManager), the drain below
        // took the step "indoors to outdoors", and every queued trigger went through TrySpawn at the menu (plan row P10-24).
        // No return: the day gate must still run, so that it forgets this run's last day. During a run the else branch is
        // unchanged: a step from indoors to outdoors drains exactly as before.
        if (Api.GameQuery.DayTimePoints < 0)
        {
            _pendingSpawns.Clear();
            _wasInstanced = false;
        }
        else
        {
            // Drain deferred spawns the moment the player steps back onto a plain outdoor board.
            bool isInstanced = !Api.GameQuery.IsOutdoors;
            if (_wasInstanced && !isInstanced && _pendingSpawns.Count > 0)
            {
                DrainPendingSpawns();
            }
            _wasInstanced = isInstanced;
        }

        // Gate.DaysRolledOver reads GameManager.CurrentDay and resets itself when no run is loaded,
        // so the next run primes instead of comparing with this run's last value.
        int days = Api.Gate.DaysRolledOver(ref _lastDay);
        if (days > 0)
        {
            try { OnDayRollover(days); }
            catch (Exception ex) { Log.Warn($"[TriggerService] day-rollover processing failed: {Log.ExceptionText(ex)}"); }
        }
    }

    // ─────────────────────────────────────────────────────────────── setup ──

    private static bool TryCompleteOneTimeSetup()
    {
        if (_setupAttempted) return false;
        if (GameRegistry.Count == 0) return false;
        _setupAttempted = true;

        ResolveTypes();

        _ready = _gameManagerType != null && _gmInstanceProp != null && _giveCardMethod != null;
        if (!_ready)
            Log.Warn("[TriggerService] could not resolve GameManager or GiveCard — triggers inactive");
        else
            Log.Info($"[TriggerService] initialized with {TriggerLoader.LoadedTriggers.Count} trigger(s)");

        return _ready;
    }

    private static void ResolveTypes()
    {
        foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
        {
            if (_gameManagerType == null) _gameManagerType = asm.GetType("GameManager", false);
            if (_cardDataType    == null) _cardDataType    = asm.GetType("CardData",     false);
            if (_gameManagerType != null && _cardDataType != null) break;
        }

        if (_gameManagerType == null) { Log.Warn("[TriggerService] GameManager type not found"); return; }

        // Instance is on MBSingleton<T> base — requires FlattenHierarchy or base-type walk.
        _gmInstanceProp = _gameManagerType.GetProperty("Instance",
            BindingFlags.Static | BindingFlags.Public | BindingFlags.FlattenHierarchy);
        if (_gmInstanceProp == null)
        {
            for (var t = _gameManagerType.BaseType; t != null; t = t.BaseType)
            {
                _gmInstanceProp = t.GetProperty("Instance",
                    BindingFlags.Static | BindingFlags.Public | BindingFlags.FlattenHierarchy);
                if (_gmInstanceProp != null) break;
            }
        }

        // GiveCard(CardData, ...) — first overload whose first param is CardData.
        if (_cardDataType != null)
        {
            _giveCardMethod = _gameManagerType.GetMethods(Flags)
                .FirstOrDefault(m => m.Name == "GiveCard"
                    && m.GetParameters() is { Length: >= 1 } ps
                    && ps[0].ParameterType == _cardDataType);
        }

        // GetFromID<T> generic on UniqueIDScriptable for typed card lookup.
        _getFromIdGeneric = typeof(UniqueIDScriptable)
            .GetMethods(BindingFlags.Public | BindingFlags.Static)
            .FirstOrDefault(m => m.Name == "GetFromID" && m.IsGenericMethodDefinition);
    }

    // ─────────────────────────────────────────────────────── day-tick logic ──

    // days: how many in-game days began since the last poll (usually 1). Each trigger still rolls
    // at most once per poll, but its frequency counter advances by every day that passed.
    private static void OnDayRollover(int days)
    {
        bool isInstanced = !Api.GameQuery.IsOutdoors;
        foreach (var def in TriggerLoader.LoadedTriggers)
        {
            def.DaysAccumulated += days;

            float daysNeeded = def.DaysBetweenFires;
            if (def.DaysAccumulated < daysNeeded) continue;

            def.DaysAccumulated -= daysNeeded;

            // Roll spawn chance (SpawnChancePercent is 0-100).
            float roll = UnityEngine.Random.Range(0, 100);
            if (roll >= def.SpawnChancePercent)
            {
                Log.Debug($"[TriggerService] '{def.UniqueID}': chance roll failed ({roll:F0} >= {def.SpawnChancePercent})");
                continue;
            }

            // Check MaxOnBoard cap.
            if (def.MaxOnBoard > 0 && CountOnBoard(def) >= def.MaxOnBoard)
            {
                Log.Debug($"[TriggerService] '{def.UniqueID}': MaxOnBoard={def.MaxOnBoard} reached — skipping");
                continue;
            }

            // Outdoor-only triggers defer when the player is inside — fire on outdoor exit.
            if (def.SpawnLocation > 0 && isInstanced)
            {
                if (!_pendingSpawns.Contains(def))
                {
                    _pendingSpawns.Add(def);
                    Log.Debug($"[TriggerService] '{def.UniqueID}': player indoors — spawn deferred until outdoor exit");
                }
                continue;
            }

            if (TrySpawn(def))
                Log.Debug($"[TriggerService] '{def.UniqueID}': spawned '{def.TriggerCardUID}' (roll {roll:F0} < {def.SpawnChancePercent})");
        }
    }

    private static void DrainPendingSpawns()
    {
        Log.Info($"[TriggerService] player exited indoors — firing {_pendingSpawns.Count} deferred spawn(s)");
        var toSpawn = new List<TriggerDefinition>(_pendingSpawns);
        _pendingSpawns.Clear();
        foreach (var def in toSpawn)
        {
            // Re-check MaxOnBoard — another card may have appeared while the player was indoors.
            if (def.MaxOnBoard > 0 && CountOnBoard(def) >= def.MaxOnBoard)
            {
                Log.Debug($"[TriggerService] '{def.UniqueID}': MaxOnBoard={def.MaxOnBoard} reached on drain — skipping");
                continue;
            }
            if (TrySpawn(def))
                Log.Debug($"[TriggerService] '{def.UniqueID}': deferred spawn fired on outdoor exit");
        }
    }

    // ─────────────────────────────────────────────────────────────── spawn ──

    private static bool TrySpawn(TriggerDefinition def)
    {
        if (_giveCardMethod == null || _gmInstanceProp == null) return false;

        // SpawnLocation > 0 = outdoor only — safety guard for the drain path (deferred spawns
        // should not reach here while still indoors/caved, but guard just in case).
        if (def.SpawnLocation > 0 && !Api.GameQuery.IsOutdoors)
        {
            Log.Debug($"[TriggerService] '{def.UniqueID}': indoor/cave safety guard — spawn blocked");
            return false;
        }

        var gm = _gmInstanceProp.GetValue(null, null);
        if (gm == null)
        {
            Log.Warn($"[TriggerService] '{def.UniqueID}': GameManager.Instance is null — skipping spawn");
            return false;
        }

        var cardData = ResolveCardData(def.TriggerCardUID);
        if (cardData == null)
        {
            Log.Warn($"[TriggerService] '{def.UniqueID}': TriggerCardUID '{def.TriggerCardUID}' not found in registry — trigger inactive");
            return false;
        }

        try
        {
            var ps   = _giveCardMethod.GetParameters();
            var args = new object[ps.Length];
            args[0] = cardData;
            for (int i = 1; i < ps.Length; i++)
            {
                var pt = ps[i].ParameterType;
                args[i] = pt.IsValueType ? Activator.CreateInstance(pt) : null;
            }
            _giveCardMethod.Invoke(gm, args);
            return true;
        }
        catch (Exception ex)
        {
            var inner = ex is TargetInvocationException tie ? tie.InnerException ?? ex : ex;
            Log.Warn($"[TriggerService] '{def.UniqueID}': GiveCard threw: {Log.ExceptionText(inner)}");
            return false;
        }
    }

    private static object ResolveCardData(string uid)
    {
        if (_getFromIdGeneric != null && _cardDataType != null)
        {
            try
            {
                var typed = _getFromIdGeneric.MakeGenericMethod(_cardDataType);
                var result = typed.Invoke(null, new object[] { uid });
                if (result != null) return result;
            }
            catch (Exception ex)
            {
                Log.Debug($"[TriggerService] GetFromID<CardData>('{uid}') failed: {Log.ExceptionText(ex)}");
            }
        }
        return GameRegistry.GetByUid(uid);
    }

    // ──────────────────────────────────────────────────── board-count query ──

    private static int CountOnBoard(TriggerDefinition def)
    {
        if (_gmInstanceProp == null) return 0;
        var gm = _gmInstanceProp.GetValue(null, null);
        if (gm == null) return 0;

        if (GetMemberValue(gm, "AllCards") is not IList allCards)
        {
            // Returning 0 here reads as "none on the board", so the MaxOnBoard test passes and the trigger spawns
            // without limit. A missing member is already named by GetMemberValue; this covers one that resolved
            // but no longer reads as a list.
            if (!_allCardsShapeWarned)
            {
                _allCardsShapeWarned = true;
                Log.Warn("[TriggerService] GameManager.AllCards did not read as a list, so cards on the board cannot be counted "
                       + "and no trigger's MaxOnBoard limit is being enforced. Logged once.");
            }
            return 0;
        }

        int count = 0;
        foreach (var card in allCards)
        {
            if (card == null) continue;
            if (!IsInPlayerEnv(card)) continue;

            var model = GetMemberValue(card, "CardModel") as UniqueIDScriptable;
            if (model == null) continue;

            var cardUID = model.UniqueID;
            if (cardUID == def.TriggerCardUID) { count++; continue; }
            if (def.MaxOnBoardUIDs.Count > 0 && def.MaxOnBoardUIDs.Contains(cardUID)) count++;
        }
        return count;
    }

    private static bool IsInPlayerEnv(object card)
    {
        var env = GetMemberValue(card, "CardEnvironment");
        if (env == null) return false;
        return GetMemberValue(env, "MatchesPlayerEnv") is true;
    }

    // ─────────────────────────────────────────────────── reflection helpers ──

    private static object GetMemberValue(object target, string name)
    {
        if (target == null) return null;
        var t   = target.GetType();
        var key = (t, name);
        if (!_memberCache.TryGetValue(key, out var member))
        {
            member = (MemberInfo)t.GetProperty(name, Flags) ?? t.GetField(name, Flags);
            _memberCache[key] = member;
        }
        if (member == null)
        {
            // Every caller is a step of CountOnBoard, and each of them treats null as "nothing to count". A game
            // update that renames one of these members would otherwise switch the MaxOnBoard limit off in silence.
            if (_missingMemberWarned.Add(key))
                Log.Warn($"[TriggerService] {t.Name}.{name} not found (renamed by a game update?), so cards on the board cannot be counted "
                       + "and a trigger's MaxOnBoard limit is not being enforced. Logged once per member.");
            return null;
        }
        if (member is PropertyInfo pi && pi.CanRead) { try { return pi.GetValue(target, null); } catch (Exception ex) { Log.Debug($"[TriggerService] '{name}' property read threw: {Log.ExceptionText(ex)}"); } }
        if (member is FieldInfo   fi)                { try { return fi.GetValue(target);        } catch (Exception ex) { Log.Debug($"[TriggerService] '{name}' field read threw: {Log.ExceptionText(ex)}"); } }
        return null;
    }
}
