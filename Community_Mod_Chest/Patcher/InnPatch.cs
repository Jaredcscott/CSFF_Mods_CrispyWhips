using System;
using CSFFModFramework.Api;
using CSFFModFramework.Util;
using HarmonyLib;

namespace CommunityModChest.Patcher
{
    /// <summary>
    /// Village Inn Counter mechanics (the counter card inside the cmcInnInterior env;
    /// the cmcInn entrance card itself only has the vanilla-cabin-style "Enter" DA):
    ///   - The counter holds an "Inn Account" balance (SpecialDurability1, max <see cref="AccountMax"/>; 500 until
///     1.70.6, raised so one gold nugget's deposit fits whole, owner 2026-12-07 "Raise the cap").
    ///     Drag Salt / a metal Nugget (any type) / a Duros Coin onto the counter (the
    ///     "Deposit Currency" CI) to add its value to the balance - see
    ///     <see cref="CurrencyValue"/>. A deposit is rejected outright (item untouched)
    ///     if the account has no headroom left at all.
    ///   - "Purchase Meal" (DaytimeCost 2) and "Stay the Night" (DaytimeCost 1; it rents a
    ///     cmcInnRentedBed for 6 hours rather than sleeping, plan 1.6) draw 30 and 50
    ///     from the balance (<see cref="InnPrices"/>), marked up while Wanted or Banished (BalanceGate,
    ///     DeductBalance and the tooltip all price through VillagePricing.Apply); stat
    ///     effects are applied via JSON StatModifications.
    ///   - "Work Odd Jobs" DA is deliberately NOT gated or paid from the account - it
    ///     PAYS the player (pure JSON ProducedCards: 2 Salt, once a day through the hidden
    ///     cmcStatInnWorkCooldown; vanilla balance pass 1.69.17, it paid 1-2 copper nuggets
    ///     with no cap before). "Community Service" beside it pays nothing and lowers
    ///     Village Crime by 6 (pure JSON, VillagePricing.RestitutionJsonActionKeys).
    ///   - "Sell Firewood" counts bundles in the clamped hidden cmcStatInnFirewoodCount
    ///     (0..3) and pays one Salt on every fourth (Firewood trades at 4, Salt at 15).
    ///   - CardAction.CollectActionModifiers postfix sets the native ActionBlockedMessage
    ///     when the balance is too low, so the two buttons show pre-emptively greyed out
    ///     with a clear tooltip reason (vanilla DismantleActionButton reads
    ///     ActionBlockedMessage via GameManager.CheckActionBlockers) instead of silently
    ///     no-oping on click. The Cancel/AfterWrapped hooks below remain as a safety net
    ///     (e.g. bulk "Eat All").
    /// </summary>
    internal static class InnPatch
    {
        private const string CounterUid   = "cmcInnCounter";
        private const string BalanceStat   = "SpecialDurability1";
        private const float  MealPrice     = InnPrices.MealPrice;   // 30 (Chiwei, c178573716)
        private const float  SleepPrice    = InnPrices.SleepPrice;  // 50
        private const float  AccountMax    = 1500f; // = InnWagerPatch.AccountMax = the counter's SpecialDurability1 MaxValue (CMC-InnAccountCap.Tests.ps1)
        private const string SaltGuid      = "f91b5676fc26c0e48a4ee6fd9dfc2ffa";
        internal const string FirewoodCountStatUid = "cmcStatInnFirewoodCount";
        internal const int FirewoodPerSalt = 4;

        // Blocked-button tooltips. Each is a Localization/SimpEn.csv + SimpCn.csv row read through BlockedMessage
        // (framework Api.Localized); the English here is the fallback and must equal the row's English column.
        private static BlockedMessage NoBalanceMessageFor(float price) => new BlockedMessage(
            "CMC_Inn_BalanceTooLow_BlockedMessage",
            "Inn account balance too low - deposit Salt, coins, or nuggets on the counter. This costs {0}.",
            price.ToString("0"));

        private static BlockedMessage RoomAlreadyRentedMessage() => new BlockedMessage(
            "CMC_Inn_RoomAlreadyRented_BlockedMessage",
            "You already have a room: sleep in the Rented Bed.");

        // The counter's four C#-handled actions, by ActionName.LocalizationKey (CardData/Location/CMC_InnCounter.json).
        // Matched exactly, like every other handler on this card (InnWagerPatch, InnOddJobPatch, InnEveningPatch
        // dispatch by key): until 2026-11-12 (inn W1) these four matched a word inside the English display name
        // ("Night", "Meal", "Deposit", "Firewood"), so a new counter action whose name merely contained one of
        // those words would have been charged, gated or counted as the wrong thing.
        internal const string SleepActionKey        = "CMC_InnCounter_DA_Sleep";
        internal const string MealActionKey         = "CMC_InnCounter_DA_Meal";
        internal const string DepositActionKey      = "CMC_InnCounter_CI_Deposit";
        internal const string FirewoodSellActionKey = "CMC_InnCounter_CI_SellFirewood";

