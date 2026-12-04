using System;
using System.Collections.Generic;
using CSFFModFramework.Api;
using CSFFModFramework.Util;

namespace CommunityModChest.Patcher
{
    /// <summary>
    /// Shared currency-value formula for the Inn/Academy "Deposit Currency" CIs.
    /// Salt is a flat value; Nuggets are priced off their own SpecialDurability4
    /// metal-type reading (memory: reference_metal_type_sd4), so every metal tier
    /// (copper/bronze/tin/iron) is supported without needing per-metal item variants.
    /// Nuggets carry a 2.25x multiplier over their raw SD4 reading: a mint-scale coin
    /// credits half its SD4 reading, and DurosCoinage mints 5 coins per nugget, so an
    /// unminted nugget (raw ore, no smithing labor) is priced 10% under that
    /// mint-then-deposit equivalent (copper: 100 SD4 -> 225 credit, vs. 250 if minted
    /// first) - just enough of a discount to encourage coin production without making
    /// raw-ore deposits pointless.
    /// Duros Coins themselves are priced off their own CardData.TradingValue - the
    /// same field the vanilla innkeeper reads - NOT the SD4/2 mint-scale formula.
    /// DurosCoinage's higher denominations (Ghost Copper, Bronze, White Copper, Pure
    /// Tin, ...) are priced by rarity/denomination, not raw metal-purity SD4, so the
    /// SD4/2 approximation only happened to match the base Copper Coin and badly
    /// undervalued every other tier (player report 2026-08-23: e.g. a 1800-value Pure
    /// Tin Coin deposited as 60, matching Tin's SD4=120 rather than its real worth).
    /// SD4/2 remains a fallback for a coin with no TradingValue set.
    /// </summary>
    internal static class CurrencyValue
    {
        public const string SaltGuid   = "f91b5676fc26c0e48a4ee6fd9dfc2ffa";
        public const string NuggetGuid = "4b0f4937a5ecb90499428c8c10288afc";
        public const string CoinUid    = "e5f5d2a633f3437780d6198c3d1e9fdd"; // DurosCoinage: Metal Coin (optional soft dep)

        private const float SaltValue = 15f;

        /// <summary>The stats every copper nugget the village pays out spawns with: Metal Quality 50, Quality 50,
        /// Metal Type 100 (copper). A bare spawn is Metal Type 0, which smelts as nothing (vanilla balance pass row 2.3;
        /// root CLAUDE.md "A perk's starting items spawn at the card's DEFAULT stats").</summary>
        internal static readonly Dictionary<string, float> CopperNuggetStats = new()
        {
            { "SpecialDurability2", 50f },
            { "SpecialDurability3", 50f },
            { "SpecialDurability4", 100f },
        };
        private const float DefaultMetalTypeValue = 100f; // copper fallback if SD4 is unreadable
        private const float NuggetValueMultiplier = 2.25f; // 90% of the 5-coins-per-nugget mint value (2.5x)

        /// <summary>Value of a dragged Salt/Nugget/Coin card, or 0 if it's none of those.</summary>
        public static float ValueOf(object givenCard)
        {
            if (givenCard == null) return 0f;
            string uid = CardUtil.GetCardUniqueId(givenCard);
            if (uid == null) return 0f;

            if (uid.Equals(SaltGuid, StringComparison.OrdinalIgnoreCase))
                return SaltValue;
            if (uid.Equals(NuggetGuid, StringComparison.OrdinalIgnoreCase))
                return NuggetDepositValue(CardUtil.GetDurability(givenCard, "SpecialDurability4"));
            if (uid.Equals(CoinUid, StringComparison.OrdinalIgnoreCase))
                return CoinValue(givenCard);

            return 0f;
        }

        /// <summary>
        /// What one freshly spawned coin is worth, read from the coin's own CardData.TradingValue (the same
        /// field <see cref="CoinValue"/> reads off a card the player holds), or 0 when the coin does not resolve
        /// (DurosCoinage is not installed). A coin whose data carries no TradingValue is priced at half the
        /// default metal-type reading, the same fallback CoinValue gives such a coin. Used by the Market Stall's
        /// Collect as Coins, which pays out at this price so a coin is never worth more in the stall's takings
        /// than it is at the Inn Counter.
        /// </summary>
        public static float CoinPrice()
        {
            var coin = UniqueIDScriptable.GetFromID<CardData>(CoinUid);
            if (coin == null) return 0f;
            return coin.TradingValue > 0f ? coin.TradingValue : DefaultMetalTypeValue / 2f;
        }

        private static float CoinValue(object card)
        {
            var cardData = CardUtil.GetCardData(card);
            float tradingValue = Reflect.GetFloat(cardData, "TradingValue", 0f);
            if (tradingValue > 0f) return tradingValue;

            // Fallback for a coin with no TradingValue set (older DurosCoinage data).
            return MetalTypeValue(card) / 2f;
        }

        /// <summary>
        /// EA 0.70 put the precious and soft metals on the same Metal Nugget card, as Metal Type readings
        /// Gold 150, Silver 160 and Lead 170. Read raw, gold and silver would trade below iron (200) and lead
        /// above it, so these three are priced by rarity instead (owner decision Q4, 2026-12-03,
        /// Documentation/Decisions/EA070_Map_Support_Decisions.html). Copper to iron keep their raw reading.
        /// </summary>
        internal static readonly Dictionary<int, float> PreciousMetalTypeValue = new()
        {
            { 150, 600f }, // Gold
            { 160, 400f }, // Silver
            { 170, 80f },  // Lead
        };

        private static float MetalTypeValue(object card) => NuggetMetalValue(CardUtil.GetDurability(card, "SpecialDurability4"));

        /// <summary>The metal value of a Metal Type reading: the rarity price for gold, silver and lead, the reading
        /// itself for copper to iron, copper's for an unreadable one. Pure, so
        /// Development_Tools/Tests/CMC-MetalRarityPrice.Tests.ps1 calls it from the built DLL.</summary>
        internal static float NuggetMetalValue(float sd4)
        {
            if (float.IsNaN(sd4) || sd4 <= 0f) return DefaultMetalTypeValue;
            return PreciousMetalTypeValue.TryGetValue((int)Math.Round(sd4), out float rarity) ? rarity : sd4;
        }

        /// <summary>What one Metal Nugget of this Metal Type reading credits at the Inn or Academy counter.</summary>
        internal static float NuggetDepositValue(float sd4) => NuggetMetalValue(sd4) * NuggetValueMultiplier;
    }
}
