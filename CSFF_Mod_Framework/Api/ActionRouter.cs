using CSFFModFramework.Util;

namespace CSFFModFramework.Api;

/// <summary>When a handler runs relative to the original game action.</summary>
public enum ActionTiming
{
    /// <summary>
    /// Suppress the original action entirely. <see cref="ActionHandler.Before"/> runs
    /// first and decides (return true = cancel; a null Before always cancels). The
    /// framework substitutes the canonical "handled" coroutine that restores game
    /// state (PLAYINGCARD → SELECT, IsPerformingAction toggle — lifted from WDI).
    /// </summary>
    Cancel,

    /// <summary>Run <see cref="ActionHandler.Before"/> in the prefix; the original action proceeds.</summary>
    Before,

    /// <summary>
    /// Let the original action run to completion (preserving its DaytimeCost timing,
    /// popup state, and side effects), then run <see cref="ActionHandler.After"/> —
    /// the single framework-owned IEnumerator wrap point. An optional
    /// <see cref="ActionHandler.Before"/> still runs in the prefix (e.g. requirement
    /// pre-checks, capturing values into <see cref="ActionContext.Tag"/>). By the time
    /// <c>After</c> runs, <see cref="ActionContext.Produced"/> holds the cards the action created.
    /// </summary>
    AfterWrapped,
}

/// <summary>Context for one intercepted action dispatch.</summary>
public sealed class ActionContext
{
    /// <summary>The CardAction / CardInteraction being performed.</summary>
    public object Action { get; internal set; }

    /// <summary>The receiving in-game card (drag target / button owner).</summary>
    public object Card { get; internal set; }

    /// <summary>
    /// The dragged card for card-on-card actions (CardOnCardActionRoutine route, or the
    /// ActionRoutine route when the game passes one); null otherwise.
    /// </summary>
    public object GivenCard { get; internal set; }

    /// <summary>UniqueID of the receiving card.</summary>
    public string CardUid { get; internal set; }

    /// <summary>Action display name (ActionName.DefaultText), or null.</summary>
    public string ActionName { get; internal set; }

    /// <summary>Action LocalizationKey (ActionName.LocalizationKey), or null.</summary>
    public string ActionKey { get; internal set; }

    /// <summary>Which game method the action arrived through (e.g. "ActionRoutine").</summary>
    public string Route { get; internal set; }

    /// <summary>Handler scratch slot — set it in Before, read it in After.</summary>
    public object Tag { get; set; }

    /// <summary>
    /// The in-game cards the game created while this action was in flight, in spawn order
    /// (2.28.0, plan feature 11). Filled for <see cref="ActionTiming.AfterWrapped"/> dispatches
    /// only and complete when <see cref="ActionHandler.After"/> runs; empty in <c>Before</c> and
    /// for <c>Cancel</c>/<c>Before</c> timings. <see cref="ProducedUids"/> holds each card's
    /// UniqueID at the same index. Replaces the Before/After instance-ID snapshot diff.
    ///
    /// <para><b>Window.</b> Every <see cref="SpawnService.CardSpawned"/> (vanilla
    /// <c>GameManager.OnCardSpawned</c>) raised between the wrapped action's first step and its
    /// end. Measured on EA 0.68b (plan W0-4, 2026-10-09): a <c>ProducedCards</c> drop, the
    /// inventory contents and default liquid of a dropped container (after the container
    /// itself), a new liquid from <c>CurrentLiquidDrop</c>, a transform, a drag's products, and a
    /// <c>SpawnService.Spawn</c> made from <c>Before</c> of an action that lasts more than a frame
    /// all land INSIDE the window, so no later "settled" pass is needed.</para>
    ///
    /// <para><b>Attribution.</b> A spawn goes to the most recently started routed action still in
    /// flight, so when one wrapped action runs inside another the inner one gets its own
    /// products and the outer one does not see them (innermost first). A stack button action's
    /// first card dispatches on <c>PerformStackActionRoutine</c> and the other members on nested
    /// routes, so each member's handler sees its own member's products. A nested action that no
    /// <c>AfterWrapped</c> handler wraps counts as part of the action that runs it.</para>
    ///
    /// <para><b>Over-collection (by contract, not filtered).</b> The window is a time window, not
    /// a causal one: a card ANOTHER card creates while this action passes its ticks (a campfire
    /// burning out into its extinguished form, a cooking recipe finishing, an NPC's drop) is
    /// collected too. Match the cards you expect by UniqueID; never assume every entry is
    /// yours.</para>
    ///
    /// <para><b>Never collected.</b> Spawns that never raise <c>OnCardSpawned</c>: a liquid
    /// merged into the same liquid already in a container, save-data drops (into another
    /// environment, from a background source, or <c>CurrentSaveDataDrop</c>), auto-solved event
    /// cards, and save loads. Spawns that can land AFTER the window: event-card drops of a
    /// NESTED routed action (the root action spawns them), <c>AddedCardsInOtherEnvs</c> into the
    /// current environment, and a <c>GiveCard</c>/<c>SpawnService.Spawn</c> started from
    /// <c>After</c> or from an action that ends in the same frame.</para>
    /// </summary>
    public IReadOnlyList<object> Produced => _producedView ?? (IReadOnlyList<object>)Array.Empty<object>();

    /// <summary>UniqueIDs of <see cref="Produced"/>, index for index.</summary>
    public IReadOnlyList<string> ProducedUids => _producedUidsView ?? (IReadOnlyList<string>)Array.Empty<string>();

    /// <summary>Cap on one context's collection, so a context whose action was abandoned mid-flight cannot grow without bound.</summary>
    internal const int MaxProduced = 512;