        private static bool _initialized;

        // One latch per cause (CLAUDE.md Silent Catch Blocks, G5).
        private static readonly System.Collections.Generic.HashSet<string> _warned = new(StringComparer.Ordinal);

        private static void WarnOnce(string cause, string message)
        {
            if (_warned.Add(cause)) Plugin.Logger.LogWarning(message);
        }

        // ── Registration ─────────────────────────────────────────────────────

        public static void Initialize(Harmony harmony)
        {
            if (_initialized) return;
            _initialized = true;

            if (CardUtil.FindGameType("InGameCardBase") == null)
            {
                Plugin.Logger.LogWarning("[InnPatch] InGameCardBase not found - inn account mechanics inactive.");
                return;
            }

            TryPatchBlockedMessage(harmony);

            // Cancel gate - blocks Meal/Sleep if the account balance is too low
            ActionRouter.Register(new ActionHandler
            {
                Name          = "InnSleepGate",
                CardPredicate = ctx => ctx.CardUid == CounterUid && IsSleepAction(ctx.ActionKey),
                Timing        = ActionTiming.Cancel,
                // One room at a time: a Rented Bed already on this board refuses a second rental.
                Before        = ctx => RentedBedOnBoard() || BalanceGate(ctx, SleepPrice),
            });

            ActionRouter.Register(new ActionHandler
            {
                Name          = "InnMealGate",
                CardPredicate = ctx => ctx.CardUid == CounterUid && IsMealAction(ctx.ActionKey),
                Timing        = ActionTiming.Cancel,
                Before        = ctx => BalanceGate(ctx, MealPrice),
            });

            // AfterWrapped - stat effects already applied by JSON; this draws from the account
            ActionRouter.Register(new ActionHandler
            {
                Name          = "InnSleepConsume",
                CardPredicate = ctx => ctx.CardUid == CounterUid && IsSleepAction(ctx.ActionKey),
                Timing        = ActionTiming.AfterWrapped,
                After         = ctx => DeductBalance(ctx, SleepPrice),
            });

            ActionRouter.Register(new ActionHandler
            {
                Name          = "InnMealConsume",
                CardPredicate = ctx => ctx.CardUid == CounterUid && IsMealAction(ctx.ActionKey),
                Timing        = ActionTiming.AfterWrapped,
                After         = ctx => DeductBalance(ctx, MealPrice),
            });

            // Deposit CI - Cancel gate first (registration order matters: a full account
            // must short-circuit before InnDepositApply ever runs, so the dragged item
            // is never consumed for zero value).
            ActionRouter.Register(new ActionHandler
            {
                Name          = "InnDepositGate",
                CardPredicate = ctx => ctx.CardUid == CounterUid && IsDepositAction(ctx.ActionKey),
                Timing        = ActionTiming.Cancel,
                Before        = DepositGate,
            });

            // Timing.Before (not AfterWrapped): the balance MUST be written before the
            // native routine's own MiniTicksCost advance runs (UseMiniTicks:CostsAMiniTick,
            // 1 mini-tick = 3 in-game minutes) - writing it in AfterWrapped would apply the
            // new balance only after that tick's refresh pass already read the stale value
            // (memory: reference_givecard_postfix_stat_init - stat writes precede ticks).
            ActionRouter.Register(new ActionHandler
            {
                Name          = "InnDepositApply",
                CardPredicate = ctx => ctx.CardUid == CounterUid && IsDepositAction(ctx.ActionKey),
                Timing        = ActionTiming.Before,
                Before        = DepositApply,
            });

            // Sell Firewood CI: count the bundle after it is consumed, pay a Salt on every fourth.
            ActionRouter.Register(new ActionHandler
            {
                Name          = "InnFirewoodSpawnSalt",
                CardPredicate = ctx => ctx.CardUid == CounterUid && IsFirewoodSellAction(ctx.ActionKey),
                Timing        = ActionTiming.AfterWrapped,
                After         = FirewoodSpawnSalt,
            });

            Plugin.Logger.LogDebug("[InnPatch] initialized.");
        }

        // ── Action key predicates (exact LocalizationKey, see the key constants above) ──

        internal static bool IsSleepAction(string actionKey) =>
            string.Equals(actionKey, SleepActionKey, StringComparison.Ordinal);

        // "Stay the Night" rents a room (plan 1.6, Nexus c178551927): it drops this bed on the Inn board for
        // 6 hours (its own SpoilageTime, destroyed at 0) instead of starting a sleep, so an interrupted
        // sleep can be taken up again while the room lasts.
        internal const string RentedBedUid = "cmcInnRentedBed";

