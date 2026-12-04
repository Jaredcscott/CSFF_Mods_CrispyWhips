using CSFFModFramework.Data;
using CSFFModFramework.Loading;
using CSFFModFramework.Util;

namespace CSFFModFramework.Injection;

/// <summary>
/// Keeps Gold, Silver and Lead (Metal Type 150-170, EA 0.70) out of mod blueprints' "any metal" slots (framework
/// 2.29.4, owner decision Q3 "Block in C#", 2026-12-03). The rule is the pure <see cref="PreciousMetalSlotRules"/>.
///
/// <para>
/// WHY C#: 0.70 put the three precious metals on the same Metal Nugget card as copper (100) to iron (200). A slot's
/// Special4 range is one interval, so the Forged Metal Nail (0..200), ACT's Forged Wheel Hub and Wheel Rim, CMC's
/// Burglar's Kit, FarTerritory's Rope and Pitons, Sirus23's Sheep Bell and the like (Special4 off) took a lead nugget
/// as if it were copper. No JSON range can exclude 150-170 and keep 200.
/// </para>
/// <para>
/// LOAD (<see cref="LoadAll"/>): every loaded mod blueprint (framework-owned included, vanilla never) with at least
/// one spent slot whose Special4 rule is guarded joins the set, unless its JSON carries <c>"AllowPreciousMetals": true</c>.
/// </para>
/// <para>
/// PLAY: one postfix on <c>BlueprintElement.CompatibleInGameCard</c>, the per-slot check every placement path runs
/// through. It refuses a card vanilla accepted when the card's SpecialDurability4 is named "Metal Type", its current
/// value is 150-170, the element is spent and guarded, and the blueprint the check runs for is in the set. The
/// element is a struct with no link to its blueprint, so the blueprint comes from a context set by prefixes on
/// <c>InGameCardBase.CanReceiveInInventoryInstance</c> and <c>DropInInventory</c>, else the slot's current card, the
/// candidate's container or the inspected card (the same order as <see cref="MatchAcrossService"/>). A vanilla
/// blueprint is never refused: vanilla's own any-metal recipes (smithed and cast blanks) take gold as vanilla means.
/// </para>
/// </summary>
internal static class PreciousMetalSlotGuard
{
    private const string Tag = "[PreciousMetalSlots]";
    internal const string OptOutKey = "AllowPreciousMetals";
    private const string MetalTypeStatName = "Metal Type";

    private static readonly HashSet<CardData> _guarded = new();
    private static readonly Dictionary<CardData, bool> _carriesMetalType = new();
    private static readonly HashSet<string> _loggedRefusals = new(StringComparer.Ordinal);
    private static readonly HashSet<string> _warned = new(StringComparer.Ordinal);
    private static bool _patchApplied;

    private static AccessTools.StructFieldRef<BlueprintElement, CardData> _requiredCard;
    private static AccessTools.StructFieldRef<BlueprintElement, CardTabGroup> _requiredTabGroup;
    private static AccessTools.StructFieldRef<BlueprintElement, OptionalRangeValue> _special4;
    private static AccessTools.StructFieldRef<BlueprintElement, bool> _dontSpend;

    private static InGameCardBase _context;
    private static int _refusals;

    internal static int BlueprintCount => _guarded.Count;

    /// <summary>Builds the guarded blueprint set. Safe to call again: it starts from empty.</summary>
    internal static void LoadAll()
    {
        _guarded.Clear();
        _carriesMetalType.Clear();
        _loggedRefusals.Clear();
        if (!EnsureFieldAccess()) return;

        int slots = 0, optedOut = 0;
        foreach (var uid in JsonDataLoader.AllModUniqueIds)
        {
            var card = GameRegistry.GetByUid<CardData>(uid);
            if (card == null || card.BlueprintStages == null || card.BlueprintStages.Length == 0) continue;

            int here = 0;
            var guardedAt = new List<string>();
            for (int s = 0; s < card.BlueprintStages.Length; s++)
            {
                var elems = card.BlueprintStages[s]?.RequiredElements;
                if (elems == null) continue;
                for (int e = 0; e < elems.Length; e++)
                {
                    if (!IsGuardedElement(ref elems[e])) continue;
                    here++;
                    guardedAt.Add($"{s}.{e}");
                }
            }
            if (here == 0) continue;

            if (JsonDataLoader.ParsedJsonByUniqueId.TryGetValue(uid, out var tree) && tree != null
                && tree.TryGetValue(OptOutKey, out var v) && v is bool b && b)
            {
                optedOut++;
                Log.Debug($"{Tag} {uid}: \"{OptOutKey}\": true; its any-metal slot(s) {string.Join(", ", guardedAt.ToArray())} take gold, silver and lead.");
                continue;
            }
            _guarded.Add(card);
            slots += here;
            Log.Debug($"{Tag} {uid}: guarded slot(s) {string.Join(", ", guardedAt.ToArray())}.");
        }
        Log.Info($"{Tag} {slots} any-metal slot(s) on {_guarded.Count} mod blueprint(s) refuse Metal Type {PreciousMetalSlotRules.Low}-{PreciousMetalSlotRules.High}" +
                 (optedOut > 0 ? $" ({optedOut} blueprint(s) opted out with \"{OptOutKey}\")." : "."));
    }

