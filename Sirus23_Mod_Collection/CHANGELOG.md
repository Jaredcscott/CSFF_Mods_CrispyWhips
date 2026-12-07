# Changelog: Sirus23 Mod Collection

All notable changes to this project will be documented in this file.
Format follows [Keep a Changelog](https://keepachangelog.com/en/1.0.0/).

---

## [1.22.17] - 2026-12-06

### Fixed

- **A sheep taken or wandered off in the night can no longer leave its remains beside it.** If the game ever failed to remove the sheep, the night roll still left Sheep Remains, an orphan lamb and Predator Tracks while the sheep stayed. The sheep is now removed first, and the remains, lamb and tracks appear only once it is gone; a failed removal writes a warning to the log instead. No change on a normal night.
- Technical: `Patcher/SheepPenPatch.cs` `RollForSheep` reads `CardUtil.TryRemoveCard`'s result on both loss branches, as `RollAwaySheep` already did (audit W8). Gate: `Development_Tools/Tests/Sirus23-SheepModule.Tests.ps1` P-ROLL, re-pinned to remove-first (watched red on the pre-fix order).

## [1.22.16] - 2026-12-03

### Fixed

- Technical: Fantasy Forest EA 0.70 removed the Coop location (`Env_Coop`, `617d3fd9af4c9e4499e62d2b3250dcd9`), so `Patcher/IndoorOrCaveEnv.cs` no longer lists it among the man-made shelters. The entry matched nothing on 0.70; nothing in play changes. Found by a GUID diff of the 0.69e and 0.70b exports (mission csff-ea070-map-support-2026-12-02).
- **Training a Truffle Hog no longer risks feeding the piglet instead.** With Herbs and Fungi, "Train to Root" is now the piglet's first drag action rather than its last. The game runs the first drag action whose conditions pass, and the piglet's three vanilla "Feed" actions sat ahead of it, open whenever the piglet is under three-quarters fed; if one of them accepted the acorn, dragging Edible Acorns onto a fully trusting piglet fed it and the hog could not be made. Below full Trust the drag still feeds the piglet as before. In-game check: harness row T2.574 now checks the order and drops the acorn on a half-fed piglet.
- Technical: if a game update renames `CardAction.ActionSounds`, the training action now logs one warning (it still works, with no sound) instead of failing silently; its two sibling reflection reads already warned.
- Technical: removed eight reflection writes of JSON-format keys (`OverrideIconWarpData`/`WarpType`, `RequiredTagsOnBoardWarpData`/`WarpType`, `DroppedCardWarpData`/`WarpType`, `TransformIntoWarpData`/`WarpType`) from the sheep pregnancy and birth setup in `Patcher/GameLoadPatch.cs`. No game type declares them, so every one returned false and did nothing; the resolved reference beside each is unchanged, so pregnancy, birth and lactation behave as before.

## [1.22.15] - 2026-11-18

### Changed

- Technical: the fox's "Give Berry Mix" and the owl's "Give Owl Treat" interactions use the same text keys as their other interactions (`FC_FoxCompanion_CI4_ActionName` and `FC_OwlCompanion_CI4_ActionName`, each with its `_ActionDescription` key, renamed in the two card files and both CSVs). The text is unchanged in English and Chinese.

## [1.22.14] - 2026-11-11

### Fixed

- **Only one hawk and only one owl, as the cards say.** While you were raising an Eyas, the wild Hawk still came to the clearings and could be tamed, and when the Eyas grew up you had two Hawk Companions. The same happened with an Owlet and the night Owl. Now the wild bird stays away while its young bird or its companion is with you, and returns about three days after you have neither. Two things follow from that: while you hold an Owlet the wild Owl does not visit at night and cannot be caught in a trap, and while you hold an Eyas there is no wild Hawk in the clearings. Having a companion first already worked (a bird's nest gives no Eyas or Owlet while you have that bird) and is unchanged. **This version needs CSFF Mod Framework 2.29.2 or newer.**
- Technical: `Animals/Hawk.json` and `Animals/Owl.json` add `Spawn.AlsoSuppressWhileCardsOnBoard` (`fc_eyas`, `fc_owlet`) beside `Spawn.SuppressWhileCardOnBoard`, the framework 2.29.2 key. The young bird becomes the companion in one action and a retired tick with either card on the board zeroes the 288-tick return timer, so the hand-over does not bring the wild bird back. Gate: `Development_Tools/Tests/Sirus23-YoungBirdSuppressor.Tests.ps1` (every card that grows into a suppressor card by itself must be in that manifest's list; derived from the JSON). In-game check: tracker row T2.2205.

### Changed

- **Now requires CSFF Mod Framework 2.29.2 or later (was 2.29.0).** The Recall Whistle's result line and the nightly check on unpenned sheep use framework code added after 2.29.0, and the one-hawk and one-owl fix uses a 2.29.2 manifest key. Update the framework together with this mod.

## [1.22.13] - 2026-11-08

### Added

- **Wild sheep and rams now roam like the base game's wild animals.** Chiwei asked for sheep that can be hunted or caught in traps the way base-game animals are. A Wild Sheep wanders the oak clearings, Flower Glade and Pine Meadows, and a Wild Ram the pine clearings and hills, day and night, leaving tracks your Tracking skill helps you find. Approach one to hunt it: it only ever tries to run and never attacks. A baited Pit Trap catches one alive, as the same Wild Sheep or Wild Ram card as before, which you can still tame with Fresh Meadowgrass or slaughter. A baited Log Trap kills it. A sheep killed in a hunt or a log trap leaves a Wild Sheep or Wild Ram Carcass that butchers with a knife for the same meat, fat, hide, bones and offal as slaughtering a live one. While a caught wild sheep is on your board no second one roams; about a week after it is tamed, slaughtered or left on another map, or a week after a kill, a new one comes back. Wild sheep no longer appear out of nowhere on your board. A save holding a wild sheep or ram card keeps it, with Tame and Slaughter. The week, the fight values and the track odds are first guesses.
- Technical: `Animals/WildSheep.json` and `Animals/WildMaleSheep.json` are framework-generated agents (species `sirus_wild_sheep` and `sirus_wild_ram`) with the trap stamp of the base game's Agent_Doe and Agent_Boar1 (Wariness 15, Pit Trap and Log Trap 0, Snare and Deadfall immune). The pit trap's live catch card is also `Spawn.SuppressWhileCardOnBoard`, because a trapped agent is retired through exists 0 and only the suppressed-respawn path restores it. The fight is a generated Passive encounter on the doe's body template with no Aggression. New cards `sh_wild_sheep_carcass` and `sh_wild_male_sheep_carcass` (Butcher copies each live card's Slaughter yield; they use the Sheep Remains picture for now). The two spawn triggers stay in place at `SpawnChance` 0, so an older copy of either file left in an install spawns nothing. Gate: `Development_Tools/Tests/Sirus23-WildSheepAnimals.Tests.ps1`. Harness row T2.2143 (load and carcasses); T2.2144 is a person's check of the catch, the hunt and the respawn in play.
- **Food Bowl for your companions.** Chiwei asked for food bowls so pets need not be carried around and fed by hand. Make a Food Bowl from one Clay Bowl (Farming > Animal Husbandry, shown once you have a Clay Bowl), Place it, and put meat, bird meat, fish or bones in its three slots. A Wolf, Fox, Owl or Hawk Companion in that place that drops below half Hunger eats one piece from it on its own, with the usual small Morale lift. Pick Up sets any food in it down. It feeds companions only where you are: the game does not run a companion's upkeep on a map you are not on, so a companion left at camp does not eat from the bowl while you are away, and eats from it once you are back if it is below half. The Wolf Pup, Owlet and Eyas are still raised by hand, and the Ferret and Truffle Hog keep their own hand-fed Hunger bar. The half is a first guess.
- Technical: `fc_food_bowl` (placed, its InventoryFilter is exactly the framework's VanillaIds AnimalFoods, the set the companions already auto-eat), `fc_food_bowl_portable` and `sh_bp_food_bowl`. `Patcher/WolfTickPatch.cs` `TryBowlFeed` runs before the loose-food rule (below 20%) and finds bowls through `GameQuery.CardsInPlayerEnv`, never a bare AllCards scan. Gates: `Development_Tools/Tests/Sirus23-CompanionFoodBowl.Tests.ps1` and `AllCards-EnvScoping.Tests.ps1` (FindBowlsInPlayerEnv). Harness row T2.2142.
- **The Hunting Hawk and the other companions now keep each other company both ways.** The Hawk's Morale already fell a quarter more slowly beside a Wolf or Fox Companion. It now does beside an Owl Companion too, and the Wolf, Fox or Owl Companion's Morale falls the same way beside the Hawk. With more than one of them on the board at once, only the highest-priority one (Wolf, else Fox, else Owl) counts on each side, so it never stacks three ways. The size of the bonus is a first guess, matching what the Hawk already got.
- Technical: `WolfCompanion.json`, `FoxCompanion.json` and `OwlCompanion.json` each gain a `Companionship (fc_hawk_companion)` `PassiveEffects` entry (`ConsumableChargesModifier` 0.05, mirroring `HawkCompanion.json`'s own three entries, the third of which, the Owl entry, is new in this version). Each card's new entry excludes the other two ground companions in `RequiredCardsNOTOnBoardWarpData` - every card already has its own wolf>fox>owl single-bonus ladder among its pre-existing Companionship effects, so the hawk entry (lowest priority on every card) has to exclude both of a card's own higher-priority companions or it double-stacks with whichever is also present. Gate: `Development_Tools/Tests/Sirus23-Balance.Tests.ps1` (`Get-HawkReciprocityDefects`, watched red on the pre-change files then green; its expectation table and fixture are kept in sync with the shipped exclusion lists). Tracker row T2.2200 (person check, pending).

### Changed

- Technical: `Patcher/RecallWhistlePatch.cs`'s `Notify` now calls the framework's `Api.Localized.Text` instead of its own typed `LocalizationManager.GetText` call (fleet plan section 10, W0.10 row 5). Same current-language-with-English-fallback semantics. Gate: `Development_Tools/Tests/Framework-Localized.Tests.ps1`.
- Technical: `Patcher/WolfTickPatch.cs`'s auto-drink now reads and spends a container's liquid through the framework's `CardUtil.GetLiquidQuantity`/`ModifyLiquid` instead of its own raw-reflection copy of the same pattern (fleet plan section 10, W0.10 row 8). A drunk-from container's liquid card is no longer left behind at quantity 0, same fix as CMC's cat; the wolf's own `tag_WaterAny` gate was already correct and is unchanged. Gate: `Development_Tools/Tests/Framework-LiquidQuantity.Tests.ps1`.

### Fixed

- Technical: `Patcher/CompanionStayPatch.cs` warns once and stops retrying if a game update renames `EnvID.EnvCard`, as it already did for `NextEnvironment`, instead of folding that miss into a per-transition Info line; `Patcher/RecallWhistlePatch.cs`'s result-line catch logs the full exception like every other catch in the module. The owl's three per-transition destination lines move to LogDebug: they were held at Info as a travel tracer for the `river-bridge-east-click-noop` retro, which graduated 2026-10-12. Found by the 69th fleet review (`companions` module code-quality and mod-report).
- **The Fox Companion's card says what neglect really does.** It said a fox left hungry or thirsty would wander off. It does not: it loses Health and, at 0, dies and leaves its body, as its own "Fox Has Died" message says. The card now reads "Keep it fed and watered, or it will weaken and die", in English and Chinese.
- Technical: the wolf's "Give Bone Treat" interaction uses the same text keys as its other interactions (`FC_WolfCompanion_CI5_ActionName` and `_ActionDescription`, renamed in both CSVs; the text is unchanged) and carries the empty `ActionSounds` fields its siblings carry. `Patcher/WolfTickPatch.cs` now logs one warning when a dead wolf, a companion leaving at 0 Morale, or food a companion ate from the board cannot be removed (causes `wolf-death-remove`, `depart-remove`, `feed-remove`), as the Food Bowl path already did, instead of failing silently.
- **Hovering a bowl over a Lactating Sheep no longer throws an error with WikiMod installed.** With WikiMod, dragging a Clay Bowl over the ewe to Milk her logged a WikiMod error and the tooltip left out what milking does to her. Milking works as before: 150 Sheep Milk into the bowl, and 2.5 of her milk used, and only while she is at least half full.
- Technical: the "Milk" CardInteraction (`LactatingSheep.json` CardInteractions[2]) is now ModType 0 on both sides, like all 14 vanilla `CreatedLiquidInGivenCard` actions, and the Usage -2.5 drain moved to `Patcher/SheepMilkPatch.cs` (an `ActionRouter` AfterWrapped handler, ACT's `TeaStationPatch` `DrainWaterCharge` shape). WikiMod 3.5.4's drag tooltip (`InGameCardBaseMod.ApplyDetailedTooltip`) swaps the receiving card for `instance.ContainedLiquid` when the action can give liquid to the dragged bowl; the sheep holds none, so `TooltipFormatter.FormatCardStateChange` read `card.CardModel` on null for any non-zero change. Gate: `Development_Tools/Tests/Mods-LiquidFillModType.Tests.ps1` (the Sirus23 pin is gone).
- **A Lactating Sheep milked dry becomes a Tame Sheep again.** Her card always meant to, but never did: a ewe milked to empty stayed a Lactating Sheep. Now the milking that empties her turns her back into a Tame Sheep that keeps her Nourishment, Wool and Manure progress and can be bred again. Milk keeps coming while you milk, so "empty" means less than 0.05 left after the milking, a first guess.
- Technical: `LactatingSheep.json` `UsageDurability.OnZero` was ModType 1 (DurabilityChanges), which ignores its `TransformIntoWarpData` `sh_tame_sheep`; it is now ModType 2 (Transform, `.decomp/CardModifications.cs`), keeping `TransferSpoilage`. The Milk drain is a direct field write, which never fires OnZero, so `Patcher/SheepMilkPatch.cs` does the swap itself with `CardUtil.TransformCardInPlace` when a milking leaves Usage below `DryOffMargin` (0.05), then sets Pregnancy (SpecialDurability4) to 0, a Tame Sheep's own start. The in-place swap keeps Wool and Poop where the game's Transform would reset them to a Tame Sheep's defaults (a full fleece). Gate: `Development_Tools/Tests/Mods-LiquidFillModType.Tests.ps1`.
- **The wolf, owl and hawk now take their treats.** Dragging Bones onto your Wolf Companion always fed it instead of giving it the treat, and Dried Meat or Dried Bird Meat did the same to the Owl and Hawk Companions: the feeding action took those cards first, so Give Treat never ran. Bones are now only the wolf's treat, and Dried Meat and Dried Bird Meat only the owl's and hawk's, the way dried berries already were for the fox. A treat fills less Hunger than a meal and lifts Morale more. Bird bones still feed the wolf, and companions still eat Bones and dried meat on their own from the board or a Food Bowl.
- Technical: removed Bones (`674b640f46671f1418af4559b259b442`) from `WolfCompanion.json` CardInteractions[0] "Feed Wolf", and MeatDried (`f4be79e87ba98db41a9c9e31bb76c33d`) and BirdMeatDried (`1e3f5517c9203e74b9c76a7bae1a3920`) from "Feed Owl" and "Feed Hawk"; each was also the only trigger of the card's later "Give Treat", and two ungated drag actions that accept one card fire only the first (wolf module audit W1; the owl and hawk had the same collision). Gate: `Development_Tools/Tests/Sirus23-WolfCare.Tests.ps1` (no card in the mod accepts one given card in two ungated drag actions).
- **A thirsty wolf now loses Health, like the fox, owl and hawk.** The card says to keep the wolf fed, watered and happy, but only Hunger ever hurt it: a wolf could go without water forever. Its Health now falls 2 points every 15 minutes while its Thirst is empty, on top of the 2 it loses while its Hunger is below a tenth, the same numbers as the fox, and it does not mend while it is that thirsty. A wolf whose Health reaches zero dies and leaves a body, as it does from hunger. It still drinks on its own from water on the board below 20% Thirst.
- Technical: the wolf's Health tick moved into `Patcher/WolfHealthRule.cs` (host-free), which adds the fox's "Parched Health Drain" (Thirst ratio at or below 0.05, -2 per tick) to the existing hunger drain and mend; `WolfTickPatch.TryManageHealth` now reads Thirst (`UsageDurability`). `WolfTickPatch` also logs one warning per cause when a companion stat cannot be read (the NaN branch of `TryGetStat`, which silently stopped every upkeep rule) or written (the fresh-spawn fill, Health, Morale, Hunger and Thirst writes, and the water taken from a container) (wolf module audit W2, W3, W4). Gate: `Development_Tools/Tests/Sirus23-WolfCare.Tests.ps1`.

## [1.22.12] - 2026-10-30

### Changed

- **Actions that were silent now make a sound.** Chiwei raised that smithing made no sound. The cause was 40 sound references in this mod naming sounds the game does not have (`Wood`, `Fiber`, `Metal`), so those actions and newly made cards played nothing. Each now names a base-game sound: wooden things use the wood sound, fibre and woven things the grass sound, and metal things the metal sound. Which sound goes with which action is a matter of taste and can be tuned.
- Technical: every name in a `*SoundsWarpData` list is now a base-game AudioClip, remapped by `Development_Tools/SpriteCheck/remap_sound_names.py` from one table (fleet plan 4.1, Prompt 12; finding `Documentation/Research/Fleet/APE_Port/W0.1_missing_audio.md`). The table is a taste call and tunable. `Development_Tools/Tests/Mods-SoundNamesAreClips.Tests.ps1` fails on any name that is not a clip.
- **Needs CSFF Mod Framework 2.29.0 or later for the one-time Comfort reset.** The reset that clears the Comfort older Lanolin Salves wrote permanently into a save now runs in the framework, from a short list this mod ships, instead of this mod's own code. It still runs once per save, as the save loads, and a save that already had it does not get it again. It now also writes Comfort the way the game does, so Comfort's statuses update with it, and it marks the save done only after the reset is confirmed: if it cannot run at the load it tries again on each tick instead of waiting for the next load. On an older framework it does not run.
- Technical: `Patcher/ComfortFixupPatch.cs` and its `Plugin.cs` registration are deleted; the reset is a `StatResets.json` row (stat Comfort `be10ed6d196f5d043b7a819f9f1fd1ff`, latch `sh_stat_comfort_fixup_done`, target `default`, `When` `RunStart`, log tag `ComfortFixup` with the same reset line), read by the framework's `Injection/StatResetsService.cs` (fleet plan 6.7, Prompt 26, `Documentation/Research/Fleet/APE_Port/W0.10_redundant_code.md` row 7 and its As built section). From Community Mod Chest's copy it takes the write through `StatAccess.Modify` checked before the latch, the per-tick retry and one warning per cause after 8 failures (the old copy warned on every failed load). `Sirus23_Mod_Collection.csproj` ships the file; `Modules.json` moves it into the textiles module. The build compiles against the shared `HerbsAndFungi/lib/CSFFModFramework.dll` and calls no 2.29.0 member, so the requirement is the data file, not the DLL. Gate: `Development_Tools/Tests/Framework-StatResets.Tests.ps1` pins the row's order and line.

## [1.22.11] - 2026-10-23

### Fixed

- **Behind the scenes:** wild-animal taming, the sheep pen's night roll and Tend Flock each leave one warning in the log if a game update stops them reading the game's NPC or card lists or a sheep's Nourishment, instead of failing silently.

## [1.22.10] - 2026-10-22

### Fixed

- **The Ferret says what it eats.** Its card and the Feed Ferret action said raw meat; it eats Meat or Bird Meat, raw, cooked, boiled or dried, and now says so in English and Chinese.

## [1.22.9] - 2026-10-20

### Fixed

- **Mouse raids no longer stop completely while the owl is on your board.** Near the top of the hidden raid timer the owl's half-speed cut kept halving the last small gap, so the timer crept toward its trigger point without ever reaching it and no raid could roll while the owl stayed (measured in the game). The owl now lets the timer reach the top, so raids still come with the owl present, about half as often, as 1.22.8 intended.
- **Picking up a stocked Sheep Feeder no longer deletes the feed inside it.** The grass, hay and other feed now spill onto the board when you pack the feeder up, the same as the Sheep Pen already did with its sheep.
- **Spoiled dairy, dishes, treats and carcasses now turn into Rotten Remains instead of vanishing.** When the spoilage bar fills, 25 Sirus23 foods (butter, cream, buttermilk, yogurt, whey, ricotta, smoked and aged cheese, the dairy dishes, Warm Milk, Bone Treat, Owl Treat, Berry Mix, and the Hawk and Owl carcasses) leave Rotten Remains for the compost bin, like base-game food.
- **Napping and sleeping on the Felt Bedroll now count as sleep.** Both actions carried a broken tag, so effects and objectives that look for a sleep action skipped them. They carry the base-game sleep tag now.
- **Plough the Field no longer adds two empty action tags to the game.** The Ox Plough action carried two invalid tag names; they are removed and the action works as before.
- **Pack Bond retries if granting it fails.** Bonding with the wolf now grants Pack Bond through the framework, which undoes a half-finished grant so the next Bond tries again, instead of leaving the perk listed without its +5 Tracking. Pack Bond now needs CSFF Mod Framework 2.28.0; on an older framework the Bond logs a warning saying so and grants nothing.
- **Tend Flock can no longer make wool twice from one fleece.** It now empties a sheep's Wool bar before handing over the wool, and if the bar cannot be emptied that sheep is left unsheared (no wool) instead of being sheared again on every press. That failure, and a feed card spent without filling a sheep's Nourishment, now show as a warning in the log, once each per session. The owl's cave and building checks also warn once in the log if they ever start failing after a game update (the owl would then follow into caves), where before they logged nothing a player could see.
- **Tend Flock says it feeds the flock too.** The plain Tend Flock button now reads "Feeds and shears", as the wolf version and the README already did.
- **Wool Tunic Blueprint names the real recipe** (woven cloth and twine, not a wool blanket), and the Shears, Butter Churn, Cheese Cloth, Sheep Feeder and Woven Cloth blueprints carry "Blueprint" in their names like the rest. The Shears Blueprint's requirement now reads "Metal Nugget": any metal nugget unlocks and builds it, not only iron.
- **Chinese:** the unlock requirement on 16 sheep, felt and wool blueprints and the Churn Butter action description are now translated; they showed in English before. The five renamed blueprints have Chinese names that say blueprint (图纸).

---

## [1.22.8] - 2026-10-19

### Added

- **The fox helps you forage.** While your Fox Companion follows you, your Foraging Aid rises by 4, the stat base-game coats raise by 8.4, so a forage turns up a little more. Tell the fox to Stay Here and the bonus stops; a fox you leave staying on another map gives nothing there. Retrieve Partridge and Scout Ahead are unchanged. **The 4 is a first guess and tunable, not a balanced result.**
- **The owl keeps the mice down.** While your Owl Companion is on the board you are standing on (following you at night, or told to Stay Here at the camp you are in), base-game mouse raids on your food come about half as often: the hidden raid timer climbs at half speed, so a raid still comes, just rarer. An owl left on another map, or roosting in a cave by day, does nothing for you. Night Watch is unchanged. **The half is a first guess and tunable, not a balanced result.**
- **Lanolin waterproofs felt and wool.** Drag Lanolin onto a Felt Hat, Felt Mittens, Felt Vest, Felt Boots, Wool Socks or Wool Tunic and choose **Work in Lanolin** (15 minutes; the Lanolin is used up). The piece shows a full Waterproofing bar that empties over about three days, and while you wear it you get +0.28 Rain Protection, at full strength until the bar is down to its last fifth, then fading to nothing. The game rounds Rain Protection to whole steps, so one treated piece alone does nothing; two or more worn together give Minor Protection, the same as a coat, and even a full treated set never does better than a coat (with a coat on top it reaches Medium). Treat it again to refill the bar. Base-game clothing and the Lanolin Salve are unchanged. **The 0.28, the three days and the fade point are first guesses and tunable, not a balanced result; not yet tried in the game.**

---

## [1.22.7] - 2026-10-15

### Changed

- **The wolf now herds your flock as well as guarding it.** With your Wolf Companion in the same location, unpenned sheep wander off at 1% a night instead of 4% (the predator chance was already 1%). It stacks with the Sheep Bell by multiplying: wolf and bell together give 0.5%. The same applies to a flock you left behind with a wolf on Stay Here. The 1% is a first guess.
- **Tend Flock is faster with the wolf.** With the Wolf Companion in your location the Sheep Feeder shows **Tend Flock with the Wolf** for 1 time unit instead of 2, and the normal Tend Flock button is hidden; without the wolf nothing changes. Both do the same work. The 1 unit is a first guess.

### Fixed

- **A Wool Blanket, Feather Pillow or Felt Rug left on another map no longer keeps working.** Measured in the game: a blanket and a pillow left on the starting map, and a rug left in the Village, still counted after you travelled away, so their +10 Body Temperature or +10 Sanctuary followed you. They now count only on the map you are standing on. Carried in your pack they behave as before.

---

## [1.22.6] - 2026-10-15

A balance pass to sit beside the base game instead of steamrolling it. Ships with CSFF Mod Framework 2.28.0 or later.

### Fixed

- Taming a wild sheep or ram now fails 70% of the time (**Not yet**), as the balance pass intended; the miss never happened before, so every attempt tamed.
- **The wolf, fox and owl no longer cancel fights you start.** Their guards stopped fights with no animal on the board, which were the fights you chose (Follow the Tracks, Corner the Boar) and the scripted Flintclaw fight, and never reached a real predator attack. Now they turn away a wild bear, wolf, wolf pack or boar that comes to attack: the wolf 40% of the time, the fox and owl 15%. Follow the Tracks is no longer hidden while the wolf is with you.
- **Night Watch and Guard Camp no longer put you to sleep.** They wrote the game's asleep clock. Night Watch now eases Stress by 10, once a night.
- **Felt and wool clothing warms you.** It raised Cold Resistance, which gave no warmth and could cost you Frost Blessed. Each piece now adds warmth like base-game clothing: Hat, Mittens and Boots +2, Vest and Wool Tunic +4, Wool Socks +1, set bonus +1.
- **Foods no longer start out looking spoiled.** Berry Mix, Bone Treat, Owl Treat, Berry Yogurt, Buttermilk Hardtack, Ricotta Rye Round, Salted Butter, Smoked Cheese, Soured Turnroot and the owl and hawk carcasses started with a full spoilage bar that never finished. They start fresh and now spoil when the bar fills. Cards already in a save keep their bar.
- **Fetched and slaughtered meat has real quality.** Meat from Flush Prey, Scout Ahead, a slaughtered sheep and Sheep Remains came out at Quality 0 with no cut.

### Changed

- **Companion perks cost like the base game's:** Wolf Friend 30 Suns, Fox and Owl Friend 15. Start with Sheep 15 Suns, Shepherd's Start 1 Moon and 10 Suns. Characters already made keep their companions.
- **Fetches are chances, not certainties.** Flush Prey 30%, Scout Ahead 40% (one Meat), Retrieve Partridge 35%, Retrieve Mouse 50%. Each costs the companion 48 Hunger and 30 Morale and can be done once a day per companion.
- **Tracking grows slower:** Track Scents, Flush Prey and Scout Ahead give +1 Tracking; Pack Bond gives +5.
- **Lambs grow up over time.** Feeding a lamb brings it about five days closer to adult instead of making it one at once.
- **Lanolin Salve** gives +15 Comfort for about a day instead of for good. The Comfort older salves left in a save is cleared once, the first time the save loads in 1.22.6.
- **Wool Blanket, Felt Bedroll, Feather Pillow and Felt Rug no longer stack.** The bedroll warms you only while you nap or sleep on it. Any number of Wool Blankets give +10 Body Temperature once. The pillow and rug give +10 Sanctuary once, instead of +10 Comfort each.
- **Wild sheep** turn up a third as often, and feeding one is a 30% chance to tame it.
- **An underfed sheep** (below a quarter Nourishment) grows no wool and gives no milk.
- **Ox Cart** carries 6000 (was 8000), still slows you a little with a Bull, and takes 24 hours to research.
- **Research takes longer** for felt and wool clothing, the bedroll, rug and blanket, the Sheep Pen, Sheep Feeder, Cheese Cloth and Wolf Den (24 hours); Felted Wool, Wool Yarn and Woven Cloth take 6 hours.
- **Sheep Pen** is built in two stages and needs 4 Long Sticks as well.
- **Woven Cloth** needs a Weighted Loom on the board.
- **Dairy dishes** spoil (the flatbread in about five days, Buttered Roots and Creamy Mash in about two, Clarified Butter in about a month) and are worth more: each is a little more filling than its two parts. Aged Sheep Cheese keeps about a month.
- **Slaughter gives more meat:** sheep 8, ram and lactating sheep 10, lamb 3.

## [1.22.5] - 2026-10-14

### Fixed

- **Card pictures sit where they belong again.** In the previous update every item picture was stretched to fill its whole card, sitting high with the name banner over it. The pictures are back in the game's own framing: centred, low on the card, with space above, like the vanilla cards beside them. Thanks to CHIWEI for the report.

## [1.22.4] - 2026-10-14

### Fixed

- **Spoilage shows the bacteria icon** on 11 foods, treats and carcasses that showed the hourglass, as vanilla food does.

## [1.22.3] - 2026-10-14

### Added

- **The animals breathe:** the wild owl and hawk, the wolf, fox, owl and hawk companions, the eyas, owlet and wolf pup, the ferret, the truffle hog and every sheep and lamb. Needs CSFF Mod Framework 2.28.3.

## [1.22.2] - 2026-10-13

### Fixed

- **The Fox, Owl and Wolf Friend perks now give the companion as a starting item, not as equipment.** A companion cannot be worn, so the game dropped it on the ground and still logged an equip. Nothing changes in play: the companion starts beside you as before.

## [1.22.1] - 2026-10-12

### Fixed

- **The fox's travel bonus works.** The "Fox Scouting" status that shortens a journey never took hold. A following fox now shortens each leg, and a fox told to Stay Here no longer shortens the leg you set off on.
- **Feeding a full sheep says "This sheep is not hungry"**, not "Not enough wool to shear". The Feed and Shear refusals have their own English and Chinese text.

### Changed

- **New pictures for the Snared Owl and the Bone Treat, and a cleaner Ram.** The snared owl lies still with its wings bound, the bone treat has its dried meat wound round the bone, and the white left beside the ram's ears is gone.

## [1.22.0] - 2026-09-28

The Working Farmstead: the bull ploughs, the flock fertilises, wool yarn goes onto the loom, and the flock grows faster. Most of this is not yet confirmed in a running game, and every number is a first guess.

### Added

- **Ox Plough.** 4 Planks and 2 Rope (Farming > Agriculture), researchable once a Bull has been on your board. Drag it onto a Fallow or Tilled Field with a Bull on the board to Plough the Field: tilled like the hoe does, in half an hour, and the Bull gets hungrier. It lasts 50 fields.
- **Ox Cart.** 8 Planks and 4 Rope (Survival > Support). Held in the hand it carries 8000 against the Travois's 4000 and wears down as it is hauled; drag a Plank onto it to repair it. The Travois's travel penalty is lifted while a Bull is on the board.
- **Hunting Hawk.** A wild daytime Hawk can be tamed with a mouse, squirrel or Partridge Carcass. In spring an Eyas can be found at bird's nests. The Hawk Companion's Send Hawk Hunting brings back a Hare Carcass or Partridge Carcass about 45 hunts in 100, half the wolf's rate. It borrows the owl's pictures for now.
- **Ferret.** A small tame animal for your pack, fed raw meat scraps. While it is fed, it adds 20 points to a Snare's chance of catching a hare and 10 to a Log Trap's. The animal trader sometimes stocks one on spring and autumn visits.
- **Truffle Hog (with Herbs and Fungi).** Drag Edible Acorns onto a Piglet at 95% Trust or more for Train to Root. A carried, fed hog improves truffle digging. Without Herbs and Fungi nothing shows.
- **Recall Whistle.** Cut from one Bone Pieces (Farming > Animal Husbandry). Blow the Whistle brings every Wolf, Fox, Owl or Hawk Companion left in another place onto your board with its stats as they were. The owl answers only at night and only outdoors.
- **Owlets.** About one nest climb in twenty finds an Owlet that grows into the Owl Companion. The Owl Companion now roosts in the nearest cave by day and returns to you at night (20:00 to 06:00). You can pick through the Wild Owl's tracks for Feathers and a bone.
- **Tame the wild wolf.** Offer the lone wild wolf meat, fresh or dried, for a Wolf Companion with full Hunger, Thirst and Morale.
- **Wolf Pup.** Offer meat to a wolf pack for a Wolf Pup that grows into a Wolf Companion in about forty days. Only one wolf or pup can follow you at a time.
- **Wolf Den and Owl Perch.** Camp structures under Farming > Animal Husbandry. While the wolf shares a place with its den, or the owl with its perch, its Hunger and Morale drain a quarter more slowly. Each den or perch applies its own slowdown, so build one per companion.
- **Fox and Owl Health, with Treat Wounds.** Both now have a Health bar (480) that falls only while Hunger or Thirst is empty. Drag a healing remedy onto a companion for Treat Wounds (+192 Health). An empty Hunger bar no longer kills a fox or sends an owl away at once: it starts the Health drain instead. The wolf is unchanged.
- **Companions keep each other company, and the fox scouts.** Companions sharing a place lose Morale a quarter more slowly. A following fox shortens each travel leg by 15 minutes.
- **Well-fed flock.** Sheep and rams have a Nourishment bar. Drag grass, hay or herbivore feed onto one to Feed it. Tend Flock tops up every sheep below two thirds before shearing, and falls back to base-game Dry Fodder when the feeder is empty. A well-fed sheep regrows wool and milk 50% faster; an unfed one never starves.
- **Seasons on the flock.** Wool regrows 25% faster in spring. In winter milk comes 25% slower and Nourishment drains twice as fast, unless the sheep is in a Sheep Pen.
- **Sheep manure, twin lambs, shearing rams.** Sheep and rams drop Manure about every four days for the compost bin. 15% of births are twins. Rams grow a fleece and can be sheared by hand or by Tend Flock for 2 Wool and a 25% chance of Lanolin. Rams from older saves load with a full fleece.
- **Wash Wool.** Wash a Wool with a filled water container and Washed Wool spins into two Wool Yarn.
- **Herb flavours in dairy.** Stir wild garlic, wood sorrel, clover, nettle leaf, frostleaf or juniper berries into Sheep Cheese and Butter. With Herbs and Fungi, ground yarrow or dried chamomile can replace Frostleaf Powder in the Lanolin Salve.
- **Buy a Tame Sheep and a Ram from the animal trader.** The Green Glade trader can bring each on spring and autumn visits, on its own 50% roll, so you can start a breeding pair without a sheep perk.
- **A sheep slaughtered in full fleece gives a fleece-on pelt.** At half Wool or more you get the base game's Fresh Fur instead of Fresh Hide, sized like a small fur. A Tame Sheep in full fleece no longer also drops loose Wool, so shear her first.
- **Sheep butter works like base-game butter.** All three sheep butters can be added to Raw Minced Meat, Blood Curd or raw fish for the raw fillings, and melted in a Clay Bowl, Clay Cauldron or Cooking Pot that already holds melted butter.
- **Felt clothing can be dyed.** Put a Felt Hat, Mittens, Vest or Boots into a Clay Basin, Rain Cistern or Tanning Pit holding dye. The piece is renamed for its colour and gains a Colour Intensity bar that fades over a couple of days. Warmth is unchanged.
- **Felt Rug and felt set bonus.** 3 Felted Wool make a Felt Rug (+10 Comfort). Wearing three or more felt pieces adds +4 Cold Resistance once.
- **Lanolin stands in for Fat in six base-game recipes:** the Healing, Pine, Soothing and Bug Repellent Salves, the Candle and the Soap. Needs CSFF Mod Framework 2.28.0 or later; on an older framework those recipes take Fat only.
- **Sheep Pen fence.** A placed pen's fence wears down over about twenty days. At zero the sheep stay inside but are at risk each night like loose sheep. Drag a Plank onto the pen to Mend the Fence and restore half the bar.
- **Sheep Bell.** 1 Metal Nugget and 1 Rope. Unpenned sheep in the same place are half as likely to wander off overnight.
- **Predators leave tracks and sometimes an orphan lamb.** A predator kill leaves Predator Tracks; Follow the Tracks starts the base game's wolf fight. A Fox or Owl Companion scares the predator off about one time in three, and the button is hidden with a Wolf Companion on the board. Half the time a taken Lactating Sheep's lamb is left beside the remains (full Growth bar needs framework 2.28.0 or later).
- **Harsh Wilds raids endanger the flock.** After you see a black bear or eagle raid, unpenned sheep in that place face double the predator chance that night and the next. The lynx is left out.
- **The base game's Enclosure counts as a pen,** and **a flock you walk away from is still at risk:** loose sheep left behind roll each night to wander off or be taken. A Wolf Companion told to Stay Here guards them, a Sheep Bell halves the wandering, and the Enclosure keeps them safe. A loss while you are away leaves no remains, tracks or lamb, and the log names each one.

### Changed

- **Card art in the vanilla form.** 62 card pictures are cropped to the subject and saved as small images, so each item fills its card like a vanilla item and the pictures take about a sixth of the space.
- **New or cleaner pictures** for Sheep Milk (the base game's clay bowl filled with milk), the Wild Ewe and Ram (no painted rock or collar), and the Owl Perch, Sheep Pen and Wolf Den.
- **Felt Bedroll: you can sleep on it.** It has the base-game Bedroll's Nap (4 hours) and Sleep (8 hours), as its card always claimed.
- **Companions drink only water.** They used to drink from any listed container, so with other mods they could empty a pickle vat of brine or a kettle of tea. Now only a container that holds water counts, from any mod, and Give Water is offered only for one.
- **Yarn is now Wool Yarn, and works on any loom.** Any base-game loom recipe that takes yarn also takes Wool Yarn, and the cloth comes out at base quality.
- **Sheep cheese has flavours.** Sheep Cheese carries the Firm Cheese Wedge's flavours, and Aged and Smoked Cheese the Aged Cheese Wedge's (Smoked adds Smokey). The seven dairy dishes keep the flavours of the food they were made from. Cheese already in a save keeps none.
- **Text catches up with the game.** The Owl card, the Owl Friend perk and the mod description say the owl roosts in a cave by day. The Lanolin Salve says it does not spoil. The README says a worn Sheep Pen still shelters sheep from the winter hunger.

### Fixed

- **The Wool Yarn blueprint could never be researched.** It now unlocks once a Wool is on the board.
- **A Lactating Sheep in a clearing or grove made milk about a hundred times too fast.** The base game's grazing bonus no longer reaches sheep.
- **A tamed wild fox or wolf was never retired from the world,** so its den could not spawn a replacement. It is now.
- **A tamed companion or pup could appear in the next place over.** A new card that lands away from you is now moved to your side.
- **A ewe that gave birth stayed a plain Tame Sheep.** She now becomes a Lactating Sheep, and the ram-nearby and pregnancy effects use the sheep's own conditions.
- **A second Wolf Den or Owl Perch does add comfort.** The old note that it adds nothing was wrong.
- **Piles of felt garments can be spread out,** so a dyed piece can be picked from a pile holding a plain one.
- **A sheep's birth said "Cow has given birth!".** It now says "Sheep has given birth!", and the bar reads "Pregnancy".
- **Butchering Sheep Remains gave a Fresh Skin no leather recipe would take.** It now matches the skin from butchering a sheep directly. Reported by Chiwei.
- **The owl's attack no longer cancels what you are doing.** With framework 2.28.0 or later it waits until your current action finishes. Reported by Chiwei.
- **Pack Bond applies the moment the wolf bond forms,** not after the next reload.
- **Shears worn down to 0 Durability kept shearing forever.** They now last 50 uses and break with a "Shears Worn Out" notice.
- **Salted Butter and Clarified Butter could not go into dough.** Both now take the same three Add actions as fresh butter, including in existing saves.
- **22 blueprints appeared without the item they say they need.** The Ox Cart, for one, was researchable with no Bull ever on the board. They now wait for their "Requires:" item. A blueprint already unlocked in a save stays unlocked.
- **The Wolf Companion's Health bar has a name.** It reads "Health" like the others.
- The README's game version reads EA 0.68.
- Internal: the owl's roost check is lighter and clears a stale dusk return on load, and a failed move of a tamed animal out of the world is now logged. No change in play.

---

## [1.21.7] - 2026-09-23

### Fixed

- **Sheep butter's own recipes work: Butter the Roots, Salt the Butter and Clarify.** Dragging sheep butter onto roasted cattail roots, salting it or clarifying it did nothing, because the butter lost its own actions on every load. It now keeps them and still adds the base game's, so it goes into stews and dishes as before.

---

## [1.21.6] - 2026-09-22

### Fixed

- **Cheese Cloth, Felt Mittens and the Ram were see-through in places.** Cutting the 1.21.5 art off
  its paper backing leaked through a gap in each picture's ink outline and ate away the pale parts
  inside it, so the board showed through the middle of the cloth, down the face of both mittens, and
  across the ram's shoulder. All three are solid again, with their painted weave, felt and fleece
  intact, and the gaps that are meant to be see-through (the shears' handles, the curl of the ram's
  horn, between a sheep's legs) are untouched.

---

## [1.21.5] - 2026-09-18

### Changed

- **New art for the dairy and wool cards and the sheep.** Cream, Curdled Milk, Wool, Yarn, Felted
  Wool, Woven Cloth, Wool Blanket and Wool Tunic have new paintings that show what each one is: a
  squat pot of cream with a drip from its pinched lip, white curds floating in pale whey, crimped
  wool locks, a two-ply ball of yarn, felt folded once, a blanket with two russet stripes and a
  fringe. Whey and Lanolin were borrowing the game's Old Milk and Fat pictures and now have their
  own. The Lamb, Ram, Tame Sheep and Lactating Sheep were painted standing in a meadow, unlike
  every other card; they are now the same animals on a plain card, and the Lactating Sheep, whose
  picture was an exact copy of the Tame Sheep's, now shows its udder. The Owl Carcass is now a dead
  owl lying on its side. The Cheese Cloth blueprint was still showing the old Woven Cloth picture
  and now shows the cheese cloth.

## [1.21.4] - 2026-09-18

### Changed

- **Finished art for fifteen cards that were showing a placeholder.** Ten items were plain white
  cards, as were the blueprints for four of them: Berry Mix, Berry Yogurt, Bone Treat, Buttermilk
  Hardtack, Feather Pillow, Owl Treat, Ricotta Rye Round, Salted Butter, Smoked Cheese and Soured
  Turnroot. Five more borrowed another item's picture: Clarified Butter showed Butter's, Sour Cream,
  Warm Milk and Yogurt all showed Cream's, and Cheese Cloth showed Woven Cloth's. Each now has its
  own illustration. Art only, no gameplay change.

### Fixed

- **Buttermilk showed no picture at all.** Its image pointed at `ClayBowl`, a sprite name the game
  does not have, so the card rendered blank. It now has its own illustration.

- **Felt Mittens sat on a white rectangle.** Its picture still carried the white paper it was
  painted on, where every other card is cut out cleanly; it now matches them. The sixteen new
  pictures above also lose a faint paper texture that was left around their edges, and the
  download is a little smaller for it. Art only, no gameplay change.

## [1.21.3] - 2026-09-17

### Changed

- **Smaller download (now 16.2 MB).** The build script wrote a second, byte-identical copy of every
  card image into `Resource/Texture2D/` alongside `Resource/Picture/`, which nothing ever read, so
  every release archive carried the whole art set twice. The Felt Mittens image had also shipped at
  1696x2528 instead of the 512-wide size the rest of the mod uses. Both fixed; no gameplay change.

- **Every dairy food in this mod now adds Dairy Saturation, the way vanilla milk and cheese do.**
  Eating or drinking a Sirus23 dairy product used to leave that stat untouched, so nothing in the
  game could tell a Sheep Cheese from a Turnroot. This is what lets Community Mod Chest's Lactose
  Intolerant trait react to our dairy the same way it reacts to vanilla's: Sheep Cheese, Aged Sheep
  Cheese and Smoked Cheese add 7.5, Ricotta adds 3.75, Warm Milk, Yogurt and a mug of Sheep Milk add
  4.5, Butter, Salted Butter and Clarified Butter add 18, Cream and Sour Cream add 10.5, Whey adds
  0.75 and Buttermilk adds 2.25, matching vanilla's own cheese, milk and butter amounts. The mixed
  dairy dishes add half of their main dairy ingredient's amount: Berry Yogurt 2.25, Buttered Roots 9,
  Buttermilk Hardtack 1.125, Cheese-Stuffed Flatbread 3.75, Creamy Mash 5.25, Ricotta Rye Round 1.875
  and Soured Turnroot 5.25. Nothing about spoilage, nutrition or trading value changes.

## [1.21.2] - 2026-09-09

### Changed

- **A Wolf Companion now reduces the pen-or-perish predation roll instead of cancelling it.** With
  a wolf on the board, each unpenned sheep or ram rolls at 1% predation per night (6% without a
  wolf); the 4% wandering-off roll is unchanged, and penned sheep stay exempt. Until now the wolf's
  presence skipped the roll entirely, so for anyone playing with the wolf (one of this mod's own
  headline features) the Sheep Pen had no consequence to prevent: playthrough r33 logged five
  nights of "stood guard" with zero losses and the tester recorded "Sheep do not die" (tracker
  T2.101). The nightly log line still says the wolf stood guard and now states the odds it rolled
  at, and a loss under guard is logged as such. Both percentages remain balance placeholders, not
  final-tuned values. NOT yet confirmed in-game: the SheepRemains drop on a predator kill is still
  untested and needs a night without a wolf.

## [1.21.1] - 2026-09-09

### Changed

- **Wild fox tame now accepts fresh berries.** The "Attempt to Tame" drag on a wild fox (the
  GameSourceModify patch on vanilla `Agent_Fox1` / `Agent_Fox2`) only accepted DRIED Springberries,
  Bilberries and Juniper Berries. Fresh berries, which a player is far more likely to be holding when
  a fox turns up, were silently refused: a drag the trigger rejects greys the card out with no action
  name, no tooltip and no message. All three fresh berries now work as bait, and the action text says
  "fresh or dried". This is the prime suspect behind the r33 report "vanilla foxes do not respond to
  berry gifts" (tracker T2.99) and is NOT yet verified in-game; T2.99 stays `fail` until a tester
  drags berries onto a wild fox with this version deployed. The second candidate cause (whether the
  patch lands on the fox agent at all) is answered by the `GameSourceModify: [Sirus23 Mod
  Collection] patched Agent_Fox1` line, which needs one launch with `VerboseLogging = true` in the
  framework cfg; that flag is armed but the game had not been run since it was set. The Fox
  Companion's own "Give Treat" bond action is unchanged and still wants dried berries.

## [1.21.0] - 2026-09-07

### Added

- **Salvage the Sheep Remains.** A sheep lost to a predator overnight leaves a `Sheep Remains` card
  that, until now, could only rot away. Dragging any cutting tool onto it now offers **Salvage
  Remains** (3 DTP), returning 2x Wool, 1x Fresh Hide, 2x Raw Meat and 1x Bones. A lost sheep is now
  a partial recovery instead of a dead-end card.
- **Dairy preservation branch.** Every dairy product in the chain used to spoil on the same short
  clock with no way to extend it. Two preservation steps now exist: drag **Salt** onto Butter for
  **Salted Butter** (3x the shelf life of fresh butter), and drag any fire source onto Sheep Cheese
  to **Smoke the Cheese** for **Smoked Cheese** (4x the shelf life of fresh cheese, and the mod's
  highest-value dairy product).
- **Cheese cloth gains a second use.** The cheese cloth only ever participated in the Curdle step.
  Dragging it onto Curdled Milk now offers **Strain Curds** (3 DTP), a fire-free way to press cheese
  by hand. It costs more time than "Press Cheese" and the whey runs off and is lost, so the fire
  route stays the better one when you have a fire.
- **Cooked-dish payoff for the cultured dairy line.** Yogurt, Sour Cream, Ricotta and Buttermilk were
  all eat-raw terminals with no second use. Each now has a drag-onto-vanilla-food dish, matching the
  pattern the 1.17.0 Butter/Cream/Sheep Cheese dishes already use: Yogurt onto Dried Springberries
  for **Berry Yogurt**, Sour Cream onto Boiled Turnroot for **Soured Turnroot**, Ricotta onto a Rye
  Roundbread for a **Ricotta Rye Round**, and Buttermilk onto Wheat Hardtack for **Buttermilk
  Hardtack**. Every one of the mod's 11 dairy products now has a use past the eat button.
- **Feather Pillow** (blueprint under Tailoring > Cloth: 1 Woven Cloth + 12 Feathers + 4 Twine).
  Processing an owl carcass yields 6 Feathers and nothing in the mod consumed them, so they piled up
  with no sink. The pillow is a bedding item granting +10 Comfort while carried.
- **Craftable companion treats.** Three cheap crafted foods, one per companion, each giving twice the
  bond a raw treat does (+300 vs. +150) plus a small Morale gain and Loneliness relief for the player:
  **Bone Treat** (1 Bones + 1 Dried Meat) for the wolf, **Owl Treat** (1 Raw Meat + 1 Salt) for the
  owl, and **Berry Mix** (1 Dried Springberries + 1 Dried Bilberries) for the fox. All three
  blueprints sit under Survival > Cooking. The companions' existing raw-food "Give Treat" actions are
  unchanged; these are an additional, deliberate bonding act rather than a replacement.

### Notes

- **All nutrition, shelf-life, bond and Comfort values in this release are initial balance guesses,
  not tuned numbers.** In particular the treats' +300 bond and the preservation multipliers are
  placeholders chosen to be clearly better than the raw alternative, and no more than that.
- The ten new cards ship with **placeholder white card art**. The JSON already points at the final
  filenames, so real art drops in over the same names with no JSON change.
- None of this release has been verified in a running game; the acceptance checks are filed in
  `.claude/playthrough-test-status.json` (T2.201 through T2.206).

## [1.20.7] - 2026-09-07

### Fixed

- **The wild owl's night attack could never fire.** `Animals/Owl.json` set `Encounter.Aggression.BaseWeight`
  to 600 while `Movement.PlayerAttraction.BaseWeight` is 1e9, and duty selection is winner-take-all
  rather than weighted-random: `InGameNPC.SelectDuty` sorts eligible duties by weight descending and
  expands its random-pick group only while the next weight is EQUAL to the top one. The attack window
  (22-04) sits entirely inside the owl's activity window (20-06), the seek-player duty carries no
  per-day cap, and `MoveDutyAction.CanBePerformed` is unconditionally true for Teleport, so the seek
  duty won every single tick the attack duty was eligible. The attack duty existed, was attached, and
  never once ran. Present since the M5 conversion (framework 2.25.0).
- The weight is now equal to `PlayerAttraction.BaseWeight` (1e9), the same fix the M4 pass applied to
  `Traps.Bait.DutyWeight` for the same reason: seek, bait-raid and attack all tie at the top and the
  owl picks uniformly among them, with `Aggression.MaxPerDay: 1` capping it at one attack per night.
  Those three weights must now be retuned together, and framework 2.25.28's validator enforces it.
- **Player-visible:** a wild owl at night can now actually attack, up to once per night, where before
  it could only be fought by pressing Approach. Not yet playtested (tracker T2.176).

## [1.20.6], 2026-09-06

### Removed

- **`Animals/TestHare.json`**, the undocumented "Test Hare" test species added in v1.20.0 no longer
  ships. It was authored purely as an internal proof that the Animal Modding System can produce a
  working wild animal from one manifest with no mod C# and no new art, and was deliberately left out
  of `ModInfo.json`/`README.md`, but nothing gated it, so the framework loaded it into real games
  and players could find a card literally named "Test Hare" wandering the Oak groves. Its
  `Approach` button was worse: the manifest declared no `Encounter` section, so the framework's
  last-resort fallback wired it to the vanilla `Combat_EncounterDuck`, meaning approaching the hare
  opened a duck fight with the duck's own portrait and body template. The game already has a real
  vanilla hare, so this is a straight removal rather than a promotion to documented content. Nothing
  else in the mod referenced `sirus_test_hare`, no localization rows, no C#, no card or perk, so
  no other behavior changes. Existing saves are unaffected beyond the hare ceasing to spawn.
  (Closes audit finding **M4**.)

## [1.20.5], 2026-09-02

### Fixed

- **Sheep Milk now keeps spoiling while you are away** (`AlwaysUpdate: true` on the CT9 liquid).
  Game patch EA 0.67e fixed the same bug for every live vanilla spoilable liquid ("Rye Flour and
  other bulky powders not properly updating their spoilage when stored in bulk in a container
  while the player is away") - Sheep Milk was the only mod liquid still missing the flag, so milk
  stored in a container effectively stopped spoiling whenever its location was off-screen.

## [1.20.4], 2026-09-01

### Fixed

- **Restored the Fox Companion's ambient-encounter suppression** (`EncounterGuards/FoxGuard.json`:
  35% chance to suppress a wildlife/ambient encounter while a tamed Fox Companion is on the board,
  advertised since 1.15.0). The 1.20.3 fox rework deleted this file along with the duplicated
  wild-fox species scaffolding, but the guard was keyed on `fc_fox_companion` - the tame companion
  card, which the rework kept - so the deletion silently regressed a live companion feature rather
  than removing dead wild-fox data. Builds 1.20.3 (2026-08-25) through this fix shipped without the
  suppression. Restored verbatim; the README's Fox Companion section now also documents the
  suppression (it never did, unlike the Wolf/Owl sections).

## [1.20.3], 2026-08-25

### Fixed

- **Wild Fox tame path no longer duplicates a wild fox.** The 1.15.0 "Wild Fox tame path" shipped an
  entirely separate hand-authored species (`Animals/Fox.json`, `NPCAgent/Agent_WildFox.json`,
  `Encounter/Encounter_WildFox.json`, 4 `NPCStat/Stat_WildFox_*.json` shells, `EncounterGuards/
  FoxGuard.json`, `Patcher/WildFoxLifecyclePatch.cs`) that roamed alongside the game's own real wild
  foxes instead of extending them, two foxes doing the same job. Removed all of that and replaced it
  with a `GameSourceModify/` patch (`VanillaFox_Agent1.json`, `VanillaFox_Agent2.json`) that appends
  the "Attempt to Tame" drag-and-drop action directly onto the real vanilla `Agent_Fox1`/`Agent_Fox2`
  NPCAgents (the ones already spawned from vanilla's `BurrowFox1`/`BurrowFox2`). Same bait items
  (Springberries/Bilberries/Juniper Berries), same `fc_fox_companion` result. `Patcher/
  CompanionHuntPatch.cs`'s `FoxTameInit` handler now matches the tame action against those two real
  agent UIDs and retires the tamed instance via the vanilla `AgentExists` NPCStat instead of a
  custom one. **Not yet verified in-game**, same unverified status the original 1.15.0 feature had.

## [1.20.2], 2026-08-23

### Fixed

- **Finished the spinning-wheel refactor cleanup (feature-honesty).** `Wool.json`'s "Spin Wool", `Yarn.json`'s "Weave Cloth", and `WoolBlanket.json`'s "Sew Tunic" `CardInteraction`s still triggered on a deleted `SpinningWheelLocation` GUID (`e8fc22c8d4de01944b482a3fd8e44efa`) left over from before 1.20.0 moved wool spinning onto its own blueprint chain, silently dead, zero effect if a player somehow still had that GUID on the board. Removed all three, along with their now-orphaned `SimpEn.csv`/`SimpCn.csv` rows, and corrected `Features.json`'s stale "Spinning Wheel" feature-map entry to describe the real blueprint-based chain (`sh_bp_yarn` / `sh_bp_woven_cloth` / `sh_bp_wool_blanket` / `sh_bp_wool_tunic`) instead of the removed vanilla integration. No player-visible change, wool spinning has worked via blueprints since 1.20.0; this only removes dead code the player never saw.
- Removed stale "ships with placeholder white-card art, pending final illustration" README language for the three Prepared Dairy Dishes and the three Felt items (Mittens/Vest/Bedroll), all six shipped with finished illustrated art in 1.19.0/1.20.0 and the placeholder disclaimer was never updated.

## [1.20.1], 2026-08-22

### Fixed

- **Wild Owl teleporting into sealed caves/mines.** The untamed Owl's nightly "visit the player"
  duty (`Animals/Owl.json` `Movement.PlayerAttraction`, engine `MoveDutyAction` with
  `MoveDestination: MoveToPlayer` + `MovementType: Teleport`) had no environment-type check at
  all, it always teleported straight to wherever the player currently stood, including caves,
  mines, and man-made structures a bird has no way to enter. Reported: the Owl appeared inside
  AdvancedCopperTools' fully-sealed "Metal Mines". New `WildOwlDutyGuardPatch` postfixes
  `MoveDutyAction.CanBePerformed` to suppress the duty when the player's current environment is
  a known cave/mine/tunnel/structure, falling back to the Owl's next-highest-weight duty instead.
  This is the untamed-agent counterpart to the existing `CompanionStayPatch` cave exclusion,
  which only covered the TAMED Owl companion's follow-along behavior. The shared cave/structure
  UID+tag allowlist was extracted from `CompanionStayPatch` into a new `IndoorOrCaveEnv` helper
  so both patches read from one list.

## [1.20.0], 2026-08-17

### Fixed

- **CRITICAL, 8 character-creation perks were silently free at character creation instead of
  gated.** `Pk_SH_CraftingKit`, `Pk_SH_HusbandryKit`, `Pk_SH_StartShears`, `Pk_SH_StartSheep`,
  `Pk_SH_ShepherdsStart`, `Perk_FoxFriend`, `Perk_OwlFriend`, and `Perk_WolfFriend` had all reverted
  to `StartUnlocked: true` in an earlier game-version-update commit, undoing a fix that had been
  verified working in-game the same day it was reverted. Restored `StartUnlocked: false` on all 8.
- **Feature honesty, removed the last remnants of the deleted Spinning Wheel.** The structure was
  removed some time ago (spinning is blueprint-only now), but the cleanup was never finished: 3
  permanently-untriggerable `CardInteraction` blocks referencing its deleted CardData GUID (`Wool`
  "Spin Wool", `Yarn` "Weave Cloth", `WoolBlanket` "Sew Tunic") and a dead item grant on `Pk_SH_
  CraftingKit` (silently failed to spawn) are removed; "a spinning wheel" is stripped from
  `ModInfo.json`'s Description, `README.md` (two mentions), and the Crafting Kit perk's description
  (+ both localization CSVs), none of these ever matched shipped content.
- Added the missing `FC_Owl_Tame_ActionName` localization key to both `SimpEn.csv`/`SimpCn.csv` (the
  M6 tame interaction's "Attempt to Tame" button text had no CSV row).

### Changed

- `ModInfo.json`/`README.md` now mention the wild Owl's M3/M4 mechanics (discoverable tracks, snare
  capture), shipped since the Animal System's M3/M4 milestones but never previously documented for
  players.

### Added

- `Documentation/Design/Owl_Feature_Map.md`, a 33-row per-interaction trigger→outcome table covering
  the Owl's full presence/tracks/traps/encounters/tame/companion-care surface, the regression anchor
  for the upcoming in-game acceptance pass.
- `Animals/TestHare.json`, a fully-generated, day-active test species (no hand-authored `NPCAgent`,
  `CardData`, C#, or PNG, reuses the vanilla `Hare_Wild` sprite). Undocumented/test-only by design;
  proves the Animal Modding System's manifest-only authoring path on a species other than the Owl.

---

## [1.19.0], 2026-08-16

### Changed
- **Wild Owl taming is now skill-gated and fully framework-driven (CSFFModFramework 2.25.0, Animal
  System M6).** `Animals/Owl.json` gained `Interactions`/`Companion` sections; the tame roll is
  resolved natively by the engine's own weighted-collection selection instead of always succeeding
 , success chance scales with `Skill_Tracking` (50% at skill 0, 75% at skill 150, TUNABLE), and a
  failed attempt has a 1-in-5 chance to trigger the owl's own combat encounter instead of just doing
  nothing. A failed attempt also makes the owl flee.
- The hand-authored "Attempt to Tame" `DragAndDropAction` in `NPCAgent/Agent_WildOwl.json` is
  removed, the framework's `TameInteractionBuilder` now generates it from the manifest.
  `Patcher/WildOwlLifecyclePatch.cs` is deleted and `Patcher/CompanionHuntPatch.cs`'s owl-specific
  `OwlTameInit` handler is removed; the framework's new `CompanionService` now retires the wild owl
  and initializes the companion's stats on a successful tame. Fox's tame flow (`FoxTameInit`,
  `WildFoxLifecyclePatch.cs`) is unchanged, it has not migrated onto the framework companion
  service yet.

---

## [1.18.0], 2026-08-16

### Added
- **"Tend Flock" herd action on the Sheep Feeder.** Turns the previously storage-only feeder
  into a husbandry hub: one click shears every ready tame or lactating sheep in the current
  environment, spawning 2x Wool (and a 25% chance of Lanolin) per sheep and resetting its Wool
  stat, exactly matching the individual Shear action's own thresholds and output, not-ready
  sheep are silently skipped. Implemented via `ActionRouter` (`SheepFeederPatch.cs`), the same
  "JSON is just a button hook, Harmony does the real work" pattern as Grind All.
  **Milking is intentionally NOT automated.** Vanilla milk production runs the engine's
  `GameManager.AddCard` coroutine to attach a nested liquid-card instance to a dragged
  container's `ContainedLiquid` slot (confirmed by decompile), there's no existing precedent
  in this codebase for driving that from C#, and this DA has no container to attach to (no bowl
  is dragged). Automating it would need either a redesigned feeder inventory that also accepts
  water/dairy containers, or a first-of-its-kind `AddCard` reflection path, both bigger design
  calls than this pass. Milking by hand (drag a container onto a Lactating Sheep) is unaffected.

## [1.17.0], 2026-08-16

### Added
- **Prepared dairy dishes.** Butter, Sheep Cheese, and Cream now each have a cooked-dish payoff
  beyond the eat button, via a new drag-onto-vanilla-food `CardInteraction` on each dairy item
  (no vanilla file was modified, a `CookingRecipe` station-array injection was considered but
  ruled out: the framework has no declarative way to append an embedded `CookingRecipe` entry to
  a station's `CookingRecipes` array without either full C# or risking an unintended overwrite
  of the station's existing vanilla recipes, so a drag-to-transform `CardInteraction` on the
  mod's own dairy item, the same proven pattern as `CMC_OldGrowthBark`'s "Tan Hide" and this
  mod's own Butter "Clarify" CI, was used instead):
  - Drag **Butter** onto a vanilla **Roasted Cattail Root** → **Buttered Roots** (`sh_buttered_roots`).
  - Drag **Sheep Cheese** onto a vanilla **Wheat Roundbread** → **Cheese-Stuffed Flatbread**
    (`sh_cheese_stuffed_flatbread`).
  - Drag **Cream** onto a vanilla **Mashed Turnroot** → **Creamy Mash** (`sh_creamy_mash`).
  - Each dish is a plain CT0 food item (`EdibleStats` + an explicit `Eat` `DismantleAction`,
    since `EdibleStats` alone renders no eat button) with stronger nutrition than either raw
    ingredient. The original plan's third example was "Creamy Stew," but vanilla has no CT0
    solid "stew" dish to serve as a transform target (stew is a liquid/`CookingRecipe`
    mechanic), substituted with Mashed Turnroot + Cream ("Creamy Mash") instead.
  - **Nutrition values, trading values, and ingredient pairings are initial balance guesses,
    not final-tuned numbers.** All three ship with placeholder white-card art pending final
    illustration.
- **Owl trap catching (CSFFModFramework Animal M4 test vehicle).** The Owl companion can now be
  caught with a vanilla Snare (`Traps` block on `Animals/Owl.json`, framework's declarative
  `TrapIntegrator`, no mod-side C#): 70% caught alive as `wildowl_tied` (Snared Owl, must be fed
  or it works itself free; can be released or killed for its carcass), 30% as `wildowl_carcass`.
  Owl is immune to Deadfall/Log/Pit traps (`Wariness: 25`, those three types set to a 10000
  effective-weight penalty). Placeholder art on the new `wildowl_tied` card, pending final
  illustration. **Known gap:** feeding the trapped owl consumes bait but does not yet reset its
  hunger stat, the framework's `SimpleCardChange` path exposes no NPC-stat hook for that; deferred.

## [1.16.1], 2026-08-16

### Fixed
- **Sheep Pen art.** The Sheep Pen blueprint, placed structure, and portable item all referenced
  `sh_sheep_pen`, a shipped-but-blank placeholder PNG, every Sheep Pen card rendered with no image.
  Swapped all three to the vanilla `Enclosure_Door` sprite (the same sprite vanilla's own
  `EnclosureEntrance` structure uses for its livestock-pen entrance) and deleted the now-unused
  placeholder PNG.

## [1.16.0], 2026-08-16

### Added
- **Sheep Pen** (`sh_sheep_pen`, blueprint `sh_bp_sheep_pen`, 8 Plank + 4 Rope + 4 Stone, registered
  under Farming › Animal Husbandry alongside the Sheep Feeder), a buildable enclosure holding up to 4
  tame sheep/rams (`InventoryFilter` accepts both `tag_Sheep` and `tag_Ram`, since tame rams carry both
  tags). Confirmed via decompile that a plain container works: tame sheep already carry
  `AlwaysUpdate: true`, and that flag keeps applying regardless of container nesting, so wool regrowth,
  milk, and ram-proximity breeding continue normally while penned. The pen ships
  `SpillsInventoryOnDestroy: true` so using its "Pick Up" action while sheep are inside releases them
  onto the ground first instead of destroying them (the vanilla default for a container with no spill
  flag set is to recursively delete its contents on pickup, this was caught and fixed before shipping,
  not inherited from the Sheep Feeder chassis it's cloned from).
- **Pen-or-perish night escape/predation.** Every in-game night, a tame sheep, ram, or lactating sheep
  left OUTSIDE a pen (in the player's current environment) risks wandering off or being taken by a
  predator overnight; a predator kill leaves a new **Sheep Remains** card (`sh_sheep_remains`) behind so
  the loss is always explainable, never a silent disappearance. A **Wolf Companion** present in that
  environment suppresses the roll entirely that night (mirrors the wolf's existing wildlife-suppression
  presence check). Penned sheep are always exempt, checked before any roll fires.
  **The escape (4%) and predation (6%) per-sheep nightly chances are conservative starting
  placeholders, not balanced/final values**, flagged for playtest feedback. `Patcher/SheepPenPatch.cs`.
- Known scope limit: the nightly check only evaluates the environment the player currently occupies , 
  a flock left at a distant, unvisited environment is not rolled against until the player returns to it.
  `CardData/Location/SheepPen.json`, `CardData/Item/SheepPen_Portable.json`,
  `CardData/Item/SheepRemains.json`, `CardData/Blueprint/Bp_SheepPen.json`. Ships with placeholder
  white-card art (`sh_sheep_pen.png` / `sh_sheep_remains.png`) pending final illustration.

## [1.15.0], 2026-08-16

### Added
- **Wild Fox tame path.** A Wild Fox can now be encountered in the wild (daytime, 6:00–20:00) and
  tamed by offering it dried berries, a fresh character without the **Fox Friend** perk can obtain
  the same Fox Companion this way. Approaching the fox opens a brief encounter (flee or minor
  scuffle) before the tame drag-action becomes available. Built on the Animal Modding System's
  Ref-path manifest (`Animals/Fox.json` + hand-authored `NPCAgent/Agent_WildFox.json` +
  `Encounter/Encounter_WildFox.json`), mirroring the already-shipped Wild Owl chain, the framework's
  `AnimalLifecycleTicker` owns the fox's death/respawn lifecycle; `Patcher/WildFoxLifecyclePatch.cs`
  + a new `CompanionHuntPatch` handler only supply the tame-flow NPC retirement glue the framework
  doesn't cover yet. Wildlife encounters are partially suppressed while a tamed Fox Companion is on
  the board (`EncounterGuards/FoxGuard.json`, 35% chance). The equivalent Wild Wolf tame path is a
  planned follow-up, not included here, the Wolf remains perk-only. Ships with a placeholder white
  `WildFox.png` pending final illustration.

## [1.14.0], 2026-08-16

### Added
- **Felt Mittens** (`sh_felt_mittens`, hands, +5 Cold Resistance) and **Felt Vest** (`sh_felt_vest`,
  outer torso, +12 Cold Resistance) extend the felt-working line alongside the existing Felt Hat and
  Felt Boots. Both craft from 2 Felted Wool via new blueprints (`sh_bp_felt_mittens`,
  `sh_bp_felt_vest`) registered in the Cloth subtab of the Tailoring tab. The Felt Vest occupies the
  same `eTag_OuterTorso` slot as the Wool Tunic (one outer-torso garment at a time), matching that
  item's existing slot choice. Both items ship with placeholder white-card art pending final
  illustration, and their Cold Resistance values are an initial balance guess, not final-tuned
  numbers. `CardData/Item/FeltMittens.json`, `CardData/Item/FeltVest.json`,
  `CardData/Blueprint/Bp_FeltMittens.json`, `CardData/Blueprint/Bp_FeltVest.json`.
- **Felt Bedroll** (`sh_felt_bedroll`) closes the gap between the README's long-standing "wool
  clothing and bedding" claim and the mod actually shipping only one bedding item (Wool Blanket).
  Felts 3 Felted Wool into a bedding item that is a distinctly stronger upgrade over the Wool
  Blanket rather than a reskin: +16 to the same sleep-insulation stat the blanket boosts
  (`888d2d2a99e3f044291c6748a0fa8d78`, vs. the blanket's +10), at 900g vs. the blanket's 700g. New
  blueprint `sh_bp_felt_bedroll` is registered in the Cloth subtab of the Tailoring tab. Ships with
  placeholder art pending final illustration; the stat bonus is an initial balance guess against the
  Wool Blanket, not a final-tuned number. `CardData/Item/FeltBedroll.json`,
  `CardData/Blueprint/Bp_FeltBedroll.json`.

## [1.13.2], 2026-08-15

### Fixed
- **All 8 character-creation perks (Wolf Friend, Fox Friend, Owl Friend, Shepherd's Start, Sheep
  Husbandry Kit, Shepherd's Crafting Kit, Start with Shears, Start with Sheep) were unselectable at
  character creation.** An unintended edit set `StartUnlocked: false` on all eight, which turns a
  perk from a free starter pick into one gated behind earned Suns/Moons meta-currency, on a fresh
  profile (0 Suns/Moons) none were affordable, so none of the mod's companion or husbandry content
  was reachable at character creation. Reverted all eight to `StartUnlocked: true`, restoring the
  free-starter-perk behavior described in this mod's README. `CharacterPerk/*.json`.

## [1.13.1], 2026-08-12

### Fixed
- **Owl companion still followed the player into caves and man-made structures despite the 1.5.7
  fix.** Root cause: that fix's indoor/cave detection relied entirely on the destination
  environment's `CardTags` (`tag_Cave`/`tag_EnvCaveSystem`/`tag_EnvIndoors`), but this proved
  unreliable, Community_Mod_Chest's 7 building interiors (Inn, Academy, both cottages, Village
  Hall, Apothecary's Cabin, Jail Cell) shipped with **zero** `CardTags` at all, and vanilla cave
  data can't be independently verified offline (obfuscated tag names in the static JSON export).
  The Owl-follow check now checks the destination's UniqueID against a curated list of every
  known cave/mine/tunnel and man-made structure across the vanilla game and this mod fleet (30
  vanilla caves/mines, 16 vanilla home-construction environments, 7 Community_Mod_Chest building
  interiors, 5 AdvancedCopperTools clone caves) as the primary signal, with the CardTags scan kept
  as a secondary check for content not on that list. `Patcher/CompanionStayPatch.cs`.

## [1.5.7], 2026-08-09

### Fixed
- **Owl companion no longer follows the player into caves or structures.** It has `AlwaysUpdate`
  follow behavior like Wolf/Fox, so it was tagging along through any environment transition , 
  including a Portal Hub teleport straight into a modded mining cave, bypassing a "collapsed
  tunnel" obstruction meant to gate that passage. The Owl is now left behind (saved into the
  current outdoor environment, same mechanism as the existing "Stay Here" action) whenever the
  destination carries an indoor/cave biome tag (`tag_Cave`, `tag_EnvCaveSystem`, `tag_EnvIndoors`).
  Wolf and Fox are unaffected. `Patcher/CompanionStayPatch.cs`.

## [1.5.6], 2026-08-07

### Added
- **Full Chinese localization.** Created `Localization/SimpCn.csv` covering all 269 player-visible
  strings, the 30 already-translated entries that had been stranded in `SimpEn.csv`'s unread third
  column (Chinese mode never reads `SimpEn.csv`) were carried over, and the remaining ~239 keys
  (companion animal dialog/actions, Sheep Husbandry items/blueprints/perks, felt-working chain) were
  translated. Fixes the "some parts are still missing" Chinese-text gap reported for this mod.

### Fixed
- **4 `SimpEn.csv` rows had unquoted internal commas, silently truncating their in-game English text**
  at the first comma (`FC_WolfCompanion_CardDescription`, `FC_WolfCompanion_DA2_ActionDescription`,
  `sh_butter_churn_portable_CardDescription`, `sh_sheep_feeder_CardDescription`). Wrapped the affected
  fields in double quotes; no wording changed.

## [1.5.5], 2026-08-07

### Added
- **13 perishable dairy items and Sheep Milk now carry `tag_Preservable`** (Butter, Buttermilk,
  Clarified Butter's precursors, Cream, Curdled Milk, Ricotta, Sheep Cheese, Aged Sheep Cheese, Sour
  Cream, Warm Milk, Whey, Yogurt, Owl Carcass, Sheep Milk). This is a vanilla CardTag with no shipped
  vanilla users; third-party mods that bulk-match spoilage-rate effects onto it (e.g. freshness/
  preservation perk mods) now apply correctly to our dairy chain. Deliberately excluded: Lamb (its
  `SpoilageTime` channel is relabeled "Growth", not spoilage) and the Owl/Fox/Wolf Companions (relabeled
  "Hunger"), tagging those would apply a food-freshness effect to pet hunger/growth rates, which is a
  different mechanic wearing the same durability channel.

## [1.5.4], 2026-08-02

### Fixed
- **Companion animals (Wolf, Fox, Owl) never auto-drank from a Rain Cistern, or any water container.** The auto-drink upkeep read each source's own `CurrentLiquidQuantity`, but containers (Rain Cistern, Clay Basin, Watering Trough, Clay Bowl/Jar, Copper Bottle/Jar, Waterskin, and the modded vessels) store their water in a separate `ContainedLiquid` child card, so every container reported 0 water and was skipped, and a thirsty companion sat next to a full cistern without drinking. The upkeep now resolves the container's `ContainedLiquid` when reading the available water and when draining it, matching how the game's own `GetCurrentDurability(Liquid)` routes. Water sources that are themselves a Liquid card are unaffected.
- **Lactating Sheep could be sheared infinitely, the same bug 1.5.2 fixed for Tame Sheep.** The Shear CardInteraction's Wool gate (`RequiredSpecial1Percent`) was authored under `RequiredReceivingContainerDurabilities` (checks the sheep's *container*, always empty on the base board, a permanent no-op) instead of `RequiredReceivingDurabilities` (checks the sheep card itself). Moved the gate to the correct field; Shear now re-locks until Wool regenerates, matching the intended once-per-regrowth-cycle design.
- **Lactating Sheep's Lanolin never dropped from Shear at the intended rate.** `DropChance.BaseDropChance` was set to `0.25`, vanilla `DropChance.BaseDropChance` is a 0–100 percent scale, not a 0–1 fraction, so the real chance was 0.25% (1-in-400) instead of the intended 25%. Corrected to `25.0`, matching the 1.5.2 fix already applied to Tame Sheep.
- **Sheep hides (`SkinFresh`) dropped from Slaughter with zero durability stats.** `Lamb`, `Male Sheep`, `Tame Sheep`, `Wild Male Sheep`, `Wild Sheep`, and `Lactating Sheep`'s Slaughter action now sets the produced hide's stats via `TransferRules` at spawn time instead of leaving them at the default zero.

### Changed
- **Tame Sheep's Shear gate now unlocks at 50% Wool regrowth instead of 99%.** Lowered `RequiredReceivingDurabilities.RequiredSpecial1Percent` from `0.99` to `0.5` on both Tame Sheep and Lactating Sheep, shearing is available sooner into the regrowth cycle.

## [1.5.3], 2026-07-27

### Changed
- **30 tradeable items now have NPC trading values** (previously 0 = free at trading tables).
  Dairy follows vanilla's scale (milk 15, butter 45, sheep cheese 150, aged sheep cheese 400);
  wool textiles anchor to vanilla cloth (wool 40, woven cloth 300, wool tunic 900, felt boots
  500); tools/equipment (Shears 400, Butter Churn 250); livestock anchors to vanilla animals
  (Lamb 800, Ram 2500, Tame Sheep 3000, Lactating Sheep 3500). Wild Sheep and Wild Ram
  intentionally stay 0, wildlife, not market goods. Part of the fleet-wide trading reprice.

## [1.5.2], 2026-07-22

### Fixed

- **Tame Sheep could be sheared infinitely.** The Shear CardInteraction's 99%-Wool gate
  (`RequiredSpecial1Percent`) was authored under `RequiredReceivingContainerDurabilities`
  (checks the sheep's *container*, which is always empty on the base board, the gate was a
  permanent no-op) instead of `RequiredReceivingDurabilities` (checks the sheep card itself).
  Moved the gate to the correct field; Shear now re-locks until Wool regenerates (~480 DTP)
  after each shearing, matching the intended once-per-regrowth-cycle design.
- **Lanolin never dropped from Shear.** `BaseDropChance` was set to `0.25`, vanilla
  `DropChance.BaseDropChance` is a 0–100 percent scale, not a 0–1 fraction, so the real chance
  was 0.25% (1-in-400) instead of the intended 25%. Corrected to `25.0`.

## [1.5.1], 2026-07-17

### Fixed

- **Clothing warmth applied while unequipped and stacked per copy.** Felt Hat, Felt Boots, Wool Socks,
  and Wool Tunic now set `AffectStatsOnlyWhenEquipped: true` (matching vanilla convention for every
  equippable item with a passive stat effect), so their Cold Resistance bonus only applies while worn
  in the correct equipment slot.
- **Woven Cloth no longer warms the player passively.** The raw crafting material carried an unintended
  always-on Body Temperature bonus; removed.
- **Wild Ram bred without being tamed first.** `Wild Ram` no longer carries the Ram tag that the
  sheep-husbandry breeding passive checks for, it must be tamed into a `Ram` first, matching the
  intended design.

---

## [1.5.0], 2026-07-16

### Added

#### Companion "Stay Here" / "Follow Me"
- Wolf, Fox, and Owl companions each gain two new self-actions: **Stay Here** (companion stays behind in its current environment instead of following you) and **Follow Me** (resumes following). Only one of the two is ever shown, depending on current state.
- `CompanionStayPatch.cs`, postfixes `InGameCardBase.IndependentFromEnv` so a "staying" companion is treated like any other environment-bound card on the next environment change, instead of riding along via `AlwaysUpdate`.
- Backed by a hidden per-instance flag (`SpecialDurability2`, always hidden from the UI) so the state persists across saves.

## [1.3.10], 2026-07-12

### Added

#### Wild Owl
- **Wild Owl**, a nocturnal forest creature powered by the animal system. Spawns on the world board and roams the forest. Offer a fish to begin taming, or leave it alone and it will wander away over time.
- **Owl Companion**, a tamed Wild Owl. Runs the **Night Hunt** duty at night (guards the camp and hunts prey). Returns in the morning. On death drops an **Owl Carcass**.
- **Owl Carcass**, new item; process to obtain owl feathers.
- Animal system data: `Agent_WildOwl.json`, `Encounter_WildOwl.json`, five NPC stats (`Exists`, `Blood`, `Wildness`, `RespawnTimer`, `CompanionRespawn`), `Duty_WildOwl_NightHunt`, `WildOwl_MoveToPlayer` move-duty action.
- `WildOwlLifecyclePatch.cs`, handles spawning, taming sequence, companion registration, and respawn timer.
- New artwork: `WildOwl.png`, `OwlCarcass.png`.

#### Transfer guard
- `CompanionContainerGuardPatch.cs`, prevents any companion card (wolf, fox, owl) from being moved into a container. The vanilla `CannotBeTransferred` flag only guards the drag-and-drop path; this patch enforces the rule on all programmatic transfer paths as well.

### Changed

- `Bp_Yarn.json` renamed to `Bp_SHYarn.json` to prevent UniqueID conflicts with other mods that may ship a `Bp_Yarn` blueprint.
- `WolfTickPatch.cs` updated, morale/hunger/thirst stats initialised on spawn so the companion is not immediately removed by the tick handler on the first DTP tick after taming.
- Existing sheep, lamb, and fox companion cards updated with minor data fixes.

### Fixed

- Wolf (and all companions) can no longer be dropped into containers by the player, enforced by the new `CompanionContainerGuardPatch`.

---

## [1.3.2], 2026-07-07

### Added

- **Lanolin Salve** (`sh_lanolin_salve`), the shearing byproduct finally has a use. Blend 1 Lanolin + 1 Frostleaf Powder (blueprint `sh_bp_lanolin_salve`, Survival › Medical subtab, discovered when Lanolin is on the board, 2h research) into a soothing salve. **Apply to Skin** (15 min) consumes the salve and restores +15 Comfort. Uses the vanilla `Salve_Soothing` card art.

---

## [1.3.0], 2026-06-21

### Added

#### Sheep Husbandry

**Animals**
- **Wild Sheep**, roams the forest; offer fresh meadowgrass to tame it or slaughter for resources
- **Wild Ram**, offer fresh meadowgrass to tame or slaughter; spawns occasionally on the board
- **Tame Sheep**, shear for wool, keep near a ram to breed over time, or slaughter
- **Lactating Sheep**, recently gave birth; milk daily with a clay bowl, shear for wool, or slaughter
- **Ram**, keep near tame sheep to impregnate them over time, or slaughter for resources
- **Lamb**, grows into a tame sheep or ram by end of fall; feed meadowgrass or straw

**Dairy**
- **Sheep Milk** (liquid), fresh sheep milk; base ingredient for the entire dairy chain
- **Warm Milk**, comforting and nutritious
- **Cream**, rich cream skimmed from fresh sheep milk; fatty and filling
- **Butter**, churned sheep butter; drag a fire source to clarify into pure fat
- **Buttermilk**, tangy byproduct of churning butter
- **Clarified Butter**, pure golden fat; extremely calorie-dense and long-lasting
- **Sour Cream**, tangy cultured cream; rich and filling
- **Curdled Milk**, press over a fire to make cheese and whey
- **Sheep Cheese**, fresh cheese; leave out to age; spoilage bar fills as it ages
- **Aged Sheep Cheese**, richly flavoured aged cheese; excellent nutrition
- **Ricotta**, soft ricotta made from reheated whey
- **Yogurt**, tangy fermented sheep milk; more nutritious and hydrating than fresh milk
- **Whey**, liquid byproduct of cheese making; mildly nutritious
- **Lanolin**, waxy byproduct of shearing

**Wool & Textile**
- **Wool**, raw wool sheared from a sheep; spin into yarn
- **Yarn**, spun wool yarn; weave into cloth
- **Woven Cloth**, woollen cloth; provides a small amount of warmth; craft into clothing or blankets
- **Felted Wool**, compressed wool fibres; can be cut and shaped without weaving
- **Cheese Cloth**, fine cloth used to curdle milk into cheese

**Clothing**
- **Wool Blanket**, greatly improves sleep quality in cold weather
- **Wool Tunic**, warm woollen tunic with excellent insulation
- **Wool Socks**, worn beneath boots to keep feet dry and warm
- **Felt Hat**, thick felt hat; keeps the head warm in cold weather
- **Felt Boots**, dense felt boots; insulate against cold ground

**Tools & Structures**
- **Shears**, metal shears for shearing sheep; lasts for many uses
- **Butter Churn** (portable kit + placed station), churn milk into butter and buttermilk
- **Sheep Feeder** (portable kit + placed structure), wooden trough for storing meadowgrass or straw for sheep

**Blueprints**
- Shears, Butter Churn, Cheese Cloth, Yarn, Woven Cloth, Felted Wool, Wool Blanket, Wool Tunic, Wool Socks, Felt Hat, Felt Boots, Sheep Feeder

**Spawn Triggers**
- Wild sheep and wild rams occasionally spawn on the board during the run

---

#### Animal Companions

- **Wolf Companion**, loyal wolf that follows you; keep it fed and watered; can be sent on hunts
- **Fox Companion**, quick-witted fox that has taken a liking to you; keep it fed and watered
- **Owl Companion**, silent owl that perches nearby and watches over camp at night; keep it fed and watered

---

#### Perks

**Sheep Husbandry**
- **Shepherd's Start**, begin with two tame sheep, a ram, a lactating ewe, and shears
- **Sheep Husbandry Kit**, begin with a full breeding flock: a ram, a lactating ewe, and a lamb
- **Shepherd's Crafting Kit**, begin with wool, warm milk, and all processing equipment (spinning wheel, butter churn, cheese cloth)
- **Start with Sheep**, begin with a tame sheep; pairs well with Start with Shears
- **Start with Shears**, begin with sheep shears; pairs well with Start with Sheep

**Animal Companions**
- **Wolf Friend**, start with a loyal wolf companion
- **Fox Friend**, start with a curious fox companion
- **Owl Friend**, start with a wise owl companion
- **Pack Bond**, your bond with the wolf runs deep; heightened instincts sharpen your tracking