    private List<object> _produced;
    private List<string> _producedUids;
    private System.Collections.ObjectModel.ReadOnlyCollection<object> _producedView;
    private System.Collections.ObjectModel.ReadOnlyCollection<string> _producedUidsView;

    /// <summary>Spawns refused because <see cref="MaxProduced"/> was reached.</summary>
    internal int ProducedOverflow;

    /// <summary>Appends one spawn; false (and counted) once the cap is reached. Pure.</summary>
    internal bool AddProduced(object card, string uid)
    {
        if (_produced == null)
        {
            _produced = new List<object>(4);
            _producedUids = new List<string>(4);
            _producedView = _produced.AsReadOnly();
            _producedUidsView = _producedUids.AsReadOnly();
        }
        if (_produced.Count >= MaxProduced) { ProducedOverflow++; return false; }
        _produced.Add(card);
        _producedUids.Add(uid);
        return true;
    }
}

/// <summary>
/// A registered action interception. Card identity: set <see cref="CardUid"/> (exact,
/// case-insensitive) or <see cref="CardPredicate"/> (evaluated per dispatch). Action
/// identity is two-tier (CLAUDE.md §Harmony Patching Pitfalls): <see cref="ActionKeyPrefix"/>
/// matches ActionName.LocalizationKey (ordinal prefix), falling back to
/// <see cref="ActionNamePrefix"/> against ActionName.DefaultText (case-insensitive prefix).
/// Leave both null to match every action on the card.
/// </summary>
public sealed class ActionHandler
{
    /// <summary>Diagnostic label used in log lines.</summary>
    public string Name;

    /// <summary>Exact receiving-card UniqueID to match (case-insensitive).</summary>
    public string CardUid;

    /// <summary>Predicate alternative to <see cref="CardUid"/> (e.g. UID prefix families).</summary>
    public Func<ActionContext, bool> CardPredicate;

    /// <summary>Tier-1 action identity: ordinal prefix match on ActionName.LocalizationKey.</summary>
    public string ActionKeyPrefix;

    /// <summary>Tier-2 action identity: case-insensitive prefix match on ActionName.DefaultText.</summary>
    public string ActionNamePrefix;

    /// <summary>When the handler runs. Default <see cref="ActionTiming.Before"/>.</summary>
    public ActionTiming Timing = ActionTiming.Before;

    /// <summary>
    /// Prefix-time callback. For <see cref="ActionTiming.Cancel"/>: return true to
    /// suppress the original (null Before = always suppress). For Before/AfterWrapped:
    /// optional pre-step; the return value is ignored.
    /// </summary>
    public Func<ActionContext, bool> Before;

    /// <summary>Post-completion callback for <see cref="ActionTiming.AfterWrapped"/>.</summary>
    public Action<ActionContext> After;

    // Dispatch dedup (ActionRouter.ClaimDispatch): one card's action reaches the router through
    // up to three nested game methods in one frame (PerformStackActionRoutine, then
    // PerformActionAsEnumerator, then ActionRoutine), all passing the same card, so each handler
    // dispatches once per (frame, card, given card). Keyed on the frame ALONE until 2.26.4, which
    // skipped every stacked card after the first on EA 0.68a: its inline coroutine runner runs
    // cards 2..N of a stack action inside card 1's frame. Measured live 2026-09-23 (tracker
    // T2.260): a 3-card stack Open ran Open 3 times and fired its AfterWrapped handler once. The
    // given card is in the key for the other stack, a stack DROPPED onto one receiver. What the
    // key still cannot tell apart is the same pair performing the action twice within one frame.
    internal int LastDispatchFrame = -1;
    internal object LastDispatchCard;
    internal object LastDispatchGiven;
}

/// <summary>
/// The framework-owned action dispatch layer (Centralization Tier 2, P3). ONE set of
/// Harmony patches on <c>GameManager.ActionRoutine</c> / <c>CardOnCardActionRoutine</c> /
/// <c>PerformStackActionRoutine</c> / <c>PerformActionAsEnumerator</c>; mods register
/// <see cref="ActionHandler"/>s instead of patching those methods themselves.
///
/// <para>Card-on-card actions (every drag CardInteraction, stack drag, NPC-driven
/// CardOnCardAction and cooking result) reach the game as
/// <c>CardOnCardActionRoutine(_Action, _GivenCard, _ReceivingCard, ...)</c>, which applies the
/// GIVEN card's own changes and then tail-calls
/// <c>ActionRoutine(..., _ModifiersAlreadyCollected: true, _GivenCard)</c> and waits for it.
/// Since 2.25.29 the card-on-card prefix owns that dispatch (both cards resolved by parameter
/// NAME) and the tail-call leg is skipped, so a drag dispatches exactly once, with Before /
/// Cancel running BEFORE the dragged card is consumed. Until 2.25.28 the card-on-card leg
/// resolved its cards positionally on a receiver-first assumption: receiver-keyed handlers
/// silently never matched there and fired on the tail-call leg instead (after the dragged
/// card's changes had already been applied, so a Cancel gate refused a Sell / Deposit / Stock /
/// Cut only after the dragged card was destroyed), while card-unbounded handlers fired twice
/// per drag. A bare index swap was built and reverted on 2026-08-16 because with correct cards
/// on both legs every receiver-keyed handler fired twice. Memory:
/// reference_actionrouter_cardoncardaction_dual_dispatch; tracker T1.56 / T1.81.</para>
///
/// <para>Built in: two-tier action identity, per-handler frame dedup, and the SINGLE
/// IEnumerator wrap point — multiple iterator postfixes on the same coroutine cannot
/// compose (only the first wrapper observes the original), so all AfterWrapped handlers
/// for a dispatch run inside one framework wrapper, in registration order.</para>
///
/// <para>Patches are applied lazily on the first <see cref="Register"/> call — a game
/// with no ActionRouter consumers pays zero dispatch overhead. With handlers registered,
/// non-matching actions cost one snapshot-array scan with early exits.</para>
/// </summary>
public static class ActionRouter
{
    private static readonly List<ActionHandler> _handlers = new();
    private static ActionHandler[] _snapshot = Array.Empty<ActionHandler>();
    private static bool _patchAttempted;
    private static readonly List<MethodInfo> _patchedMethods = new();

