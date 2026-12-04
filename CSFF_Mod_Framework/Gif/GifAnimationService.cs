using CSFFModFramework.Api;
using CSFFModFramework.Reflection;
using CSFFModFramework.Util;
using UnityEngine.UI;

namespace CSFFModFramework.Gif;

/// <summary>
/// Runtime service: resolves which GifFrameSet a card should display and drives GifPlayer.
///
/// Durability evaluation:
///   - Evaluates each ConditionSet in order; first set where ALL DurabilityConditions pass wins.
///   - Normalized value = CurrentValue / MaxValue (0..1 range).
///   - If no condition set matches, falls back to CardGif.
///
/// Called from GifAnimationPatch postfixes on CardGraphics.Setup and
/// CardGraphics.RefreshCookingStatus.
/// </summary>
internal static class GifAnimationService
{
    // -------------------------------------------------------------------------
    // Durability slots, indexed by DurabilityConditionDef.DurabilityType
    // -------------------------------------------------------------------------
    //
    // A slot's live value is a float on InGameCardBase; its Active flag and MaxValue sit on the
    // CardData's DurabilityStat. The liquid slot has no DurabilityStat: its maximum is
    // CardData.MaxLiquidCapacity. Before 2.26.4 this read InGameCardBase fields named after the
    // CardData stats plus an "InGameDurability" type, none of which exist, and looked CardModel up
    // as a field although it is an auto-property; every GIF lookup returned null.
    // All reads go through Reflect (property, then field).

    private static readonly string[] DurabilityStatNames = new[]
    {
        "SpoilageTime",       // 0
        "UsageDurability",    // 1
        "FuelCapacity",       // 2
        "Progress",           // 3
        null,                 // 4 liquid: CardData.MaxLiquidCapacity
        "SpecialDurability1", // 5
        "SpecialDurability2", // 6
        "SpecialDurability3", // 7
        "SpecialDurability4", // 8
    };

    private static readonly string[] CurrentValueNames = new[]
    {
        "CurrentSpoilage", "CurrentUsageDurability", "CurrentFuel", "CurrentProgress",
        "CurrentLiquidQuantity", "CurrentSpecial1", "CurrentSpecial2", "CurrentSpecial3", "CurrentSpecial4",
    };

    private static readonly HashSet<string> _warned = new();

    public static bool HasDefinitions => GifLoader.CardDefinitions.Count > 0;

    // -------------------------------------------------------------------------
    // Entry points called from patches
    // -------------------------------------------------------------------------

    /// <summary>
    /// Called from the CardGraphics.Setup postfix.
    /// Finds the card Image component, attaches/updates a GifPlayer, and selects the active GIF.
    /// CardGraphics are pooled, so a card with no GIF must also stop a player left on the image by
    /// the card it was last set up for: that player paints overrideSprite and would otherwise keep
    /// animating the previous card's frames over this card's art.
    /// </summary>
    public static void OnCardSetup(object cardGraphics, object inGameCard)
    {
        if (!HasDefinitions) return;

        try
        {
            var image = FindCardImage(cardGraphics);
            if (image == null) return;

            bool cooking = inGameCard is InGameCardBase card && card && card.IsCooking();
            ShowFrameSet(image, inGameCard, cooking);
        }
        catch (Exception ex)
        {
            Log.Debug($"GifAnimationService.OnCardSetup: {Log.ExceptionText(ex)}");
        }
    }

    /// <summary>
    /// Called from the CardGraphics.RefreshCookingStatus postfix. Vanilla has just rewritten
    /// CardImage.overrideSprite with the static art; this re-selects the GIF (cooking override,
    /// condition sets, base GIF) and puts the current frame straight back.
    /// </summary>
    public static void OnRefreshCookingStatus(object cardGraphics)
    {
        if (!HasDefinitions) return;

        try
        {
            if (cardGraphics is not CardGraphics graphics) return;
            var card = graphics.CardLogic;
            if (!card) return;

            var image = FindCardImage(graphics);
            if (image == null) return;

            ShowFrameSet(image, card, card.IsCooking());
        }
        catch (Exception ex)
        {
            Log.Debug($"GifAnimationService.OnRefreshCookingStatus: {Log.ExceptionText(ex)}");
        }
    }

    private static GifCardDefinition DefinitionFor(object inGameCard)
    {
        var uniqueId = GetCardUniqueId(inGameCard);
        if (uniqueId == null) return null;
        return GifLoader.CardDefinitions.TryGetValue(uniqueId, out var def) ? def : null;
    }