    // A slot that is spent and whose Special4 rule takes the precious band and some other metal.
    private static bool IsGuardedElement(ref BlueprintElement el)
    {
        if (_dontSpend(ref el)) return false;
        var s4 = _special4(ref el);
        bool active = (bool)s4;   // OptionalValue.Active is protected; the implicit bool is its null-safe read
        return PreciousMetalSlotRules.IsGuardedRange(active, active ? s4.FloatValue : 0f, active ? s4.MaxValue : 0f);
    }

    private static bool EnsureFieldAccess()
    {
        if (_requiredCard != null && _requiredTabGroup != null && _special4 != null && _dontSpend != null) return true;
        try
        {
            _requiredCard = AccessTools.StructFieldRefAccess<BlueprintElement, CardData>("RequiredCard");
            _requiredTabGroup = AccessTools.StructFieldRefAccess<BlueprintElement, CardTabGroup>("RequiredTabGroup");
            _special4 = AccessTools.StructFieldRefAccess<BlueprintElement, OptionalRangeValue>("Special4");
            _dontSpend = AccessTools.StructFieldRefAccess<BlueprintElement, bool>("DontSpend");
            return true;
        }
        catch (Exception ex)
        {
            Log.Warn($"{Tag} BlueprintElement.RequiredCard / RequiredTabGroup / Special4 / DontSpend not found (a game update?); the gold, silver and lead block is off: {Log.ExceptionText(ex)}");
            _requiredCard = null; _requiredTabGroup = null; _special4 = null; _dontSpend = null;
            return false;
        }
    }

    /// <summary>Installs the patches once per process, and only when some mod blueprint has a guarded slot.</summary>
    internal static void ApplyPatch(Harmony harmony)
    {
        if (_patchApplied || _guarded.Count == 0) return;
        _patchApplied = true;
        try
        {
            var check = AccessTools.Method(typeof(BlueprintElement), nameof(BlueprintElement.CompatibleInGameCard),
                new[] { typeof(InGameCardBase), typeof(InGameCardBase), typeof(bool) });
            if (check == null)
            {
                Log.Warn($"{Tag} BlueprintElement.CompatibleInGameCard(InGameCardBase, InGameCardBase, bool) not found (a game update?); the gold, silver and lead block is off.");
                return;
            }
            harmony.Patch(check, postfix: new HarmonyMethod(typeof(PreciousMetalSlotGuard), nameof(CompatibleInGameCard_Postfix)));

            var canReceive = AccessTools.Method(typeof(InGameCardBase), nameof(InGameCardBase.CanReceiveInInventoryInstance),
                new[] { typeof(InGameCardBase), typeof(bool) });
            if (canReceive != null)
                harmony.Patch(canReceive, prefix: new HarmonyMethod(typeof(PreciousMetalSlotGuard), nameof(Context_Prefix)),
                    finalizer: new HarmonyMethod(typeof(PreciousMetalSlotGuard), nameof(Context_Finalizer)));
            else
                Log.Warn($"{Tag} InGameCardBase.CanReceiveInInventoryInstance(InGameCardBase, bool) not found; a drop on a blueprint card on the board may skip the block.");

            var drop = AccessTools.Method(typeof(InGameCardBase), nameof(InGameCardBase.DropInInventory), new[] { typeof(InGameCardBase) });
            if (drop != null)
                harmony.Patch(drop, prefix: new HarmonyMethod(typeof(PreciousMetalSlotGuard), nameof(Drop_Prefix)),
                    finalizer: new HarmonyMethod(typeof(PreciousMetalSlotGuard), nameof(Drop_Finalizer)));
            else
                Log.Warn($"{Tag} InGameCardBase.DropInInventory(InGameCardBase) not found; a drop on a blueprint card on the board may skip the block.");
            Log.Debug($"{Tag} patched BlueprintElement.CompatibleInGameCard, CanReceiveInInventoryInstance and DropInInventory.");
        }
        catch (Exception ex)
        {
            Log.Warn($"{Tag} failed to install the patches; the gold, silver and lead block is off: {Log.ExceptionText(ex)}");
        }
    }

    // ── Context ──────────────────────────────────────────────────────────────────────────────────────────

    private static void Context_Prefix(InGameCardBase __instance, out InGameCardBase __state)
    {
        __state = _context;
        _context = __instance;
    }

    private static void Context_Finalizer(InGameCardBase __state) => _context = __state;

    private struct DropState
    {
        public InGameCardBase Previous;
        public int Refusals;
    }

    private static void Drop_Prefix(InGameCardBase __instance, out DropState __state)
    {
        __state = new DropState { Previous = _context, Refusals = _refusals };
        _context = __instance;
    }