    /// <summary>Number of registered handlers.</summary>
    public static int Count => _snapshot.Length;

    /// <summary>
    /// Registers a handler and (on first use) applies the dispatch patches.
    /// Returns the handler for later <see cref="Unregister"/>; null if invalid.
    /// </summary>
    public static ActionHandler Register(ActionHandler handler)
    {
        if (handler == null) return null;
        if (handler.CardUid == null && handler.CardPredicate == null)
        {
            Log.Warn($"[ActionRouter] handler '{handler.Name ?? "?"}' has neither CardUid nor CardPredicate — not registered.");
            return null;
        }
        if (handler.Timing == ActionTiming.AfterWrapped && handler.After == null)
        {
            Log.Warn($"[ActionRouter] handler '{handler.Name ?? "?"}' is AfterWrapped but After is null — not registered.");
            return null;
        }
        handler.Name ??= handler.CardUid ?? "handler";
        if (handler.Timing == ActionTiming.AfterWrapped) EnsureProducedHook();

        lock (_handlers)
        {
            _handlers.Add(handler);
            _snapshot = _handlers.ToArray();
        }
        EnsurePatched();
        Log.DebugSampled("[ActionRouter] registered", $"[ActionRouter] registered '{handler.Name}' ({_snapshot.Length} total)");
        return handler;
    }

    /// <summary>Removes a previously registered handler.</summary>
    public static void Unregister(ActionHandler handler)
    {
        if (handler == null) return;
        lock (_handlers)
        {
            if (_handlers.Remove(handler))
                _snapshot = _handlers.ToArray();
        }
    }

    // ── Patch application ────────────────────────────────────────────────────

    private const BindingFlags Flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

    // Per-route arg-index maps resolved from the live method signatures at patch time
    // (signatures shift between game versions - e.g. ActionRoutine's _GivenCard sits at
    // index 6 in EA 0.64f; never hardcode positions). Where the game names a parameter we
    // resolve by NAME first: positional "first InGameCardBase" resolution is exactly what
    // inverted the card-on-card leg (its signature is GIVEN card first, receiver second).
    private static int _arGivenIdx = -1;     // ActionRoutine: _GivenCard (trailing optional param)
    private static int _arModsIdx = -1;      // ActionRoutine: _ModifiersAlreadyCollected - true ONLY on the tail-call from CardOnCardActionRoutine
    private static int _cocReceiverIdx = -1; // CardOnCardActionRoutine: _ReceivingCard (the SECOND InGameCardBase param)
    private static int _cocGivenIdx = -1;    // CardOnCardActionRoutine: _GivenCard (the FIRST InGameCardBase param)
    private static int _paeActionIdx = -1;   // PerformActionAsEnumerator: CardAction param
    private static int _paeCardIdx = -1;     // PerformActionAsEnumerator: InGameCardBase param

    // True when the card-on-card prefix is installed AND dispatching: the ActionRoutine leg then
    // skips the tail-call (see IsCardOnCardTailCall) so each drag dispatches exactly once. False
    // (the routine is left unpatched) whenever a parameter name failed to resolve, which
    // degrades to one dispatch per drag on the ActionRoutine leg - never to a double dispatch
    // and never to the pre-2.25.29 inverted read.
    private static bool _cocOwnsDispatch;