    // Plays the card's GIF on the image, or stops a player left there when the card has none (a
    // pooled CardGraphics keeps the player of the card it last showed). A definition with
    // ConditionSets also gets a once-a-second re-check, since vanilla never refreshes the art
    // when a durability crosses a condition's range.
    private static void ShowFrameSet(Image image, object inGameCard, bool isCooking)
    {
        var def = DefinitionFor(inGameCard);
        var selection = def == null ? default : ResolveFrameSet(def, inGameCard, isCooking);
        var player = image.GetComponent<GifPlayer>();
        bool watch = def != null && def.ConditionSets.Count > 0;
        if (selection.FrameSet == null && !watch)
        {
            if (player != null) { player.SetResolver(null); player.Stop(); }
            return;
        }
        if (player == null) player = image.gameObject.AddComponent<GifPlayer>();
        player.CaptureStatic();
        player.SetResolver(watch ? () => ResolveLive(def, inGameCard) : null);
        if (selection.FrameSet != null) ApplyGif(image, selection.FrameSet, selection.Loop);
        else player.Stop();
        player.ReapplyCurrentFrame();
    }

    // The watch loop's resolver: no frames once the card is gone, which shows the still art.
    private static GifSelection ResolveLive(GifCardDefinition def, object inGameCard)
    {
        if (inGameCard is not InGameCardBase card || !card) return default;
        return ResolveFrameSet(def, card, card.IsCooking());
    }

    // -------------------------------------------------------------------------
    // Internal helpers
    // -------------------------------------------------------------------------

    // Each branch returns the shared frames with the Loop of the play definition that matched beside them. The frame
    // set is shared by every card that names the GIF, so it is never written here (plan row P10-21: each branch used to
    // stamp its Loop on it, and the card resolved last decided for every card showing that GIF).
    private static GifSelection ResolveFrameSet(GifCardDefinition def, object inGameCard, bool isCooking)
    {
        // Cooking override takes highest priority
        if (isCooking && def.CookingGif != null &&
            GifLoader.GifFrameSets.TryGetValue(def.CookingGif.GifName, out var cookFs))
        {
            return new GifSelection(cookFs, def.CookingGif.Loop);
        }

        // Evaluate condition sets in order — first matching set wins
        foreach (var cs in def.ConditionSets)
        {
            if (cs.Gif == null || !GifLoader.GifFrameSets.TryGetValue(cs.Gif.GifName, out var csFs)) continue;
            if (ConditionsPass(cs, inGameCard))
            {
                return new GifSelection(csFs, cs.Gif.Loop);
            }
        }

        // Fall back to base CardGif
        if (def.CardGif != null && GifLoader.GifFrameSets.TryGetValue(def.CardGif.GifName, out var baseFs))
        {
            return new GifSelection(baseFs, def.CardGif.Loop);
        }

        return default;
    }

    private static bool ConditionsPass(ConditionSetDef cs, object inGameCard)
    {
        if (cs.DurabilityConditions.Count == 0) return true;

        foreach (var dc in cs.DurabilityConditions)
        {
            if (!DurabilityConditionPasses(dc, inGameCard))
                return false;
        }

        return true;
    }

