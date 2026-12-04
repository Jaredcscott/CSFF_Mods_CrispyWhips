using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;
using CSFFModFramework.Api;
using CSFFModFramework.Util;

namespace WaterDrivenInfrastructure.Patcher
{
    /// <summary>
    /// Manages fishpond population breeding gate and Filled ↔ Stocked threshold transforms.
    ///
    /// Two behaviours:
    ///   1. Breeding gate  — a species only grows when its count is ≥ 2; fractional
    ///      growth accumulated while count < 2 is floored away each poll.
    ///   2. Threshold swap — when Pike+Perch+Minnow total exceeds 10 the pond transforms
    ///      to Stocked; when it falls below 10 it reverts to Filled. Populations are
    ///      preserved across the swap via CardUtil.TransformInPlacePreservingStats.
    ///
    /// Uses the same EnsureCardReflection / cache pattern as ActionInterceptPatch to avoid
    /// the silent-null failures that plagued the prior direct-GetProperty approach.
    /// Polling and stat get/set are driven by the framework's TickEvents/CardUtil
    /// (Centralization Tier 1/2) instead of a local StartCoroutine poll loop.
    /// </summary>
    public static class FishpondPopulationPatch
    {
        private const string FilledID   = "water_sawmill_fishpond_filled";
        private const string StockedID  = "water_sawmill_fishpond_stocked";
        private const string WinterID   = "water_sawmill_fishpond_winter";
        private const float  StockedThreshold   = 10f;
        private const float  PollIntervalSeconds = 2f;

        private static ManualLogSource Logger => Plugin.Logger;
        private static readonly BindingFlags Flags =
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

        // ── reflection caches: mirror ActionInterceptPatch.EnsureReflection pattern ──
        private static Type _cardBaseType;
        private static readonly Dictionary<Type, PropertyInfo> _cardModelCache = new Dictionary<Type, PropertyInfo>();
        private static FieldInfo _uidField;

        // ── pond cache — repopulated every 60 s; iterated every 2 s ──
        private static readonly List<UnityEngine.Object> _pondCache = new List<UnityEngine.Object>();
        private const float FullScanIntervalSeconds = 60f;

        public static void ApplyPatch(Harmony harmony)
        {
            try
            {
                // Framework-owned real-time interval ticks (CSFFModFramework.Api.TickEvents)
                // replace the local StartCoroutine(WaitForSecondsRealtime) dual-interval loop —
                // one registration per cadence instead of a single loop checking Time.time.
                TickEvents.Interval(FullScanIntervalSeconds, RefreshPondCache, "FishpondPop.RefreshPondCache");
                TickEvents.Interval(PollIntervalSeconds, CheckCachedPonds, "FishpondPop.CheckCachedPonds");
                Logger?.LogDebug("[FishpondPop] tick intervals registered");
            }
            catch (Exception ex)
            {
                Logger?.LogError($"[FishpondPop] ApplyPatch: {ex}");
            }
        }

        // Full scene scan — runs once every 60 s instead of every 2 s.
        private static void RefreshPondCache()
        {
            _pondCache.Clear();

            // No run is loaded (main menu, between runs). The framework's ticks keep firing there, so leave
            // before the scene scan (CSFFModFramework/CLAUDE.md, "Process-lifetime ticks vs per-run state").
            // The cache was emptied above, so no pond of the last run is kept. A null here is the normal
            // answer at the menu, not a reflection miss, so nothing is logged.
            if (CardUtil.GetGameManagerInstance() == null) return;

            if (_cardBaseType == null)
                _cardBaseType = ReflectionMiss.GameType(AccessTools.TypeByName("InGameCardBase"), "InGameCardBase", "no fishpond is found, so ponds neither turn Stocked nor hold their breeding rule");
            if (_cardBaseType == null) return;

            var cards = UnityEngine.Object.FindObjectsOfType(_cardBaseType);
            if (cards == null || cards.Length == 0) return;

            foreach (UnityEngine.Object card in cards)
            {
                if (card == null) continue;
                EnsureCardReflection(card);
                string uid = GetUID(card);
                if (uid == FilledID || uid == StockedID || uid == WinterID)
                    _pondCache.Add(card);
            }
        }

        // Per-2s tick — iterates only cached ponds, evicts destroyed entries.
        private static void CheckCachedPonds()
        {
            // No run is loaded: act on nothing (same rule as RefreshPondCache, which empties the cache).
            if (CardUtil.GetGameManagerInstance() == null) return;

            for (int i = _pondCache.Count - 1; i >= 0; i--)
            {
                var card = _pondCache[i];
                if (card == null) // Unity destroyed-object check
                {
                    _pondCache.RemoveAt(i);
                    continue;
                }

                string uid = GetUID(card);
                if (uid == null) continue;

                bool isFilled  = uid == FilledID;
                bool isStocked = uid == StockedID;
                bool isWinter  = uid == WinterID;
                if (!isFilled && !isStocked && !isWinter) continue;

                // ── breeding gate (all pond variants including winter) ──
                GateBreedingGrowth(card, "SpecialDurability1"); // Pike
                GateBreedingGrowth(card, "SpecialDurability2"); // Perch
                GateBreedingGrowth(card, "SpecialDurability3"); // Minnow

                if (isWinter) continue; // winter: no Filled↔Stocked swap

                // ── read populations (decides whether to swap; TryTransform re-reads
                //    fresh values itself via CardUtil.TransformInPlacePreservingStats) ──
                float s1 = CardUtil.GetDurability(card, "SpecialDurability1");
                float s2 = CardUtil.GetDurability(card, "SpecialDurability2");
                float s3 = CardUtil.GetDurability(card, "SpecialDurability3");
                if (float.IsNaN(s1) || float.IsNaN(s2) || float.IsNaN(s3)) continue;

                float total = s1 + s2 + s3;

                // ── threshold swap ──
                if (isFilled && total > StockedThreshold)
                {
                    Logger?.LogDebug($"[FishpondPop] Filled→Stocked (pike={s1:F2} perch={s2:F2} minnow={s3:F2} total={total:F1})");
                    TryTransform(card, StockedID);
                }
                else if (isStocked && total < StockedThreshold)
                {
                    Logger?.LogDebug($"[FishpondPop] Stocked→Filled (pike={s1:F2} perch={s2:F2} minnow={s3:F2} total={total:F1})");
                    TryTransform(card, FilledID);
                }
            }
        }