    private static void EnsurePatched()
    {
        if (_patchAttempted) return;
        _patchAttempted = true;

        var gmType = Reflection.ReflectionCache.FindType("GameManager");
        if (gmType == null)
        {
            Log.Warn("[ActionRouter] GameManager type not found — router inactive.");
            return;
        }

        // ActionRoutine - single-card DismantleActions, plus the tail-call leg of every
        // card-on-card action (which carries _GivenCard and _ModifiersAlreadyCollected = true).
        bool actionRoutinePatched = false;
        var actionRoutine = AccessTools.Method(gmType, "ActionRoutine");
        if (actionRoutine != null)
        {
            _arGivenIdx = ResolveParamIndex(actionRoutine, "_GivenCard", "InGameCardBase", skip: 1);
            _arModsIdx = FindParamIndexByName(actionRoutine, "_ModifiersAlreadyCollected");
            if (_arGivenIdx < 0)
                Log.Warn("[ActionRouter] GameManager.ActionRoutine has no _GivenCard parameter on this game version - handlers see GivenCard = null on that route.");
            actionRoutinePatched = TryPatch(actionRoutine, nameof(ActionRoutine_Prefix), nameof(Shared_Postfix));
        }
        else Log.Warn("[ActionRouter] GameManager.ActionRoutine not found.");

        // PerformStackActionRoutine — DismantleAction buttons on card stacks.
        var stackRoutine = AccessTools.Method(gmType, "PerformStackActionRoutine");
        if (stackRoutine != null)
            TryPatch(stackRoutine, nameof(StackAction_Prefix), nameof(Shared_Postfix));
        else Log.Warn("[ActionRouter] GameManager.PerformStackActionRoutine not found.");

        // CardOnCardActionRoutine - card-on-card interactions (drags, stack drags, NPC-driven
        // CardOnCardActions, cooking results). Its signature is (_Action, _GivenCard,
        // _ReceivingCard, ...) - GIVEN card first - and it ends by tail-calling ActionRoutine
        // with _ModifiersAlreadyCollected: true and waiting for it (the only call site in the
        // game that passes true; .decomp/GameManager.cs, re-verified 2026-09-08 on EA 0.67i).
        // The prefix here owns dispatch for those actions ONLY when both card parameters and
        // the tail-call marker resolve by name; otherwise the routine is left unpatched and the
        // ActionRoutine leg (which also receives _GivenCard) dispatches once with correct cards,
        // at the cost of Before/Cancel running after the dragged card's own changes.
        var cardOnCard = AccessTools.Method(gmType, "CardOnCardActionRoutine");
        if (cardOnCard != null)
        {
            _cocGivenIdx = FindParamIndexByName(cardOnCard, "_GivenCard");
            _cocReceiverIdx = FindParamIndexByName(cardOnCard, "_ReceivingCard");
            bool cardsResolved = _cocGivenIdx >= 0 && _cocReceiverIdx >= 0 && _cocGivenIdx != _cocReceiverIdx;
            if (cardsResolved && _arModsIdx >= 0 && actionRoutinePatched)
                _cocOwnsDispatch = TryPatch(cardOnCard, nameof(CardOnCard_Prefix), nameof(Shared_Postfix));

            if (_cocOwnsDispatch)
                Log.Debug($"[ActionRouter] card-on-card dispatch owned by CardOnCardActionRoutine (given={_cocGivenIdx}, receiver={_cocReceiverIdx}, tail-call marker={_arModsIdx}); its ActionRoutine tail-call is skipped.");
            else
                Log.Warn($"[ActionRouter] CardOnCardActionRoutine left unpatched (given={_cocGivenIdx}, receiver={_cocReceiverIdx}, marker={_arModsIdx}, actionRoutinePatched={actionRoutinePatched}): "
                       + "drags dispatch once on the ActionRoutine leg, so Before/Cancel handlers run after the dragged card's own changes.");
        }
        else Log.Debug("[ActionRouter] GameManager.CardOnCardActionRoutine not found (OK on this game version).");

        // PerformActionAsEnumerator — fallback individual-action execution path.
        var performAction = AccessTools.Method(gmType, "PerformActionAsEnumerator");
        if (performAction != null)
        {
            _paeActionIdx = FindParamIndex(performAction, "CardAction", skip: 0);
            _paeCardIdx = FindParamIndex(performAction, "InGameCardBase", skip: 0);
            TryPatch(performAction, nameof(PerformAction_Prefix), nameof(Shared_Postfix));
        }
        else Log.Debug("[ActionRouter] GameManager.PerformActionAsEnumerator not found (OK on this game version).");

        WarnOnExternalPostfixes();
        // This pass runs when the first content mod registers a handler, usually in its Awake,
        // before later plugins have applied their own patches: before 2.26.8 it was the only pass
        // and never saw SkillSpeedBoost's or PartnerOverhaul's postfixes. Check again once, at the
        // first run boot, when every plugin has loaded. OnGMInitialized re-fires on every run
        // start, so the handler latches (once per process).
        GameManager.OnGMInitialized += RecheckExternalPostfixesOnce;
    }

    private static bool _externalPostfixesRechecked;
    private static readonly HashSet<(MethodBase, string)> _externalPostfixWarned = new();

    private static void RecheckExternalPostfixesOnce()
    {
        if (_externalPostfixesRechecked) return;
        _externalPostfixesRechecked = true;
        WarnOnExternalPostfixes();
    }

    /// <summary>Applies one route's prefix + postfix pair; returns false when Harmony rejected it.</summary>
    private static bool TryPatch(MethodInfo method, string prefixName, string postfixName)
    {
        try
        {
            Plugin.Harmony.Patch(method,
                prefix: new HarmonyMethod(typeof(ActionRouter).GetMethod(prefixName,
                    BindingFlags.Static | BindingFlags.NonPublic)) { priority = Priority.High },
                postfix: new HarmonyMethod(typeof(ActionRouter).GetMethod(postfixName,
                    BindingFlags.Static | BindingFlags.NonPublic)));
            _patchedMethods.Add(method);
            Log.Debug($"[ActionRouter] patched {method.Name}");
            return true;
        }
        catch (Exception ex)
        {
            Log.Warn($"[ActionRouter] failed to patch {method.Name}: {Log.ExceptionText(ex)}");
            return false;
        }
    }

    /// <summary>Index of the (skip+1)-th parameter assignable from the named game type, or -1.</summary>
    private static int FindParamIndex(MethodInfo method, string typeName, int skip)
    {
        var ps = method.GetParameters();
        int seen = 0;
        for (int i = 0; i < ps.Length; i++)
        {
            var t = ps[i].ParameterType;
            bool match = false;
            for (var cur = t; cur != null; cur = cur.BaseType)
            {
                if (cur.Name == typeName) { match = true; break; }
            }
            if (!match) continue;
            if (seen++ == skip) return i;
        }
        return -1;
    }

    /// <summary>Index of the parameter carrying exactly this name (ordinal), or -1.</summary>
    private static int FindParamIndexByName(MethodInfo method, string name)
    {
        var ps = method.GetParameters();
        for (int i = 0; i < ps.Length; i++)
        {
            if (string.Equals(ps[i].Name, name, StringComparison.Ordinal)) return i;
        }
        return -1;
    }