        private static bool RentedBedOnBoard()
        {
            foreach (var card in GameQuery.CardsInPlayerEnv())
                if (CardUtil.GetCardUniqueId(card) == RentedBedUid) return true;
            return false;
        }

        internal static bool IsMealAction(string actionKey) =>
            string.Equals(actionKey, MealActionKey, StringComparison.Ordinal);

        internal static bool IsDepositAction(string actionKey) =>
            string.Equals(actionKey, DepositActionKey, StringComparison.Ordinal);

        internal static bool IsFirewoodSellAction(string actionKey) =>
            string.Equals(actionKey, FirewoodSellActionKey, StringComparison.Ordinal);

        // ── Sell Firewood CI ───────────────────────────────────────────────────────

        /// <summary>Whether a sale that finds <paramref name="countBefore"/> bundles already counted pays a Salt,
        /// and the count it leaves. Pure, so CMC tests can pin the 1-in-4 rate.</summary>
        internal static bool FirewoodSalePays(float countBefore, out float countAfter)
        {
            int c = Math.Max(0, (int)Math.Round(countBefore));
            if (c + 1 >= FirewoodPerSalt) { countAfter = 0f; return true; }
            countAfter = c + 1;
            return false;
        }

        private static void FirewoodSpawnSalt(ActionContext ctx)
        {
            // Vanilla balance pass (1.69.17): Firewood trades at 4 and Salt at 15, so a Salt per bundle (2 for oak
            // or alder) minted currency from the woodpile. The count lives in a clamped hidden stat, never a static.
            float before = HiddenStat.Get(FirewoodCountStatUid);
            if (before < 0f)
            {
                Plugin.Logger.LogWarning($"[InnPatch] {FirewoodCountStatUid} is not readable, so this firewood sale was not counted.");
                return;
            }
            bool pays = FirewoodSalePays(before, out float after);
            if (!HiddenStat.Set(FirewoodCountStatUid, after))
            {
                Plugin.Logger.LogWarning($"[InnPatch] {FirewoodCountStatUid} could not be written, so this firewood sale paid nothing.");
                return;
            }
            if (pays) SpawnService.Spawn(SaltGuid);
            Plugin.Logger.LogDebug($"[InnPatch] Firewood sold: count {before:0} -> {after:0}{(pays ? ", paid 1 Salt" : "")}.");
        }

        // ── Pre-emptive blocked-message tooltip (native vanilla gating) ────────

        private static void TryPatchBlockedMessage(Harmony harmony)
        {
            try
            {
                var cardActionType = AccessTools.TypeByName("CardAction");
                if (cardActionType == null)
                {
                    Plugin.Logger.LogWarning("[InnPatch] CardAction type not found - blocked-message tooltip inactive.");
                    return;
                }

                var method = AccessTools.Method(cardActionType, "CollectActionModifiers");
                if (method == null)
                {
                    Plugin.Logger.LogWarning("[InnPatch] CollectActionModifiers not found - blocked-message tooltip inactive.");
                    return;
                }

                harmony.Patch(method, postfix: new HarmonyMethod(typeof(InnPatch), nameof(CollectActionModifiers_Postfix)));
            }
            catch (Exception ex)
            {
                Plugin.Logger.LogWarning($"[InnPatch] TryPatchBlockedMessage failed: {ex.InnerException?.ToString() ?? ex.ToString()}");
            }
        }

        // __0 = _ReceivingCard (InGameCardBase) - the card the DismantleAction belongs to.
        private static void CollectActionModifiers_Postfix(object __instance, object __0)
        {
            try
            {
                if (__instance == null || __0 == null) return;
                if (CardUtil.GetCardUniqueId(__0) != CounterUid) return;

                string actionKey = CardUtil.GetActionLocalizationKey(__instance);
                bool isMeal = IsMealAction(actionKey);
                bool isSleep = IsSleepAction(actionKey);
                if (!isMeal && !isSleep) return;

                if (isSleep && RentedBedOnBoard())
                {
                    RoomAlreadyRentedMessage().WriteTo(__instance);
                    return;
                }

                float price = VillagePricing.Apply(isMeal ? MealPrice : SleepPrice);
                float balance = CardUtil.GetDurability(__0, BalanceStat);
                if (!float.IsNaN(balance) && balance >= price) return; // affordable: leave message untouched

                // Don't clobber a message another mechanism may have already set this pass.
                if (BlockedMessage.AlreadySetOn(__instance)) return;

                NoBalanceMessageFor(price).WriteTo(__instance);
            }
            catch (Exception ex)
            {
                Plugin.Logger.LogWarning($"[InnPatch] CollectActionModifiers_Postfix failed: {ex.InnerException?.ToString() ?? ex.ToString()}");
            }
        }

