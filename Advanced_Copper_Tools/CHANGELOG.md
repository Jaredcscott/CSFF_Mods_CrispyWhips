# Advanced Copper Tools: Changelog

All notable changes to this mod are documented here.

## [1.18.19] - 2026-12-06

### Changed

- **The Tea Blending Station takes tea ingredients only.** It used to accept anything dryable or millable, so raw meat, fish, sausages, dough, ore and stone fitted in its herb slots. It now takes herbs, leaves, flowers, bark, tea roots and fungi, Billberries, Springberries, Dried Lichen and Blanched Nettles, plus the Herbs and Fungi teas (Chaga, Reishi, Elderflower, Cut Ginger, the four currants and berries) when that mod is installed. Cooked Fly Agaric and Fresh Peas stay out. Dried willow bark, wild garlic and spirit mushrooms still fit, so the three teas brew as before. Lit and unlit station alike.
- Technical: both `CardData/Location/TeaBlendingStation.json` and `TeaBlendingStationLit.json` `InventoryFilter`: `AcceptedTagsWarpData` narrowed from seven tags to `tag_Grindable`, `tag_Herb`, `tag_DryingRackSanctuary`, `tag_QuickDryable`; `AcceptedCardsWarpData` lists 4 vanilla and 8 Herbs and Fungi cards; new `NOTAcceptedCardsWarpData` (Cooked Fly Agaric, Fresh Peas) with `NOTAcceptedCardsWarpType` 3 (`CardFilter.SupportsCard` rejects NOT cards first, then admits card OR tag; an H&F id the framework cannot resolve is dropped with one Info line). Admits 39 vanilla cards, was 131. Fleet plan FG-57, owner decision 2026-12-05. Gate: `Development_Tools/Tests/AdvancedCopperTools-TeaStationFilter.Tests.ps1` (watched red on the pre-fix stations).

## [1.18.18] - 2026-12-03

### Fixed

- **Fantasy Forest EA 0.70: recipes that need a partner mod are hidden at the right moment again.** EA 0.70 made the game's run setup finish over several frames, so the check that hides those recipes when the partner mod is missing would have run before the setup instead of after it.
- Technical: `Patcher/PartnerBlueprintGatePatch.cs` registers through `Patcher/InitStatsHook.cs` (new) patches the compiled `MoveNext` of `GameManager.InitializeStatsAndActions` (a `private IEnumerator` since EA 0.70b, `private void` through 0.69e) and runs each registered hook once, on the call that returns false, which is where the old postfix ran; a postfix on the method itself now runs before its body. It falls back to a plain postfix where the method is still void. Gate: `Development_Tools/Tests/Framework-IteratorBuilderPostfix.Tests.ps1` (watched red on the pre-fix files).

- **The Wheelbarrow Handles can be built again on EA 0.70.** The game renamed the sharp-knife tool group `GpTag_SharpKnife` to `GpTag_SharpCuttingTool` at EA 0.70a, so the recipe's knife slot named a group that no longer exists and no tool fitted it. `CardData/Blueprint/Bp_WheelbarrowHandles.json` now names the new group.
- Technical: Fantasy Forest EA 0.70 removed the Awakened Hearth (`HearthAwakened`, `760141d2251da2947b2d537c4b2eeacb`), so `Patcher/VanillaFireKettlePatch.cs` no longer lists it among the lit fires that take the kettle, cauldron and pan. The plain Hearth keeps its slots; nothing in play changes. Found by a GUID diff of the 0.69e and 0.70b exports (mission csff-ea070-map-support-2026-12-02).

### Added