    /// <summary>By-name resolution first; the positional (skip+1)-th match on the type name only as the fallback.</summary>
    private static int ResolveParamIndex(MethodInfo method, string name, string typeName, int skip)
    {
        int byName = FindParamIndexByName(method, name);
        return byName >= 0 ? byName : FindParamIndex(method, typeName, skip);
    }

    /// <summary>
    /// True when an ActionRoutine argument array is the tail-call from CardOnCardActionRoutine:
    /// that is the only call in the game passing _ModifiersAlreadyCollected = true (the
    /// card-on-card routine collected them itself), and the card-on-card prefix has already
    /// dispatched this action with both cards. Pure; exercised offline by
    /// Development_Tools/Tests/Framework-ActionRouterDispatch.Tests.ps1.
    /// </summary>
    private static bool IsCardOnCardTailCall(object[] args, int modifiersCollectedIdx)
        => modifiersCollectedIdx >= 0
           && args != null
           && args.Length > modifiersCollectedIdx
           && args[modifiersCollectedIdx] is bool collected
           && collected;

    /// <summary>
    /// Part 4 guardrail: ActionRouter's single wrap point only fixes the iterator
    /// composition hazard if every action-intercepting mod migrates. During the
    /// migration window, warn when another plugin still postfixes a routed method.
    /// </summary>
    private static void WarnOnExternalPostfixes()
    {
        foreach (var method in _patchedMethods)
        {
            try
            {
                var info = Harmony.GetPatchInfo(method);
                if (info?.Postfixes == null) continue;
                foreach (var p in info.Postfixes)
                {
                    if (p.owner == Plugin.PluginGuid) continue;
                    if (!_externalPostfixWarned.Add((method, p.owner))) continue;
                    Log.Warn($"[ActionRouter] WARNING: external postfix by '{p.owner}' detected on "
                           + $"{method.Name} — possible iterator composition conflict. Migrate that "
                           + "mod onto ActionRouter handlers.");
                }
            }
            catch (Exception ex) { Log.Debug($"[ActionRouter] WarnOnExternalPostfixes: patch-info read failed for {method.Name}: {Log.ExceptionText(ex)}"); }
        }
    }

    // ── Route prefixes ───────────────────────────────────────────────────────

    // ActionRoutine(CardAction, InGameCardBase receiver, InGameNPCOrPlayer, bools..., InGameCardBase given)
    private static bool ActionRoutine_Prefix(object[] __args, ref IEnumerator __result, ref object __state)
    {
        if (_snapshot.Length == 0 || __args == null || __args.Length < 2) return true;
        // The card-on-card prefix already dispatched this action (with both cards, before the
        // dragged card was consumed); dispatching again here is the double fire that sank the
        // 2026-08-16 bare index swap. The per-frame dedup in DispatchPrefix cannot catch it
        // because the card-on-card routine yields between the two legs.
        if (_cocOwnsDispatch && IsCardOnCardTailCall(__args, _arModsIdx)) return true;
        var given = _arGivenIdx >= 0 && __args.Length > _arGivenIdx ? __args[_arGivenIdx] : null;
        return DispatchPrefix("ActionRoutine", __args[0], __args[1], given, ref __result, ref __state);
    }

    // PerformStackActionRoutine(CardAction, List<InGameCardBase>, ...)
    private static bool StackAction_Prefix(object[] __args, ref IEnumerator __result, ref object __state)
    {
        if (_snapshot.Length == 0 || __args == null || __args.Length < 2) return true;
        var list = __args[1] as IList;
        if (list == null || list.Count == 0) return true;
        return DispatchPrefix("PerformStackActionRoutine", __args[0], list[0], null, ref __result, ref __state);
    }

    // CardOnCardActionRoutine(CardOnCardAction, InGameCardBase _GivenCard, InGameCardBase _ReceivingCard,
    // InGameNPCOrPlayer, bools...) - GIVEN card first; both indices are resolved by parameter name.
    // Installed only when _cocOwnsDispatch (see EnsurePatched); its ActionRoutine tail-call is skipped.
    private static bool CardOnCard_Prefix(object[] __args, ref IEnumerator __result, ref object __state)
    {
        if (_snapshot.Length == 0 || __args == null || __args.Length < 2) return true;
        var receiver = _cocReceiverIdx >= 0 && __args.Length > _cocReceiverIdx ? __args[_cocReceiverIdx] : null;
        var given = _cocGivenIdx >= 0 && __args.Length > _cocGivenIdx ? __args[_cocGivenIdx] : null;
        return DispatchPrefix("CardOnCardActionRoutine", __args[0], receiver, given, ref __result, ref __state);
    }

    private static bool PerformAction_Prefix(object[] __args, ref IEnumerator __result, ref object __state)
    {
        if (_snapshot.Length == 0 || __args == null) return true;
        var action = _paeActionIdx >= 0 && __args.Length > _paeActionIdx ? __args[_paeActionIdx] : null;
        var card = _paeCardIdx >= 0 && __args.Length > _paeCardIdx ? __args[_paeCardIdx] : null;
        return DispatchPrefix("PerformActionAsEnumerator", action, card, null, ref __result, ref __state);
    }

    // ── Dispatch core ────────────────────────────────────────────────────────

    private sealed class WrapState
    {
        public List<ActionHandler> Handlers;
        public ActionContext Ctx;
    }