    // False when the condition's own range test fails, and also when it cannot be judged: every other exit warns once
    // (a member the game no longer has, a slot whose stat is inactive or has no maximum), because the card would otherwise
    // stay on its base GIF with nothing in the log. The warning keys on card and slot, since the watch loop asks again
    // about once a second. An Active that cannot be read as a bool stays fail-open.
    private static bool DurabilityConditionPasses(DurabilityConditionDef dc, object inGameCard)
    {
        int idx = dc.DurabilityType;
        if (idx < 0 || idx >= CurrentValueNames.Length) return false;

        if (!Reflect.TryGetMember(inGameCard, "CardModel", out var model))
        {
            WarnOnce("CardModel-missing", $"{inGameCard.GetType().Name}.CardModel not found; GIF condition sets inactive.");
            return false;
        }
        if (model == null) return false;

        float max;
        var statName = DurabilityStatNames[idx];
        if (statName == null)
        {
            if (!Reflect.TryGetMember(model, "MaxLiquidCapacity", out var capacity))
            {
                WarnOnce("MaxLiquidCapacity-missing", $"{model.GetType().Name}.MaxLiquidCapacity not found; GIF condition on slot {idx} inactive.");
                return false;
            }
            max = capacity == null ? 0f : CardUtil.ToFloat(capacity);
        }
        else
        {
            if (!Reflect.TryGetMember(model, statName, out var stat) || stat == null)
            {
                WarnOnce(statName + "-missing", $"{model.GetType().Name}.{statName} not found; GIF condition on slot {idx} inactive.");
                return false;
            }
            if (!Reflect.TryGetMember(stat, "Active", out var activeValue) || activeValue is not bool isActive)
            {
                // Fail open, as before: a stat whose Active flag cannot be read is treated as active.
                WarnOnce("Active-missing", $"{stat.GetType().Name}.Active not found or not a bool; GIF condition on slot {idx} treats the stat as active.");
            }
            else if (!isActive)
            {
                var inactiveUid = GetCardUniqueId(inGameCard);
                WarnOnce("slot-off:" + inactiveUid + ":" + idx, $"card {inactiveUid} GIF condition slot {idx} reads a stat that is not active; the condition never passes.");
                return false;
            }
            if (!Reflect.TryGetMember(stat, "MaxValue", out var statMax))
            {
                WarnOnce("MaxValue-missing", $"{stat.GetType().Name}.MaxValue not found; GIF condition on slot {idx} inactive.");
                return false;
            }
            max = statMax == null ? 0f : CardUtil.ToFloat(statMax);
        }
        if (max <= 0f)
        {
            var noMaxUid = GetCardUniqueId(inGameCard);
            WarnOnce("slot-off:" + noMaxUid + ":" + idx, $"card {noMaxUid} GIF condition slot {idx} reads a stat with no maximum (0 or less); the condition never passes.");
            return false;
        }

        var currentName = CurrentValueNames[idx];
        if (!Reflect.TryGetMember(inGameCard, currentName, out var current) || current == null)
        {
            WarnOnce(currentName + "-missing", $"{inGameCard.GetType().Name}.{currentName} not found; GIF condition on slot {idx} inactive.");
            return false;
        }

        float normalized = Mathf.Clamp01(Convert.ToSingle(current) / max);
        return normalized >= dc.MinNormalized && normalized <= dc.MaxNormalized;
    }

    private static string GetCardUniqueId(object inGameCard)
    {
        if (inGameCard == null) return null;

        // CardModel is an auto-property on InGameCardBase ({ get; private set; }), so it must be
        // read as a property: a field lookup returns null for it.
        if (!Reflect.TryGetMember(inGameCard, "CardModel", out var cardData))
        {
            WarnOnce("CardModel-missing", $"{inGameCard.GetType().Name}.CardModel not found; GIF animations inactive.");
            return null;
        }
        if (cardData is UniqueIDScriptable uid) return uid.UniqueID;
        return cardData == null ? null : Reflect.GetMember(cardData, "UniqueID") as string;
    }

    private static void WarnOnce(string cause, string message)
    {
        if (_warned.Add(cause)) Log.Warn($"GifAnimationService: {message}");
    }

    // -------------------------------------------------------------------------
    // Image discovery — searches CardGraphics and its hierarchy for the card art Image
    // -------------------------------------------------------------------------

    // Candidate field names for the main card art Image on CardGraphics
    private static readonly string[] CardImageFieldNames = new[]
    {
        "CardImage", "CardArt", "UseSprite", "ArtImage", "MainImage",
        "CardGraphicsImage", "spriteImage", "Image",
    };

    private static Image FindCardImage(object obj)
    {
        if (obj == null) return null;

        // The card art Image the game itself writes (CardGraphics.CardImage); no reflection needed.
        if (obj is CardGraphics graphics && graphics.CardImage != null) return graphics.CardImage;

        var t = obj.GetType();

        // 1. Try named fields on the object
        foreach (var name in CardImageFieldNames)
        {
            var fi = t.GetField(name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            if (fi == null) continue;
            var val = fi.GetValue(obj);
            if (val is Image img) return img;
            // Could be a Component — check if it has an Image
            if (val is Component comp)
            {
                var ci = comp.GetComponent<Image>();
                if (ci != null) return ci;
            }
        }

        // 2. If obj is a Component, search its own GameObject and children
        if (obj is Component c)
        {
            // Self
            var selfImg = c.GetComponent<Image>();
            if (selfImg != null) return selfImg;
            // Children — pick the first one named "CardImage" or the very first Image child
            Image firstChild = null;
            foreach (var img in c.GetComponentsInChildren<Image>(includeInactive: true))
            {
                if (img.gameObject.name.Equals("CardImage", StringComparison.OrdinalIgnoreCase))
                    return img;
                firstChild ??= img;
            }
            return firstChild;
        }

        return null;
    }

    private static void ApplyGif(Image image, GifFrameSet frameSet, bool loop)
    {
        if (image == null || frameSet == null) return;

        var player = image.GetComponent<GifPlayer>();
        if (player == null) player = image.gameObject.AddComponent<GifPlayer>();

        player.SetFrameSet(frameSet, loop);
    }
}