- **A filled placed Copper Bathtub can be topped up from a bowl or bucket.** The Full and Warm tubs gain **Refill with Water**: drag a container holding 50 or more water (any water, as the empty tub's Fill with Water takes) onto a tub that is not full, and it uses 50 water and fills the tub to the top. A full tub does not show the action. Refill from River still adds 300. English and Chinese.
- Technical: `CardData/Location/CopperBathtub_Full_Placed.json` and `CopperBathtub_Warm_Placed.json` each gain one `CardInteractions` entry copying `CompatibleCards`, `RequiredGivenLiquidContent` (`GpTag_WaterAny`, 50 or more) and `GivenCardChanges` from the empty placed tub's Fill with Water, with `ReceivingCardChanges` `ModType` 1 and `Special2Change` +2400 (Water Level clamps at 2400) and `RequiredSpecial2Percent` 0 to 0.99 with `HideActionIfNotMet`; no `ModifyLiquid` on the tub, so Water Level stays its only water meter. Four new rows in `SimpEn.csv` and `SimpCn.csv`. Owner call D1 (2026-12-02, plan row P10-6). Gate: `Development_Tools/Tests/AdvancedCopperTools-PathTo10.Tests.ps1`, context "a filled placed tub takes water from a container".

### Changed

- **Rendered Oil counts as animal food when you drink it.** Its Drink action was tagged as a plant food, so diet perks that like or dislike meat reacted to it the wrong way round. It now carries the meat tag, as rendered animal fat should. Technical: `CardData/Item/Oil.json` Drink `ActionTagsWarpData` `VegetarianAction` to `CarnivorousAction` (vanilla ActionTag); the teas keep the plant tag. Owner call D18 (2026-12-02), summary IT-W1. Gate: `Development_Tools/Tests/AdvancedCopperTools-OilDietTag.Tests.ps1`.
- Technical: the Tool Belt (`CardData/Item/ToolBelt.json`) and both tap spigots (`CardData/Location/SapTapSpigot.json`, `ResinTapSpigot.json`) now declare their card tags, as every other item and structure of the mod already did: `CardTagsWarpData` `tag_Preservable` on the belt and `tag_Preservable` plus `tag_Structure` on each spigot, each with `CardTagsWarpType` 3 (no `tag_Metal` or `tag_SmeltsAt1100` on the belt, which is not a smelting recipe). `Perk_Wheelbarrow.json` and `Perk_TeaBlendingStation.json` now carry the unused `EquippedCardsWarpData` / `EquippedCardsWarpType` 3 key pair that the other five perks already had. Nothing a player sees changes. Gate: `Development_Tools/Tests/AdvancedCopperTools-PathTo10.Tests.ps1` (contexts "every ACT card declares its tags" and "perk key pairs").
- **The Bathtub Kit, Building Materials and Tea Blending Station perks now say what their starting items weigh, and that they start on the ground.** Each description ends with "The grant weighs <N>; it starts on the ground." (4650, 10100 and 1200), in English and Chinese, and the README perk table repeats the weight. The items lie on the ground when you start; picking a whole grant up counts toward the 4000 carry cap, which is what the number is for. Text only; nothing about what the perks give changed.
- Technical: `CharacterPerk/Perk_BathtubKit.json`, `Perk_BuildingMaterials.json` and `Perk_TeaBlendingStation.json` (`PerkDescription.DefaultText`), the same three `_PerkDescription` rows of `Localization/SimpEn.csv` and `SimpCn.csv`, and the README "Character Perks" rows. Each number is the gate's sum of `ObjectWeight` plus `AddedWeightFromDurabilities` at the card's spawn value (a granted Long Stick weighs 187 + 63 at its default Oak 1, a Small Leather 0 + 250 at the perk's `SpecialDurability4` 200: `.decomp/CardData.cs` `GetBaseWeight`), for every perk at or over the HomesteadPerks threshold, which the gate reads from `HomesteadPerks-WeightLines.Tests.ps1` at run time. A static derivation, not a measurement in a game. The "too encumbered to move at character creation" worry of audit rows I-W1 and I-W2 is refuted by research R3 (a perk's cards land on the ground at Encumbrance 0), measured on HomesteadPerks perks and not re-measured on an ACT perk. Gate: `Development_Tools/Tests/AdvancedCopperTools-PathTo10.Tests.ps1`, context "perk weight lines".

### Fixed

- **The Tea Station's fuel buttons say how much fuel they add, not a burn time that was four times too long.** Feed Wood read "(96h)" and Feed Twigs "(24h)", but the lit station burns one fuel every 15 minutes, so a load of wood lasts 24 hours and three twigs 6 hours. They now read "+96 fuel" and "+24 fuel", the way the Small Copper Stove labels its feeds, in English and Chinese. Feed Charcoal, which showed no description, now reads "Add charcoal as fuel (+8 fuel)", and the lit station's Feed Twigs no longer differs from the unlit one. Nothing about the fuel itself changed.
- **The old Iron Large Saw card now says it is old.** It is named "Iron Large Saw (old)", and its description and help say it turns into a Large Saw of iron within a quarter of an hour (or at once with Reforge as Large Saw), instead of describing a recipe that is no longer in the blueprint list. The way it cuts until then is unchanged. Technical: `CardData/Item/IronLargeSaw.json` and its three CSV rows in `SimpEn.csv` and `SimpCn.csv`, on the Iron Sheet (old) model; the 23 retired armor names are left as they are (owner call in summary IT-W3). Gate: `Development_Tools/Tests/AdvancedCopperTools-TeaFuelAndRetiredSaw.Tests.ps1`, which also holds the fuel labels.
- **A filled placed Copper Bathtub no longer takes a pour from a bowl or bucket.** By the game's code, dragging a container of water onto a filled placed tub poured the water in, but that water never raised the tub's Water Level, the baths used it up and Pick Up threw away whatever was left. The tub now refuses the pour, so its Water Level is the only water it holds. Baths, Refill from River, Pick Up and Place work as before. This was read from the game's code and has not yet been seen in a running game. A save that holds a tub you poured into should load with the tub and its Water Level; the poured water is not kept.
- Technical: `CardData/Location/CopperBathtub_Full_Placed.json` and `CopperBathtub_Warm_Placed.json`: `MaxLiquidCapacity` 2400 to 0, and `"ModifyLiquid": true` plus its `LiquidQuantityChange` removed from the `ReceivingCardChanges` of Refill from River and Cold Bath (Full) and of Refill from River, Warm Bath and Hot Bath (Warm); each keeps `ModType` 1 and its `Special2Change` (+300 or -300 Water Level). The cold tub gains `"AlwaysUpdate": true`: with no rate and no liquid capacity the framework's `AlwaysUpdateService` now judges it an inert fixture and leaves the flag as authored, so it is still tracked off-board as before; the framework gate `Development_Tools/Tests/AlwaysUpdate-Ct2Scoping.Tests.ps1` moves its `advanced_copper_tools_copper_bathtub_full_placed` pin from must-tick to inert. Gate: `Development_Tools/Tests/AdvancedCopperTools-PathTo10.Tests.ps1`, context "bathtub water is one meter".

## [1.18.17] - 2026-11-18

### Fixed

- **The Forged Wheel Hub and Forged Wheel Rim recipes no longer say copper is needed to discover them.** Their "needed" lines read "Copper Nugget Needed" and "Copper Bar Needed", but a nugget or bar of any metal makes them appear, and both recipes take any metal. They now read "Metal Nugget Needed" (the base game's own line for that card) and "Metal Bar Needed". Text only, English and Chinese. Technical: `Bp_WheelHub.json` and `Bp_WheelRim.json` `UnlockConditionsDesc`, JSON and both CSVs; each is researched from the base game's one nugget or bar card with no Metal Type filter. The Grappling Hook and the Cautery Iron keep "Copper": their recipes take copper only. Gate: `Development_Tools/Tests/AdvancedCopperTools-WarningClose-2026-11-14.Tests.ps1`.
- **The warm Copper Bathtub's help says to place it first while you are carrying it.** It said "Take a warm bath", but a tub you are carrying has no bath action: the baths are on the placed tub. It now reads "Place the bathtub, then take a warm bath". Text only, English and Chinese. Technical: `CardData/Item/CopperBathtub_Warm.json` `CardHelpSection`, JSON and both CSVs. Same gate file.
- Technical: `Patcher/GameLoadPatch.cs` now reads `DynamicLayoutSlot.AssignedCard` and `InGameCardBase.CardModel` through the framework's `Reflect.TryGetMember`, so a game update that renames either leaves one `[ACT-Fix]` error line naming the member, where before the armor combat and save-load repair would have stopped finding worn armor with nothing in the log. Nothing changes while the game has both members; an empty slot is still quiet. Same gate file (it reads the source, it does not run the game).
- **The oil-rendering recipe can be researched with Raw Fatty Fish Meat, not only with Fat.** The recipe always took either one, but only Fat made it appear, so a character who lived by fishing never saw it. Its "needed" line now names both.
- Technical: `CardData/Blueprint/Bp_Oil.json` gains a second `CardsOnBoard` entry for Raw Fatty Fish Meat under the same `ObjectiveName` ("HasFat") as the Fat entry, which the game reads as either card (the shape 20 base-game blueprints use); `UnlockConditionsDesc` reads "Animal Fat or Fatty Fish Meat Needed" in the JSON and both CSVs. Gate: `Development_Tools/Tests/AdvancedCopperTools-OilUnlock.Tests.ps1` (every card of the recipe's group unlocks it on its own; the fat-only shape goes red).
- **Correction to the 1.18.1 note on the Ore Bin: a bin from an older save does not keep its non-ore contents.** That entry said such a bin "keeps them until you take them out". What happens is that the first time the save is loaded, the game moves anything the bin no longer accepts (Salt, Stone, food) onto the ground beside it. Nothing is lost. The mod is unchanged; only the sentence was wrong.
- Technical: the game re-checks a container's filter when it re-adds saved cards (`GameManager.AddCard`). Measured by harness row T2.1386 on 2026-11-04, 2026-11-12 and 2026-11-13: the bin holds none of the three after the load and each still exists exactly once. Accepted as the intended behaviour by the owner on 2026-11-13; the row now expects it.
- **Iron armor and the Iron Shield can be oiled from a container.** Drag a bowl, pot or other container of liquid oil, such as Lamp Oil, onto an iron Metal Helmet, Armor, Bracers, Greaves, Gloves or Shield and **Oil from Container** gives it the same Oil Coat as the Oil action. It takes 15 minutes, uses 50 of the liquid and you keep the container. Like Grease with Fat and Oil, it shows only on an iron piece. This replaces the 1.18.16 note that iron armor and the Iron Shield did not have the action yet. English and Chinese. Technical: one more `CardInteractions` entry on `CopperHelmet.json`, `CopperBreastplate.json`, `CopperGauntlets.json`, `CopperGreaves.json`, `CopperGloves.json` and `CopperShield.json`: the Large Saw's container action (`RequiredGivenLiquidContent.RequiredGroupWarpData: "GpTag_FW_Oil"`, `LiquidQuantityChange` -50, `GivenCardChanges.ModType` 0) with each card's own Oil coat (`Special1Change` +288) and iron gate (`RequiredSpecial4Percent` 0.2). Gate: `Development_Tools/Tests/AdvancedCopperTools-WarningSweep-2026-11.Tests.ps1` (every card with an oil-coat action has a matching container action; watched red on the pre-fix helmet). Not yet run in a game.

- **A placed Copper Bathtub lights from any fire source.** The placed cold tub's Light Fire took only lit Tinder or a Torch, although its help says "a fire source" and the carried tub takes any. A third Light Fire now takes any other fire source and leaves it as it is; Tinder is still used up and a Torch still loses a little fuel. Technical: `CardData/Location/CopperBathtub_Full_Placed.json` gains a `CardInteractions` entry on `tag_Fire` / `tag_FireSource` (the Small Copper Stove's trigger) whose `NOTCompatibleCards` names the two hardcoded cards, so no card matches two Light Fire actions; it reuses the existing Light Fire strings. Gate: the same file (watched red on the pre-fix tub). Not yet run in a game.

- **The Forged Wheel Rim recipe says its bar must be heated.** The recipe has always needed a bar at 150 Temperature or more, as the base game's smithing recipes do, but its text said only "a copper bar", so a cold bar was refused with no reason given. The recipe and the Wheel Rim's help now say "heated copper bar". Text only, English and Chinese. Technical: `Bp_WheelRim.json` and `WheelbarrowWheelRim.json` `DefaultText` plus their CSV rows; the `Fuel` gate is unchanged. Gate: the same file (every blueprint with a Temperature floor on an ingredient says heated or hot; watched red on the pre-fix text).

- **The Copper Oil Flask's help names everything it refuels.** The Use line now says the flask pours into an unlit Metal Lantern, Lantern Oilwell or Copper Brazier, and gives the real amounts: 48 out of the flask, 48 into an oilwell or brazier and 55.2 into a Metal Lantern. Text only, English and Chinese. Technical: `CopperOilFlask.json` `CardHelpSection.DefaultText` (which still named only the lantern) and its CSV rows now agree. Gate: the same file.

- **README and Player Guide: a Copper Cauldron fits the Small Copper Stove.** They said a clay or copper cauldron does not fit. The stove holds 600 and takes cooking containers, and the Copper Cauldron has weighed 600 since 1.18.0, so it goes on alone and fills the stove, as a cooking pot does; the clay cauldron (1200) is still too heavy. Docs only: no card changed. This is read from the card data and the game's own weight check; the cauldron on the stove has not been tried in a game. The README and Player Guide also now mention Oil from Container for iron armor and that any fire source lights the placed bathtub.

- Technical: the 2026-11-12 audit asked for Melt Fat's heat gate on the Wearable Metal Pan to go from 0.5 to 50. That is not a defect and nothing changed: the game compares the gate with a 0 to 1 fraction of the pan's Temperature, so 0.5 is the half-hot pan the Cook recipe also asks for, and 50 is the value 1.18.11 removed because the action could never show. The gate file above now pins it (Melt Fat opens exactly at Cook's Temperature floor, and no percent gate in the mod asks for more than 1).

## [1.18.16] - 2026-11-11

### Changed

- Technical: `Patcher/GameLoadPatch.cs` now subscribes to the framework's `FrameworkEvents.RunStarted` instead of reflect-subscribing its own handler to `GameManager.OnGMInitialized` (fleet plan section 10, W0.10 row 6). Same run-start timing, same behavior. Gate: `Development_Tools/Tests/Framework-Events.Tests.ps1`. Needs CSFF Mod Framework 2.29.1 or later.

### Fixed

- **Large Saw (copper and iron) now gets its felling bonus on a Large Alder, not just pine, oak, birch and willow.** `SawEffectPatch`'s tree list was missing Alder's GUID entirely, so dragging the saw onto one silently fell back to the plain vanilla-axe rate (-25 Progress, wear 1) with no bonus Progress, no per-metal wear discount and no log line. Alder's Progress total (75) matches Birch's, so it now falls in the same pull counts as Birch at every metal. README's per-species tables and prose updated to match. Found by `/audit-mod AdvancedCopperTools tools`.
- **An iron Large Saw can be oiled from a container.** Drag a bowl, pot or other container of liquid oil, such as Lamp Oil, onto an iron Large Saw and **Oil from Container** gives it the same Oil Coat as the Oil action. It takes 15 minutes, uses 50 of the liquid and you keep the container. Iron armor and the Iron Shield do not have this action yet: oil them with Fat or a bowl of Oil as before. Technical: the action reads the framework's oil group (`RequiredGivenLiquidContent.RequiredGroupWarpData: "GpTag_FW_Oil"`), as the lamps do; the retired iron armor cards from before 1.18.13 also carry it, but they turn into the merged Metal armor cards within a quarter of an hour.
- **Bathtub Kit, Wheelbarrow Kit and Building Materials perks now describe what you actually get.** The Bathtub Kit promised "all materials needed" for a copper bathtub, but the bathtub also needs a Tin Solder (a mid-game item) and a hammer, which no kit perk gives; the Wheelbarrow Kit promised "all the components" but the Metal Wheelbarrow is built on a wooden wheelbarrow and also uses a Tin Solder. Both now name what you still need. The Bathtub Kit and Building Materials text also told you to tan the leather first; the leather they give has been ready to use since 1.17.3, so that warning is gone from the perk text and README. English and Chinese, text only. Found by `/critical-analysis AdvancedCopperTools bathing` (BATH-03).

- **Copper Bathtub: filling the tub while still carried, then placing it, no longer leaves it dry.** The carried Full and Warm kits' own Water Level stat defaulted to 0 instead of 2400 (full), unlike their placed counterparts; since "Place" and "Light Fire" carry the current Water Level across the transform, a tub filled before being placed arrived empty, silently hiding every bath action (Cold Bath, Wash with Soap, Warm Bath, Hot Bath all require at least 10% water) with no feedback and no way back short of noticing the unrelated "Refill from River" action. This is the same bug class the 2026-07-27 "Bathtub pick-up now preserves invested state" entry below meant to close; that fix wired the Transfer flags correctly but left the carried kits' own default at 0. Found by `/audit-mod AdvancedCopperTools bathing`.

- **Copper Bathtub: you can light the fire while carrying a full tub again, without filling the firewood bar to the brim first.** The carried Full tub's "Light Fire" needed its Firewood at 100% before the action would even appear (it was authored as `RequiredFuelPercent` 1.0 on the 0–1 scale, where its placed twin and every other bath gate use a fraction like 0.05); with the action hidden until then and no fail message, adding a few logs and expecting to light it did nothing. It now lights at 5% firewood, matching the placed bathtub. Found by `/critical-analysis AdvancedCopperTools bathing`.

- **Copper Bathtub: "Collect Charcoal" on the emptied tub can now actually find charcoal.** "Empty Water" dumped the fuel, ash and part-made charcoal together, so the emptied tub's own "Collect Charcoal" button - which has always been there, gated the same way as the lit tub's - could never see enough progress to fire; it only ever showed "Charcoal not ready yet." Emptying now keeps whatever charcoal and ash had already built up (only the fuel and the fire itself are lost), so charcoal made before you dumped the water is still there to collect afterward. Found by `/audit-mod AdvancedCopperTools bathing`.

- **Tea Station: README's reservoir heating time is back to 90 minutes.** It had regressed to "about 30 minutes," the figure a prior pass already corrected (the real time, from the station's own Water Temp rate and the 50% brew gate, is about 90 in-game minutes; PLAYER_GUIDE already said so). Found by `/audit-mod AdvancedCopperTools tea`.

- **Calming Tea's help text now names its food value.** Drinking it has always given a small Satiation boost alongside the hydration and Stress reduction it describes; Warming Tea already names its own comparable boost ("a little food value"), and Calming Tea's text now does too. No stat change, text only. Found by `/audit-mod AdvancedCopperTools tea`.
- **Iron Sheet (old) has help text.** The retired card now says it turns into a Metal Sheet of iron within a quarter of an hour, or at once with Reforge as Metal Sheet, and which recipes still take it until then (the Large Saw and the five armor recipes). Text only, English and Chinese.

- **Tea Station Kit's "Place" action no longer carries fuel/ash/charcoal/water-charge transfer flags that did nothing.** The Kit's own stats are all inactive, so it can never hold anything but zero for a newly-placed station to inherit; this is the same dead-JSON shape already removed from "Pick Up" below, left on the reverse action. No player-visible change. Found by `/audit-mod AdvancedCopperTools tea`.

- **Copper Stove: "Feed Oak Wood" is now "Feed Wood", and its dead "Light Fire" is gone.** The stove always took any wood (the base game's Wood card), not only oak; README and the player guide now say "wood +42" too. The lit stove's "Light Fire" answered only to a tag no card carries, so it could never be offered and did nothing; it is removed with its two text rows. English and Chinese. Same fixes as the Tea Station's below.

- **Tin Ore's Quality bar now has a name.** Its quality stat showed the Quality icon with no label; it now reads "Quality" (质量 in Chinese), like the other ACT cards that carry that icon. Found by `/audit-mod AdvancedCopperTools materials`.

- Technical: `CopperStove_Placed_Lit.json` loses its `tag_Lightable` CardInteraction; `CopperStove_Feed_Wood_*` rows reworded and `CopperStove_LightFire_*` rows removed in both CSVs; `TinOre.json` `SpecialDurability1` gains a `CardStatName` (`Advanced_Copper_Tools_TinOre_SpecialDurability1.CardStatName`) with a row in each CSV.

- **Tea Station: the in-game help now warns that Grind All mills your tea herbs.** Dried willow bark, wild garlic and spirit mushrooms each have their own Grind, so Grind All turns one left in a slot into powder, which no tea takes. README and the player guide already said so; now both stations' help text says it too. Found by the 66th fleet review (`/critical-analysis AdvancedCopperTools tea`).

- **Tea Station: "Take Charcoal and Ash" now empties the ash gauge.** It handed out 2 Ash but left the station's hidden ash count where it was, so the lit station could drop another Ash soon after. Taking the charcoal and ash now resets that count, as the name says.

- **Tea Station: "Feed Oak Wood" is now "Feed Wood".** It always took any wood, not only oak (the card it accepts is the base game's Wood). English and Chinese text only.

- **Tea Station: the lit station's "Light Fire" interaction is gone.** It answered only to a tag no card carries, so it could never be offered, and it did nothing if it had been. No player-visible change.

- **Copper Oil Flask and Oil now give the Metal Lantern's real number.** Their text said a bowl is worth 48 fuel; the Metal Lantern takes 55.2 from a bowl (15% more, as README and the player guide say). The flask now reads "48 out of the flask, and 48 into an oilwell or brazier or 55.2 into a Metal Lantern", and Oil's help says "48 fuel (55.2 in a metal lantern)". Text only. Found by the 66th fleet review (`lighting` module).

- **Iron Nail (old): its reforge text is now translated.** The "Becomes a Metal Nail" action and the card's Reforging and Metal Type labels had no localization key, so Chinese players saw them in English; they now have keys and rows in both localization files, as the Iron Sheet (old) already had.

- **Iron Sheet (old) no longer carries a Temperature bar.** The retired card could not be heated (it has no heatable tag), so the bar always read 0 and the value it passed on to the Metal Sheet was always 0. The stat is now inactive and the transfer is gone; the card still turns into a Metal Sheet of iron within a quarter of an hour.

- Technical: `TeaBlendingStation.json` "Take Charcoal and Ash" gains `Special1Change` -48; `TeaBlendingStationLit.json` loses the `tag_Lightable` CardInteraction and its two CSV rows; `IronSheet.json` `FuelCapacity` is `Active: false` with `TransferFuel` dropped from both transforms and the `IronSheet_FuelCapacity.CardStatName` row removed; four `IronNail_*` rows added to both CSVs. README's Harmony Patches list gains `PanMeltFatPatch` and `LargeSawPartQualityPatch` and says `TeaStationPatch` has three handlers (Draw Cold Water's). The copper stove's same two defects are fixed in the entry above.

- **Tea Blending Station: drawing cold water from the unlit station no longer uses the action shape that crashes WikiMod.** "Draw Cold Water" combined a water-charge change with filling a liquid on one action, the same combination the lit station's "Draw Boiled Water" was moved off after a WikiMod error (vanilla never combines them). The charge now drains in code after the draw, as it does for boiled water; you still lose one water charge per draw. Found by the 66th fleet review (`/audit-mod AdvancedCopperTools tea`); gate `Mods-LiquidFillModType.Tests.ps1`.

- **Tea Blending Station: "Pour Water In" needed only a trace of liquid to grant a full Water Charge.** The gate checked for 1 ml in the dragged container while draining 300 ml and awarding one full charge either way, so a nearly-empty container worked as well as a full bowl. It now requires a full 300 ml bowl, matching what it actually drains and what "Fetch from Shallow Water" already requires as a free alternative. Found by `/audit-mod AdvancedCopperTools tea`.

- **Tea Blending Station Kit's perk no longer promises tinctures.** `PerkDescription` said "Perfect for crafting teas and tinctures," but the station only ever brewed the three teas - no tincture recipe exists. Reworded to name the three teas it actually makes. Found by `/audit-mod AdvancedCopperTools tea`.

- **Tea Blending Station's "Pick Up" action no longer carries fuel/ash/charcoal/water-charge transfer flags that did nothing.** The Tea Station Kit it transforms into has all of those stats inactive, so the flags never transferred anything; picking up and re-placing the station has always reset those values to zero, and still does - only the misleading dead JSON is gone. No player-visible change.

- **README and PLAYER_GUIDE corrected on the Tea Blending Station.** PLAYER_GUIDE said a cold reservoir warms to brewing temperature in "about 30 in-game minutes"; the real figure, from the station's own Water Temp rate and the 50% brew gate, is about 90 minutes. Both docs now say so, and both now warn that Grind All will mill a dried herb you meant to brew instead (the three brew herbs each carry their own Grind interaction). PLAYER_GUIDE also gained a table of the three teas, their herbs, and their effects, which it previously never named. Found by `/audit-mod AdvancedCopperTools tea`.

- **Copper Bathtub: several wrong or swapped button labels/descriptions.** The placed empty bathtub showed "Copper Bathtub Kit" and told you to place it even once it was already placed (it now reads "Copper Bathtub (Empty)", matching the Full/Warm placed cards). The carried tub's Firewood-only fuel action and the placed tub's generic-fuel action shared one localization key in both the Full and Warm states, so one of each pair showed the other's label ("Feed Fuel" vs "Add Firewood"); each now has its own text. Two Full-state descriptions still referred to "the stove" instead of the bathtub/bath water. Audit found by `/audit-mod AdvancedCopperTools bathing`; fixed in the same session (no mechanic or balance change, English and Chinese text only).

### Changed

- **A Metal Nail weighs 100 (was 30), as Chiwei suggested.** A nail is made from one nugget (a cast of six from one bar) and smelts back into one nugget, and a vanilla copper nugget weighs 100, so the nail now weighs what its metal does. The card ships in CSFF Mod Framework, so this needs CSFF Mod Framework 2.29.1 or later. Prices are unchanged: a copper nail trades at 375 and an iron one at 1500, Chiwei's figures. An iron sheet stays at 9000, not the 18000 Chiwei proposed: a sheet is priced at 1.5 bars of its metal in every metal (copper 2250 is 1.5 copper bars, Chiwei's own figure), and 1.5 vanilla iron bars come to 9000 (`Documentation/Research/AdvancedCopperTools/metal-trading-values.md`, owner decision 2026-10-06).

## [1.18.15] - 2026-10-30

### Added

- **Metal Gloves.** A sixth armor piece, on the pattern of the Helmet, Armor, Bracers, Greaves and Shield: one recipe and one card (**Metal Gloves**, in Tailoring > Equipment), and the metal of the sheet picks its name, picture and numbers (copper, ghost bronze, tin, tin bronze, white bronze, iron). They go in the hands slot, so they wear together with Metal Bracers, and they keep the hand protection and hand damage reduction of vanilla leather gloves. Each arm gets 2 armor in copper, 2.2 ghost bronze, 2.1 tin, 2.3 tin bronze, 2.5 white bronze, 2.7 iron; they weigh 150 / 160 / 140 / 160 / 165 / 175 carried and nothing worn, and sell for 25 / 40 / 30 / 35 / 40 / 40. Unlike leather gloves they give no warmth or comfort and never wear out by time; unlike the other pieces they carry no Fear, Courage or spiritual ward. Build one from 1 metal sheet, 2 metal nails, 1 small leather, 1 sinew and a hammer; a furnace melts it into 6 nuggets of its metal, and taking it apart returns the sheet and nails. These numbers are first choices, set against vanilla gloves in `Documentation/Research/AdvancedCopperTools/metal_gloves_balance_2026-10-30.md` and not yet played.

- Technical: `CardData/Item/CopperGloves.json` and `CardData/Blueprint/Bp_CopperGloves.json` (UIDs `advanced_copper_tools_copper_gloves`, `advanced_copper_tools_bp_copper_gloves`) are the Metal Bracers' files with the equipment tag `eTag_Hands`, the Metal Type (`SpecialDurability4`) pattern and iron's rust and Oil Coat unchanged, the two vanilla leather-glove hand effects copied with their stat UIDs, and the Fear and Courage effects left out. The `BlueprintTabs.json` key is `Tab_4_Tailoring_Subtab_5_Equipment_TabName`; a `SmeltingRecipes.json` row (`InheritMetal`, 6); 26 rows in each of the two localization CSVs. `Patcher/ArmorWardTable.cs` is unchanged: no vanilla animal deals Spiritual damage and the gloves carry no `DMG_Spiritual` modifier. The art is `Development_Tools/CardArt/metal_gloves_recolour.py` over the vanilla `Gloves` sprite, then `trim_card_art.py --apply`, 0 generation credits: Chiwei's glove art can replace the six `*Gloves.png` pictures by name with no other change (fleet plan 5.7, Prompt 27).

### Changed

- **Actions that were silent now make a sound.** Chiwei raised that smithing made no sound. The cause was 301 sound references in this mod naming sounds the game does not have (`Metal`, `Water`, `Wood`, `FireIgnite`, `FireExtinguish`, `Clay` and others), so those actions and newly made cards played nothing. Each now names a base-game sound: hammering, forging and reforging metal use the smithing sound, other metal work the metal sound, adding fuel the sound of sticks, water the sound of flowing water, a bath a splash, and grinding the grinding sound. Lighting or putting out a fire stays silent: the game has no short sound for it. So does the chamber pot. Which sound goes with which action is a matter of taste and can be tuned.
- Technical: every name in a `*SoundsWarpData` list is now a base-game AudioClip, remapped by `Development_Tools/SpriteCheck/remap_sound_names.py` from one table (fleet plan 4.1, Prompt 12; finding `Documentation/Research/Fleet/APE_Port/W0.1_missing_audio.md`). The table is a taste call and tunable. `Development_Tools/Tests/Mods-SoundNamesAreClips.Tests.ps1` fails on any name that is not a clip.
- **Tin Solder is now a tool with five uses.** The 30 recipes here that take a Tin Solder stick (the bronze, ghost bronze and white bronze armor, the copper vessels, the stove, the wheelbarrow, the large saw and more) now spend one use of the stick and keep it, instead of using up the whole stick. A stick from an older save holds one use. Needs CSFF Mod Framework 2.29.0 or later, which gives the stick its uses.
- Technical: each of the 30 `act_tin_solder` slots now carries `DontSpend: true` and an `EffectOnIngredient` of ModType 1 with `Special1Change` -1 (fleet plan 5.1, W0.6 choice D6, tunable); the `"RequiredCardWarpData": "act_tin_solder"` text is unchanged. On a framework older than 2.29.0 the stick's Special1 is inactive and would never run out, so the framework floor rises to 2.29.0 (ModInfo, README). Gates: `Development_Tools/Tests/Framework-MetalPartsMerge.Tests.ps1` (every solder slot keeps the stick and spends one use) and `ACT-RecipeTextNamesIngredients.Tests.ps1` (a kept stick that spends a use is an ingredient the recipe text must name).
- **A metal sheet, nail or solder from another mod now fits our recipes.** Chiwei asked for an overarching tag. The 117 recipe slots here that take a Metal Sheet (48), a Metal Nail (39) or Tin Solder (30) now take any card carrying the matching interop tag as well as ours, through the framework's three part groups, so a sheet from another mod can be built into the same recipes. Every metal-gated sheet slot keeps its gate. The retired Iron Sheet and Iron Nail an old save may still hold keep fitting. Needs CSFF Mod Framework 2.29.0 or later (already required).
- Technical: each of those slots swaps `RequiredCardWarpData` for `RequiredTabGroupWarpData` `GpTag_FW_MetalSheet`, `GpTag_FW_MetalNail` or `GpTag_FW_Solder` (WarpType 3) and nothing else (quantity, `DontSpend`, masks, `Special4` and the solder `EffectOnIngredient` unchanged; fleet plan 6.2, Prompt 18). `TagGroups.json` (new, in the build) adds `act_iron_sheet` and `act_iron_nail` to the sheet and nail groups, because `PatchNailInterchangeability` and `PatchSheetInterchangeability` only patch a slot whose `RequiredCard` is the part, which a group slot is not. Left on the card UID: each `CardsOnBoard` reveal gate and every dismantle drop (a drop must name a card, not a group). Guard: `Development_Tools/Tests/Framework-MetalPartGroups.Tests.ps1`.

- **One Large Saw for every metal, iron included.** The Large Saw now comes in iron as well as copper, ghost bronze, tin, tin bronze and white bronze: build it from 3 Metal Sheets of one metal, 2 Wood, 2 Metal Nails of that same metal, 1 Tin Solder and a hammer, and the saw takes the sheets' metal. The Iron Large Saw is no longer a recipe of its own (it cost 2 iron sheets, 4 nails and no solder; an iron saw now costs the same as the other metals, which is a placeholder to tune). A Large Iron Saw fells a large pine or willow in one pull and a large birch or oak in two, lasts about 150 pulls, weighs 250 and sells for 150 more than a copper one, as the Iron Large Saw did. It rusts while you are wet unless it carries an Oil Coat; **Grease with Fat** and **Oil** show on an iron saw only. **The nails must now match the sheets.** A saw's nails of another metal than its sheets are refused, as is a second sheet of another metal in the sheet slot, so a saw cannot be built from mixed metals by accident. An Iron Large Saw or its recipe from an older save turns into the new card by itself within a quarter of an hour (or at once with **Reforge as Large Saw**): it becomes a Large Saw of iron, keeping its wear scaled to the new card's 100 uses, its Dullness and its warmth; its Oil Coat does not carry over, so oil it again; a learned Iron Large Saw recipe counts for the Large Saw recipe. A big saw from Chiwei's Additional Processing Equipment (its sharp and its blunt form) loads as this Large Saw, with the metal it had; its wear is capped at this saw's 100 uses and its sharpness stat does not carry over, so it loads sharp. The wear, weight, price and recipe figures here are placeholders and may be tuned.

- Technical: `LargeSaw.json` gains Metal Type 200 (`ValidValues`, a sixth `AlternateNames` entry with `ACT_LargeSaw_Iron`, `AddedWeightFromDurabilities` -125 and a `TradingValueCustomRanges` +150 at 200), the Oil Coat on `SpecialDurability3` (not Special2, which the framework's `InheritMetal` smelt rule would read as the nuggets' Metal Quality), the two iron `PassiveEffects` gated to Metal Type 200 (`Special4Range` 200-200; the rust rate -0.016 is scaled to -0.0107 for the Usage max of 100) and the Grease with Fat and Oil interactions gated by `RequiredSpecial4Percent` 0.2 with `HideActionIfNotMet`. `SawEffectPatch.CopperSawByMetal` gains a 200 rung (-25 extra Progress, wear delta 0.3333, so 150 pulls on a Usage max of 100) and reads Metal Type 0 (APE's fallback) as copper. `Bp_LargeSaw.json` raises the sheet gate from Special4 max 140 to 200 and declares `"MatchAcross": [{ "Stat": "Special4", "Elements": ["0.0", "0.2"] }]` (stage 0, the sheet slot and the nail slot; framework 2.29.0, fleet plan 6.1), its first consumer; the rule also refuses mixed sheets within the sheet slot. No second stage: the solder already spends one use and keeps the stick (Prompt 17), so splitting the nails into a stage would add nothing (W0.7). `act_iron_large_saw` and `act_bp_iron_large_saw` keep their UIDs (a renamed shipped UID resets research in every save): the card gains a hidden Progress whose `OnFull` and a free Reforge `DismantleAction` Transform it into `advanced_copper_tools_large_saw` (`TransferUsage` with `UsageTransferScale` 0.6667, `TransferFuel`, `TransferSpecial1`, `TransferSpecial4`, and an active Special4 of 200 so an old saw loads at 200); the blueprint leaves `BlueprintTabs.json`, has an empty `CardsOnBoard` and `AlsoUnlocksWarpData` [the Large Saw blueprint]. `GameLoadPatch.IronSheetBlueprintUids` swaps the retired blueprint for the Large Saw's. `UidAliases.json` maps `APE_ToolOrWeapon_BigSaw_Metal` and `APE_ToolOrWeapon_BigSaw_Metal_Blunt` to the Large Saw and `APE_Bp_ToolOrWeapon_BigSaw_Metal` to its blueprint (an alias remaps the UID only; APE's enchanting and its sharpness and quality stats are not ported). The smelt return stays 16 nuggets of the saw's own metal (the old iron card's row stays at 20 until it reforges). Gates: `Development_Tools/Tests/ACT-LargeSawMerge.Tests.ps1` (new), `ACT-SheetNailMerge.Tests.ps1`, `ACT-BalancePass.Tests.ps1` (fleet plan 5.6, Prompt 20; finding `Documentation/Research/Fleet/APE_Port/W0.7_large_saw.md`).

- **Salt-Cured Meat and Salt-Cured Fish now cure in brine, and come from CSFF Mod Framework.** The two recipes that packed raw meat or lean fish in 2 Salt are gone (a save that learned them simply no longer lists them). Instead, put raw meat or raw lean fish in a Clay Bowl of Brine (Salt dropped on a bowl of water) holding at least 100: it becomes Meat in Brine or Fish in Brine, and about two days later Salt-Cured Meat or Salt-Cured Fish. The cards keep their names, IDs, eating values and spoilage, so cured food in a save is kept, and newly cured pieces are salted, so they spoil at three quarters of the speed and keep about a third longer (a piece already in a save from before keeps its old, unsalted keeping). Another mod that uses them (Harsh Wilds' black bear raids them) now finds them with the framework alone. The cure time and the brine it uses are placeholders and may be tuned. Needs CSFF Mod Framework 2.29.0 or later (already required).
- Technical: `CardData/Blueprint/Bp_SaltCuredMeat.json` and `Bp_SaltCuredFish.json` deleted, with their `BlueprintTabs.json` entries and their three CSV rows each; `CardData/Item/SaltCuredMeat.json` and `SaltCuredFish.json`, their pictures, art records and six CSV rows each moved to `CSFFModFramework` under the same UIDs (`advanced_copper_tools_salt_cured_meat`, `advanced_copper_tools_salt_cured_fish`) and localization keys, as the metal parts moved in 2.28.0 (`Documentation/Interop_Registry.md` C7, new row C15). No `UidAliases.json` entry: the UIDs did not change, so a save resolves them directly, and with an older framework or an older ACT beside a newer framework only one copy loads (`JsonDataLoader.FindHostedUidConflicts`). The Features.json rows and the Modules.json cookware paths drop them (fleet plan 5.5, owner decision K3, Prompt 22; mechanism `Documentation/Research/Fleet/APE_Port/W0.8_curing_and_brine.md` Part A).

- **The Large Saw remembers how well its metal was worked.** A Large Saw built now keeps the smithing quality of the 3 Metal Sheets and 2 Metal Nails it was made from (their average; Quality is what striking a heated sheet or nail with a hard hammer raises), and shows it under its description: "Its sheets and nails were smithed to quality 24." It changes nothing else: the saw fells and wears exactly as before. A saw built before this version, or from another mod's parts that carry no Quality, shows no line. The saw's own stats are all in use (Dullness, Oil Coat, Metal Type), so this is kept with CSFF Mod Framework 2.29.0's new per-card values; the saw is their first user, chosen because it is the fleet plan's own example and the smallest change that uses every part of it (fleet plan 6.3, owner decision K5).
- Technical: `Patcher/LargeSawPartQualityPatch.cs` declares `act.large_saw.part_quality` with `CardState.DeclareCarry(name, true, CardStateMerge.Average, "advanced_copper_tools_large_saw")` and `CardState.DeclareBlueprintSeed(name, "SpecialDurability3", "advanced_copper_tools_metal_sheet", "advanced_copper_tools_copper_nails")`, so a part that holds the value gives it and any other framework sheet or nail gives its Special3; the solder, the wood and the kept hammer do not count. A postfix on `InGameCardBase.CardDescription(bool)` appends the line (CSV key `Advanced_Copper_Tools_LargeSaw_PartQualityLine`, English and Chinese, the number rounded) to the Large Saw only; the method returns a fresh string, so nothing shared is written. Needs CSFF Mod Framework 2.29.0 (`Api.CardState`); `lib/CSFFModFramework.dll` refreshed from its build. Harness row T2.2075 builds a saw from parts of Quality 10, 20, 30, 0 and one holding the value 60, and reads 24.
- **One Rendered Oil recipe, from fat or fatty fish meat.** Rendered Fish Oil is no longer a separate recipe: Rendered Oil now takes 2 animal fat or 2 fatty fish meat with a clay bowl (the slot accepts either card; the AUTO-FILL button fills it with one kind, a mix of the two is not tested), so the Support tab lists one oil recipe, not two. A save that had learned Rendered Fish Oil keeps its research (it carries over to Rendered Oil). The recipe still opens when you hold Animal Fat, so a player holding only fish does not see it yet (the old fish recipe opened on the fish).
- Technical: `TagGroups.json` declares `GpTag_ACT_RenderableFat` (extra cards vanilla Fat `0eb3634f696991b4d97b91626270e035` and Fatty Fish Meat `3103c059d34608a4bb95c426d9ac77e0`, label key `Advanced_Copper_Tools_GpTag_RenderableFat_TabName`); `Bp_Oil.json` slot 0 swaps `RequiredCardWarpData` for `RequiredTabGroupWarpData` on it (quantity 2, research 48 ticks, the shipped value). `Bp_RenderFishOil.json` keeps its UID as a retired stub: out of `BlueprintTabs.json`, `CardsOnBoard` emptied, `AlsoUnlocksWarpData` `advanced_copper_tools_bp_oil` (the armor-merge stub shape). Several `CardsOnBoard` entries all have to be met (CompletableObject needs every sub-objective complete), so the finding's "gate both fats" could not be built; the gate stays Fat (fleet plan 6.6, Prompt 24, finding `Documentation/Research/Fleet/APE_Port/W0.9_clutter.md`).
- **Metal Tools is no longer a pile.** The Construction > Metal Tools tab listed 19 of our recipes next to the game's 15 tool recipes. Each recipe now sits where its kind of thing lives: Tailoring > Equipment holds the Wearable Metal Pan, the five armor recipes (helmet, armor, bracers, greaves, shield), the Tool Belt and the Grappling Hook; Survival > Fire holds the Lantern Oilwell, the Copper Oil Flask and the Bedwarming Pan beside the Copper Brazier; Metal & Clay > Utensils holds the Copper Tea Kettle and the Copper Cauldron; Survival > Medical holds the Cautery Iron. The Large Saw, Copper Spigot, Copper Sap Bucket, Copper Shears and Copper Watering Can stay in Metal Tools. Nothing about a recipe changes and research carries over; only the tab differs.
- Technical: `BlueprintTabs.json` only (19 entries re-keyed, no UID touched). Only tabs the game already has are used (vanilla TabName keys; `Tab_4_Tailoring_Subtab_5_Equipment_TabName` is the key of the file `Tab_4_Tailoring_Subtab_6_Equipment`). Rule applied by `Development_Tools/Tests/ACT-RecipeClutter.Tests.ps1`: a receiving tab ends at 32 or fewer recipes in all and gains 8 or fewer, so no tab becomes the new pile; the Watering Can, Sap Bucket and Spigot stay out of the 54-recipe Agriculture tab for that reason. Counts before and after: `Documentation/Research/Fleet/APE_Port/W0.9_clutter.md`, "As built" (fleet plan 6.6, Prompt 24).
- **Bronze Sheet and Forge Iron Nails are folded into the Metal Sheet and Forged Metal Nail recipes** (shipped by CSFF Mod Framework 2.29.0, listed in Metal & Clay > Metal Crafts): hammer a heated bar of any of our metals into a sheet of that metal with the one recipe, and forge a nugget of any metal, iron included, into a nail with the one recipe. An iron nail now takes 1 nugget and 2 build ticks each, where Forge Iron Nails made 4 from 4 in 4 ticks (placeholder, tunable). A save that learned the old recipes keeps its research.
- Technical: no ACT file changes for this (the recipes live in `CSFFModFramework/CardData/MetalParts/Blueprint/`); README and Player Guide tables follow it (fleet plan 6.6, Prompt 24).

## [1.18.14] - 2026-10-25

### Fixed

- **The Wearable Metal Pan goes on a campfire.** A pan of water dragged onto a lit Campfire, Fire Pit, Fireplace, Hearth or Oven was refused with no room, though it is a cooking pot (Nexus report, February). It now goes in wherever the copper tea kettle does and its contents heat there. It weighs 300, so it fits a Campfire's 600 like a vanilla pot.
- Technical: `VanillaFireKettlePatch` adds `advanced_copper_tools_wearable_metal_pan` to each lit vanilla fire's `InventoryFilter.AcceptedCards` and heating recipe, beside the kettle. The pan's `tag_CookingPot` is a mod tag object, never the vanilla one the fires accept, so it found no slot.
- Technical: `PanMeltFatPatch` reads the Clay Bowl's `ContainedLiquid` through `Reflect.TryGetMember`. If a game update ever renames that field, Melt Fat now leaves every bowl alone and logs one warning, instead of reading the miss as "empty" and using up a bowl that holds liquid (G5, fleet review 60th pass, cookware `/code-quality`).
- **A melted-down pan keeps its metal.** Melting a Wearable Metal Pan or an unassembled Pan Head of Tin, Bronze or any metal but Copper gave plain Copper nuggets. The nuggets now carry the pan's metal, as melted armor and stoves already did (`TransferRules` `Special4: 1` on both melt drops; fleet review 60th pass, cookware `/audit-mod`).

## [1.18.13] - 2026-10-22

Needs CSFF Mod Framework 2.28.9 or later.

### Added

- **Lamps take liquid oil from a container.** Drag a clay bowl, pot or other container holding melted fat, or another mod's liquid oil, onto the Metal Lantern (carried or placed), the Lantern Oilwell or the Copper Brazier (**Pour Oil from Container**), or onto the Copper Oil Flask (**Fill from Container**). A full clay bowl of liquid oil gives the same fuel as a bowl of oil, less gives less, and you keep the container.

- **Tin, Tin Bronze and White Bronze Shields.** The shield now comes in every metal the armor does. Tin guards the shield arm with 82.5 armor, Tin Bronze 87.5, White Bronze 92.5, each 50 more against spiritual attacks; they weigh 825, 900 and 950 and sell for 240, 270 and 270. These numbers are first picks between the copper, ghost bronze and iron shields and may be tuned.

### Changed

- **One card and one recipe for each armor piece, whatever the metal.** The Helmet, Armor, Bracers, Greaves and Shield are each one recipe now (Metal Helmet, Metal Armor and so on). Build it from Metal Sheets of any one metal, copper, tin, ghost bronze, tin bronze, white bronze or iron, and the piece comes out in that metal with that metal's name, picture, armor, weight, price and extras (ghost bronze still eases fear and wards against spirits, white bronze still lifts courage, iron still rusts unless oiled). The numbers for each metal are the same as before. Your blueprint list has five armor recipes instead of twenty-eight.
- **Armor of different metals stacks, and the stack opens.** Two helmets of different metals now pile together like Metal Sheets do; use the pile's expand button to pick out the one you want.
- **Every armor recipe takes the same things.** Helmet 2 sheets, Armor 4, Bracers 2, Greaves 2, Shield 3; 4 Metal Nails; small leather (medium for the Armor and the Shield); sinew as before (a plank for the Shield); a hammer. No piece needs Tin Solder any more, the Copper Bracers and Greaves are made from sheets rather than bars, the Iron Armor takes any medium leather, and every piece takes 24 hours to research (the Shield 6 hours, the old Copper Shield's time).
- **Every shield lasts the same and weighs the same in your hand.** All shields now have 5500 durability (a little more than the wooden Shield) and lose 425 of their weight while held: the copper shield is lighter to hold than before (375), the iron one heavier (575).
- **Iron Armor has one recipe and a Refit button.** Iron Armor comes out cut for a man; **Refit for a woman** and **Refit for a man** switch the cut for free, picture included.
- **Armor you already have turns into the new cards by itself.** Within a quarter of an hour of game time each old piece becomes the new card of the same metal, keeping its wear, and stays on you if you were wearing it; a **Reforge** button does it at once. Old Iron Armor keeps its cut. One loss: an old iron piece's Oil Coat does not carry over, so oil it again. Recipes you had learned for any metal count for the new recipe of that piece.
- **Dismantling and smelting follow the metal.** Taking a piece apart gives back sheets and 4 nails of its own metal (tin pieces gave only 2 nails), and melting it in a furnace gives 17 nuggets for a helmet, 26 for armor, 13 for bracers, 17 for greaves and 25 for a shield, of its own metal (copper armor gave a few less before).
- **Any oil coats iron against rust.** The "Oil" action on iron armor, the Iron Shield and the Iron Large Saw took only this mod's Rendered Oil. It now takes any oil, the same as the lanterns: Herbs and Fungi's pressed and herbal oils, and another mod's oil if it carries the vanilla oil tag.

- **Render Hemp Seed Oil is gone.** Hemp Seed Oil, like every oil, already burns in the lanterns, brazier and flask and coats iron, so turning it into Rendered Oil did nothing. A save that learned the recipe simply no longer lists it.

### Fixed

- **Smelting Tin Ore makes a tin nugget again, not a copper one.** Tin Ore smelted inside a forge or furnace came out as a "Copper Nugget": the code meant to mark the new nugget as tin could not find it inside the furnace, and on the next tick the base game turned the unmarked nugget into copper (Nexus report, 1.18.10). The ore's drop now sets the metal itself, Metal Type 120 (tin), and carries the ore's Quality to the nugget's Metal Quality, with no code involved. Copper nuggets already smelted this way stay copper.
- **The Player Guide matches this version.** It no longer lists the retired Render Hemp Seed Oil recipe, it now explains **Pour Oil from Container** and **Fill from Container**, and it gives the real fuel per clay bowl: 55.2 in the Metal Lantern and 48 in the Copper Brazier, which it said took 24 (a flask pour likewise gives the Metal Lantern 55.2). It also now says the Grappling Hook works only in your item row, not packed in a bag or basket; that the Lantern Oilwell and Metal Lantern take an Iron Sheet; that the Copper Spigot takes a sheet of any metal; and it names the Rendered Fish Oil recipe correctly. The README's requirements and the mod list description now say, like this changelog, that this version needs CSFF Mod Framework 2.28.9 or later; they said 2.28.5 and 2.28.0.

### For mod authors

- Each refuel card (`MetalLantern`, `MetalLantern_Placed`, `LanternOilwell`, `CopperBrazier_Placed`, `CopperOilFlask`) gains a last CardInteraction triggered by `tag_WaterContainer` / `tag_ContainerOpenLarge` / `tag_WaterContainerLarge` with `RequiredGivenLiquidContent.RequiredGroupWarpData: GpTag_FW_Oil` (the framework 2.28.9 tag group: every `tag_Oil` card plus vanilla `LQ_Fat`, quantity 1 or more), `GivenCardChanges` `ModifyLiquid` with `LiquidQuantityChange -300` and `LiquidEffectScaling 1` (AllEffects), and the bowl CI's `FuelChange`. This is vanilla's Bee Skep "Feed" shape: a container holding less than 300 scales the fuel down (`CardStateChange.DurabilitiesLiquidScalingValue`). A dragged container's own tags are what trigger an interaction, never its liquid's (`CardInteractionTrigger.IsValidTrigger`), which is why the bowl CI on `tag_Oil` can never see a liquid oil.
- `Bp_RenderHempOil.json` deleted, with its `BlueprintTabs.json` entry, its three CSV rows in each file and its `PartnerBlueprintGatePatch` row.
- Armor merge (owner decisions D4 and A1-A5, 2026-10-22; `Documentation/Design/AdvancedCopperTools_Armor_Merge_As_Built.md`). The five copper UIDs (`advanced_copper_tools_copper_{helmet,breastplate,gauntlets,greaves}`, `act_copper_shield`, and their `_bp_` blueprints) are the merged cards. Metal Type is `SpecialDurability4` (100/110/120/130/140/200, default 100, hidden). Per metal: `AlternateNames` (name, description, art; the iron breastplate's woman's fit is the entry with `Special3Range` 1-1, listed first), `ArmorValueDurabilitiesMultiplier` (one exact-rung Special4 entry per non-copper metal, `WhenOutOfRange` 2, `OutOfRangeCustomValue` 1; JSON base = copper), `AddedWeightFromDurabilities`, `SpecialDurability4.TradingValueCustomRanges` (CountsForTradingValue true), and Special4-gated `PassiveEffects` (displayed Armor, the Ghost Bronze Fear rate, the White Bronze Courage, iron rust and coat wear). Iron's Oil Coat moved from Special2 to Special1 because the framework's `InheritMetal` smelt rule copies Special2 as Metal Quality; Grease with Fat and Oil are gated with `RequiredReceivingDurabilities.RequiredSpecial4Percent` 0.2 and `HideActionIfNotMet`. Dismantle drops use `TransferRules` Special4 = FromReceivingCard. The merged blueprints' sheet element is `Special4` 100-200 with `AffectResultDurabilities` and `FilterStackWithDurability` 256 plus `IngredientDurabilityAveragesReplaceResultDurabilities`. `SmeltingRecipes.json` merged rows are `InheritMetal` 17/26/13/17/25.
- Spiritual ward: the merged JSON carries no `DMG_Spiritual` modifier (one card cannot vary the spiritual-to-plain ratio by metal). New `Patcher/ArmorWardPatch.cs` postfixes `CardData.ArmorValueMultiplier` and, only while `GameLoadPatch.EncounterArmorRepair_Prefix` has seen an enemy action whose every damage type is `DMG_Spiritual` (a finalizer on `GenerateAndApplyPlayerWound` clears it), returns target / copper base from `Patcher/ArmorWardTable.cs` for the five merged UIDs at their Metal Type. Each failure warns once with `[ACT-Ward]`.
- The 23 retired cards keep their UIDs and data, gain `SpecialDurability4` at their own metal and a hidden `Progress` (max 1, +1 a tick) whose `OnFull` Transforms them into the merged UID with `TransferSpecial4`, `TransferUsage`, `TransferFuel` (iron breastplates also `TransferSpecial3`, fit 1 for the woman's cut), plus a free Reforge DismantleAction. The 23 retired blueprints leave `BlueprintTabs.json`, have empty condition lists and `AlsoUnlocksWarpData` [merged blueprint] with `AlsoUnlocksWarpType` 3, so a learned recipe carries over. `GameLoadPatch.ArmorUids` keeps all 28; `PreParityArmorUsageMax` accepts every old maximum (90/100/120/140) on the merged UIDs; `IronSheetBlueprintUids` is the Iron Large Saw plus the five merged blueprints.
- New pictures `TinShield.png`, `BronzeShield.png`, `WhiteBronzeShield.png`: a hue-band recolour of `GhostBronzeShield.png` (`Development_Tools/CardArt/metal_band_recolour.py`, 0 generation credits). Gates: `Development_Tools/Tests/ACT-ArmorMerge.Tests.ps1`, `ACT-ArmorWard.Tests.ps1`, the rewritten `ACT-AlloyArmor-MetalConsistency.Tests.ps1`.
- `GameLoadPatch.EncounterArmorRepair_Prefix`'s catch warns once per cause through `WarnArmorRepairOnce("encounter-prefix-threw", ...)` instead of one shared bool that silenced every later, different fault; `HammerGroupPatch`'s header no longer claims the whole DLL is reflection-only (code-quality G5 and H, 2026-10-23).
- `Advanced_Copper_Tools.csproj`'s `Assembly-CSharp` HintPath names `lib\Assembly-CSharp.dll`, the file MSBuild already bound (a DLL in the project folder is searched before the HintPath; the Release reference cache resolves it there), instead of the unused April `lib\Assembly-CSharp-nstrip.dll`. The `GameLoadPatch` leather-parity comment no longer calls 46080 Usage "185 hits": a hit wears 250 x `GameManager.CancelledAtTick`, so 185 holds only during a 1-point action, and its idempotency note counts quarter-hour ticks, not hits (mod audit W4 and W5, 2026-10-23). `Features.json`'s Copper Oil Flask, Metal Lantern and Copper Brazier rows record the liquid-oil refuel and its pending harness row T2.1992 (modwide audit W6).
- The `## [1.18.12]` heading below, dropped from this file by the oil commit `713533229`, is restored, so its three fixes are no longer read as part of 1.18.13.
- Card data cleanups from the item and structure audits (2026-10-23), no behaviour change: the Stove Top Mold's "Break Mold" and both Tea Blending Stations' "Grind All" drop ActionTag names that are not game ActionTags (`ScreenshotBG`, `Grind`; the tea station finds grind interactions by name and trigger tags, not by this tag), and the Lit Lantern Oilwell and Tinned Pot `LiquidSuffixName.ParentObjectID` name their own card instead of the card they were copied from.

## [1.18.12] - 2026-10-22

### Fixed

- **The Tea Station recipe names its stones correctly.** It asked for "15 large stones"; it takes 15 Heavy Stones and now says so, in English and Chinese.
- **The mod list description is up to date.** It no longer calls Partner refuelling unconfirmed (a Partner does not refuel a lit brazier or lantern), and it now mentions the Tinned Storage Pot, the Iron Lantern and Oilwell, and iron rust with the Oil Coat.
- **The README's Grappling Hook section says the hook works only in your item row**, as it has since 1.18.0; on the ground or packed in a bag or basket it does nothing.

## [1.18.11] - 2026-10-21

### Changed

- **New picture for the women's Iron Armor.** It is now the plain iron breastplate of the men's version, cut for a woman, with no engraving, and drawn closer to the base game's style.

### Fixed

- **Building a Tinned Storage Pot now makes a sound.** It was the only recipe in the mod that finished in silence; it now plays the clay sound the Copper-Rim Chamberpot uses.
- **Melt Fat on the Wearable Metal Pan now shows.** Its heat check asked for a temperature of 50 to 100 on a scale the game reads from 0 to 1, so the action was always hidden. It now shows once the pan is at least half hot, the 50% heat it was written for.
- **A tin smelt that cannot mark its nugget now says so.** If tin ore finishes smelting and the new Metal Nugget cannot be found a frame later, the log gets one warning instead of nothing; until now such a nugget kept no metal type and failed every tin recipe with no clue why.
- **A lit lantern, lit oilwell or lit stove of any metal now shows that metal's picture.** The copper flame animation played over every metal, so a Lit Tin or Lit White Bronze Lantern (carried or placed), a lit Tin Lantern Oilwell and a lit tin stove all looked copper. The animation now plays only on copper, and the other metals show their own lit art. The lit lantern's description no longer calls every lantern copper.
- **The Lantern Oilwell and Metal Lantern recipes no longer say "not iron".** Both take any metal sheet, iron included, as the recipe and its translation table already said; only the card's built-in fallback text was out of date.

## [1.18.10] - 2026-10-17

### Added

- **Iron Lantern and Iron Lantern Oilwell.** The Metal Lantern and Lantern Oilwell can now be made from an Iron Sheet as well as the other metals, and the result is named and drawn as iron in all its forms (carried, lit, placed, placed and lit), using Chiwei's iron art. It keeps its metal when you light it, put it out, place it, pick it up or let it burn out.
- **Iron gear rusts when you are wet.** The iron armor, Iron Shield and Iron Large Saw lose durability slowly while you wear them, or carry them in a bag you are wearing, with Wetness above 50 (placeholder rate: about 1% of their durability per fully wet day).
- **Oil Coat.** Drag Fat or Oil onto any of that iron gear (**Grease with Fat** or **Oil**, 15 minutes; it uses up the Fat, or the Oil and gives back its Clay Bowl) to coat it. A coated item does not rust; the coat wears off instead, only while you are wet. The coat never restores durability.
- **Tinned Storage Pot** (Construction → Furniture): a vanilla clay storage pot lined with one tin nugget. Food inside spoils at 50% of the normal rate (a plain clay pot is 70%, a sealed one 40%); it holds 2000 carried and 3000 placed. Its tin lining wears away over about a season, then it turns back into a plain clay pot and keeps everything inside. Numbers are placeholders for tuning.

### Changed

- **Salt-Cured Meat and Salt-Cured Fish now give Proteins 96** when eaten, half of what vanilla dried meat and fish give (192). They gave none.
- **A Metal Lantern or Lantern Oilwell melts back into nuggets of its own metal** (it always gave copper). An alloy lantern made before this version melts to its own metal too.

### Fixed

- **Animated copper items no longer swell to fill the card.** The moving pictures for the lit lanterns and lantern oilwells, the lit stove, brazier and tea station, the cooking cauldron, the warm bathtub and the hot tea kettle were still on the old cropped canvas, so the card stretched them over its whole face and under the name banner whenever they played (the same problem the still pictures had, reported by Chiwei). They now sit exactly where the still picture does.
- **No more false "[ACT-Fix] GetCardUid ... reflection miss" error when a hare or other wandering animal is on your board.** The game builds those animals' board cards without an ID, and the armor check read that as a broken game update and logged an error on every load. Nothing was actually wrong and your armor was never affected; the error is now only raised when the game really changes. Found while checking Banana Monk's save.

## [1.18.9] - 2026-10-15

### Removed

- **The cave system is gone.** The Metal Mines, the Copper Vein Cave, the Iron Vein Cave, the Salt Mine and the Rock Quarry are no longer on the world map, along with their ore veins, the Collapsed Rock Faces you dug through, the Copper and Iron mother lodes, and the dark mines with their Daylight Shaft. Places made by mods now live in the separate Far Territory mod, and the base game's own lands already give each of these resources a home.
- **A save made inside one of the caves loads at the Waterfall Caves**, and anything you left on a cave's board moves there too. This needs CSFF Mod Framework 2.28.5 or later.

### Changed

- **Tin Ore now comes only from panning.** Wherever a river is on the board, the Wearable Metal Pan's **Pan for Stream Tin** takes an hour and now has a 35% chance of one Tin Ore (up from 15%, so the river is a workable supply on its own). Greenstone, bog iron, salt and stone come from their usual places in the base game.
- **The Metal Lantern** is still a light to carry or set down; it just has no mine to light any more.

### Balance pass: closer to the base game

- **Metal armor lasts as long as leather armor.** Every helmet, armor, bracer and greave in all six metals now has 46080 durability, about 185 hits on its body zone, instead of breaking after one. Protection values are unchanged. Pieces in an existing save are raised when the save loads.
- **Metal armor research takes 24 hours** for every piece (it took 4 to 10).
- **The Copper Watering Can no longer has its own Drink button.** It was hidden behind the water's own Drink anyway; drinking from the can works as with any vessel.
- **The Copper-Rim Chamberpot works like going outside.** Urinate and Defecate appear when you need to go, ease the same need, and give a small mood lift (+1 Morale). A pot you defecated in gives a pile of manure when you empty it. Research takes 12 hours.
- **The Metal Wheelbarrow is built on a vanilla wooden Wheelbarrow.** It holds 6000 weight, 4500 of it weightless (was 13500, all weightless), and slows you down while you hold it, like the wooden one. It still does not wear out.
- **Copper Chest:** spoilage inside is 55% of normal (was 20%); it holds 2500 carried and 5000 placed.
- **Copper Bathtub:** a warm or hot bath gives a small morale boost (8 to 12, was 60 to 80), a cold bath 3 to 5, Wash with Soap 4 to 6 and takes 15 minutes.
- **Small Copper Stove:** holds 144 fuel (was 300); an oak log adds 42 and twigs 7; it warms a little less. A full lit stove burns about 36 hours in copper. It still keeps the night safe and carries its fuel when picked up.
- **Large saws blunt with use.** Every bonus pull adds 1 Dullness; at 25 the saw fells at the axe rate until you Sharpen it on a heavy stone, a stone or a whetstone. The bonus is smaller: copper, Ghost Bronze and Tin Bronze fell a large pine in 2 pulls and an oak in 3, White Bronze and the Iron saw a pine in 1 and an oak in 2. Saws in an existing save start sharp.
- **Tea Blending Station:** herbs dry at the vanilla Drying Rack pace unlit and half again as fast lit; Grind All takes 15 minutes for each item it grinds. Research takes 24 hours.
- **Shields:** Copper 80 armor and 5000 durability, Iron 95 and 6500, Ghost Bronze 85 and 5500.
- **Copper Tea Kettle holds 1200 ml**, like the vanilla Cooking Pot (was 2400), so a full kettle still fits on any fire.
- **Copper Cauldron:** no longer slows spoilage of what it holds, and Cook and Boil progress a little slower.
- **Ore Bin** holds 10000 placed (was 15000).
- **Metal Lantern, Lantern Oilwell, Copper Brazier and Rendered Oil** research takes 12 hours.
- **Melt Fat on the Wearable Metal Pan needs an empty clay bowl on the board**, and uses it up: the Oil gives the bowl back when you use it.
- **Perks:** Copper Bathtub and Bathtub Kit cost 2 Moons, Tea Blending Station 3 Moons; Large Saw costs 30 Suns and the saw comes half worn; Building Materials no longer includes a spoon auger.

### Fixed

- The Sap and Resin Tap Spigots' **Nothing** outcome now happens: a spigot's yield can now come up empty (250 of 850), as the base game's taps do; before, it always gave leaves, sticks or wood.

## [1.18.8] - 2026-10-14

### Fixed

- **Card pictures sit where they belong again.** In the previous update every item picture was stretched to fill its whole card, sitting high with the name banner over it. The pictures are back in the game's own framing: centred, low on the card, with space above, like the vanilla cards beside them. Thanks to CHIWEI for the report.

## [1.18.7] - 2026-10-14

### Fixed

- **Salt-Cured Fish and Salt-Cured Meat show the bacteria spoilage icon** instead of the hourglass, as vanilla food does, and their Eat buttons now count their flavours.

## [1.18.6] - 2026-10-14

### Changed

- **The mine locations stay still again.** The slow drift on the Collapsed Wall, the ore lodes and veins and the Mine Daylight Shaft (1.18.5) is off for now. The animated lit lights are unchanged.

## [1.18.5] - 2026-10-14

### Added

- **The mine locations move a little:** the Collapsed Wall, the ore lodes and veins and the Mine Daylight Shaft drift slowly, like the other location paintings. Needs CSFF Mod Framework 2.28.3.
- **Animated card art for lit lights.** The lit Copper Brazier's fire flickers and its smoke drifts, the lit Metal Lantern's glass glows warmer and cooler, and the lit Lantern Oilwell's flame sways. Unlit cards stay still.
- **Animated card art for warm and working copper.** The warm Copper Bathtub (carried and placed) steams and its fire flickers; the lit Small Copper Stove and lit Tea Blending Station glow in the firebox, and the station's kettle steams; the Copper Cauldron's lid rattles while it cooks; the Copper Tea Kettle steams from its spout while it is at least half hot.

## [1.18.4] - 2026-10-13

### Fixed

- **Taking apart copper gear gives back usable Metal Sheets.** The Copper Helmet, Breastplate, Gauntlets, Greaves and Shield, the Copper Cauldron, the Copper Pantry and the Ore Chest returned their sheets at quality 0, unlike every bronze, tin and iron piece. The sheets now come back at quality 50 as copper (same family as Chiwei's report on starting items).
- **The Wheelbarrow and Tea Blending Station perks now list their item as a starting item.** Both listed it as starting equipment, but neither can be worn, so the game dropped it on the ground anyway. Nothing changes in play. The Large Saw perk is untouched.

### Changed

- **Item weights match the base game.** The Shaped Metal Pan Head weighs 100, like every base-game shaped metal head (was 40). Calming Tea, Focus Tea, Warming Tea and Oil weigh 400, a full clay bowl (300) plus what is in it (was 300).
- **Cleaner punctuation in the English text.** Card descriptions, help text, action text, perk descriptions and the player guide no longer use long dashes. The sentences say the same thing.
- Internal: the save-load armor repair now logs a one-time warning for every way a game update could quietly switch it off.

## [1.18.3] - 2026-10-12

### Changed

- **Recipe text matches what the recipes take, in English and Chinese.** A full pass over every blueprint and finished item now lists each recipe's Tin Solder, nails, leather, sinew, mould and hammer. The Copper Gauntlets, Copper Greaves and Wheel Rim say "Copper Bar Needed" to unlock instead of naming a heated lump, and the Wheel Hub no longer asks for "heated" nuggets.
- **Smaller text fixes.** Rendered Oil, Rendered Fish Oil and Render Hemp Seed Oil no longer say "over a fire", since none needs one. The Copper Brazier says it holds two bowls of oil, not "4 charges". The Iron Large Saw and Iron Shield say metal nails. The Wheelbarrow's Chinese text no longer asks for a hammer it does not need, and the Lantern Oilwell's Chinese text says it takes any metal sheet.
- **The Tool Belt's help text lists everything it holds.** It now includes sickles, spoon augers, the whetstone, fire strikers and needles.
- Internal: Grind All logs a one-time warning if a game update breaks the fields it resets, so the old bug where station-ground powder vanished when poured cannot come back quietly.
- Internal: the Mine Darkness and Daylight Shaft helper cards now set `AffectStatsOnlyWhenNotInBackground`, so their In Dark Place effect applies only on the board you stand on. A leak was suspected but not reproduced, so this is a precaution.

## [1.18.2] - 2026-10-12

### Added

- **Copper Sap Bucket.** A copper bucket (Construction → Metal Tools: 2 metal sheets, 1 tin solder and a hammer; researchable once you hold a Metal Sheet) that hangs in a tapped tree. In a Sap Tap it holds 900, the whole three-day flow of a tap with a Copper Spigot. In a Resin Tap (Spigot) it gathers a lump of resin every 18 hours while the resin flows, up to four, and Scrape Out Resin takes one out. Taps you already have keep working with whatever they hold, and the spigot taps' pictures now show the bucket. Not yet tried in a running game.

### Changed

- **The mines produce copper at about the game's own pace (Chiwei's 1004 thread).** The Copper, Tin and Iron veins and the Copper and Iron lodes now strike like the vanilla copper vein. **Mine** takes 2 hours on a vein and 2 hours 30 minutes on a lode (was 45 minutes and 1 hour), needs Stamina 24 or more and costs 12. The second ore now grows from 0 with Smithing 0 to 150, up to 50% for copper, 40% for tin and 30% for iron, instead of a flat 50%, 40% and 30%. **Chip Away** takes 6 hours (was about 2). Lodes still never run out. Salt and Rock veins are unchanged.
- **A worn Wearable Metal Pan weighs nothing itself (Chiwei's 1004 thread).** Carried in a bag it still weighs 300, and up to 1600 of what it holds still counts for nothing.
- **The Metal Lantern turns oil into fuel 15% better than a Ceramic Lamp.** A bowl of oil, or a drag from the Copper Oil Flask, adds 55.2 fuel (the Ceramic Lamp gets 48). Both lamps hold 96 and burn 0.5 per 15 minutes, so a full Metal Lantern still lasts 48 hours and a bowl gives about 27.6 hours of light, up from 24.
- **The Copper-Buckled Tool Belt has six tool slots.** Besides hammers, knives and chisels it now takes sickles, spoon augers, fire strikers, the whetstone and metal or bone needles (threaded or not).
- **Water-Driven Infrastructure's retired rivets, solder and cast sheets are no longer accepted in ACT's slots.** WDI 1.12.3 replaced them with the shared Metal Nail, Tin Solder and Metal Sheet (Chiwei's report, 2026-10-05), and its old cards turn into those within a quarter of an hour. ACT's own retired Iron Nail and Iron Sheet stay accepted. Nothing changes in play.
- **Old Iron Sheet cleanup.** The old `act_iron_sheet` row is gone from `SmeltingRecipes.json`, since the card already becomes a Metal Sheet on its own and the recipe could never fire. The card's Reforging bar and Becomes a Metal Sheet action now have English and Chinese text.
- **Card art in the vanilla form.** 132 card pictures are cropped to the subject and saved as small palette images, so each item fills its card like a vanilla item and the pictures take about a sixth of the space.
- **New and cleaner art from the art review (pictures only).** Salt-Cured Fish is drawn as dried salted fish. The Tool Belt is a closed ring with its buckle and tools, using the vanilla hammer, the vanilla leather sheath and the copper chisel. The Ore Chest shows its ore. The four iron lantern pictures match the other metals' size. The Copper Bathtub kit box shows a towel rack instead of a herb rack, and the bathtub, Tea Station, Copper Spigot and Daylight Shaft are redrawn. Calming, Focus and Warming Tea and Oil are the game's clay bowl filled with each drink. Chiwei's metal art now covers the Small Copper Stove, Large Saw, Iron Large Saw, Forged Pan Blank, Wearable Metal Pan, Copper Cauldron, Metal Lantern and Lantern Oilwell blueprints and the Large Saw perk. White left around the Focus and Calming Tea pictures is gone.

## [1.18.1] - 2026-10-09

### Changed

- **The Ore Bin holds only ore.** Carried and placed, it accepts Greenstone, bog iron (fresh, dried, roasted or crushed), Tin Ore and Flint, and refuses everything else, including food, Salt, Stone and Metal Nuggets. Before, it took anything that was not an animal. Its help text no longer warns about Harsh Wilds' black bear, since the bin holds nothing the bear takes. A bin that already holds other things keeps them until you take them out. Not yet tried in a running game.

### Fixed

- **Allied Partners eat Salt-Cured Meat and Salt-Cured Fish.** Both now count as human food, which is what a Partner's Eat Food duty looks for. Before, a Partner given either never ate it.
- **The empty Copper Bathtub fills from a bowl or bucket of water.** Dropping a container of water on the carried or placed empty tub did nothing, and only Fill from River worked.
- **A Shaped Metal Pan Head cools down once it leaves the forge.** It stayed hot for good, kept its glowing picture, and could never be made into a Wearable Metal Pan (which needs it at 150 or below). It now cools at the same rates as vanilla's metal tool blanks, so a furnace's heat still warms it.

## [1.18.0] - 2026-09-29

Thanks to Chiwei, whose balance proposal is behind the Wearable Metal Pan and Small Copper Stove changes and whose art for every metal gives each metal product its own picture.

### Added

- **Tin, Ghost Bronze and White Bronze armor.** Each suit has a helmet, bracers, greaves and torso armor made only from sheets of its own metal. Hammer a heated bar of the metal on the Bronze Sheet blueprint, and a suit's recipes appear once you hold one of its sheets.
  - **Tin:** head and torso 32.5, arms and legs 16 each, durability 90. The lightest metal suit. No Tin Solder, 2 copper nails a piece.
  - **Ghost Bronze:** head and torso 35, arms and legs 16.5 each, plus +12.5 (head, torso) and +7.5 (each limb) against spiritual attacks, which is how wolves, bears, foxes, badgers and beavers strike. Against those it blocks more than iron. Each piece makes Fear fall 0.25 faster every 15 minutes.
  - **White Bronze:** head and torso 42.5, arms and legs 19 each, +3 Courage per piece, durability 100.
- **Iron Shield and Ghost Bronze Shield, and every shield dismantles.** The Iron Shield (3 iron sheets, plank, 4 nails, medium leather, no Tin Solder) blocks 110 on the shield arm and 160 against spiritual attacks. The Ghost Bronze Shield (3 Ghost Bronze sheets, copper nails, Tin Solder) blocks 95, and 175 against spiritual attacks. All three now have a Dismantle button returning sheets of their own metal, the plank, nails and a usable medium leather, and melt into nuggets of that metal (iron 30, Ghost Bronze 25).
- **Large Saw, nails and Small Copper Stove in every metal.** Each takes its metal from what it is made of (saw and stove from their sheets, which must all match; nail from its nugget) and shows that metal's name and Chiwei's picture. The stove keeps its metal through Place, Pick Up, lighting and burning out.
  - **Large Saw** on the four large trees: copper fells a pine or willow in one pull and a birch or oak in two, and lasts about 100 pulls. Ghost Bronze is the same and lasts about 166, Tin Bronze about 200. Tin is soft: two pulls for a pine, willow or birch, three for an oak, about 66 pulls. White Bronze fells like iron but lasts about 80.
  - **Small Stove:** Sanctuary +75 (copper, Tin Bronze), +80 (Ghost Bronze), +65 (Tin), +90 (White Bronze). A full lit stove burns about 75 hours (copper, White Bronze), 83 (Ghost Bronze), 60 (Tin) or 94 (Tin Bronze).
  - **Nails** differ only in looks.
  - **Existing saves:** saws, nails and stoves you already have, those handed out by other mods, and a stove taken back out of a bathtub or Tea Station all load as copper, with fuel, wear, ash and charcoal kept.
- **Per-metal pictures by Chiwei.** The Metal Sheet, Shaped Metal Pan Head, Wearable Metal Pan, Stove Top and Copper Cauldron show their own metal's picture. A Shaped Metal Pan Head above 150 Temperature shows one glowing picture whatever its metal.
- **Metal Lantern in every metal, from one blueprint.** The Metal Lantern (all four forms) and the Lantern Oilwell take the metal of their sheet and show its picture. Lighting, putting out, placing and burning out keep the metal. Lanterns from before this version are copper.
- **Lit Lantern Oilwell.** The Lantern Oilwell is now a lamp of its own: pour oil in, light it from any fire, and it burns 1 per 15 minutes for 24 hours, giving +10 Light against the lantern's +20.
- **Cast Copper Nails (Chiwei's 1004 thread).** One casting blueprint (Metal & Clay → Metal Crafts: 1 heated copper, tin or bronze bar, 1 mud brick and 1 clay as the mould) makes 6 nails of the bar's metal. A cast nail costs the same metal as a hammered one.
- **Copper Shears (with Sirus23 Mod Collection).** Shear Sirus23's tame sheep before you have iron (Construction → Metal Tools: 1 copper sheet and 1 copper nail, plus a hammer; the recipe appears once you hold a Metal Sheet). They use Sirus23's Shear action and snap after 30 shearings. Without Sirus23 the recipe is hidden at run start (a save that already learned it keeps it). Not yet tried in a running game.
- **Grappling Hook.** Three forged copper prongs on a coil of rope (Construction → Metal Tools: 3 copper nuggets and 1 rope, plus a hammer; the recipe appears once you hold a metal nugget). Carried in your item row it raises Climbing Aid by 72, so every climb is more likely to succeed. It never wears out.
- **Copper Spigot.** A forged copper spout (Construction → Metal Tools: 1 copper sheet and 1 tin solder; the recipe appears once you hold a Metal Sheet). Drag it onto a placed Sap Tap or Resin Tap and choose Fit Spigot: the tap drains a third as fast, so it runs about three days between refreshes instead of one. The bowl, the sap and the flow bar carry over, and Remove Spigot gives the plain tap and the spigot back. Twigs a fitted tap drops now carry its tree's wood.
- **Cautery Iron.** A copper rod with a flat head (Construction → Metal Tools: 1 heated copper ingot and 1 long stick; the recipe appears once you hold a heated metal ingot). Heat it in a fire, drag it onto an open laceration and choose Cauterize: the cut becomes its stitched form at once, and you take one Fire Burn, extra Pain from a new Cautery Burn effect and 30 Stress. It closes a cut at a burn's cost; stitching stays painless. Not yet tried in a running game.
- **Copper-Buckled Tool Belt.** A leather belt (Construction → Metal Tools: 1 copper sheet, 1 medium leather, 4 copper nails and a hammer; the recipe appears once you hold a Metal Sheet) worn in a Tool Belt slot of its own, so it never replaces a knife sheath or spear sheath. Tools in it weigh 200 less (the worn belt 250 less) and still count as on you. A blueprint's ingredient slot still does not take tools from the belt.
- **Bedwarming Pan.** A lidded copper pan (Construction → Metal Tools: 1 copper sheet, 1 long stick, 2 copper nails; the recipe appears once you hold a Metal Sheet). Fill it with embers at a burning fire, and tucked into a log bed or improvised bed it adds +3 Perceived Temperature while you sleep (a large cloth gives +2). The embers last about ten hours, then it turns back into a cold pan.
- **Dark mines with a daylight shaft.** All five caves now get no daylight, in runs already under way too: Light sits at 0 and the screen darkens. Every Mine, Chip Away, Clear the Seam and Dig Through action refuses until you bring light, such as a vanilla torch, a lit Metal Lantern, or a lit Copper Brazier or Small Copper Stove in the cave. Every exit works in the dark. The Metal Mines has a **Daylight Shaft** giving Light 15 from 8:00 to 16:00, so a player caught there without a light can wait for morning and dig out. A save in progress turns each cave dark the first time you enter it.
- **Mother lodes in the Copper and Iron caves.** Each holds one collapsed seam. Clear the Seam with a pickaxe, shovel, axe, antler or knife (2 hours a strike, 18 strikes, 2 tool uses each) and it becomes a lode you can Mine or Chip Away forever, while ordinary veins still run out. **New caves only:** a save that already visited the Copper or Iron cave gets no lode.
- **Salt-Cured Fish.** The fish twin of Salt-Cured Meat (Survival → Support: 1 raw lean fish and 2 Salt; the recipe appears once you hold Salt). It spoils far slower than dried lean fish (1800 against 840), gives Satiation 19, Fullness 7, Calories 18 and Hydration -5, adds Savoury and Salty in a dish, and the salt costs a little thirst.
- **Metal Sheets and Metal Nails trade by their metal (Chiwei's 1004 thread).** A copper Metal Sheet trades at 2250 and a copper Metal Nail at 375, and each rises with the metal as vanilla's bars do: an iron sheet is worth four times a copper one. The Cast Stove Top is 2250. Before, every sheet sat at about 100.
- **Allied Partners eat Salt-Cured Meat, Salt-Cured Fish and rendered Oil.** Teas and the Watering Can carry none of this, so a Partner never drinks them.
- **Copper Bathtub works with Herbs and Fungi's Bath Soak.** With that mod, a soak bundle dragged onto a filled or warm tub runs Soak in the Tub.

### Changed

- **Metal Sheet, Metal Nail and Tin Solder moved to CSFFModFramework 2.28.0.** The three cards, their seven blueprints, pictures, text and furnace rows now ship in the framework under the same UniqueIDs, so other mods can use them without ACT and a save keeps its parts and researched blueprints. ACT's recipes use them as before. **Needs CSFFModFramework 2.28.0 or later.**
- **One Metal Sheet and one Metal Nail in every metal, iron included (Chiwei's 1004 thread).** An Iron Sheet is now the Metal Sheet at Metal Type 200 and an Iron Nail the Metal Nail at Metal Type 200, drawn with the old iron picture. UniqueIDs are unchanged, so saves and research keep them. Every iron recipe takes Metal Sheets of iron only, and a nail of any metal fits every nail slot. Eight recipes whose product has no iron form (Small Copper Stove, Large Saw, Copper Cauldron, Copper Oil Flask, Forged Pan Blank, Lantern Oilwell, Metal Lantern, Wheelbarrow Bucket) now refuse an Iron Sheet. Smelting an iron sheet returns 6 iron nuggets (was 5) and an iron nail 1. A Metal Nail weighs 30 whatever its metal (iron nails were 15). **Old cards:** retired Iron Sheets and Iron Nails still load as "Iron Sheet (old)" and "Iron Nail (old)", turn into the new cards within a quarter of an hour, and have a Reforge button that does it at once.
- **Iron is never cheaper than copper (Chiwei's 1004 thread).** The Iron Sheet takes 6 iron nuggets instead of 3, and Forge Iron Nails takes 4 nuggets for 4 nails instead of 2. Metal Sheet and Iron Sheet weigh 100 (were 150 and 170).
- **Small Copper Stove is built in two stages, and the Cast Stove Top Mold step is gone.** Stage 1 casts its own top (a small molten crucible, kept and emptied, 2 mud bricks and 2 clay) and stage 2 assembles it (4 metal sheets, 4 copper nails and a tin solder, plus a hammer). The Stove Top Mold and Stove Top still load so old saves keep them, and the Stove Top gains **Cut Up** into 2 sheets of its metal. Dismantling the stove returns its 4 sheets instead of a copper top.
- **Small Copper Stove weighs 600 and places and picks up in about 3 minutes** (was 300 and 30 minutes). It already kept its fuel and metal.
- **Copper Cauldron is 25% larger than the clay cauldron and weighs 600** (was 1200). It takes an 8000-weight basket (was 3000) and holds 6000 ml (was 6240). It also counts as a medicine-brew station for Herbs and Fungi, like the clay cauldron.
- **Large Copper Saw costs 3 metal sheets, 2 wood and 2 copper nails** (was 2 sheets and 4 nails) and weighs 375 (was 200).
- **Copper Tea Kettle costs 2 metal sheets (was 3), and its water weighs nothing.** A full kettle weighs 180, so it fits a Campfire or the stove.
- **Wearable Metal Pan and Small Copper Stove rebalanced, from Chiwei's proposal.**
  - The Forged Pan Blank is hammered from 1 Metal Sheet of any metal instead of 4 copper nuggets, and takes that sheet's metal.
  - The Wearable Metal Pan takes 3 twine and 1 wood in place of rope, a plank, small leather and copper nails (the shaped pan head and Tin Solder stay). Dismantling returns the pan head, 3 twine and 1 wood.
  - The pan weighs 300 (was 30), holds 1600 (was 1500) and 1200 of liquid, and up to 1600 weight of what it holds no longer counts toward your load, as with the vanilla Cooking Pot.
  - The hammer slot on the pan blank, wearable pan and stove takes only a forge hammer, mallet, small stone, antler or shovel. It used to take knives and axes too.
  - Holding a Metal Sheet unlocks all four together: the pan and stove for research, and the Forged Pan Blank and Cast Stove Top Mold with no research.
  - The stove holds 600 weight, like a Campfire (one cooking pot or two clay bowls), instead of 2 slots, and keeps its fuel when picked up.
  - A placed stove, lit or not, gives +75 Sanctuary.
- **Lamp oil is worth 48 fuel, and the lantern burns twice as long (Chiwei's 1004 thread).** Every oil consumer (Metal Lantern, Copper Oil Flask, Copper Brazier) takes 48 fuel per bowl, up from 24. The Metal Lantern holds 96 and burns 0.5 per 15 minutes, 48 hours a fill (was 72 at 1 per tick). It is now built from 1 metal sheet, 1 Lantern Oilwell, 1 copper wire, 1 parchment, 1 fat and a hammer (was 2 sheets, an oilwell, a stone and Tin Solder), and no longer mentions glass. The Oil Flask holds 4 bowls (192, still two lantern fills), and the Brazier takes 2 bowls to fill, the same 16 hours a fill for half the oil. Fuel in lanterns and oilwells already in a save is not rescaled, so a half-full lantern of 36 is now 37% full.
- **Panning for Stream Tin moved to the Wearable Metal Pan.** The Shaped Metal Pan Head never wore out, so it panned tin for free without limit. The Wearable Metal Pan loses 1 of its 100 uses per try.
- **"Bronze" armor is now Tin Bronze armor** and takes Tin Bronze sheets only. It used to take any sheet from Ghost Bronze to White Bronze. Pieces you already have keep working.
- **Copper armor and the Copper Shield take copper only.** They used to accept a sheet or heated bar of any metal, iron included.
- **Armor recycles into its own metal.** Smelting a Tin, Ghost Bronze, Tin Bronze, White Bronze or iron piece, or the Iron Large Saw, returns nuggets of that metal, and dismantling an alloy piece returns sheets of its own metal (quality 50).
- **The Copper Bathtub washes like the river.** Warm and Hot Baths now take Filth down by 500 (was 200) and a Cold Bath and Wash with Soap by 400 (was 200 and 100). All four also take Rash and Wolfsbane Exposure down by 100 and Mud Applied and Soothing Cream Applied by 50, and leave you fully wet. Morale, Stress and warmth effects are unchanged. A stronger bath also cures more of anything that reads Filth, such as the Harsh Wilds fleas.
- **The Copper Chest and Ore Bin no longer claim to be animal-proof.** Vanilla wildlife cannot raid them, but the Harsh Wilds autumn black bear destroyed Dried Meat in a placed Copper Chest. The text now says so.
- **Render Hemp Seed Oil is hidden without Herbs and Fungi,** like Copper Shears without Sirus23. It could never unlock there. Rendered Oil and Rendered Fish Oil still work, and a save that already learned the recipe keeps it. With Herbs and Fungi nothing changes.
- **No plugin dependency on Herbs and Fungi.** Load order never mattered, so the declaration is gone. Nothing changes in play.
- **The Copper Watering Can's text says it waters garden plots.** It always could: each watering takes 300 ml, so a full 1500 ml can waters five times.
- The Bronze Sheet blueprint's text names Tin, which it always accepted.
- With Community Mod Chest 1.69.3 or later, the Academy's Armorer course teaches every armor recipe, and passing Metallurgy also hands over the Bronze Sheet recipe.

### Fixed

- **Piles of Large Saws and Lantern Oilwells can be spread out.** Both come in one card per metal and piled with no expand toggle, so you could not pick the bronze saw out of a pile holding a copper one.
- **A Partner on Fire keeping can pick the Copper Stove, Copper Brazier and Metal Lantern refuel actions.** The duty only performs a feed action that carries certain action tags, and these cards had none, so it could be assigned but never refuelled anything. They now carry the same tags as the Campfire feeds. The brazier and lantern may still not be refuelled, because the duty picks the fire to tend by a tag only their lit cards carry, and only their unlit cards have refuel actions. The mod description no longer says a Partner tends their fuel.
- **Salt-Cured Meat tastes of something.** It carried no flavour. It now adds Savoury and Earthy at vanilla's strengths, plus Salty at medium strength.
- **Tea Station's Grind All keeps freshness and quality, and takes its time.** Every herb used to come out as brand-new powder at quality 0, and the button cost no time. Each herb now grinds as its own hand grind does (Dry Frostleaf at quality 100 comes out 150, as with a stone mortar), and the action takes 30 minutes.
- Text fixes from the release audit: the Chinese Shaped Metal Pan Head and Wearable Metal Pan descriptions were already right but their record of the English was stale, and the README now names every load-time pass and the one daylight entry ACT adds to the vanilla Light stat.

---

## [1.17.3] - 2026-09-28

Thanks to Chiwei, whose report is behind this release.

### Fixed

- **Trait starting items are usable.** Bathtub Kit, Building Materials and Wheelbarrow Kit gave Planks of no wood, Small Leather no recipe accepts, Large Cloth at quality 0 and a Spoon Auger at quality 0. They now start as oak Planks, Small Leather (quality 50), Large Cloth at quality 50 and a copper Spoon Auger at quality 50, and the Wheelbarrow Bucket is copper at quality 50. Needs CSFFModFramework 2.28.0.
- **Dismantling returns usable materials.** Planks, leather, Large Cloth and the Wheelbarrow Bucket that come back from dismantling armor, the Wearable Metal Pan, the Wheelbarrow and its Handles, the Copper Bathtub, the pantries, the Ore Bin and the Tea Blending Station are oak Planks, quality-50 leather and cloth, and a copper bucket. A dismantled Copper Stove returns a copper Cast Stove Top.
- **The Wheelbarrow Bucket and the Metal Sheet carry their metal.** Both show a Metal Quality, and the bucket a Metal Type, taken from what they were made from. Smelting the bucket, a Metal Sheet, Iron Sheet, Copper Cauldron, Stove Top Mold or Cast Stove Top returns nuggets of its own metal instead of quality-0 copper (an Iron Sheet used to melt back into copper). Sheets and buckets made before this update keep quality 0. The smelting half needs framework 2.28.0.
- **The Copper Pan Blank takes the metal of its nuggets.** It used to come out as Metal Type 0 at quality 0.

---

## [1.17.2] - 2026-09-27

### Changed

- **The Copper Shield out-blocks the wooden Shield against every kind of blow.** It lacked the wooden Shield's +50 against spiritual attacks, so it blocked less than the wooden one there. It now has the same +50: 90 armor on the shield arm, 140 against spiritual attacks.

## [1.17.1] - 2026-09-27

### Changed

- **Ore Chest renamed Ore Bin, with its own art.** It is drawn as an open-topped copper bin heaped with ore, where it had borrowed the Copper Chest picture. Bins already built or carried keep working.

### Fixed

- The Ore Bin blueprint description now lists the 1 Tin Solder its recipe has always needed.

## [1.17.0] - 2026-09-26

### Added

- **Iron Large Saw.** Forged from 2 Iron Sheets, 2 wood and 4 iron nails with a hammer (Construction → Metal Tools, researchable once you hold an Iron Sheet). It adds -50 Progress on the four large trees where the copper saw adds -25, so a large pine, willow or birch falls in one pull and an oak in two. 150 uses; melts back down for 20 nuggets.
- **Copper Shield.** A copper-faced shield held in hand like the wooden Shield: 90 armor on the shield arm against any blow, 8000 durability. Made from 3 copper sheets, 1 plank, 4 copper nails, 1 medium leather and 1 Tin Solder; melts back down for 22 nuggets. It keeps protecting after a reload.
- **Pan for Stream Tin.** At any river, the Wearable Metal Pan can pan gravel for an hour with a 15% chance of one Tin Ore, losing 1 use per try. The Tin Vein Cave stays the fast source.
- **Warm Up and Wait by Fire on the lit Copper Brazier**, the same two actions the Small Copper Stove already had.
- Own art for the four Bronze armor pieces and their blueprints, the Salt Vein and the Rock Vein, which borrowed other pictures.

### Changed

- **Copper fires behave like fires.** While lit, the Small Copper Stove and the Copper Brazier dry you out, keep bugs down (the brazier also mosquitoes) and light the area, with the values of the vanilla fires, and make you easier to spot (Stealth -150). The stove gave none of these before; the brazier gave light only.
- **Any lamp oil fuels the Metal Lantern, the Copper Brazier and the Copper Oil Flask,** not only Rendered Oil. With Herbs and Fungi installed that includes its hemp seed, linseed, peanut, truffle and seven herbal oils. Each clay bowl adds 24 fuel and gives the bowl back.

### Fixed

- Text: the lit Copper Brazier's help text claimed it "boosts morale", which it never did, and the Large Copper Saw's help text left Tin Solder out of its own recipe.
- The README's Crafting Tabs table was missing several blueprints and no longer says reaching the Tin Vein Cave is required before most of the mod can be built.

## [1.16.11] - 2026-09-26

### Fixed

- **Sheets, the Copper Cauldron and the Copper Oil Flask keep the metal they were made from.** The game added a recipe's carried-over metal type to the product's own starting value instead of replacing it, so every Metal Sheet, Bronze Sheet, Copper Cauldron and Copper Oil Flask came out as White Bronze whatever went in, and copper-made sheets could enter the Bronze armor recipes. A copper bar now makes a Copper Sheet and a Tin Bronze bar a Tin Bronze Sheet. Items crafted before this update keep the metal they were given.

## [1.16.10] - 2026-09-26

Thanks to Chiwei, whose report is behind both fixes in this release: ACT overwriting the vanilla
fire capacities, and alloy sheets that could not be picked out of a pile.

### Fixed
- **Vanilla fires keep their own capacities again.** Since 1.7.5 (May 2026), ACT raised every
  vanilla fire it lets the copper kettle and cauldron onto to a capacity of 2580: Campfire (600),
  Fireplace (1200), Fire Pit (2400) and the lit Oven (1200), lit or out. The unlit Oven was not on
  the list, which is why the Oven's capacity jumped when it was lit. The two Hearths, which hold two
  slots in vanilla, were turned into 2580-weight inventories the same way; they have their two slots
  back. The number came from a wrong
  estimate of the kettle's full weight, counting its water at 1 weight per unit where water weighs
  0.33. ACT no longer changes any fire's capacity, so the vanilla cooking ladder is back: a Campfire
  takes two clay bowls or one cooking pot, a Fireplace one clay cauldron, a Fire Pit two.
- **The Sauna Stove no longer holds items.** ACT gave it the same 2580 capacity, and since its
  vanilla filter is empty it then accepted any card, food included, and did nothing with it. ACT no
  longer touches the Sauna Stove at all.
- **ACT no longer widens what vanilla fires accept or heat.** The copper kettle and cauldron are let
  onto fires, and heated there, by name only. Before, each fire was also opened to several vanilla
  container tags and the heating recipe matched a vanilla tag, so vanilla items carrying those tags
  could be let in or heated as well.
- **Metal Sheets of different metals can be picked apart.** Copper, Ghost Bronze, Tin, Tin Bronze and
  White Bronze sheets are one card named after its metal, so they pile together, and the pile had no
  expand toggle: there was no way to drag out a bronze sheet for the Bronze Armor Set. The pile now
  has the toggle, as vanilla metal nuggets and bars do. Cast Stove Tops, Stove Top Molds and shaped
  pan blanks, which also come in several metals, get the same toggle, and so do Copper Nails, to
  match Iron Nails. There are no alloy nails: Copper Nails are hammered from copper-grade nuggets only
  and carry no metal type, so every nail is the same.

### Changed
- **The Copper Cauldron weighs 1200, the same as the vanilla clay cauldron (was 520).** It follows the
  same fire rules as a result: one fits a Fireplace, two fit a Fire Pit, and a Campfire is too small.
  It is also kept out of the Oven, which refuses the clay cauldron by name. It is heavier to carry.
- **A full Copper Tea Kettle needs a Fireplace, Fire Pit or Oven.** The kettle weighs 180 and its
  water counts, so full of water it weighs about 970, more than a Campfire's 600. A Campfire takes it
  about half full, and the Copper Stove holds it at any fill. With the old 2580 capacities it fit
  anywhere.
- In an existing save, a fire already holding more than its restored capacity keeps only what fits when the
  save loads: the game puts a container's cards back one at a time and drops the one that no longer fits onto
  the board, so nothing is lost but the extra cauldron or pot is outside the fire. (Corrected 2026-10-13: this
  entry used to say the fire keeps everything it held. A harness probe put two vanilla Cooking Pots, 600 each,
  into a vanilla Campfire and reloaded: one stayed, one was dropped, so it is vanilla load behaviour and not
  something this mod does; tracker T2.283 and T2.462.)

### Docs
- The README, the Player Guide and the cauldron's in-game text (English and Chinese) now say which
  fires take the kettle and the cauldron. The README's compatibility note, which said ACT changes
  nothing else on vanilla cards, now lists exactly what ACT adds to each fire.
- **The Player Guide's recipes match the blueprints again.** Most had drifted: every recipe that
  takes Tin Solder now says so, and the sheet, stove, pan, saw, armor, wheelbarrow parts, lantern,
  oil, chest and tea station recipes, the armor's crafting tab and unlock, the Tea Station reservoir
  (8 bowls, not 300) and the smelting recovery table (read from the mod's own smelting table; the
  kettle and wheelbarrow bucket it listed are not in it) are corrected.

## [1.16.9] - 2026-09-23

### Docs
- **The README no longer says the Tea Blending Station must be empty before you pick it up.** It
  never had to be: picking it up sets anything still in its six slots down beside you, and the
  README now says so. The troubleshooting line that told you to drain the reservoir first is
  corrected too; the only requirement is that the stove is out. The Player Guide had the same
  mistake and is corrected the same way, and its Copper Bathtub section no longer says the tub
  must be empty before Pick Up: a full or warm tub can be picked up too. No gameplay change.

## [1.16.8] - 2026-09-18

### Changed
- **Salt-Cured Meat has its own picture.** It was borrowing the game's Cooked Meat picture; it is
  now a thick red slab caked in coarse salt, on both the item and its blueprint.

## [1.16.7] - 2026-09-18

### Changed
- **Download is about a third of its previous size: 37.2 MB to 11.8 MB.** Two separate causes, both
  in packaging rather than in the mod. The build script wrote a second, byte-identical copy of every
  card image into `Resource/Texture2D/` alongside `Resource/Picture/`, which nothing ever read, so
  every release archive carried the whole art set twice. Separately, the three Copper Bathtub images
  had shipped at 2400x1792 instead of the 512-wide size every other card in this mod uses. Both are
  fixed. No gameplay, content or balance change, and the bathtub art is unchanged apart from its
  resolution.

## [1.16.6] - 2026-09-08

### Docs
- **README under-claimed a confirmed feature (docs-honesty, under-claiming direction).** The v1.15.9
  entry still read "Not yet verified in-game" for Copper Stove / Copper Brazier / Metal Lantern
  Firekeeping-duty compatibility, but the playthrough tracker confirmed it in-game on 2026-08-15
  (T2.85). Updated the v1.15.9 entry and added a player-facing sentence to the Small Copper Stove,
  Copper Brazier and Metal Lantern sections stating a recruited Partner tends their fuel under the
  vanilla Fire keeping duty. Also noted the Ownership panel on the Brazier and Lantern (who may claim
  and refuel them) is still unconfirmed (T2.212, pending). No code change.

## [1.16.5] - 2026-09-06

### Fixed
- **Bronze/White-Bronze armor is now actually craftable as designed, and the Copper tier is no
  longer strictly obsolete at the same unlock point.** `MetalSheet.json`'s Metal Type stat
  (`SpecialDurability4`, plus the unused `SpecialDurability2/3`) was authored with field names that
  don't exist on the game's `DurabilityStat` type (`DurabilityName`/`MaxDurability`/`StartDurability`/
  `Restricted`/`IsHidden` instead of the real `Active`/`FloatValue`/`MaxValue`/`RestrictToSpecificValues`/
  `ValidValues`/`HidingOptions`), so it silently deserialized inactive: every Bronze armor blueprint's
  bronze-grade metal-type gate was a no-op, and a plain Copper Sheet satisfied it just as well.
  Rewrote the field names so Metal Type is genuinely active (`ValidValues` 100/110/120/130/140), and
  added a new **Bronze Sheet** blueprint (`act_bp_bronze_sheet`, Metal & Clay -> Metal Crafts) that
  hammers a heated Ghost Bronze/Tin Bronze/White Bronze bar into the same sheet card, now correctly
  tagged bronze-grade (110-140) - the only way to produce a sheet that satisfies the Bronze armor
  recipes. A plain Copper Sheet (Metal Type 100, from the base Metal Sheet blueprint) no longer
  qualifies. Not yet verified in-game.
- **Cross-mod safety**: WaterDrivenInfrastructure's Cast Metal Sheet is now tagged Metal Type 100
  (copper-grade), so ACT's sheet-interchangeability patch can no longer hand WDI players a sheet that
  bypasses the Bronze gate above. WDI needs its own version bump to ship this - tracked separately.
- **All four Bronze armor blueprints' research-unlock gate now actually requires a bronze-grade
  sheet.** `Bp_BronzeHelmet.json`, `Bp_BronzeBreastplate.json`, `Bp_BronzeGauntlets.json`, and
  `Bp_BronzeGreaves.json` gated "researchable" on holding ANY Metal Sheet (no metal-type filter),
  while their own `UnlockConditionsDesc` said "Bronze Sheet Needed" and the crafting-time gate
  correctly required Metal Type 110-140. A plain Copper Sheet could prematurely unlock research on
  all four. Added the same `Special4Range: {110, 140}` filter the new Bronze Sheet blueprint already
  uses, so the unlock text now matches what actually gates it.
- **Bronze Armor (torso) now requires medium leather, matching its own recipe everywhere else.**
  `Bp_BronzeBreastplate.json` required `GpTag_LeatherSmall` while README and the item's own dismantle
  recovery (`SkinLeatherMedium`) both said medium - a copy-paste leftover from the Helmet recipe that
  let a player upgrade small leather to medium for a Tin Solder and some build time. Now requires
  `GpTag_LeatherMedium`, matching Copper Armor's equivalent recipe.
- **Removed the non-functional armor quality-scaling scaffolding instead of leaving it disclosed as
  broken.** All 13 armor items' `ArmorValueDurabilitiesMultiplier` block read from `SpecialDurability2`
  (Metal Quality), which every ACT armor item declares inactive - the multiplier could never move off
  its 1.0x floor, and the in-game `EffectName` text ("Armor (+X) interpolated by quality from 1 to
  1.5") kept advertising scaling that never happened. Cleared the multiplier array, disabled the
  matching `EffectScalesWithDurabilities` block, and reworded `EffectName` to the flat value it
  actually applies (e.g. "Armor (+30)"). Also removed `GameLoadPatch.cs`'s
  `RepairArmorMultipliers`/`FixArmorMultiplier` - a 1.16.4 fix that only ever restored this same
  no-op entry, and would otherwise have kept re-adding the multiplier block this pass just removed.
- **Armor-repair reflection misses are no longer silent.** `Patcher/GameLoadPatch.cs`'s
  `FindEquippedArmorCards` returned an empty list on ANY reflection miss with no breadcrumb, so a dead
  `CharacterWindow` / `EquipmentSlotsLine` / `Slots` chain was indistinguishable from a legitimate
  "no armor equipped": `RepairArmorCards` reported both as `changed 0`, and a field rename after a game
  update would have disabled the equipped-armor half of the save/reload repair with zero log output.
  The file already had the right machinery for this (a per-cause `HashSet` plus `WarnArmorRepairOnce`,
  carrying a comment describing this exact hazard) wired into 2 of its 3 reflection exits; the third had
  none. Added `CharacterWindow-null`, `EquipmentSlotsLine-null` and `EquipmentSlots-null` so the
  warn-once covers every early return rather than only the catch. No behaviour change when reflection
  succeeds; a failure is now an error line naming the cause. Checked while in there: ACT is clear of the
  EA 0.67x `GraphicsManager.GetSlotForCard` arity break that is throwing in a sibling mod, because it
  never calls that method and its only reflected method call, `UpdatePassiveEffects`, matches the live
  zero-arg card-level overload.

### Changed - documentation / honesty corrections
- **`ModInfo.json`'s Description no longer claims armor tracks the metal it was built from.** All 13
  ACT armor items (Copper/Bronze/Iron) declare their Metal Type stat inactive and carry no
  metal-variant names - only the Oil Flask and Cauldron actually track metal. Corrected to say so.
- **`ModInfo.json` and README no longer call the bathtub's Wash with Soap "a bigger cleansing and
  mood boost."** It's smaller than the free Warm Bath on the same card (Filth -100 / Morale +30-40,
  and consumes a Soap, versus the free bath's Filth -200 / Morale +60-80 plus three more stats) - its
  real advantage is that it doesn't require the fire to be stoked. Reworded everywhere this claim
  appeared.
- **README's Metal Sheet section (Base Materials) no longer contradicts its Bronze Armor Set
  section.** Both now describe the real, current path: copper-grade sheets from the base Metal Sheet
  blueprint, bronze-grade sheets from the new Bronze Sheet blueprint above. Also corrected a
  README claim that armor value rises with durability/quality - it doesn't; see the Fixed section of
  [1.16.4] above for the corrected record on that.
- **Disclosed undocumented art reuse.** Bronze Helmet/Bracers/Greaves/Armor (and their blueprints)
  reuse the Copper set's sprites, and the Ore Chest reuses the Copper Chest sprite - both now noted
  in the README next to the Iron tier's distinct art, matching how reuse is disclosed elsewhere in
  this doc (e.g. the Cave Prospector perk icon reusing tin vein art). No new art shipped this pass.
- **Removed the "Metal Pan" row from README's Character Perks table.** That perk (backed by
  `Perk_MetalPanTester.json`) was deleted in [1.16.4] as unreachable dev content, but the README row
  describing its starting kit was never removed, so the README kept advertising a 5-Suns perk that
  had not existed for a release already. 7 perks now ship and 7 are documented.
- **The bathtub's Wash with Soap "bigger cleansing and mood boost" claim is now actually reworded
  everywhere it appears, not just in ModInfo.json.** The prior line item above was incomplete: the
  same phrase was still live in README's Copper Bathtub Actions list and in the card's own in-game
  `ActionDescription` (JSON + both localization CSVs). All three now read "a quick clean and mood
  boost that doesn't need the fire lit."
- **README's `GameLoadPatch` description no longer says "copper armor" only.** The armor-repair net
  it describes has covered all 13 Copper/Bronze/Iron items since [1.16.4]; the README wording was
  never updated to match.
- **Smelting Recovery table now lists all smeltable items.** Added the 8 rows that were missing
  despite having real `SmeltingRecipes.json` entries: Iron Sheet, Iron Helmet, Iron Bracers, Iron
  Greaves, Iron Armor (Male/Female), Copper Watering Can, and Copper-Rim Chamberpot.
- **README no longer advertises the armor-multiplier repair that this same release deleted.**
  `README.md`'s Harmony-hook list still described `GameLoadPatch` as a postfix that "repairs a missing
  `ArmorValueDurabilitiesMultiplier` entry on every ACT armor piece" - but the fix above removed
  `RepairArmorMultipliers`/`FixArmorMultiplier` outright, so that clause described code that no longer
  exists. Two same-release fixes left unreconciled: one corrected the tier scope (copper -> all three
  tiers), the other deleted the mechanism being scoped. The bullet now describes what the postfix
  actually does, and additionally documents `PatchSheetInterchangeability` (ACT Copper/Iron Sheet slots
  also accept WDI's matching Cast Sheet, tier-locked, no-op without WDI), which shipped undocumented.
  The player-facing behavior it backs - armor keeps mitigating across a save/reload, via
  `RepairArmorCards` + `RefreshArmorPassiveEffects` - is unchanged and still real.
- **Copper Cauldron no longer claims "six cooking slots".** `CopperCauldron.json` ships an empty
  `InventorySlots`/`InventorySlotsWarpData` and is governed by `MaxWeightCapacity: 3000`, which is the
  standard vanilla weight-limited container shape (vanilla `Basket`, `Chest`, `Shelf` and `CookingPot`
  all ship it). Capacity was never broken, but the item count is not capped at six: it depends on
  ingredient weight. README's Overview bullet and Features list now say so. The Tea Blending Station's
  "six herb slots" is untouched and remains accurate - that one IS a real 6-entry `InventorySlots` array.
- **Tea Station's per-card transform log demoted to Debug.** `Patcher/TeaStationPatch.cs` logged
  `[TeaStation] Transformed -> {uid}` at Info once per converted card, so a single "Grind All" sprayed
  the log, against CLAUDE.md's per-item-loop logging norm. The line's own comment set the release
  condition ("Info until the 1.15.8 pour-quantity fix is play-verified"), and that gate is satisfied:
  the playthrough tracker records T2.83 = pass and no retrospective names the line as a confirmation
  signal. Now `LogDebug`, stale comment removed.
- **`IronNailSmeltPatch` renamed to `TinOreSmeltPatch`.** The class handled only `act_tin_ore`
  smelting and nothing about iron nails, so a contributor searching for iron-nail logic by filename
  landed in the wrong file. Renamed the file and the class (`git mv`, so history follows) and updated
  the `Plugin.cs` registration and the README hook list; the README entry now also mentions the
  Metal Quality (SpecialDurability2) carry-over it was already doing. No behavior change. The dead
  `IronOreUid` constant this class used to carry was already gone.
- **Ore Chest README no longer implies a food filter it does not have.** The description said the
  crate was for bulk raws "rather than food", but its `InventoryFilter` only excludes the four
  animal-size tags, so food fits fine. Reworded to state the real mechanic: food fits but gains
  nothing, because the Ore Chest has no spoilage protection (that is the Copper Chest's job).
- **Armor-repair reflection now leaves a breadcrumb on every early return.**
  `FindEquippedArmorCards` returned an empty list on a `CharacterWindow` / `EquipmentSlotsLine` /
  `Slots` reflection miss with no log, so `RepairArmorCards` reported "changed 0" - indistinguishable
  from a genuine "no armor equipped", meaning a field rename after a game update would silently
  disable the equipped-armor half of the repair. Added three per-cause `WarnArmorRepairOnce`
  breadcrumbs so the warn-once covers every early return, not just the catch. Logging only, no
  behavior change.

### Known state
- `EffectScalesWithDurabilities` blocks remain on all 13 armor items with `Active: false`. This is
  deliberate and matches vanilla: all 2709 vanilla `PassiveEffects` entries sampled carry the key, so
  the disabled-in-place form IS the vanilla shape and deleting it would deviate from it. The defect
  that mattered (an `EffectName` advertising "interpolated by quality from 1 to 1.5" that could never
  happen) was fixed above by rewording to the flat value.

## [1.16.4] - 2026-09-01

### Fixed
- **Bronze and Iron armor now get the same save/reload combat repair as Copper.** The armor repair
  net (re-adds modded armor to `GameManager.ArmorCards` after a save load and at encounter start,
  refreshes passive effects) only listed the 4 Copper UIDs - the Bronze (4 items) and Iron (5 items,
  incl. both breastplate fits) tiers shipped later were never added, so their armor dropped out of
  the game's combat armor list, and stopped mitigating at all, after a save/reload. All 13 armor
  items are covered now. Internal repair methods renamed tier-neutral. Not yet verified in-game.
  **Correction, 2026-09-06 (see [1.16.5]):** this entry originally also credited the same patch with
  restoring an emptied `ArmorValueDurabilitiesMultiplier` as an armor-quality-scaling fix. That part
  was a no-op - the multiplier reads a Metal Quality stat that every ACT armor item declares
  inactive, so it always interpolates to the same 1.0x floor whether the array is present or empty.
  Removed that claim; see [1.16.5] for the corrected record.

### Removed
- **`Perk_MetalPanTester` deleted (dead dev content).** The hidden "Metal Pan" character-creation
  perk had `HiddenUntilUnlocked` with empty unlock conditions - impossible to unlock or ever see
  in-game. Leftover dev-testing perk (same pattern as the previously removed Cave Prospector);
  flagged by the 2026-09-01 fleet feature audit. Its localization rows were removed with it. No
  player-visible change.

## [1.16.3] - 2026-08-25

### Performance
- **Combat-encounter copper-armor repair no longer rescans the whole board on every hit.**
  `EncounterArmorRepair_Prefix` (fires on `EncounterPopup.GenerateAndApplyPlayerWound`, i.e. every
  wound during every fight) walked the full live-card list with reflection on each call. Switched to
  the framework's `CardFinder.AllCards()`, which caches that same scan and only re-walks it when the
  board's card count actually changes: repeat wounds within a fight (and fights on an unchanged
  board) now hit the cache instead of re-scanning. No behavior change, same cards found.
- **Tin-ore smelt metal-type/quality tagging no longer re-walks the class hierarchy by reflection on
  every smelt.** `IronNailSmeltPatch` had its own hand-rolled `AllCards` field lookup (run twice per
  smelt); replaced with the same cached `CardFinder.AllCards()` the sibling `IronVeinQualityPatch`
  already used.

## [1.16.2] - 2026-08-24

### Removed
- **Cave Prospector perk removed.** The Collapsed Rock Face gates it described have applied to every
  character by default since v1.15.6; the perk itself controlled nothing, and unlike Forest Scout
  in HerbsAndFungi it was never given a compensating stat bonus, so its 1-Star cost bought literally
  no mechanical effect. The cave network (portal + dig-through access) is unchanged; only the
  do-nothing perk pick is gone.

## [1.16.1] - 2026-08-16

### Fixed
- **Blank card art on Rendered Fish Oil and Salt-Cured Meat blueprints.** Both referenced sprite
  names that don't exist (`FishMeatFattyRaw`, `ClayBowl`) and rendered as a blank/locked card.
  Rendered Fish Oil now uses the vanilla Clay Bowl art (`Bowl_Clay`) to match its own "render in a
  clay bowl" description; Salt-Cured Meat's blueprint and finished item now use the vanilla Dried
  Meat art (`Meat_Cooked`).

## [1.16.0] - 2026-08-16

### Added
- **Ore Chest**: a high-capacity, animal-safe sealed metal crate for bulk mining raws (Greenstone,
  Bog Iron, Tin Ore, Salt, Stone). No spoilage protection, just a lot of weight-based storage.
  Craftable at Construction → Furniture.
- **Salt-Cured Meat**: raw meat cured in Salt into a slow-spoiling travel ration; gives the Salt
  Mine a self-contained ACT payoff beyond feeding vanilla cooking. Craftable at Survival → Support.
- **Bronze / White-Bronze armor tier**: Bronze Helmet, Bracers, Greaves, and Armor, slotting
  between the Copper and Iron tiers. Gated on a bronze-grade metal sheet (any of Ghost Bronze / Tin
  Bronze / White Bronze) via the existing SD4 metal-type system, not a new sheet item. Furnace
  recyclable like every other ACT armor piece.
- **Wash with Soap**: a new interaction on the Copper Bathtub (Warm/Hot): drag vanilla Soap in for
  an extra-deep clean and a bigger mood boost. No new item, no new art.

## [1.15.9] - 2026-08-14

### Internal
- Marked the Copper Stove, Copper Brazier, and Metal Lantern (both lit and unlit variants of each)
  as compatible with the vanilla Firekeeping duty, so a recruited Partner NPC can be assigned to
  tend their fuel. Not yet verified in-game, so no player-facing behavior claim until confirmed.

## [1.15.8] - 2026-08-14

### Fixed
- **Powder ground at the Tea Station no longer vanishes when poured into bottles, cloth bags, or
  wooden barrels.** (Nexus bug report, 2026-08-10.) Powders such as Wheat Flour or medicine powder
  are solids with a pourable liquid form: the game stores their pour quantity on the card instance
  (`CurrentLiquidQuantity`, initialized to `SolidToLiquidInfo.LiquidQuantity` on a fresh card), and
  the built-in pour-into-container action always destroys the solid card and adds that quantity of
  liquid to the container. The Grind All in-place transform reset this quantity to 0, so pouring
  station-ground powder destroyed the card and added nothing; powder produced by a grinding disc
  or spawned directly was unaffected. Grind All now initializes the pour quantity exactly as
  vanilla card creation does. Note: powder ground BEFORE this update carries its zero quantity in
  the save file and will still vanish, so grind fresh material after updating.
- **Tin Ore can now be smelted in any smelting container, not only iron-capable ones.** Its
  `PassiveEffects` container gates referenced `tag_SmeltingContainerIron` instead of the general
  `tag_SmeltingContainer` used by every other smeltable item in the mod, and it was also missing
  the `tag_SmeltsAt1100` item tag those items carry. Corrected both: Tin Ore now behaves like the
  30+ other smeltable items in the mod and matches its own description ("Smelt it in a forge or
  furnace").

## [1.15.7] - 2026-08-09

### Documentation
- Documentation review for publish pass. Cross-checked README.md and ModInfo.json `Description`
  against shipped `CardData/`, `CharacterPerk/`, `WorldMap/`, and C# source for the 26 commits
  since the last public export (2026-07-17): both were already fully up to date (Salt Mine/Rock
  Quarry, bathtub Hot Bath tier, iron armor Male/Female split, Rendered Fish Oil, tin solder/nail
  cross-mod interchangeability, watering can and reservoir description corrections, Collapsed Rock
  Face "Always" seal fix). No content changes required. Version bump only.

## [1.15.6] - 2026-08-09

### Fixed
- **Collapsed Rock Face walls (Copper/Iron/Tin/Salt/Quarry cave passages) now spawn for every
  player by default, not only after equipping the Cave Prospector perk.** The perk was never
  actually required to dig through a wall (that's gated on tool tags, pickaxe/shovel/axe/antler/
  knife, on the wall's own `CardInteraction`); it only controlled whether the wall existed at all,
  which meant these passages were silently wide open on any save, including existing saves that
  install this mod without ever taking Cave Prospector. Requires `CSFFModFramework` 2.21.1+ (new
  `SealTrigger` type `"Always"`).

## [1.15.5] - 2026-08-07

### Fixed
- **5 stale Chinese translations re-synced to current English.** `Localization/SimpCn.csv` rows for
  `Bp_Handles` (gate item changed from Copper Sheet to Plank), the Building Materials and Metal Pan
  Tester starting perks (leather now specified as raw/untanned), the Large Saw help text (recipe now
  includes copper nails), and the Copper Brazier pack-up action (now preserves remaining oil) had
  drifted from their English source after earlier content edits. Caught by the fleet Chinese-parity
  checker's stale-anchor check (E23).

## [1.15.4] - 2026-08-07

### Added
- **Calming Tea, Focus Tea, and Warming Tea now carry `tag_Preservable`.** This is a vanilla CardTag
  with no shipped vanilla users; third-party mods that bulk-match spoilage-rate effects onto it (e.g.
  freshness/preservation perk mods) now apply correctly to our three perishable teas, which previously
  had no coverage.

## [1.15.3] - 2026-08-03

### Added
- **Iron-tier armor fastener slots now also accept Copper Nail and both WaterDrivenInfrastructure rivets** (previously only accepted Iron Nail): cross-tier fastener interchangeability is now bidirectional, matching the copper-tier slots' existing acceptance of Iron Nail/WDI rivets.
- **New Tin Solder ↔ WaterDrivenInfrastructure Alloy Solder interchangeability**: any blueprint requiring Tin Solder now also accepts WDI's Alloy Solder (soft dependency; no effect without WDI installed).

### Fixed
- **Copper Watering Can no longer advertises unimplemented interactions.** `CardDescription`, `CardHelpSection`, and README previously claimed it could "douse fires" and "pour into any water container", but neither interaction exists; the can only supports Fill from Water, Drink, and Empty Out. Text corrected to match.
- **Tea Blending Station's README description corrected**: the built-in reservoir is an 8-charge Water Charges tank, not a "300-capacity" reservoir; that figure belonged to the station's unrelated stove fuel stat and had bled into the wrong sentence.
- `Oil.json`'s card art reference corrected (`ClayBowl` → `Bowl_Clay`); it was pointing at a nonexistent sprite name and rendering blank.

### Changed
- Calming Tea, Focus Tea, and Warming Tea's spoilage stat is now labeled "Spoilage" instead of "Freshness," for consistency with the rest of the mod.

## [1.15.2] - 2026-07-28

### Changed
- **Rock Vein yield is now deterministic: 3 Stone + 3 Heavy Stone per strike, guaranteed, on both the Mine Stone (pickaxe) and Chip Away actions**, replacing the previous mixed guaranteed/chance drop table (2 Stone + 60% chance +1 + 50% chance Heavy Stone on Mine Stone; 1 Stone + 25% chance Heavy Stone on Chip Away). With the vein's existing 6-strike depletion count, this makes every Rock Vein worth exactly 18 Stone + 18 Heavy Stone regardless of which tool is used.

## [1.15.1] - 2026-07-28

### Changed
- **Collapsed Rock Face tunnels now drop 3 Heavy Stone (up from 1)** when cleared, alongside the existing 3 Stone; this applies to all six "Dig Through" actions (Copper, Tin, Iron, Salt, Salt↔Quarry, Quarry).
- **Rock Vein now also yields Heavy Stone**, matching the Collapsed Rock Face tunnels: 50% chance per pickaxe ("Mine Stone") strike, 25% per "Chip Away" strike. Rock Vein already shared the same 6-strike depletion count as every other vein; this brings its drop table in line with the tunnels too.

## [1.15.0] - 2026-07-28

### Added
- **Two new cave locations extend the mine network east.** A **Salt Mine** (3 × Salt Vein, dropping vanilla Salt) sits east of Copper Vein Cave, and a **Rock Quarry** (3 × Rock Vein, dropping vanilla Stone in bulk, 2–3 per pickaxe strike) sits east of Tin Vein Cave (Metal Mines). The two are connected to each other north–south (Rock Quarry south, Salt Mine north). Both new passages, and the link between them, use the same Collapsed Rock Face / Cave Prospector perk gating as the existing Tin/Copper/Iron network: open by default, sealed by the perk, one-time dig with a pickaxe, shovel, axe, antler, or knife to clear.

## [1.14.3] - 2026-07-27

### Fixed
- **Bathtub pick-up now preserves invested state.** Previously, picking up a filled or warmed placed bathtub silently discarded its firewood, water level, ash, and charcoal progress, and picking up a Warm tub degraded it straight to the cold Full kit instead of a matching Warm kit. The two portable kit variants (`copper_bathtub_full`, `copper_bathtub_warm`) now carry the same Firewood/Charcoal/Ash/Water-Level stats as their placed counterparts, and every kit↔placed transform (Place, Pick Up, Light Fire, and heat-depleted cooldown) transfers those values both directions. A picked-up Warm tub now stays a Warm kit; setting it back down restores it exactly as it was. Also corrected a pre-existing, previously-unflagged bug of the same class on the Empty variant's Pick Up (and everywhere else this shipped): the JSON key `TransferProgress` does not exist on the game's `CardStateChange` struct (only `TransferFuel`/`TransferCharges`/`TransferSpecial1-4` do); it silently deserializes to nothing, so charcoal progress was never actually transferred anywhere it was declared, including in the Warm bathtub's own pre-existing heat-depleted cooldown. All occurrences renamed to the real field, `TransferCharges`.
- **Iron Sheet's research-discovery gate now actually requires an iron-grade nugget.** It previously fired on any vanilla Metal Nugget regardless of metal type (the `UnlockConditionsDesc` said "Iron Nugget Needed" but nothing enforced it at the discovery stage; only the build-time recipe checked metal type). Now filters on `SpecialDurability4` 200 (iron), mirroring the already-correct Tin Solder pattern.
- **Collapsed Rock Face (Copper Vein Cave, Iron Vein Cave) no longer shows tin-vein art.** Both now use the vanilla `Tunnel_1` rockfall sprite already used by the Tin Vein Cave's own collapsed wall, matching what the passage actually looks like.

## [1.14.2] - 2026-07-27

### Changed
- **Small Copper Stove now has an NPC trading value (1500)**: it was the mod's one 0-cost
  tradeable item. Anchored to vanilla copper goods (Copper Bottle 800, Copper Jar 900). Part
  of the fleet-wide trading reprice.

## [1.14.1] - 2026-07-20

### Changed
- **Iron Armor now offers separate Male/Female torso variants** (`IronArmor_M.png` / `IronArmor_F.png`) instead of one unisex piece. Same Torso +45 protection and recipe as before: art only.

## [1.14.0] - 2026-07-17

### Fixed
- **Iron Sheet's card art**: it referenced the now-removed `IronSheet.png` sprite (replaced by the image-upgrade pass's `MetalSheet_Iron.png`) on both the item and its blueprint; it was silently falling back to a missing-sprite placeholder in-game.

### Added
- **Copper/Iron Sheet interchangeable with WaterDrivenInfrastructure's Cast Copper/Iron Sheet** (same tier only: Iron Sheet only pairs with Cast Iron Sheet) when WDI is installed. Nails were already cross-mod/cross-tier interchangeable with WDI's rivets (v1.11.5 and earlier); this closes the equivalent gap for sheets, and additionally makes Copper Nail accept WDI's new Iron Rivet. Soft dependency: no behavior change when WDI isn't installed.

### Removed
- **Copper Mattress-Frame Bed**: shipped in [1.12.0] (full kit/blueprint/placed CardData, sprite, and localization) and removed here: Community_Mod_Chest already ships the equivalent (`CopperBedFrame` → `Bp_ComfortableBed` → `ComfortableBed_Placed`), so this mod's own bed was redundant and will not return.

## [1.13.0] - 2026-07-16

### Added
- **Rendered Fish Oil blueprint** (Survival → Support tab): render 2 fatty fish meat + a clay bowl into the same Rendered Oil the fat and hemp recipes produce, a third lamp-fuel source for fishing playstyles. Unlocks when fatty fish meat is on board (16 ticks research).
- **Chamberpot waste → Manure**: the Copper-Rim Chamberpot's Empty action now leaves a pile of vanilla Manure, plugging the pot into the vanilla compost/fertilizer chain.

## [1.12.0] - 2026-07-14

### Added
- **Herbal Tea Beverages**: three brewable teas close the Tea Blending Station's long-standing "no output" gap: Calming Tea (dried willow bark), Warming Tea (dried wild garlic), and Focus Tea (dried spirit mushrooms). Brew any of them at the lit station once the reservoir is hot, consuming one Water Charge.
- **Bathtub Hot Bath tier**: the warm bathtub's bath action now splits into a lukewarm Warm Bath (5–50% heat) and a genuinely better Hot Bath (≥50% heat) with a bigger mood boost and a real Stress reduction, so keeping the fire stoked now matters mechanically, not just narratively.
- **Bronze-tier Oil Flask & Cauldron**: both items now carry a Metal Type stat and pick up copper/ghost bronze/tin/tin bronze/white bronze naming from whichever metal sheet built them, mirroring the existing Wearable Metal Pan pattern.
- **Copper Watering Can**: fills from any shallow water source; pours into water containers, douses fires, or serves as an emergency drink.
- **Copper-Rim Chamberpot**: a small hygiene convenience item: a minor mood bump for four uses before it needs emptying.
- **Copper Mattress-Frame Bed**: a kit → placed furniture piece with a passive comfort bonus while you're in its environment, better than sleeping on the ground. **Removed in [1.14.0]**: Community_Mod_Chest already ships the equivalent (`CopperBedFrame` → `Bp_ComfortableBed` → `ComfortableBed_Placed`), making this mod's own bed redundant.
- **Iron-Grade Armor Tier**: a new Iron Sheet (forged from iron nuggets) feeds an iron helmet/bracers/greaves/armor set with higher Armor Values and durability than the copper originals, so the Iron Vein Cave now has a genuine equipment payoff beyond nails.

## [1.11.6] - 2026-07-12
*(Covers changes since the last published release on 2026-06-23.)*

### Added
- **Cave Prospector perk**: optional 1-Star challenge perk that seals the cave network with Collapsed Rock Face barriers. Clear each barrier once to reopen the route and recover loose stone.
- **Wearable Metal Pan rain collection**: the wearable pan can now catch fresh rainwater during rain.

### Changed
- **Copper construction recipes now use tin solder more broadly**, adding a solder requirement to advanced copper builds such as armor, stove, cauldron, bathtub, brazier, kettle, oil flask, lantern oilwell, wheelbarrow parts, and the large saw.
- **Cave barriers accept more tools**: Collapsed Rock Faces can be cleared with a pickaxe, shovel, axe, antler, or knife instead of only pickaxe/shovel.
- **Tin Solder unlock and recipe now gate on tin nuggets** instead of the old raw Tin Ore requirement.
- **Iron Nails now gate on dried Bog Iron** and the ACT-only Iron Ore item was removed in favor of vanilla Bog Iron.
- **Tin Vein mining time now matches Copper and Iron Veins**, and iron/tin vein behavior has been normalized across cave nodes.

### Fixed
- **Iron Vein drops now spawn as usable vanilla Bog Iron with correct quality** instead of ACT Iron Ore or zero-quality output.
- **Cave Prospector gates now use framework sealable gates**, fixing portal bypass/stale travel-button behavior after digging through the walls.
- **Localization duplicate and truncation issues were cleaned up**, restoring corrupted Copper Stove, Tea Station, Copper Pantry, Metal Lantern, Large Saw, Metal Pan perk, and Chinese text rows.
- **Copper Stove help text now correctly lists charcoal as valid fuel.**

### Technical
- Nail interchangeability now delegates to `CSFFModFramework.Api.BlueprintAlternates` instead of a duplicated local implementation.
- ACT now uses the framework `ContentModPlugin` lifecycle for patch registration.

## [1.11.3] - 2026-07-04

### Changed
- **Tin Vein** mining times raised to match Copper Vein and Iron Vein: pickaxe 6→8, Chip Away 8→24. All three ore veins now take the same time to mine.

## [1.11.2] - 2026-07-04

### Fixed
- **Iron Vein** mining with a pickaxe cost 20 daytime ticks per strike (roughly 2 hours per attempt), far more than Copper Vein (8) or Tin Vein (6) for a comparable yield. Reduced to 8 to match Copper Vein.
- Bog iron mined directly from an Iron Vein now spawns at **50% Quality** instead of 0%. Vein-mined iron previously skipped the vanilla Fresh → Dried process (which normally raises Quality), leaving it at the lowest possible grade.

## [1.10.1] - 2026-06-21

*(Changes since v1.8.0, covering v1.9.0, v1.10.0, and v1.10.1)*

### Added
- **Iron Ore**: a raw ore chunk that smelts into an iron-grade metal nugget in a forge or furnace at 900°C. Heavier than copper ore and harder to refine.
- **Tin Ore**: a raw ore chunk that smelts into a tin-grade metal nugget at 900°C.
- **Iron Nail**: a hand-forged iron nail; stronger than copper and interchangeable with copper nails in all construction recipes.
- **Tin Solder**: a tin solder stick for joining metal parts or sealing seams.
- **Forge Iron Nails** (blueprint): convert iron-grade metal nuggets into iron nails in a forge.
- **Forge Tin Solder** (blueprint): melt a tin-grade metal nugget into solder sticks.
- **Copper Vein, Iron Vein, Tin Vein**: mineable ore veins found inside the new cave locations; use a pickaxe for best yield, or any digging/striking tool for slower extraction.
- **3 new world map locations**: Copper Vein Cave, Iron Vein Cave, and Tin Vein Cave: explorable cave areas each containing a dedicated ore vein.

### Changed
- **Building Materials** perk: cost reduced from 4 Moons to 2 Moons; kit description corrected ("small leather" instead of "leather").
- **Bathtub Kit** perk: cost reduced from 2 Moons to 1 Moon.
- **Large Saw** perk: converted to a drawback perk (45 Suns cost, was 3 Moons): the saw is powerful but you pay a survival penalty for starting with it.

### Fixed
- Iron Ore and Tin Ore now correctly produce **iron-grade** and **tin-grade** metal nuggets when smelted. Previously they defaulted to copper-grade, meaning they were only accepted by copper forge recipes and couldn't be used for iron tool blueprints.
- Ore cave veins now drop **vanilla Bog Iron** directly rather than a custom intermediate item, aligning with vanilla smelt chains and improving compatibility.

### Technical
- Saw effect logic migrated to the framework's Tier 2 ActionRouter API (no player-visible change).
- ⚠️ **All item UniqueIDs had underscores stripped** (e.g. `advanced_copper_tools_copper_nails` → `advancedcoppertoolscoppernails`). This is a **save-breaking change**: items from v1.8.0 saves will not be recognized after upgrading. Start a new run after updating.