    /// <summary>
    /// True when <paramref name="h"/> has not yet dispatched for this (<paramref name="card"/>,
    /// <paramref name="given"/>) pair in <paramref name="frame"/>, and records that it now has.
    /// The same pair arriving through a second route in the same frame is refused. A different
    /// card in the same frame is not: the next card of a stack button action (a new
    /// <paramref name="card"/>), or the next dragged card of a stack dropped onto one receiver
    /// (a new <paramref name="given"/>; WaitForCardOnCardActionConfirmation runs cards 2..N in
    /// fast mode), both of which EA 0.68a's inline runner can dispatch inside one frame. Pure,
    /// so Development_Tools/Tests/Framework-ActionRouterDispatch.Tests.ps1 drives it directly.
    /// </summary>
    internal static bool ClaimDispatch(ActionHandler h, int frame, object card, object given)
    {
        if (h.LastDispatchFrame == frame
            && ReferenceEquals(h.LastDispatchCard, card)
            && ReferenceEquals(h.LastDispatchGiven, given)) return false;
        h.LastDispatchFrame = frame;
        h.LastDispatchCard = card;
        h.LastDispatchGiven = given;
        return true;
    }

    private static bool DispatchPrefix(string route, object action, object card, object given,
        ref IEnumerator result, ref object state)
    {
        try
        {
            if (action == null || card == null) return true;
            var snapshot = _snapshot;

            string cardUid = CardUtil.GetCardUniqueId(card);
            ActionContext ctx = null;
            List<ActionHandler> afterMatches = null;

            foreach (var h in snapshot)
            {
                if (h.CardUid != null
                    && !string.Equals(h.CardUid, cardUid, StringComparison.OrdinalIgnoreCase))
                    continue;

                // Identity established (or predicate pending) — build the context lazily;
                // action-name extraction is the expensive part of a dispatch.
                ctx ??= BuildContext(route, action, card, given, cardUid);

                if (h.CardUid == null && !SafeBool(h.CardPredicate, ctx, h.Name)) continue;
                if (!ActionMatches(h, ctx)) continue;

                if (!ClaimDispatch(h, Time.frameCount, card, given)) continue;

                switch (h.Timing)
                {
                    case ActionTiming.Cancel:
                        if (h.Before == null || SafeBool(h.Before, ctx, h.Name))
                        {
                            Log.Debug($"[ActionRouter] '{h.Name}' canceled '{ctx.ActionName ?? ctx.ActionKey}' on {cardUid} ({route})");
                            result = HandledActionStub(card);
                            return false;
                        }
                        break;

                    case ActionTiming.Before:
                        if (h.Before != null) SafeBool(h.Before, ctx, h.Name);
                        break;

                    case ActionTiming.AfterWrapped:
                        if (h.Before != null) SafeBool(h.Before, ctx, h.Name);
                        (afterMatches ??= new List<ActionHandler>()).Add(h);
                        break;
                }
            }

            if (afterMatches != null)
                state = new WrapState { Handlers = afterMatches, Ctx = ctx };
        }
        catch (Exception ex)
        {
            Log.Warn($"[ActionRouter] {route} dispatch error: {Log.ExceptionText(ex)}");
        }
        return true;
    }

    // Shared postfix for all routes — the single wrap point. Only allocates when the
    // prefix matched at least one AfterWrapped handler.
    private static void Shared_Postfix(object __state, ref IEnumerator __result)
    {
        if (__state is not WrapState ws) return;
        __result = RunWrapped(__result, ws);
    }

    // ── ActionContext.Produced collection (2.28.0, plan feature 11) ──────────
    // Contexts of wrapped actions now in flight, oldest first. A spawn is attributed to the LAST
    // entry (the most recently started action still running), which is the innermost one when a
    // routed action nests in another. Entries are removed wherever they sit when their wrapper
    // ends, because two unrelated actions need not finish in LIFO order. Main thread only.
    private static readonly List<ActionContext> _inFlight = new();
    private const int MaxInFlight = 64;
    private static bool _producedHooked;
    private static bool _inFlightEvictWarned;
    private static bool _producedOverflowWarned;

    /// <summary>Number of wrapped actions now collecting spawns (diagnostics and the offline gate).</summary>
    internal static int InFlightCount => _inFlight.Count;

    // Once per process (pattern (b) of root CLAUDE.md "Per-Run Event Registration"): the latch
    // returns before either subscription, so a re-fired OnGMInitialized never stacks a second
    // CardSpawned handler. OnGMInitialized clears contexts left behind by an action the inline
    // coroutine runner abandoned in the previous run (its wrapper never reached its end).
    private static void EnsureProducedHook()
    {
        if (_producedHooked) return;
        _producedHooked = true;
        try
        {
            SpawnService.CardSpawned += OnCardSpawnedWhileInFlight;
            GameManager.OnGMInitialized += ResetCollecting;
        }
        catch (Exception ex)
        {
            Log.Warn($"[ActionRouter] could not hook CardSpawned; ActionContext.Produced stays empty: {Log.ExceptionText(ex)}");
        }
    }

    private static void OnCardSpawnedWhileInFlight(object card, string uid)
    {
        if (_inFlight.Count == 0) return;
        if (!CollectSpawn(card, uid) && !_producedOverflowWarned)
        {
            _producedOverflowWarned = true;
            var top = _inFlight[_inFlight.Count - 1];
            Log.Warn($"[ActionRouter] ActionContext.Produced reached {ActionContext.MaxProduced} cards for "
                   + $"'{top.ActionName ?? top.ActionKey}' on {top.CardUid} ({top.Route}); further spawns are not "
                   + "collected for it. Usually an action the game abandoned mid-flight; warned once per process.");
        }
    }

    /// <summary>
    /// Starts collecting spawns for <paramref name="ctx"/>. Returns true when the in-flight list
    /// was full and its OLDEST context (most likely abandoned) was dropped to make room. Pure:
    /// no Unity or logging calls, so the offline gate can drive it.
    /// </summary>
    internal static bool BeginCollecting(ActionContext ctx)
    {
        bool evicted = false;
        if (_inFlight.Count >= MaxInFlight) { _inFlight.RemoveAt(0); evicted = true; }
        _inFlight.Add(ctx);
        return evicted;
    }