    // Vanilla DropInInventory's fallback reads CardsInInventory[-1] when the slot it picked refuses the card and
    // another element would take it (see MatchAcrossService.Drop_Finalizer). A throw after a refusal inside this
    // call is that refusal: nothing is placed.
    private static Exception Drop_Finalizer(Exception __exception, DropState __state, ref bool __result)
    {
        _context = __state.Previous;
        if (__exception is ArgumentOutOfRangeException && _refusals != __state.Refusals)
        {
            WarnOnce("drop-fallback", $"{Tag} a refused card fell into vanilla DropInInventory's fallback, which reads slot -1; treated as refused (nothing placed). Logged once.");
            __result = false;
            return null;
        }
        return __exception;
    }

    // ── The check ───────────────────────────────────────────────────────────────────────────────────────

    // Runs for every per-slot check, every frame per visible blueprint card. Leaves after a bool test and one float
    // compare for any card outside 150-170, which is nearly every card.
    private static void CompatibleInGameCard_Postfix(ref BlueprintElement __instance, InGameCardBase _Card, InGameCardBase _CardsAlreadyInStack, bool _Debug, ref bool __result)
    {
        if (!__result || _guarded.Count == 0 || (object)_Card == null) return;
        try
        {
            float metal = _Card.CurrentSpecial4;
            if (!PreciousMetalSlotRules.IsPrecious(metal)) return;
            var model = _Card.CardModel;
            if ((object)model == null || !CarriesMetalType(model)) return;

            var s4 = _special4(ref __instance);
            bool active = (bool)s4;
            if (!PreciousMetalSlotRules.Refuse(!_dontSpend(ref __instance), active, active ? s4.FloatValue : 0f, active ? s4.MaxValue : 0f, true, metal))
                return;

            var bp = ResolveBlueprint(_Card, _CardsAlreadyInStack);
            if (bp == null || !InCurrentStage(ref __instance, bp)) return;

            __result = false;
            _refusals++;
            if (Log.Verbose && _Debug) LogRefusal(bp, model, metal);
        }
        catch (Exception ex)
        {
            WarnOnce("check:" + ex.GetType().Name, $"{Tag} the check threw (the card is accepted as vanilla decided; logged once per cause): {Log.ExceptionText(ex)}");
        }
    }

    private static bool CarriesMetalType(CardData model)
    {
        if (_carriesMetalType.TryGetValue(model, out var yes)) return yes;
        var s4 = model.SpecialDurability4;
        yes = (bool)s4 && string.Equals(s4.CardStatName.DefaultText, MetalTypeStatName, StringComparison.Ordinal);
        _carriesMetalType[model] = yes;
        return yes;
    }

    // The guarded blueprint card the check runs for, or null.
    private static InGameCardBase ResolveBlueprint(InGameCardBase card, InGameCardBase alreadyInStack)
    {
        InGameCardBase bp;
        if ((object)_context != null) bp = _context;
        else if ((object)alreadyInStack != null) bp = alreadyInStack.CurrentContainer;
        else
        {
            var own = card.CurrentContainer;
            if ((object)own != null && own.CardModel && own.CardModel.IsBlueprintCard) bp = own;
            else
            {
                var gm = MBSingleton<GraphicsManager>.Instance;
                bp = gm ? gm.InspectedCard : null;
            }
        }
        if (!bp) return null;
        var m = bp.CardModel;
        return (object)m != null && _guarded.Contains(m) ? bp : null;
    }

    // The checked element is one of the blueprint's current-stage elements (matched by required card and tab group,
    // as elements have no identity of their own), so a context left from another card never misattributes a slot.
    private static bool InCurrentStage(ref BlueprintElement checkedElement, InGameCardBase bp)
    {
        var stages = bp.CardModel.BlueprintStages;
        int stage = bp.BlueprintData != null ? bp.BlueprintData.CurrentStage : 0;
        if (stages == null || stage < 0 || stage >= stages.Length) return false;
        var elems = stages[stage]?.RequiredElements;
        if (elems == null) return false;
        object card = _requiredCard(ref checkedElement);
        object group = _requiredTabGroup(ref checkedElement);
        for (int e = 0; e < elems.Length; e++)
        {
            ref var el = ref elems[e];
            if ((object)_requiredCard(ref el) == card && (object)_requiredTabGroup(ref el) == group && IsGuardedElement(ref el)) return true;
        }
        return false;
    }

    private static void LogRefusal(InGameCardBase bp, CardData model, float metal)
    {
        var bpUid = bp.CardModel ? bp.CardModel.UniqueID : "?";
        var key = bpUid + "|" + model.UniqueID + "|" + metal;
        if (!_loggedRefusals.Add(key)) return;
        Log.Debug($"{Tag} {bpUid} refused {model.UniqueID} (Metal Type {metal}): gold, silver and lead do not go in its any-metal slots.");
    }

    private static void WarnOnce(string key, string message)
    {
        if (_warned.Add(key)) Log.Warn(message);
    }
}