        // ── breeding gate ─────────────────────────────────────────────────────────────

        /// <summary>
        /// A species can only breed if it has ≥ 2 individuals.  The JSON passive rate
        /// runs unconditionally; this method floors any fractional growth that accumulated
        /// during a poll cycle back to the integer baseline, effectively zeroing the rate
        /// for species below the breeding threshold.
        /// </summary>
        private static void GateBreedingGrowth(object card, string statName)
        {
            float cur = CardUtil.GetDurability(card, statName);
            if (float.IsNaN(cur) || cur >= 2f) return;          // ≥ 2 → breeding allowed
            float floored = (float)Math.Floor(cur);
            if (Math.Abs(cur - floored) < 0.00001f) return;     // already an integer, nothing to do
            if (CardUtil.SetDurability(card, statName, floored)) return;

            // The write was refused. The stat was readable a moment ago (a NaN read returns above), so this
            // is a write path the game changed, and CardUtil says nothing about it above Debug level.
            // Without the floor the fraction keeps growing and the species crosses the breeding gate by
            // itself, so say so once per stat (this runs every 2 seconds for every cached pond).
            if (!_floorWriteWarned.Add(statName)) return;
            Logger?.LogWarning($"[FishpondPop] could not write the breeding floor to {statName} (CardUtil.SetDurability returned false): a fishpond species below 2 fish keeps its fractional growth and can start breeding by itself [logged once per stat per session]");
        }

        private static readonly HashSet<string> _floorWriteWarned = new HashSet<string>(StringComparer.Ordinal);

        // ── transform ─────────────────────────────────────────────────────────────────

        // CardUtil.TransformInPlacePreservingStats formalizes exactly this sequence
        // (capture durability stats → CardModel swap + SetupCardSource/ResetCard reinit →
        // restore captured stats) — it replaces the hand-rolled GetFromID + CardModel
        // cache + SetupCardSource reflection that used to live here.
        // No stat names are passed, so all eight survive the swap, SpecialDurability4 (the Eel count,
        // plan feature 6) included: CardUtil.AllDurabilityStats lists it.
        private static void TryTransform(object card, string targetUID)
        {
            try
            {
                if (!CardUtil.TransformInPlacePreservingStats(card, targetUID))
                {
                    Logger?.LogError($"[FishpondPop] Transform to '{targetUID}' failed");
                    return;
                }

                Logger?.LogDebug($"[FishpondPop] transform complete → {targetUID}");
            }
            catch (Exception ex)
            {
                Logger?.LogError($"[FishpondPop] TryTransform failed: {ex.InnerException?.Message ?? ex.Message}");
            }
        }

        // ── reflection helpers ────────────────────────────────────────────────────────

        /// <summary>
        /// Populates the CardModel property cache for this card's concrete type.
        /// Must be called before GetUID so the cache is warm.
        /// Mirrors the first half of ActionInterceptPatch.EnsureReflection.
        /// </summary>
        private static void EnsureCardReflection(object card)
        {
            if (card == null) return;
            Type cardType = card.GetType();
            if (_cardModelCache.ContainsKey(cardType)) return;

            try
            {
                var cmProp = ReflectionMiss.Property(cardType, "CardModel", Flags, "no fishpond is found, so ponds neither turn Stocked nor hold their breeding rule");
                _cardModelCache[cardType] = cmProp; // cache even if null

                // Resolve the UniqueID field from the first card model we encounter
                if (_uidField == null && cmProp != null)
                {
                    var model = cmProp.GetValue(card);
                    if (model != null)
                        _uidField = ReflectionMiss.Field(model.GetType(), "UniqueID", Flags, "a card model that is not a UniqueIDScriptable cannot be identified by the fishpond scan");
                }
            }
            catch (Exception ex)
            {
                Logger?.Log(LogLevel.Debug, $"[FishpondPop] EnsureCardReflection({card.GetType().Name}): {ex.InnerException?.Message ?? ex.Message}");
                _cardModelCache[cardType] = null;
            }
        }

        private static string GetUID(object card)
        {
            try
            {
                if (card == null) return null;

                // Direct path: card IS a CardData/UniqueIDScriptable
                if (card is UniqueIDScriptable s) return s.UniqueID;

                // Indirect path: read CardModel property (InGameCardBase descendants)
                _cardModelCache.TryGetValue(card.GetType(), out var cmProp);
                if (cmProp == null) return null;

                var model = cmProp.GetValue(card);
                if (model == null) return null;

                if (model is UniqueIDScriptable s2) return s2.UniqueID;

                // Fallback: field access (handles any UniqueIDScriptable subclass)
                return _uidField?.GetValue(model) as string;
            }
            catch (Exception ex)
            {
                // Hot path (called every ~2s per cached pond) — breadcrumb so a reflection break
                // here (e.g. CardModel/UniqueID field rename) doesn't silently stop pond upkeep.
                Logger?.Log(LogLevel.Debug, $"[FishpondPop] GetUID({card?.GetType().Name}) failed: {ex.InnerException?.Message ?? ex.Message}");
                return null;
            }
        }

    }
}