    /// <summary>Stops collecting for <paramref name="ctx"/> wherever it sits in the in-flight list. Pure, idempotent.</summary>
    internal static void EndCollecting(ActionContext ctx)
    {
        for (int i = _inFlight.Count - 1; i >= 0; i--)
        {
            if (ReferenceEquals(_inFlight[i], ctx)) { _inFlight.RemoveAt(i); return; }
        }
    }

    /// <summary>
    /// Attributes one spawn to the innermost in-flight context. True when collected or when
    /// nothing is in flight; false only when that context is at its cap. Pure.
    /// </summary>
    internal static bool CollectSpawn(object card, string uid)
    {
        if (_inFlight.Count == 0 || card == null) return true;
        return _inFlight[_inFlight.Count - 1].AddProduced(card, uid);
    }

    /// <summary>Forgets every in-flight context (run start). Pure.</summary>
    internal static void ResetCollecting() => _inFlight.Clear();

    // MoveNext is stepped manually (rather than `while (original.MoveNext()) yield return ...`)
    // so a throw from the WRAPPED GAME'S OWN coroutine can be caught outside the yield: C#
    // iterators cannot yield inside a try block that has a catch clause.
    //
    // What the catch achieves, and what it does NOT (corrected 2.26.2; this comment used to claim
    // it prevented the busy-lock):
    //   - It DOES let this wrapper finish normally, so whatever drives it finishes too. A vanilla
    //     caller that started the action with StartCoroutineEx(..., out controller) reads
    //     controller.state == Finished instead of hanging on Running forever, because
    //     CoroutineController.Start has no catch (.decomp/CoroutineController.cs). The exception
    //     is logged once with the route, action and card attached, and After handlers are skipped.
    //   - It does NOT clear the busy-lock. A C# iterator that throws is finished: every later
    //     MoveNext returns false, so the rest of GameManager.ActionRoutine never runs, including
    //     `RootAction = null` (.decomp/GameManager.cs line 5646 on EA 0.68b) and the return to
    //     GameStates.SELECT. If the throwing action was the root action, RootAction stays set and
    //     every click still answers "I can't do two things at once..." until a restart.
    //     ChangeEnvironmentCrashGuard and AddInstancedEnvCrashGuard differ in the way that
    //     matters: they swallow the throw INSIDE a call the action waits on, so the action itself
    //     survives and clears RootAction. This catch sits OUTSIDE the action.
    // The real defence is keeping the throw from happening at all: see CardUtil.TryRemoveCard
    // and Patching/BugFixes/SaveStaleCardGuard.cs for the 2026-09-19 autosave case.
    //
    // What the inline coroutine runner hides from this catch (read from the decompiles of EA 0.68a
    // on 2026-09-22 and EA 0.68b on 2026-09-25; the runtime effect is observed on neither).
    // StartCoroutineEx defaults to InlineRoutineRunner in both (.decomp/InlineRoutineRunner.cs,
    // CoroutineRunnerMode.Inline). A yielded IEnumerator passes through `original.Current` below
    // and the runner pushes it as its OWN stack frame, so a throw inside it never reaches
    // `original.MoveNext()` and this catch never runs. The runner logs it, drops the whole chain
    // (this wrapper and the action included), and leaves the controller Running (CreateInline,
    // never MarkFinished), so whatever waits on it hangs.
    // Which nested calls take that path changed between the two builds. 0.68a had replaced
    // `yield return StartCoroutine(X())` with `yield return X()` inside ActionRoutineSteps
    // (ProduceCards, the event AddCard) and the durability OnFull/OnZero chain. 0.68b wraps its
    // nested calls to ProduceCards, AddCard, RemoveCard, ChangeEnvironment, LoadCardSet,
    // ChangeCardDurabilities, CheckAllStatsForActions, a spawned card's Init and the OnFull/OnZero
    // DoActionForDurability chain back in StartCoroutine (that form rose from 2 sites to 30 in
    // GameManager.cs and from 1 to 17 in InGameCardBase.cs between the two decompiles). A
    // yielded Coroutine is not an IEnumerator, so InlineRoutineRunner.Step hands off and waits on
    // it as a separate Unity coroutine instead of stacking it: a throw there stays inside that
    // child rather than dropping the runner's chain, and this catch still does not see it. Whether
    // the waiting action then resumes is Unity's behaviour for a faulted child coroutine, not
    // observed here. The nested yields still inline on 0.68b are GameManager's
    // PerformActionNested and ApplyCardStateChange calls. Launching the game with
    // `-coroutineRunner Unity` restores the 0.68 runner, which is the A/B test for any lockup
    // whose stack shows InlineRoutineRunner.Step.
    private static IEnumerator RunWrapped(IEnumerator original, WrapState ws)
    {
        bool completedCleanly = true;
        // Collect spawns from the action's first step to its end (ActionContext.Produced). The
        // finally covers a wrapper that is disposed early; a wrapper the coroutine runner simply
        // drops is never disposed, which BeginCollecting's cap and the run-start reset bound.
        if (ws.Ctx != null && BeginCollecting(ws.Ctx) && !_inFlightEvictWarned)
        {
            _inFlightEvictWarned = true;
            Log.Warn($"[ActionRouter] {MaxInFlight} wrapped actions were in flight at once; the oldest stopped collecting "
                   + "ActionContext.Produced. Usually actions the game abandoned mid-flight; warned once per process.");
        }
        try
        {
            if (original != null)
            {
                while (true)
                {
                    bool moved;
                    try
                    {
                        moved = original.MoveNext();
                    }
                    catch (Exception ex)
                    {
                        completedCleanly = false;
                        Log.Error($"[ActionRouter] wrapped action coroutine threw. The exception was contained so anything "
                            + $"waiting on this action can finish, but the game's own action did not complete: if it was the "
                            + $"root action, every later click answers \"I can't do two things at once...\" until a restart. "
                            + $"Route='{ws.Ctx?.Route}' Action='{ws.Ctx?.ActionName ?? ws.Ctx?.ActionKey}' "
                            + $"Card='{ws.Ctx?.CardUid}'. Exception: {ex}");
                        break;
                    }
                    if (!moved) break;
                    yield return original.Current;
                }
            }
        }
        finally
        {
            // Closed BEFORE the After handlers run, so a spawn an After handler starts is never
            // credited to the action it follows.
            if (ws.Ctx != null) EndCollecting(ws.Ctx);
        }

        // The action didn't finish normally — skip After handlers, whose contract assumes
        // the wrapped action actually completed.
        if (!completedCleanly) yield break;

        foreach (var h in ws.Handlers)
        {
            try { h.After(ws.Ctx); }
            catch (Exception ex) { Log.Warn($"[ActionRouter] After handler '{h.Name}' threw: {Log.ExceptionText(ex)}"); }
        }
    }