        // ── Account balance gate/consume (Meal/Sleep) ──────────────────────────

        private static bool BalanceGate(ActionContext ctx, float basePrice)
        {
            float price = VillagePricing.Apply(basePrice);
            float balance = CardUtil.GetDurability(ctx.Card, BalanceStat);
            bool affordable = !float.IsNaN(balance) && balance >= price;
            if (!affordable)
                Plugin.Logger.LogDebug($"[InnPatch] '{ctx.ActionName}' blocked - Inn account balance {balance:0} below price {price:0} (base {basePrice:0}).");
            return !affordable; // return true = cancel
        }

        private static void DeductBalance(ActionContext ctx, float basePrice)
        {
            float price = VillagePricing.Apply(basePrice);
            float balance = CardUtil.GetDurability(ctx.Card, BalanceStat);
            if (float.IsNaN(balance)) balance = 0f;
            if (!CardUtil.SetDurability(ctx.Card, BalanceStat, Math.Max(0f, balance - price)))
            {
                Plugin.Logger.LogWarning($"[InnPatch] Could not draw {price:0} for '{ctx.ActionName}': the Inn account ({BalanceStat}) did not take the write, so it cost nothing.");
                return;
            }
            CardVisualsRefresh.RefreshDurabilityVisuals(ctx.Card);
            CardVisualsRefresh.RefreshOpenInventoryPopup();
            Plugin.Logger.LogDebug($"[InnPatch] '{ctx.ActionName}' drew {price:0} (base {basePrice:0}) from the Inn account (balance now {Math.Max(0f, balance - price):0}).");
        }

        // ── Deposit CI ──────────────────────────────────────────────────────────

        private static bool DepositGate(ActionContext ctx)
        {
            float balance = CardUtil.GetDurability(ctx.Card, BalanceStat);
            // Same write-back proof as AcademyPatch.DepositGate: the native action takes the dragged
            // card after every prefix step and DepositApply (Before) cannot cancel, so an account that
            // cannot be read or written refuses the deposit here, with the card kept.
            if (float.IsNaN(balance) || !CardUtil.SetDurability(ctx.Card, BalanceStat, balance))
            {
                WarnOnce("deposit-unwritable", $"[InnPatch] The Inn account ({BalanceStat}) cannot be read or written - deposits are refused and the dragged card is kept. Logged once.");
                return true; // cancel
            }
            bool full = balance >= AccountMax - 0.5f;
            Plugin.Logger.LogDebug($"[InnPatch] DepositGate fired: balance={balance:0} full={full}");
            return full; // return true = cancel
        }

        private static bool DepositApply(ActionContext ctx)
        {
            // CONFIRMED WORKING 2026-08-09 (log-verified: three successful deposits in a live
            // session, 0->50->100, demoted from the 2026-08-08 TEMP DIAGNOSTIC LogInfo escalation
            // per CLAUDE.md Debugging Discipline - see project_cmc_innkeeper_academy_deposit_bug
            // memory). AcademyPatch's identical DepositGate/DepositApply pair was confirmed separately
            // (tracker T2.62, 2026-08-14; harness T2.127, 2026-10-12), and its diagnostics are gone.
            string givenUid = CardUtil.GetCardUniqueId(ctx.GivenCard) ?? "null";
            float givenSd4 = CardUtil.GetDurability(ctx.GivenCard, "SpecialDurability4");
            Plugin.Logger.LogDebug($"[InnPatch] DepositApply fired: GivenCard UID={givenUid} SD4={givenSd4}");

            float value = CurrencyValue.ValueOf(ctx.GivenCard);
            if (value <= 0f)
            {
                Plugin.Logger.LogWarning($"[InnPatch] Deposit triggered but the dragged card (UID={givenUid}) had no recognized currency value.");
                return true;
            }

            float balance = CardUtil.GetDurability(ctx.Card, BalanceStat);
            if (float.IsNaN(balance)) balance = 0f;
            float newBalance = Math.Min(balance + value, AccountMax);
            if (!CardUtil.SetDurability(ctx.Card, BalanceStat, newBalance))
            {
                // DepositGate's write-back passed this same frame; if this still fails the card is
                // already committed to the native action and cannot be kept here.
                Plugin.Logger.LogWarning($"[InnPatch] Deposit of {value:0} (UID={givenUid}) was NOT credited: the Inn account ({BalanceStat}) did not take the write.");
                return true;
            }
            CardVisualsRefresh.RefreshDurabilityVisuals(ctx.Card);
            CardVisualsRefresh.RefreshOpenInventoryPopup();
            Plugin.Logger.LogDebug($"[InnPatch] Deposited {value:0} into the Inn account (balance now {newBalance:0}/{AccountMax:0}).");
            return true;
        }
    }
}