    private static ActionContext BuildContext(string route, object action, object card, object given, string cardUid)
        => new()
        {
            Route = route,
            Action = action,
            Card = card,
            GivenCard = given,
            CardUid = cardUid,
            ActionName = CardUtil.GetActionName(action),
            ActionKey = CardUtil.GetActionLocalizationKey(action),
        };

    private static bool ActionMatches(ActionHandler h, ActionContext ctx)
    {
        if (h.ActionKeyPrefix == null && h.ActionNamePrefix == null) return true;
        if (h.ActionKeyPrefix != null && ctx.ActionKey != null
            && ctx.ActionKey.StartsWith(h.ActionKeyPrefix, StringComparison.Ordinal))
            return true;
        if (h.ActionNamePrefix != null && ctx.ActionName != null
            && ctx.ActionName.StartsWith(h.ActionNamePrefix, StringComparison.OrdinalIgnoreCase))
            return true;
        return false;
    }

    private static bool SafeBool(Func<ActionContext, bool> fn, ActionContext ctx, string name)
    {
        try { return fn(ctx); }
        catch (Exception ex)
        {
            Log.Warn($"[ActionRouter] handler '{name}' threw: {Log.ExceptionText(ex)}");
            return false;
        }
    }

    // ── Canonical cancel stub ────────────────────────────────────────────────
    // Lifted from WDI's proven FinishHandledAction: restores game state so a canceled
    // action doesn't leave the UI stuck in PLAYINGCARD / IsPerformingAction.

    // One Warning per cause, however often a cancelled action runs the stub (every cancelled click does). Never cleared: a
    // renamed member stays renamed for the whole process.
    private static readonly HashSet<string> _warned = new(StringComparer.Ordinal);

    private static void WarnOnce(string cause, string message)
    {
        if (_warned.Add(cause)) Log.Warn($"[ActionRouter] {message}");
    }

    private static IEnumerator HandledActionStub(object receivingCard)
    {
        SetGameState("PLAYINGCARD");
        SetIsPerformingAction(receivingCard, true);
        yield return null;
        SetIsPerformingAction(receivingCard, false);
        SetGameState("SELECT");
    }

    private static void SetGameState(string stateName)
    {
        var gm = CardUtil.GetGameManagerInstance();
        if (gm == null) return;
        ApplyGameState(gm, stateName);
    }

    // The write itself, taking the manager so a stand-in can drive it (the sweep suite's P10-14 Context).
    private static void ApplyGameState(object gm, string stateName)
    {
        try
        {
            var gmType = gm.GetType();
            var prop = CardUtil.GetCachedProperty(gmType, "CurrentGameState");
            var field = prop == null ? CardUtil.GetCachedField(gmType, "CurrentGameState") : null;
            var valueType = prop?.PropertyType ?? field?.FieldType;
            if (valueType == null || !valueType.IsEnum)
            {
                WarnOnce("game-state-member:" + gmType.FullName,
                    $"{gmType.FullName}.CurrentGameState is missing or is not an enum (a game update may have renamed or retyped it), so a cancelled action can leave the UI stuck in PLAYINGCARD.");
                return;
            }

            var value = Enum.Parse(valueType, stateName);
            var setter = prop?.GetSetMethod(nonPublic: true);
            if (setter != null) setter.Invoke(gm, new[] { value });
            else if (field != null) field.SetValue(gm, value);
            else
                WarnOnce("game-state-readonly:" + gmType.FullName,
                    $"{gmType.FullName}.CurrentGameState has no setter (a game update may have changed it), so a cancelled action can leave the UI stuck in PLAYINGCARD.");
        }
        catch (Exception ex)
        {
            WarnOnce("game-state-write:" + stateName,
                $"Setting GameManager.CurrentGameState to {stateName} failed (a game update may have renamed or removed that GameStates value), so a cancelled action can leave the UI stuck in PLAYINGCARD: {Log.ExceptionText(ex)}");
        }
    }

    private static void SetIsPerformingAction(object card, bool value)
    {
        if (card == null) return;
        if (!Reflect.SetMember(card, "IsPerformingAction", value))
            WarnOnce("is-performing-action:" + card.GetType().FullName,
                $"{card.GetType().FullName}.IsPerformingAction is missing or could not be written (a game update may have renamed or retyped it), so a cancelled action can leave the card stuck in its performing state.");
    }
}
