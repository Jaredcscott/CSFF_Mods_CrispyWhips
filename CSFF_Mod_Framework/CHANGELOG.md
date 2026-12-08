# CSFF Mod Framework: Changelog

All notable changes to CSFFModFramework are documented here.

---

## [2.29.6] - 2026-12-07

### Fixed

- **Fantasy Forest EA 0.70: cards that mods hand over with set qualities arrive with them again.** Since EA 0.70 the framework's way of giving a card with chosen stats (a log's wood, a nugget's metal, a tool's wear) could not find the game's own call any more, so those cards arrived at their default stats instead, which for many materials means unusable (a Plank of no wood). Mods that give cards this way include Community Mod Chest (hireling chores, commissions, the market stall, the town wood pile, the jail, the cat's gifts, boar hunts), Sirus23 (companion hunts, the recall whistle, the sheep pen, the owl roost), Water-Driven Infrastructure (typed nuggets, sawn planks) and the framework's own kit contents.
- Technical: `Api/SpawnService.ResolveAddCard` required exactly 17 parameters on `GameManager.AddCard`'s drop overload; EA 0.70 appended an optional `EnvID _ActionEnvironment` (18), so the lookup returned null, warned once and `SpawnWithStats` returned false on every call. It now accepts trailing optional parameters and `PadOptionalArguments` fills them with their defaults. Gate: `Development_Tools/Tests/Framework-SpawnServiceAddCard.Tests.ps1` (runs the built resolver against `lib/Assembly-CSharp.dll` in a child process; watched red on the deployed pre-fix build against EA 0.70c).

## [2.29.5] - 2026-12-04

### Fixed

- **Fantasy Forest EA 0.70b: The framework, and every mod built on it, works again with the standard BepInEx settings.** EA 0.70b moved the game to a newer Unity, which removes the object BepInEx keeps every mod on as the game starts, unless BepInEx is set to hide it. Every mod then loaded without an error and was switched off a moment later: its changes to the game were undone and nothing it does each frame ran. This version hides that object itself (what BepInEx's own `HideManagerGameObject = true` setting does), which keeps every BepInEx mod you run working, not only this one.
- Technical: `Plugin.Awake` sets `gameObject.hideFlags = HideFlags.HideAndDontSave` first. Without it the manager object is destroyed after "Chainloader startup complete", each plugin's `OnDestroy` runs (`UnpatchSelf`) and `Update`, `OnGUI` and plugin-hosted coroutines stop. Measured 2026-12-04 on a test copy of EA 0.70b with every suite mod and stock settings: no mod logged anything after the chainloader and the test harness never answered in 153 s; with the object hidden the framework ran on and the harness answered in 15 s.
- **Fantasy Forest EA 0.70b: no more "Field not found: UIVertex.uv0" errors.** The card-motion effect was built against the old Unity, in which a texture coordinate had two parts; EA 0.70b's has four, so every redraw of the game's screen logged that error and the effect did nothing.
- Technical: the framework (and every mod's `lib/`) now builds against EA 0.70b's own `UnityEngine*.dll`; `CardMotionEffect.ModifyMesh` binds `UIVertex.uv0` as `Vector4` with no source change (Vector2 and Vector4 convert implicitly). New gate `Development_Tools/Tests/Build-UnityBinaryCompat.Tests.ps1` scans every built mod DLL against the installed game's Unity members (watched red on the 2.29.4 DLL); `/extract-latest-carddata` now copies the Unity modules on every game update.

## [2.29.4] - 2026-12-03

### Added

- **You can hide the metal part blueprints too (suggested by rinpine).** The framework carries the Metal Sheet, Metal Nail and Tin Solder for Advanced Copper Tools, Water-Driven Infrastructure and Community Mod Chest, so a player who has the framework only for another mod saw six part blueprints in Metal & Clay > Metal Crafts that nothing they play uses. They are not part of the portal: the Portal Kit is made from base-game items. A new setting, `[General] ShowMetalPartsBlueprints` (default `true`), leaves those six out when set to `false`. It does nothing while an installed mod builds with the parts, because hiding them would leave that mod's recipes with no way to make what they need; the log then names the mod. Parts you already hold keep working.
- Technical: `Plugin.cs` binds the option (English and Chinese description) into `Injection/BlueprintInjector.ShowMetalPartsBlueprints`. `BlueprintInjector.InjectAll`, after the two Portal Kit hides, calls `FindMetalPartsUser` over `JsonDataLoader.JsonByUniqueId` (ordinal search, framework-owned UIDs skipped by `ModDiscovery.FrameworkManifestName`) for the three part UIDs, the three `GpTag_FW_*` part groups and the three `tag_x_*` part tags; with a user it logs `metal parts blueprints kept ... but <mod> builds with the metal parts`, without one it drops `MetalPartsBlueprintUids` (the six Metal Crafts entries of the framework's `BlueprintTabs.json`) from `_queued` and logs `metal parts blueprints hidden` once. Blind spot: C# references and Pikachu-loaded mods are not scanned. Gate: `Development_Tools/Tests/Framework-ShowMetalPartsBlueprints.Tests.ps1` (wiring, the hidden set equal to the tab file, behaviour of `FindMetalPartsUser` from the built DLL, the repo's three part users caught, planted breaks). Tracker T2.2309.

### Fixed

- **Gold, silver and lead stay out of "any metal" recipes (EA 0.70).** Fantasy Forest EA 0.70 made gold, silver and lead nuggets out of the same Metal Nugget card as copper and iron, so a recipe that takes any metal took them too: a lead nugget hammered into a Forged Metal Nail, a gold one into a Sheep Bell. In every mod recipe that takes any metal, a gold, silver or lead nugget, bar, sheet or crucible is now refused, as if it were the wrong item. Recipes made for one of those metals (a lead-only slot) are not touched, and neither is any vanilla recipe. Mods built on the framework get this without changes; a mod that wants a recipe to take them adds `"AllowPreciousMetals": true` to that blueprint.
- Technical: `Injection/PreciousMetalSlotRules.cs` (the pure rule: a slot is guarded when its Special4 range admits a Metal Type in 150-170 and one outside it, or Special4 is off) and `Injection/PreciousMetalSlotGuard.cs` (at load, every mod blueprint with a guarded spent slot, from `JsonDataLoader.AllModUniqueIds`, never vanilla; in play, a postfix on `BlueprintElement.CompatibleInGameCard` with the blueprint context of `MatchAcrossService`). A card counts when its SpecialDurability4 is named "Metal Type". `LoadOrchestrator` phase 8d runs it after GameSourceModify; the patches are installed only when some blueprint is guarded. Owner decision Q3, 2026-12-03. Gate: `Development_Tools/Tests/Framework-PreciousMetalSlotGuard.Tests.ps1`.
- **Fantasy Forest EA 0.70: setting a stat from code works again, and so does the wildlife raid's stress.** EA 0.70 gave the game's stat-change method an extra optional setting, so the framework no longer found it: `StatAccess.Set` and `Modify` wrote nothing (with a warning) and a raid never added its Stress. Both find it again.
- Technical: `Util/ReflectionHelpers.FindMethodWithOptionalTail` / `PadOptionalArgs` (internal) take the leading parameter types with any optional tail and pad the `Invoke` argument list (`MethodInfo.Invoke` never fills optional parameters). `Api/StatAccess.ResolveChangeStatValue` and `Wildlife/WildlifeRaidService` use them for `GameManager.ChangeStatValue(InGameStat, float, StatModification, TemporaryStatApplication _Application = null)`. Pinned by `Framework-ReflectedSignatures.Tests.ps1`.
- **Fantasy Forest EA 0.70: mod animal registration and flavour pairings run at the end of the game's run setup again.** EA 0.70 made that setup finish over several frames, which would have run both before it instead of after it.
- Technical: new internal `Patching/InitStatsHook.cs`; `Animals/SpawnRegistrar` and `Injection/FlavourMatrixInjector` register through it. It patches the compiled `MoveNext` of `GameManager.InitializeStatsAndActions` (a `private IEnumerator` since EA 0.70b, `private void` through 0.69e) and runs each registered hook once, on the call that returns false, which is where the old postfix ran; a postfix on the method itself now runs before its body. It falls back to a plain postfix where the method is still void. Gate: `Development_Tools/Tests/Framework-IteratorBuilderPostfix.Tests.ps1` (watched red on the pre-fix files).

- **Setting a stat from code now lands on the value asked for even while a perk, a card or a status is changing that stat.** A stat's value is its base plus whatever its active effects add, kept inside its range. When mod code set a stat to a value while an effect was pushing it against the top of its range, the framework moved the base by the wrong amount and the stat ended up somewhere else (with a stat capped at 100, a +20 effect and a base of 95, setting it to 50 gave 65). The framework's direct stat write had the opposite slip: it put the asked-for value into the base, so the stat read that value plus the effect, and adding to a stat that way slowly folded the effect into the base. Both now set the base so the stat reads the value asked for. No shipped mod writes a stat that an effect changes today (the only vanilla stats written this way are Morale, from Community Mod Chest's road meetings, and the jail's Satiation, Hydration and Weight top-up, and nothing in our mods or in normal vanilla play adds an effect to them), so nothing changes in play.
- Technical: `Api/StatAccess.cs` (framework plan rows AF1 and AF2, module report `modules/api/mod-report.md` findings 1 and 2): `TryChange` computes `Set`'s permanent delta as `StatValueMath.PermanentDeltaForReading(target, CurrentBaseValue, ModifierSum(live, gm.NotInBase))`, the base minus the modifier sum (was `target - SimpleCurrentValue`, the clamped reading), and returns at once when the stat already reads the target; `Modify` passes its delta unchanged. `SetCurrentValue` writes `CurrentBaseValue = StatValueMath.BaseForReading(value, ModifierSum(...))` for a live `InGameStat` (was `Reflect.SetMemberAny(stat, value, "CurrentValue", "CurrentBaseValue")`, where `CurrentValue` is a method on `InGameStat`, so the raw value went into the base); other object shapes keep that fallback. `ModifierSum` adds `GlobalModifiedValue`, `CurrentCompositeValue`, `TemporaryModifiedValue` and, when not `NotInBase`, `AtBaseModifiedValue`, the terms `InGameStat.CurrentValue` sums (`.decomp/InGameStat.cs`, EA 0.69e). New `Api/StatValueMath.cs` holds the arithmetic in BCL types. A target the base cannot reach (vanilla clamps the base into the live range too) still reads as near as the clamps allow. Gate: `Development_Tools/Tests/Framework-StatAccessModifierArithmetic.Tests.ps1` (runs `StatValueMath` from the built DLL against a model of the two game formulas pinned to the decompile, plus the call shapes in `StatAccess.cs`; watched red on the pre-fix source and build); runtime row `TestHarness/client/scenarios/FW/T2.2290_fw_statuid_set_under_modifier.json`.
- **The Portal Kit's description reads more plainly** ("Place it anywhere and use the portal to travel to other worlds."), in English and Chinese.
- Technical: `CardData/Hub/csffmfw_portal_kit.json` `CardDescription.DefaultText` and the `CSFFMFW_PortalKit_CardDescription` rows of `Localization/SimpEn.csv` and `SimpCn.csv` lose their em-dash (framework plan row AF13, 2026-11-22 audit W12).
- **For mod authors: a few framework helpers now report what went wrong instead of failing quietly, and one no longer repeats work.** Nothing changes in play on the current game version.
- Technical (framework plan rows AF5, AF6, AF8, AF9, AF14; 2026-11-22 audit W3, W4, W6, W7, W13): `Api/RecipeInjector.cs` `AlreadyInjected` matches a tags-only `RecipeSpec` (no card) on its `CompatibleTags` set against recipes with no card, so it is added once rather than on every load pass, and `SetObjectArray` warns naming the field and type of an entry it drops (card-based specs are matched as before). `Api/GameContent.cs` `All<T>` returns a new `List<T>`, the snapshot its doc promised, instead of a lazy walk of the live dictionaries. `Api/ModRegistry.cs` and `Api/MapCacheRegistry.cs` warn once per session behind a static latch, with text that holds after a failed load phase. `Util/CardUtil.cs` `QueueImprovementAutoComplete` resolves `nameof(GameManager.AddImprovementToBuild)` through `RequiredMethod`, so a run-time miss warns once like its two sibling improvement helpers (Community Mod Chest's river bridge calls it). `Portal/PortalService.cs` `GiveCardViaReflection` starts an `IEnumerator` returned by the name-resolved `GiveCard` through `PortalArrivalNextEnvGuard.Track`, as the AddCard path does (EA 0.69e's `GiveCard` returns void, so nothing changes today). Gate: `Development_Tools/Tests/Framework-AuditSweep-2026-12-01.Tests.ps1`.
- **The Portal Hub can no longer pack itself up when you travel, even after a future game update.** Every "Travel to X" button on the Portal Hub is built from the hub's own "Pack Up Portal" action, with the part that removes the hub and hands back a kit taken out. If a game update had renamed either of those two parts, they would have stayed in, and every travel click would also have packed up the hub. The framework now checks both first; if either is missing it adds no travel buttons for that session and writes an error to the log naming what is missing, instead of adding buttons that take the hub apart. Nothing changes in play on the current game version.
- Technical: `Portal/PortalService.cs` (2026-11-15 audit W1, plan row P10-1): `InjectHubTravelDAs` returns with a `Log.Error` naming `CardAction.ReceivingCardChanges` or `CardAction.ProducedCards` when either `AccessTools.Field` lookup (or the `ReceivingCardChanges` default) is null, before any travel action is added, in the shape of the `DismantleActions` guard; the per-world clears are unchanged when both resolve. Gates: `Development_Tools/Tests/Framework-WarningSweep-2026-11-18.Tests.ps1` (W1, source structure) and two new `Framework-ReflectedSignatures.Tests.ps1` rows for `CardAction.ReceivingCardChanges` and `CardAction.ProducedCards`.
- **Two more places where a game update could have broken portal travel without a word in the log now say what broke.** Portal travel starts the travelling card at the game's current tick, and gives each "Travel to X" button its name data, time cost and timing mode copied from the hub's "Pack Up Portal" action. If a game update had renamed or retyped any of those pieces, the framework would have carried on with a start tick of 0, or with the Pack Up cost and timing, and said nothing. It now writes one warning per piece, naming it, the first time it finds it missing. Nothing changes in play on the current game version.
- Technical: `Portal/PortalService.cs` (2026-11-15 audit W5 and W6, plan rows P10-4 and P10-5): new `WarnMemberMissOnce` (a `HashSet<string>` latch, one `Log.Warn` per member per session; kept in `PortalService` because `CardUtil.RequiredMember` is private and warns only on a missing member, not a retyped one). `TryStartAddCardFromSource` calls it for `GameManager.CurrentTickInfo` when the read is not a `Vector3Int`; `InjectHubTravelDAs` calls it for a null `LocalizedString.ParentObjectID`, `CardAction.DaytimeCost` or `CardAction.UseMiniTicks` lookup before the per-world loop. Behaviour when a lookup resolves is unchanged. Gates: `Development_Tools/Tests/Framework-WarningSweep-2026-11-18.Tests.ps1` (W5, W6, source structure) and three new `Framework-ReflectedSignatures.Tests.ps1` rows for `GameManager.CurrentTickInfo`, `LocalizedString.ParentObjectID` and `CardAction.UseMiniTicks` (`CardAction.DaytimeCost` was already pinned).
- **Two more places where a game update could have broken something without a word in the log now say what broke.** The framework guards the game's wildlife encounters with one hook; if a game update had renamed the part it hooks, the hook would not have been installed, every encounter guard from every mod would have stopped working, and the only trace was a line most players never see. That line is now a warning. Separately, a mod that adds a selectable character to the character-select list had its character silently left off if a game update renamed one of the two lists; the framework now says which list is missing and which character it could not add. Nothing changes in play on the current game version.
- Technical: `Patching/EncounterGuardPatch.cs` (2026-11-15 audit W2, plan row P10-2): the two install-skip lines in `ApplyPatch` (`EncounterPopup` type not found, 3-parameter `StartEncounter` not found) are `Log.Warn`, were `Log.Debug`; which starts the prefix passes is unchanged. `Injection/CharacterRosterInjector.cs` (W4, plan row P10-6): `InjectAll` resolves `Gamemode.FatesCharacters` and `Gamemode.WaysCharacters` once with `ReflectionHelpers.FindField` ?? `FindProperty` before the append loop and warns, naming `Gamemode.<member>` and the character, when a roster the entry targets has no such member; keyed on the member, not on `Collections.Append` adding 0, which is also true for a character already on the roster. Gates: `Development_Tools/Tests/Framework-WarningSweep-2026-11-18.Tests.ps1` (W2, W4, source structure) and three new `Framework-ReflectedSignatures.Tests.ps1` rows for `EncounterPopup.StartEncounter`, `Gamemode.FatesCharacters` and `Gamemode.WaysCharacters`; `Development_Tools/Lts/ReflectedNames.json` rebuilt (one site count).
- **A GIF animation that cannot be judged now says why in the log.** A card's GIF can switch with a durability (a different loop when a tool is nearly used up, a lamp that is lit). If a game update had renamed one of the values that condition reads, or a mod author had put a condition on a slot the card does not use (a stat that is switched off, or one with no maximum), the card would simply have stayed on its normal GIF with nothing in the log. The framework now writes one warning, naming the card and the slot or the missing value, the first time it meets one. A card whose condition works animates exactly as before and logs nothing new.
- Technical: `Gif/GifAnimationService.cs` (2026-11-15 audit W8, plan row P10-3): `DurabilityConditionPasses` reads `CardData.MaxLiquidCapacity`, `DurabilityStat.MaxValue` and `OptionalValue.Active` with `Reflect.TryGetMember` (was `Reflect.GetFloat` and `Reflect.GetMember`, which give 0 or null for a missing member). A missing maximum calls `WarnOnce("<member>-missing", ...)` naming the type, member and slot and returns false; an `Active` that does not read as a `bool` calls `WarnOnce("Active-missing", ...)` and stays fail-open as before; a stat that is inactive, or a maximum of 0 or less, calls `WarnOnce("slot-off:" + uid + ":" + idx, ...)` naming the card and slot and returns false. The normalized range test stays silent, and the latch is the existing `_warned` set (the watch loop re-asks about once a second). Gates: `Development_Tools/Tests/Framework-WarningSweep-2026-11-18.Tests.ps1` (W8, source structure and behaviour from the built DLL) and three new `Framework-ReflectedSignatures.Tests.ps1` rows (`CardData.MaxLiquidCapacity`, `DurabilityStat.MaxValue`, `OptionalValue.Active`); `Development_Tools/Lts/ReflectedNames.json` is unchanged (no lookup string added or renamed). No shipped mod card has a GIF condition on an inactive stat or a stat with no maximum.
- **Drops added by a mod's `DropInjections.json` now say so in the log if a game update breaks the way they are found.** A mod can add items to the drops of a forage, dig or similar action on locations it names by card, by name or by tag. If a game update had renamed one of the parts the framework reads to find those locations and actions, every such rule would have quietly matched nothing, and the only trace was the line reading "0 drop(s) appended", which does not say why. The framework now writes one warning, naming the missing part and what stopped working, the first time it meets one. Nothing changes in play on the current game version, and a location or action that simply has an empty name stays silent.
- Technical: `Injection/DropInjector.cs` (2026-11-15 audit W3, plan row P10-7): new `WarnMemberMissing` (one `WarnOnce`, keyed per type and member, with one sentence per member from `MissingEffect`) is called for the seven game members the location and action read chain reaches by name: `CardData.DismantleActions`, `CardAction.ProducedCards`, `CardData.CardName`, `CardData.CardTags` and `CardAction.ActionName` when their `CardUtil.GetCachedField` lookup comes back null, and `LocalizedString.LocalizationKey` and `.DefaultText` when `GetStringMember` finds neither a field nor a property (after its per-(type, member) cache, which the 2026-11-14 M1 fix keeps). Never on a value: a member that is present and holds null or empty stays silent, and every lookup and read is otherwise unchanged. Gates: `Development_Tools/Tests/Framework-WarningSweep-2026-11-18.Tests.ps1` (W3: source structure plus behaviour from the built DLL on stand-in objects) and six new `Framework-ReflectedSignatures.Tests.ps1` rows (`CardData` `DismantleActions`, `CardName`, `CardTags`; `CardAction` `ActionName`; `LocalizedString` `LocalizationKey`, `DefaultText`; `CardAction.ProducedCards` is already pinned by the `Portal/PortalService.cs` row).

- **Three more places where a skipped step could go unnoticed now say so in the log.** The framework lets mods refuse an NPC's move (Community Mod Chest and Far Territory use this to keep agents off a board). If a game update had renamed a part that refusal hook attaches to, the hook would not have been installed and every such refusal would have stopped working, with only a line most players never see; that line is now a warning. A mod's `Characters.json` entry that names no character (the name missing, empty or not text) was dropped without a word; the framework now warns once for each such entry, naming the mod and which entry it was. And when two mods' move-refusal checks both failed, only the first failure was reported, because the warning was filed under the check's short name alone; each is now reported once under its full name. Nothing changes in play on the current game version, and which moves a refusal blocks is untouched.
- Technical: `Patching/MoveGuardPatch.cs` (plan row P10-13; no audit id, recorded in the W7 line of `.audit/summary.md`): the two install-skip lines in `ApplyPatch` (game types not found; `GameManager.MoveNPC(InGameNPC, EnvID)` not found) are `Log.Warn`, were `Log.Debug`. `Injection/CharacterRosterInjector.cs`: `ParseManifest` takes the mod name (`ParseManifest(string json, string modName)`, passed from `InjectAll`) and warns, naming the mod and the entry's place in the list, before the same `continue` for an entry with no, an empty or a non-string `Character`; every other early-out is as it was. `Api/Npc.cs` `EvaluateMoveGuards`: the thrown-guard `WarnOnce` is keyed on the declaring type's full name plus the method name, and the message names both. Gate: `Development_Tools/Tests/Framework-WarningSweep-2026-11-18.Tests.ps1` (W7b: source structure and behaviour from the built DLL; the W7 `ParseManifest` spec and fixture follow the new signature and level). `GameManager.MoveNPC` is already pinned by the `Api/Npc.cs` row of `Framework-ReflectedSignatures.Tests.ps1`. No shipped mod has a `Characters.json`, so none logs the new line.
- **Two map features that a future game update could have broken the wrong way now fail the safe way and say so.** A mod can put a board card on a location only while a quest is running (a `QuestActive` conditional drop). If a game update had renamed the part the framework uses to ask whether the quest is finished, the framework would have read every started quest as still running and spawned those cards on every arrival and every new day, forever, with nothing in the log. It now leaves those cards off and writes one warning naming what is missing. Separately, a path that a challenge card blocks and the player clears (a CardPresence sealable gate) is meant to stay open whenever the framework cannot read the saved state; if a game update had renamed the part it reads, a path the player had already cleared could have sealed itself again. It now keeps the path open and writes one warning. Nothing changes in play on the current game version, and no shipped mod uses either feature today.
- Technical: `Injection/ConditionalDropService.cs` (2026-11-19 audit W2, plan row P10-15): `IsQuestActive` hands the resolved quest to the new `QuestReadsActive`; a null `QuestLog.QuestComplete(bool)` lookup, or a result that is not a `bool`, now calls `WarnOnce` keyed on the quest type and returns false (was `completeMethod?.Invoke(...)` read through `is not true`, so it returned true); a `QuestStarted` that is not true still returns false and warns once only when `CardUtil.FindProperty` and `CardUtil.FindField` both miss the member, never on a false value. `Injection/SealableGateService.cs` (2026-11-19 audit W4, plan row P10-17): `EnvSaveContainsCard` hands the matched env-save entry to the new `EntryContainsCard`; a missing `<entry type>.ContainsCard(CardData)`, a result that is not a `bool`, a missing `GameManager.EnvironmentsData` field, a value that is null or not a dictionary, and a throw (was a Debug line, then false) each call `WarnOnce` and return true, the open side of the class's fail-open contract; the answers (an empty argument, no run, a card UID that resolves to no card, no entry for that environment) still return false silently. Each file gains a `HashSet<string>` `_warned` latch with `WarnOnce`, never cleared per run. A healthy read answers exactly as before. Gates: `Development_Tools/Tests/Framework-WarningSweep-2026-11-18.Tests.ps1` (P10-15, P10-17: source structure plus behaviour from the built DLL on stand-in quests and env-save entries) and three new `Framework-ReflectedSignatures.Tests.ps1` rows (`QuestLog` `QuestStarted`, `QuestComplete`; `EnvironmentSaveDataByReference` `ContainsCard`; `GameManager.EnvironmentsData` is already pinned by the `Util/CardUtil.cs` row); `Development_Tools/Lts/ReflectedNames.json` rebuilt (one site count).
- **Three more places where a game update could have left something stuck or half-working, without a word in the log, now say so.** When a mod handles an action itself and cancels the game's, the framework puts the game's screen state and the card's "busy" flag back so the game is not left stuck; if a game update had renamed either one, that restore would have silently done nothing. The framework also writes a hand-built improvement into the saved list of built improvements the moment its last stage completes, so quitting right after it keeps it; if a game update had renamed the call it uses, that step was skipped without a word (the connection the improvement opens still opened). And a drop that a mod's `DropInjections.json` adds to a forage or dig action is filled in with its item count and chance by name: if a game update had renamed one of those, the drop would still have been counted as added but would have dropped nothing, or dropped every time. The framework now writes one warning naming the part in each case, and does not add a drop it cannot fill in. Nothing changes in play on the current game version.
- Technical: `Api/ActionRouter.cs` (2026-11-19 audit W1, plan row P10-14): `SetGameState` hands the manager to the new `ApplyGameState`, which calls `WarnOnce` (new `_warned` latch) keyed on the manager type when `GameManager.CurrentGameState` is missing, is not an enum or is a property with no setter, and keyed on the state name (was a `Log.Debug` line) when `Enum.Parse` or the write throws; `SetIsPerformingAction` reads the bool `Reflect.SetMember` returns and warns once per card type on false; `gm == null` (the main menu) and a null card stay silent. `Patching/ConnectionGatePatch.cs` (W3, plan row P10-16): `RegisterIfComplete` hands the call to the new `TryStartBuildingImprovement`, which warns once (new latch) naming `GameManager.StartBuildingImprovement` when it is not found and `InGameCardBase.CardEnvironment` when that read is null, and skips the call; the "not a blueprint improvement" and no-GameManager returns stay silent. `Injection/DropInjector.cs` (W5, plan row P10-18): the `CardDrop.Quantity`, `CardDropChance.Active` and `CardDropChance.BaseDropChance` writes (were `?.SetValue`) go through the new `GetWriteField`, one `WarnMemberMissing` warning per type and member with a sentence each in `MissingEffect`, and `AppendDrop` returns `AppendResult.Failed` before it creates the drop when any is missing, so the `N drop(s) appended` summary stays truthful. A healthy read or write is exactly as before. Gates: `Development_Tools/Tests/Framework-WarningSweep-2026-11-18.Tests.ps1` (P10-14, P10-16, P10-18: source structure plus behaviour from the built DLL on stand-in managers, cards and drop types) and six new `Framework-ReflectedSignatures.Tests.ps1` rows (`GameManager` `CurrentGameState` and `StartBuildingImprovement`; `InGameCardBase` `IsPerformingAction`; `GameStates` `PLAYINGCARD` and `SELECT`; `CardDrop` `Quantity`); `Development_Tools/Lts/ReflectedNames.json` rebuilt (one site count).
- **A warning about a bad character entry now says which mod it came from.** A mod's `Characters.json` can put a character on the Fates list, the Ways list or both. An entry naming any other list is skipped with a warning, and that warning was the only one of its kind that did not say which mod's file it was in, so two mods with the same mistake wrote the same line. It now names the mod, as the other warnings about that file do. No mod in this repo ships a `Characters.json`, so nothing logs it today.
- Technical: `Injection/CharacterRosterInjector.cs` (2026-11-19 audit W9, plan row P10-22): the unknown-`Roster` `Log.Warn` in `ParseManifest` opens `[CharacterRosterInjector] {modName}: `, the shape of its sibling no-Character warning; nothing else in the method changed. Gate: `Development_Tools/Tests/Framework-WarningSweep-2026-11-18.Tests.ps1` (P10-22: source structure plus behaviour from the built DLL; the W7 and W7b specs are unchanged).
- **Two cards that share one animation each keep their own loop setting.** A card's GIF definition says whether its animation loops or plays once and holds its last frame. Several cards can name the same GIF file, and the framework keeps one copy of the decoded frames for all of them; the loop setting was written onto that shared copy each time a card picked its animation, so when two such cards disagreed, whichever card was checked last (the framework re-checks some cards once a second) decided for both, and a play-once animation could start looping or a looping one stop. Each card now keeps its own setting. No mod in this repo ships two cards that disagree, or any play-once animation, so every animation you see today plays exactly as before.
- Technical: `Gif/GifAnimationService.cs`, `Gif/GifPlayer.cs`, `Gif/GifFrameSet.cs` (2026-11-19 audit W8, plan row P10-21): `ResolveFrameSet` and `ResolveLive` return the new public `GifSelection` (the shared `GifFrameSet` plus the matching `CookingGif`, `ConditionSets[].Gif` or `CardGif` play definition's `Loop`; `default` for no GIF) and no longer write `GifFrameSet.Loop`; `ShowFrameSet` and `ApplyGif` pass the value to `GifPlayer.SetFrameSet(GifFrameSet, bool)` (was `SetFrameSet(GifFrameSet)`), which keeps it in a per-player `_loop`: the same frame set is still never restarted (only the value is taken), and a new one takes it before `PlayLoop` starts. `PlayLoop` reads `_loop` (was `_current.Loop`); the watch loop resolver is a `Func<GifSelection>` and its comparison holds the frame set and the loop value. `GifFrameSet.Loop` stays as the decode-time default (the two `GifLoader` decoders set it true) and is written nowhere else. No `.cs` file outside the framework (and its `Mod_Repos` export copy) names `GifPlayer` or `GifFrameSet`. Gate: `Development_Tools/Tests/Framework-WarningSweep-2026-11-18.Tests.ps1` (P10-21: source structure, self-demonstrations, and behaviour from the built DLL for `CardGif`, `CookingGif` and a no-condition `ConditionSets` entry; `GifPlayer` is a MonoBehaviour, so its half is source structure only).
- **Quitting to the main menu no longer writes spawn warnings, an encounter guard's chance written as "40" is read, and two guard messages say what they mean.** A mod's spawn trigger that is meant for outdoors waits while you are inside and fires when you step out. If you quit to the menu while one was waiting, the framework took the menu for "outdoors" and tried to fire it there, which wrote an info line and a warning per trigger to the log (nothing spawned, and the next run was not affected); a waiting spawn is now simply dropped when no run is loaded. An encounter guard file that wrote its chance in quotes (`"SuppressChance": "40"`) had the chance ignored, so the guard stopped every encounter it covers; the number is now read, and a chance that is not a number at all is reported with the mod, the file and the value (the guard keeps the full 100). A guard file that is not a single JSON object was reported as missing its guard lists; it now says the file is not an object. And when one animal tries the same attack in two different ways in the same moment, a guard with a percent chance now rolls for each attempt instead of once for both. Every guard file shipped in this repo writes its chance as a number, so the chances you play with are unchanged.
- Technical: `Triggers/TriggerService.cs` (plan row P10-24, found by the P10-23 coverage read): `PollUpdate` clears `_pendingSpawns` and sets `_wasInstanced` false, with no log line and no spawn attempt, when `GameQuery.DayTimePoints < 0` (the no-run signal `Gate.DaysRolledOver` already reads; -1 with no `GameManager`), before the drain check, and runs the drain and the board-state latch only otherwise; it does not return, so the day gate still resets. During a run a step from indoors to outdoors drains exactly as before, and `TrySpawn`'s null-instance `Log.Warn` stays as the guard for any other caller. `Loading/EncounterGuardLoader.cs`: `ParseGuard` reads a present `SuppressChance` through the new `TryReadChance` (a double, which is the only shape `MiniJson` gives any JSON number, whole numbers included; or a string parsed with `NumberStyles.Float` and the invariant culture; never NaN or infinity), then the same 0 to 100 clamp; any other value keeps 100 and is recorded in the new `GuardDef.UnreadSuppressChance` (`DescribeJsonValue`), which `LoadAll` warns about naming `{mod}/{file}` and the value. `LoadAll` warns "the file's root is not a JSON object" for a `ParseGuard` null of its own (was the shared "missing GuardCardUids and GuardEnvironmentUids" line, which stays for an object with neither list). `Patching/AgentEncounterGuardPatch.cs`: the `IsSuppressed` verdict key holds the start source between the agent instance and the encounter (was instance and encounter only), since a duty's encounter is dropped by the `CardAction` `StartEncounterDutyAction.StartDutyAction` builds itself and never passes `NPCAction.ToAction`, so the two hooks never judge one start; repeated `CanBePerformed` asks of one duty still share a verdict. Gate: `Development_Tools/Tests/Framework-WarningSweep-2026-11-18.Tests.ps1` (P10-24: source structure, self-demonstrations, and behaviour from the built DLL for (a), (b) and (c); five P10-23 specs updated to the new behaviour); `Development_Tools/Lts/ReflectedNames.json` is unchanged (no lookup string added or renamed).

### Changed

- **Documentation for mod authors corrected, and the world map's log lines use a plain hyphen.** The README no longer says Advanced Copper Tools and Herbs and Fungi add a portal world (only Community Mod Chest does), and it marks the `QuestActive` drop condition as never confirmed in game.
- Technical (framework plan rows AF3, AF7, AF11, AF12, AF15, AF16, AF17; 2026-11-22 audit W1, W5, W10, W11, W14, W15, M1): `Api/ContentRegistry.cs` `Register(ScriptableObject)` doc says a same-named object is taken over (the call is unchanged; the non-UID loader relies on it); `Api/GameQuery.cs` `CardsInPlayerEnvOfType` doc reads `4=Environment`; `Documentation/CSFF_Map_Travel_System.md` notes that the `CardPresence` gate model has had no shipped consumer since `262657e92` and was last confirmed in game on 2026-08-14, and marks `QuestActive` unconfirmed, as `README.md` now does; `Documentation/CSFF_GIF_Authoring.md` names the real patch targets and the synchronous registration after the GifLoader phase; `README.md` portal-world sentence names Community Mod Chest only; every em-dash in the 15 worldmap-module files (Modules.json `worldmap`, 356 characters, log strings and comments) is a hyphen. Gate: `Development_Tools/Tests/Framework-AuditSweep-2026-12-01.Tests.ps1`.
- **Small housekeeping, with no change in play.** Nine lookups for game parts that the current game version does not have are gone: a troubleshooting survey for NPC manager types that never existed (it ran only with `VerboseLogging` on and always found nothing), a second route for finding blueprint sub-tabs, and old-format drop fields that were read or written on produced cards, on the Portal Hub's travel drops and on cloned location cards. Each always came back empty, so every card, drop, blueprint tab and portal trip behaves exactly as before.
- Technical (plan rows P10-9, P10-10, P10-11; the names come from `Development_Tools/Lts/ReflectedNames.triage.json`): `Injection/NPCAgentActivationService.cs` loses `SurveyNpcManagerComponent` and its call (it probed the types `NPCManager`, `WorldNPCManager`, `AgentManager` and `NPCScheduler`, none of which the game declares; the other four surveys and the `if (Log.Verbose)` gate stay); `Injection/BlueprintInjector.cs` `AddTabObjectRecursive` loses the `SubGroupsWarpData` fallback and its `foundAnySubGroup` local (the `SubGroups` recursion stays); `Loading/ProducedCardService.cs` loses the `CardWarpData`, `CardWarpType`, `DroppedCardWarpData` and `DroppedCardWarpType` reads and writes in `TryBuildLegacyDroppedCards` and `CleanProducedCardsOnAction` (a drop is kept if and only if its card resolves, as before), with the `CachedFieldNative` helper and `AllInstance` flags that only they used; `Injection/WorldMapInjector.cs` loses `_cdField_WarpData` and its write; `Loading/CardCloneService.cs` `ActionProducesAnyUid` loses its `DroppedCardWarpData` string match. `CardsDropCollection`, `CardDrop` and `CardTabGroup` declare none of these members in the decompile of game version 0.69e, so each removed branch only ever read null. `Development_Tools/Lts/ReflectedNames.json` rebuilt; seven triage entries deleted, and the two `DroppedCardWarp*` reasons now name only `Sirus23_Mod_Collection/Patcher/GameLoadPatch.cs`. Gates: `Development_Tools/Tests/Framework-WarningSweep-2026-11-18.Tests.ps1` (DeadNames) and `Lts-ReflectedNames.Tests.ps1`.
- **More housekeeping, with no change in play.** An empty piece of portal code that did nothing (it was written empty and stayed that way) is gone, along with the line that started it, and two code comments that pointed at a portal document deleted in July now point at the README's "Portal worlds" section and the map design document. Portal travel never went through the removed piece: it is the game's own environment change, so what you hold and wear travels with you and what is on the floor stays.
- Technical: `Portal/PortalTravelPatch.cs` deleted (2026-11-19 audit W7, plan row P10-20; born a no-op in `6995619f3`, its only commit) with its `Plugin.cs` call and two-line comment and its name in the `portal` summary of `Modules.json`; `Portal/PortalService.cs` `StartEnvironmentTravel` now says why travel needs no patch (vanilla `ChangeEnvironment`: slot items travel, floor and placed items stay). The class summaries of `Portal/PortalService.cs` and `Portal/MapModLoader.cs` (2026-11-19 audit W6, plan row P10-19) cite `README.md` "Portal worlds" and `Documentation/Design/Unified_Map_Expansion_Design.md` section 9 instead of `Documentation/Portal_Hub_System.md`, deleted in `7cf5243374`; the "see also" link and the DropInjections paragraph's pointer in `Documentation/CSFF_Map_Travel_System.md` are repointed the same way. Gate: `Development_Tools/Tests/Framework-WarningSweep-2026-11-18.Tests.ps1` (P10-19, P10-20: source structure).

## [2.29.3] - 2026-11-18

### Fixed

- **For mod authors: `EnvPreCreate.json` now refuses a UID that is not an Environment card.** Before, any loaded card UID was accepted, so an item, liquid or location UID typed there by mistake added a junk environment entry to every save made with the mod. Such an entry is now skipped at load with a warning that names the mod, the entry, the UID and what the UID really is. A list of real environment cards (CardType 4) behaves exactly as before; Community Mod Chest's and Far Territory's lists are all environment cards.
- Technical: `Injection/EnvPreCreateTable.cs` (`BuildWithTypeCheck`), `Injection/EnvPreCreateService.cs` (`DescribeNonEnvironment`), README "Declarative files". Gate: `Development_Tools/Tests/Framework-WarningSweep-2026-11.Tests.ps1` (W2).
- **Several places where a future game update could have broken something without a word in the log now say what broke.** Nothing changes in play on the current game version: each of these only matters if a game update renames something the framework reaches by name. A stale starting-board override on a mod perk, a mod animal that never appears or cannot feed, and a spawn trigger that ignores its on-board limit would each have happened silently; each now writes one line naming the missing game member and what stops working.
- Technical: `Loading/PerkRelocationService.cs` (W1, warn on a missing `CharacterPerk.OverrideEnvironment`); `Animals/ReflectedField.cs` (new, log-once guard) used by `Animals/AnimalAssetFactory.cs`, `SpawnRegistrar.cs`, `DutyBuilder.cs`, `TameInteractionBuilder.cs` and `TrapIntegrator.cs` in place of `field?.SetValue` (W4: a species whose stat fields are missing is not generated, spawn registration is not patched without `NPCAgentSpawnSettings.SpawnedAgent`, and a feed action whose item-selection fields are missing is skipped); `Triggers/TriggerService.cs` (W5, warn once per (type, member) when `GetMemberValue` resolves nothing, and when `GameManager.AllCards` is not a list). Gate: `Framework-WarningSweep-2026-11.Tests.ps1` (W1, W4, W5).
- **Catch-up batching can no longer under-decay cards if one of its hooks fails to install.** Entering a place after a long absence replays the missed time in batches (`[Performance] CatchUpBatchTicks`). If a game update had stopped one of the batching hooks from installing, the replay would still have been shortened but not scaled back up, so food, fires and tools would have aged several times too slowly on every long trip, with only a startup warning. Batching now switches itself off in that case (the replay is exact, only slower) and says so once. With every hook installed, as on the current game version, nothing changes.
- Technical: `Patching/Performance/CatchUpTickBatching.cs` (W3): `Configure` stores its install result (every hook plus `GameManager.CatchingUpEnvData`) in `_hooksInstalled`, and `ArmForHop` returns on it before it writes `LastUpdatedTick`. This also stops the diagnostics-only `BatchSizeOverride` from compressing a hop when `CatchUpBatchTicks=0` installed no hooks. Gate: `Framework-WarningSweep-2026-11.Tests.ps1` (W3).
- **The framework no longer writes a warning into the log at every launch on game version 0.69e.** One of its speed-ups reuses a small array that the game's ambience effect used to create on every frame. Game version 0.69e stopped creating it, so there is nothing left to reuse, and the framework reported that as a warning each time the game started. It was never a fault and nothing changes in play. The framework now mentions it only with `VerboseLogging` on, and still warns if a later game version creates such an array again in a form the speed-up cannot reach. The `[Performance] AmbienceArrayReuseEnabled` setting stays; its description and the README now say it does nothing on 0.69e.
- Technical: `Patching/Performance/AmbienceArrayReuse.cs` (2026-11-13 audit W1): the transpiler counts the `newarr System.Single` instructions it meets; none at all is a Debug line, one or more with no `ldc.i4.3` before it is the Warn. It finds its own `Cached` field with plain reflection, so it runs outside the game. Gate: `Development_Tools/Tests/Framework-WarningSweep-2026-11-14.Tests.ps1` (W1, the transpiler run on hand-built IL from the built DLL).
- **For mod authors: an encounter guard's `GuardEnvironmentUids` now match in any letter case.** A guard file (`EncounterGuards/*.json`) lists the environments it is active in. That list was compared exactly, while the guard's card, encounter and agent lists already ignored case, so an environment UID typed with different capitals never matched and nothing in the log said so. No guard shipped by these mods was affected.
- Technical: `Loading/EncounterGuardLoader.cs` (2026-11-13 audit W2): `GuardDef.GuardEnvironmentUids` is built with `StringComparer.OrdinalIgnoreCase`. Gate: `Framework-WarningSweep-2026-11-14.Tests.ps1` (W2, `ParseGuard` from the built DLL).

### Changed

- **A little less work at every run start for players with a mod that adds NPCs or animals.** The framework's NPC troubleshooting surveys ran on every new run and every save reload, though their output only shows with `VerboseLogging` on. They now run only when it is on.
- Technical: `Injection/NPCAgentActivationService.cs` (W6): the five survey calls in `OnGameManagerInitialized` sit inside `if (Log.Verbose)`; the one-time encounter-fire diagnostic registration is unchanged. Gate: `Framework-WarningSweep-2026-11.Tests.ps1` (W6).
- **Small housekeeping, with no change in play.** Loading a mod's `DropInjections.json` does a little less repeated work, the Portal Hub's travel actions are built with a little less, an unused helper is gone, and a one-time line about an NPC's button row moved out of the normal log.
- Technical (2026-11-13 audit M1, M2, M3, M5): `Injection/DropInjector.cs` reads `CardName` through `CardUtil.GetCachedField` and caches `GetStringMember`'s field-or-property lookup per (type, member); `Portal/PortalService.cs` reads the action type's field list once, not once per registered world, and loses the uncalled `FindField`; `Patching/BugFixes/NPCActionRowOverflowFix.cs` writes its one-time layout line at Debug. README "Declarative files" now names all the card groups `TagGroups.json` ships (W4). Gate: `Framework-WarningSweep-2026-11-14.Tests.ps1`.

## [2.29.2] - 2026-11-11

### Changed

- **For mod authors: a roaming animal can be kept away by more than one card, so a mod can close a duplicate-companion gap.** In an `Animals/*.json` manifest, `Spawn.SuppressWhileCardOnBoard` names one card. That is not enough when two different cards both mean "the player already has this animal", such as a tamed companion and the young animal that grows into one: with only the young one on the board the wild animal still came and could be tamed, and the young one then grew into a second companion. A manifest can now add `Spawn.AlsoSuppressWhileCardsOnBoard`, an array of more card UIDs. The wild animal stays away while any listed card is on the board, and its return delay (`SuppressedRespawnTicks`) starts only once none of them is. This is the framework half of that fix and changes nothing by itself: a manifest that does not use the key behaves exactly as before. Sirus23 1.22.14 uses it for its hawk and owl. The key is only valid beside `SuppressWhileCardOnBoard`, which stays a single string, and every entry must be a real card, or the species is rejected at load with the field named. A framework older than 2.29.2 ignores the key and keeps the one-card behaviour. Field reference: `Documentation/Design/Animals_Schema.md`.

## [2.29.1] - 2026-11-08

### Added

- **The Interop Registry is now published** (`Mod_Repos/CSFF_Mod_Framework/Interop_Registry.md`, owner decision K7). The modder guide's "ask on Nexus" line now points third-party authors at the published registry first.
- **New `Api.NpcDuties`**: a public `NPCDuty`/`MoveDutyAction`/`NPCDutyRef` graft surface (`NewDuty`, `NewMoveAction`, `SetActionSequence`, `BuildDutyRef`, `ToDutyRefArray`, `EmptyCondition`, `EmptyWeights`, `BuildHourWindow`, `SetEnumField`, `SetDutyConditions`) for a mod that hand-builds an engine duty at runtime, taking and returning `object` since a content mod's Assembly-CSharp reference cannot name these types directly (fleet plan section 10, row 2). Replaces the byte-identical (or log-prefix-only) copies of `EmptyCondition`, `EmptyWeights` and the enum-by-name setter that Community Mod Chest's `AshPartnerDutyPatch.cs`, `CottageResidentWorkDutyPatch.cs` and WaterDrivenInfrastructure's `MillDutyPatch.cs` each carried. See README.md "C# API" table for the modder-facing summary.
- **New `EnvPreCreate.json` surface**: a mod lists its non-clone environment UIDs and the framework pre-creates their `EnvironmentsData` entry as every run starts, so a player's first visit always finds the board's default cards. This replaces Community Mod Chest's `Patcher/InteriorEnvSaveDataPatch.cs` and Far Territory's `Patcher/EnvSaveDataPreCreate.cs` (fleet plan section 10, W0.10 row 3). See README.md "Declarative files".
- **New `FrameworkEvents.RunStarted` event**: fires on every `GameManager.OnGMInitialized` (every run start or save reload), the once-per-process subscription made internally from `LoadOrchestrator.Execute`. A mod that used to reflect-subscribe its own handler to `OnGMInitialized` can subscribe to this instead (fleet plan section 10, W0.10 row 6). Five existing call sites across Community Mod Chest, Water-Driven Infrastructure and Advanced Copper Tools were migrated onto it.
- **New `Api.Npc.RegisterMoveGuard(refuse)`**: a registry of predicates asked on every attempted `GameManager.MoveNPC`, returning true to refuse the move, so a mod no longer patches `MoveNPC` itself (the framework's `Patching/MoveGuardPatch.cs` owns the one prefix; fleet plan Fleet APE Port, row 11). Community Mod Chest's `GuardTerritoryLeashPatch` (its move half) and `WildlifeIndoorGuardPatch` and Far Territory's `OwlIslandGuard` were migrated onto it, with no behaviour change intended.
- **New `Api.Localized.Text(key, englishDefault)` / `Api.Localized.Format(key, englishDefault, args...)`**: plain current-language text with an English fallback, for a log line, a UI label or an interpolated message - the same shape as QuickTransfer's own `OverlayText.Get`/`Format`, now available to any mod that already references the framework (fleet plan section 10, W0.10 row 5). Six existing hand-rolled `LocalizationManager.CurrentTexts`/`GetText` call sites across Community Mod Chest and Harsh Wilds and Sirus23 Mod Collection were migrated onto it. QuickTransfer's and UtilityBelt's own `OverlayText` and RepeatAction's `Messages` stay independent (the research doc's own exclusion - they take no framework dependency today). Mod_Update_Manager's `UpdateManagerUI` also stays independent: it has no `CSFFModFramework` reference by design (a standalone utility that must work even without the framework installed), so this is not a dedup site for it.
- **For mod authors: `GameQuery.IsInPlayerEnv(card)` is now public.** It returns true when a live card is on the board the player is on. `GameManager.AllCards` holds every card in the save, so a scan over it must pair a UID match with this test. Community Mod Chest and Sirus23 now call it in place of their own copies.
- **You can hide the Portal Kit blueprint (suggested by rinpine).** A new setting, `[General] ShowPortalBlueprint` (default `true`), leaves the Portal Kit out of the blueprint list (Magic > Implements) when set to `false`, for players who have the framework only because another mod needs it and do not use portals. Only the blueprint goes: Portal Hubs you have already built and a Portal Kit you already hold keep working, and the Arcane Wayfinder perk still gives its kit. No mod needs the blueprint itself: Community Mod Chest's village is also reached by the River Bridge, the Village Pathfinder trait or swimming the river, so the setting stays yours to choose with it installed. Quit to desktop and relaunch after changing it.

### Changed

- **The off-screen card throttle is now off by default (reported by Chiwei).** Chiwei found the game stuttered noticeably less over a long session with the framework's performance options turned off. The one measurement of this option on game version 0.69c (four runs on one late-game save, `Documentation/Benches/Framework_Perf_069c/`) found no gain from it: frames took as long with it on as off, inside the run-to-run noise. With nothing shown for it and a player report against it, `[Performance] OffScreenCardThrottleEnabled` now defaults to `false` and off-screen cards update every frame as in the unmodded game. Whether the throttle itself caused the stutter is not measured. A settings file that already exists keeps the value written in it, so to take the new default on an existing install set it to `false` (or delete the line and relaunch). The other performance options keep their defaults: the catch-up options act only when you enter a place, and the rest (the animation pool size, quiet animation logs, the slot-warning removal and the ambience array reuse) remove work the game would otherwise do; none of them has been measured against stutter either.
- **A Metal Nail weighs 100 (was 30), suggested by Chiwei.** A nail is made from one nugget and smelts back into one, and a vanilla copper nugget weighs 100, so the nail now weighs what its metal does. Its price is unchanged (375 in copper, 1500 in iron).
- For mod authors: a card whose `CardImageWarpData` names a picture that is not found now logs one warning with the picture name and the card's UID. Before, the card showed blank with nothing in the log. A missing durability icon logs only with verbose logging on.

### Fixed

- **The Lamp Oil blueprint's help now describes the Lamp Oil recipe.** It used to describe only melting fat into a bowl. It now says what the press takes (a clay bowl holding at least 280 hot liquid fat, a Cloth and a Heavy Stone) and what it gives (a bowl of Lamp Oil and 8 Stearin Cakes, keeping the bowl), in English and Chinese.
- The Lamp Oil blueprint no longer adds its Lamp Oil a second time on top of the oil the fat becomes (its result amount is now 0, as for any liquid a recipe makes in a container it keeps, since the game adds that amount on top). Nothing changes in play: the clay bowl holds 300, so a press already gave exactly a full bowl and still does.

## [2.29.0] - 2026-10-30

### Added

- **Lamp Oil is now a framework card, and the lamps take it.** Suggested by Chiwei, whose Additional Processing Equipment makes Lamp Oil (melt fat, press it with a cloth and a heavy stone) but without the oil tag, so it never mixed with hemp-seed oil in a lamp and the oil recipes of other mods could not use it. The framework now ships Lamp Oil under Chiwei's own ID (`APE_LQ_LampOil`, so an APE save needs no migration), listed in the framework's Oil group by its ID: the group Metal Lantern, Lantern Oilwell, Copper Brazier, Copper Oil Flask and Ceramic Lamp read for a bowl of liquid, next to melted fat. A bowl of it pours into a lamp in proportion to the liquid (half a bowl gives half the fuel) and keeps the bowl; it carries no oil tag on purpose, because a bowl holding a tagged liquid was also taken for a bowl-of-oil item and gave a full refuel for half a bowl. It is no longer food or meat: the wild-meat, plate and cook tags Chiwei's copy carried are gone, as the herbal oils lost theirs. The framework hosts the recipe with it, so the card is never dead without a content mod: the Lamp Oil blueprint (Survival > Fire), a Mince action on raw fatty and lean fish meat (a knife gives fat and fish scraps; added beside the base game's own actions, not in place of them) and the clay bowl picture. The same recipe also makes the Stearin Cake Chiwei's recipe makes, below. With Additional Processing Equipment 0.1.06 or older also installed, its Lamp Oil and recipe load instead (the framework skips a card another mod also ships) and keep their old tags until it drops them; nothing doubles.
- **The Stearin Cake is now a framework card too.** Suggested by Chiwei, whose Additional Processing Equipment presses it from fat beside the Lamp Oil. The framework ships it under her own ID (`APE_StearinCake`, so an APE save needs no migration) and the Lamp Oil recipe makes 8 of them with every press. A Stearin Cake does what her card does: seal a clay storage pot, refuel a torch, waterproof a leaking waterskin, treat leather skins. It is also added to the base game's "Fat or Wax" and "Waterproofing Agent" groups, so it can be the wax of a candle or the waterproofing of a bow, wherever the base game asks for either (the patches add to the two groups and never replace them). Which tags it carries is an open question for Chiwei: it keeps only the two that something needs it to have (fires take it as fuel, and the preserving effect of storage containers acts on it) and drops the animal-feed, trap-bait, fishing-bait and wild-meat tags her copy carried, which would let chickens, traps and owls eat it. The picture is vanilla's Fat chunk recoloured to wax. With Additional Processing Equipment 0.1.06 or older also installed, its card (all of its tags) and recipe load instead, and each group lists the card once.
- **Brine and Concentrated Brine are now framework cards, and salt dissolves in water.** Suggested by Chiwei, whose Additional Processing Equipment makes salt water. Drop salt on a container of water (a bowl, a pot, a pickle vat) and the water becomes **Brine**; more salt makes it saltier, and at full saltiness it becomes **Concentrated Brine**, which salts food left in it. Both use Chiwei's own IDs (`APE_LQ_SaltWater`, `APE_LQ_SaltSyrup`), so an APE save needs no migration. There is now one plain brine across the mods: Herbs and Fungi's pickle vats ferment in it, and its own Pickle Brine is retired (a saved vat of it loads as Brine). Each liquid draws the base game's clay bowl in its own colour.
- **Brine cures meat and fish.** Food soaking in Brine is salted (it spoils at three quarters of the speed, as salted food does), and raw meat or raw lean fish put in a Clay Bowl holding at least 100 Brine becomes **Meat in Brine** or **Fish in Brine**, then, about two days later, **Salt-Cured Meat** or **Salt-Cured Fish**. Out of the brine it stops curing and spoils like raw meat; **Rinse off the Brine** turns it back into raw meat or fish. Each piece soaking uses half a unit of brine every quarter hour. Salt-Cured Meat and Salt-Cured Fish moved here from Advanced Copper Tools under the same IDs, so cured food in a save is kept; newly cured pieces are salted and keep a third longer (a piece already in a save from before keeps its old, unsalted keeping); ACT's old recipe (raw meat and 2 Salt) is retired. The cure time and the brine it uses are placeholders: too short a cure would hand out long-keeping food cheaply, too long would let the meat spoil first, so they may be tuned.
- A card the framework hosts can now come with patches to base-game cards: the framework ships its own `GameSourceModify/` folder (the Mince actions and the clay bowl picture above), which the package now includes.
- **A mod's powder can now go into a jar, pouch or barrel and come back out, like salt and flour.** Suggested by Chiwei, whose Additional Processing Equipment needed a code patch of its own to make coarse sugar pour. The base game keeps its list of pourable powders where no mod file can reach it, so until now a mod powder could not be poured at all. A mod now lists its pairs in one small file and the framework does the rest: the powder pours in as its liquid form, and taking it out gives the powder back. The base game's own powders are untouched and always win. None of our mods ships a pair yet: Herbs and Fungi's ground herbs and mushrooms would need a liquid form of each first.
- A card that another mod's code turns into a powder (any powder, base-game salt and flour included) now pours its full amount, as a freshly made one does. Before, such a powder vanished when poured (the bug Advanced Copper Tools' Tea Station once had and fixed for itself).
- **The log now says when two mods overwrite the same thing in a base-game card.** When two mods both change the same field of the same card (say, the Flatbow's waterproofing stat) instead of adding to it, the second one silently wins and the first mod's change is lost. The framework now writes one warning naming both mods, the card and the field. It also warns when a mod ships its own crafting tab group that copies a base-game group by name or by its hidden ID, which can take that base-game tab's place. Each warning says what to do instead. Nothing changes in play: the warnings only report. None of our mods triggers either one; Additional Processing Equipment 0.1.06 triggers the tab-group one once, and the overwrite one as soon as another mod changes one of the nine base-game fields it replaces.
- **Metal sheets and nails now heat up, and a hard hammer raises their quality.** Suggested by Chiwei, whose Additional Processing Equipment heats and smiths its own sheet and nails. The framework's Metal Sheet and Metal Nail now do the same. In a stove or a forge they heat up and show as a Heated sheet or nail, with a glowing picture; outside one they cool down again (iron faster, unless it sits in a forge that is still at full heat). Each sheet or nail gets a few strikes, set by its metal: 1 for tin, 2 for copper and white bronze, 3 for ghost bronze and tin bronze, 4 to 6 for iron by its metal quality. Strike a heated one with a hard hammer (a metal or forge hammer, or a small stone) and it spends a strike and gains quality from your Smithing skill. Quality is a new number on the card; it does not change what a trader pays. A sheet or nail you already have keeps its metal and metal quality, starts at quality 0 and gets its strikes the first time the game updates it. Every recipe that takes a sheet or a nail takes a heated one or a cold one alike. A heated sheet and a cold one can still sit in one pile, as the base game's hot and cold metal bars do: the game piles cards of one kind whatever their temperature.
- **The Metal Sheet and Bronze Sheet recipes now need a hard hammer,** as Chiwei's smithed sheet does: a metal or forge hammer, or a small stone, where any hammering tool did before (a pickaxe, an axe or a knife among them). Your Smithing skill now adds to the quality of a sheet or a nail you make.
- **A metal sheet can now be cast.** Suggested by Chiwei, whose mod casts sheets in a mould. The new Cast Metal Sheet recipe (Metal & Clay > Metal Crafts) pours a Small Molten Crucible of copper, tin or a bronze into a mould of two mud bricks and two clay: one sheet of that metal, and the crucible comes back empty. Iron cannot be cast. Your Smithing skill adds more quality here than at the anvil.
- **A Tin Solder stick now lasts five recipes.** Suggested by Chiwei, whose solder is a tool with uses. Every recipe in Advanced Copper Tools and Water-Driven Infrastructure that takes solder now spends one use and keeps the stick, which is gone after its last use. The Tin Solder recipe makes one stick of five uses from a tin nugget, where it made two sticks that each did one recipe, so a nugget now covers five recipes instead of two. A stick you already have holds one use, which is what it was worth before.
- **Saves from Chiwei's Additional Processing Equipment keep their metal parts.** If you remove her mod, her Metal Sheet, Metal Nails and Tin Solder in a save (with their blank, cast and scrap forms) load as the framework's cards, her solder ball loads as a metal nugget, and her metal part recipes point at the framework's matching recipes. While her mod is installed nothing changes: her own cards load.
- **A mod's own metal sheet, nail or solder now fits the same recipe slots as ours.** Suggested by Chiwei, who asked for an overarching tag so a part from another mod could stand in for the shared one. A card that carries `tag_x_MetalSheet`, `tag_x_MetalNail` or `tag_x_Solder` now joins a group (Metal Sheet, Metal Nail, Solder) that every Advanced Copper Tools recipe slot for that part reads, beside the framework's own card, so it can be built into the same recipes. A sheet slot that only takes certain metals still only takes those: the group widens which cards fit, not which metals. A third party's solder should carry five uses in its first extra stat like ours; a solder card without it is not used up, because every recipe keeps the stick and spends one use.
- **A recipe can now ask that its parts be of one metal.** Until now a recipe that takes metal sheets in one slot and nails in another could be filled with a copper sheet and iron nails. A mod can now name the slots that must match, and a card of another metal than the parts already placed is refused the way the game refuses any card that does not fit: the slot does not light up, a drop does nothing and AUTO-FILL passes it by. It also holds across the stages of a recipe that remembers what an earlier stage used. No recipe uses it yet; the Large Metal Saw will be the first.
- **A mod can now keep a number on one card in your save.** Until now a mod could only remember what a card is made of in the card's eight stats (Quality, Metal Type and so on), and a card that already uses all eight had no room for a ninth. The framework now keeps named numbers on a single card (this one saw, not every saw), saved beside your save in a `CSFFModFramework` folder inside the save slot's own folder, one small file per save (AutoSave, LastDay, LastWeek and the rest each keep their own, so loading an older checkpoint loads its own values). A value can follow the card when it turns into another card, and can pass from a recipe's parts to what the recipe makes. When a card leaves the game its values are dropped at the next save, so the files do not grow. Deleting a save slot deletes its values; a save that has none (made before this version, or without the framework) simply starts with none. Advanced Copper Tools' Large Saw is the first user: it now shows the smithing quality of the sheets and nails it was built from. Owner decision K5 (fleet plan 6.3).
- **The framework now unpacks a mod's kit.** A kit card that hands over a set of cards when you place it (the Homestead Kit in Homestead Perks and the Founders Kit in Community Mod Chest) used to need code in each mod, and the two mods' copies had drifted apart. A mod now lists what its kit gives in one small file, and the framework spawns those cards, with the right quality and material, when the kit's action ends. Both Homestead kits now work this way and give exactly what they gave before: Homestead Perks 1.3.10 and Community Mod Chest 1.69.26 need this version, and on an older framework their kit would unpack into nothing. Community Mod Chest's kit also takes Homestead Perks' fix for the nails: it checks once that the Metal Nail card exists instead of logging 20 errors when it does not.
- **The framework now runs a mod's one-time stat reset.** Community Mod Chest and Sirus23 Mod Collection each clear the Comfort that their older versions wrote permanently into a save, once per save, and each did it with code of its own. A mod now lists such a reset in one small file and the framework does it. Both Comfort resets now work this way and still run once per save, each under its own marker, so a save that already had either reset does not get it again: Community Mod Chest 1.69.26 and Sirus23 Mod Collection 1.22.12 need this version, and on an older framework neither reset runs. Sirus23's reset now uses Community Mod Chest's safer write: Comfort's statuses update with it, and the save is marked done only after the reset is confirmed, so a reset that fails is tried again on the next tick instead of on the next load.

### Changed

- **One Metal Sheet recipe for copper and every alloy, one Forged Metal Nail recipe for every metal.** The Bronze Sheet recipe is folded into the Metal Sheet recipe, which now takes a heated bar of any Metal Type up to White Bronze (140); the Forge Iron Nails recipe is folded into the Forged Copper Nail recipe, now named Forged Metal Nail, which takes a nugget of any metal including iron. Metal & Clay > Metal Crafts lists two recipes fewer. A save that learned Bronze Sheet or Forge Iron Nails keeps the research (it carries over to the merged recipe), and a half-built site of the old recipe still finishes. Iron nails change: the merged recipe makes 1 nail from 1 nugget in 2 build ticks (the copper recipe's numbers), where Forge Iron Nails made 4 from 4 in 4 ticks; the material per nail is the same, the batch of four is gone, an iron nail now takes twice the time, and the research is 16 ticks (4 h) where Forge Iron Nails took 8 (2 h). These are placeholders and tunable. Sheet research (16) and build time (2) were already equal in both sheet recipes.
- Technical: `Bp_MetalSheet.json` slot 0 `Special4` MaxValue 100 to 140 (the Bronze Sheet's range was 110-140, every other field identical, so one blueprint covers 0-140); `Bp_CopperNails.json` slot 0 `Special4` MaxValue 140 to 200 (the Forge Iron Nails slot took exactly 200 of the same Metal Nugget card, mask 256 and the replace flag the same); display text of both and the nail's name and unlock line updated in `Localization/SimpEn.csv` and `SimpCn.csv`. `Bp_BronzeSheet.json` (`act_bp_bronze_sheet`) and `Bp_IronNails.json` (`advanced_copper_tools_bp_iron_nails`) keep their UIDs, ingredients and results as retired stubs, the shape of ACT's armor merge: out of `BlueprintTabs.json`, `CardsOnBoard` emptied, `AlsoUnlocksWarpData` to the merged blueprint. No `UidAliases.json` row is used for a blueprint UID. Gate: `Development_Tools/Tests/ACT-RecipeClutter.Tests.ps1`; finding `Documentation/Research/Fleet/APE_Port/W0.9_clutter.md` (fleet plan 6.6, Prompt 24).
- The framework download now carries `README.zh.md`, the Chinese modder guide, beside `README.md` (the deploy, `deploy.sh` and the Mod Update Manager suite pack copy it; fleet plan 7, Prompt 30).

### For mod authors

- `LiquidConversions.json` beside `ModInfo.json`: `[{ "Solid": "<CardData UID>", "Liquid": "<CT9 CardData UID>", "Quantity": 5 }]`. `Quantity` is the liquid units one solid card becomes when poured, capped by the room left in the container (the whole card is used even when only part fits, as in vanilla); the game's own Empty button, which every liquid gets, then returns floor(liquid / Quantity) solid cards (vanilla's powder liquids also carry their own Take Out actions: ordinary `DismantleActions` a mod writes itself). Vanilla uses 5 for a pinch of salt or a medicinal powder and about 1.5 x the solid's `ObjectWeight` for bulk powders (flour 112.5 at weight 75). Give the liquid card the same `tag_PowderLiquid` vanilla's powder liquids carry so containers that take only powders (the Pouch) accept it. Files from every mod merge in load order (mods load in `ModInfo` Name order), keyed by BOTH the solid and the liquid, as vanilla keys its own table: a card can be in one pair only, so the first mod to name it keeps it and a later row naming it is skipped with one Warn naming both mods. A row is also skipped with a Warn when `Quantity` is missing, not a number or not above 0, Solid equals Liquid, the Liquid is not CardType 9 or the Solid is, or either card is already in the base game's own table (checked when a run starts); a UID that names no card is skipped at Warn when the game or a loaded mod should have supplied it and at Debug otherwise, and counted in the Info line `[LiquidConversions] N solid-to-liquid pair(s) loaded`. Name cards loaded from JSON; a card a mod creates in its own C# load postfix is not loaded yet when the file is read. The file is a framework-only marker (`ModManifest.HasFrameworkOnlyMarkers`), so a mod carrying `ModLoaderVerison` that ships it is loaded by the framework even beside Pikachu ModLoader, and `Development_Tools/Deploy-Mods.ps1` copies it.
- Technical: `Injection/LiquidConversionTable.cs` (pure validation and merge, `Build`, `Find`, `RemoveWhere`) and `Injection/LiquidConversionInjector.cs` (resolves both UIDs after WarpResolver at load phase 5f5, caches one `SolidToLiquidConversion` per pair, and installs one Harmony postfix on the static `LiquidTransferRules.LiquidConversion(CardData)`, whose only callers are `InGameCardBase.SetModel` and `CardData.EmptyLiquidAction`). The postfix returns at once when vanilla answered and otherwise answers only for a card in the merged table; nothing is appended to `GameManager.LiquidTransfers.SolidToLiquid` (its `FillDicts` throws on a duplicate and then leaves a half-filled dictionary). A spawned powder gets its `CurrentLiquidQuantity` from vanilla's `InGameCardBase.Init`; `CardUtil.TransformCardInPlace` now sets it too, through the new public `CardUtil.SetFreshPowderLiquidQuantity(card)`, for any card with a liquid version. Finding: `Documentation/Research/Fleet/APE_Port/W0.3_powder_to_liquid.md`. Gates: `Development_Tools/Tests/Framework-LiquidConversions.Tests.ps1` (two fixture mods under `Development_Tools/Tests/Fixtures/Framework_LiquidConversions/`, a duplicate Solid and a Quantity 0 row; red on the build before this change), a new `LiquidConversions.json` case in `Framework-InjectorSkipUnresolved.Tests.ps1`, and harness row T2.2042 (the fixture powder into a Clay Jar).
- `KitContents.json` beside `ModInfo.json` (fleet plan 6.7, W0.10 row 4): `[{ "Kit": "<kit card UID>", "ActionNamePrefix": "Place", "Name": "Homestead", "LogTag": "Kits", "Items": [{ "Card": "<UID>", "Count": 15, "Stats": { "SpecialDurability4": 1 } }, { "Card": "<UID>", "Count": 20, "OnlyIfCardExists": true, "LogIfPresent": "...", "LogIfMissing": "..." }] }]`. When the player's action on the kit card ends (matched by `ActionNamePrefix` against the action's name, or `ActionKeyPrefix` against its localization key; at least one is required), each item spawns `Count` times (1 to 100) on the CURRENT board, in the listed order, through `SpawnService.Spawn` with its `Stats` (the JSON-side names `SpoilageTime`, `UsageDurability`, `FuelCapacity`, `Progress`, `SpecialDurability1` to `4`; any other name, or a value that is not a number, is dropped with a Warn at load). An `OnlyIfCardExists` item is checked once when the kit is unpacked: spawned and its `LogIfPresent` line written, or skipped with its `LogIfMissing` line; any other item whose card is not loaded is left out at load (Warn when the game or a loaded mod should have supplied it, Debug otherwise). The unpack ends with the line `[<LogTag>] <Name> contents spawned.`; these lines go out at BepInEx Debug level whether or not `VerboseLogging` is on, as a mod's own `Logger.LogDebug` would. A kit is declared once: a later kit naming the same card (in any case) is skipped with a Warn naming both mods. A kit with no prefix, no usable item or an unresolved kit card is skipped, as is an item with a bad `Count`; an unknown key is reported, and a key starting with `_` is a comment. The Info line `[KitContents] N kit(s) loaded, M item row(s)` counts the issues when there are any. The file is a framework-only marker (`ModManifest.HasFrameworkOnlyMarkers`) and `Development_Tools/Deploy-Mods.ps1` copies it.
- Technical: `Injection/KitContentsTable.cs` (pure, BCL only: `Build` validates and merges every mod's file in load order, `Plan` is the unpack, a list of spawn and log steps) and `Injection/KitContentsService.cs` (load phase 5f6 after WarpResolver checks each UID against `GameRegistry`, then registers one `ActionRouter` handler per kit at `AfterWrapped`, unregistering any earlier batch first; the unpack asks `CardUtil.GetCardDataById` for an `OnlyIfCardExists` card). New `Log.DebugAlways`, a Debug-level line not gated on `VerboseLogging`, for lines a harness scenario asserts on. Replaces Community Mod Chest's and HomesteadPerks' `Patcher/HomesteadKitPatch.cs`; the line-level diff of the two copies and which fix came from which is in `Documentation/Research/Fleet/APE_Port/W0.10_redundant_code.md` ("As built, Prompt 25"). Gates: `Development_Tools/Tests/Framework-KitContents.Tests.ps1` (21 cases: two fixture mods under `Development_Tools/Tests/Fixtures/Framework_KitContents/`, the unpack plan both ways, both migrated kits pinned to the spawn sequence their deleted patch made; red on two mutant builds), a `KitContents.json` case in `Framework-InjectorSkipUnresolved.Tests.ps1`, and the existing harness rows of both kits.
- `StatResets.json` beside `ModInfo.json` (fleet plan 6.7, W0.10 row 7): `[{ "Stat": "<GameStat UID>", "Latch": "<hidden saved GameStat UID, 0..1>", "Target": "default", "When": "FirstTick", "LogTag": "...", "LogReset": "... base {before} -> {target} ...", "LogUnchanged": "..." }]`. Each row resets the stat's BASE once per save: while its latch reads under 0.5, the framework reads the base and, unless it already reads the target, moves it there through `StatAccess.Modify` (the game's permanent change, so statuses update; a raw write with one Warn if that leaves it elsewhere), checks it, and only then writes the latch to 1. `Target` is `"default"` (the stat's own `BaseValue`, the default when the key is absent) or a number. `When` is `"FirstTick"` (the default: on each `TickEvents.DtpTick` until done, so saved stats are certainly in place) or `"RunStart"` (also at `GameManager.OnGMInitialized`, so a save is reset as it loads, and then on each tick until done). A failed read or write latches nothing and is tried again; 8 failures in a row give one Warn per cause. `LogReset` is written at Info when the reset ran (`{before}` and `{target}` are filled in), `LogUnchanged` at BepInEx Debug whatever `VerboseLogging` says when the base already read the target; without `LogUnchanged` the `LogReset` line is written either way. Lines start with `[<LogTag>] ` (default `StatResets`). Two rows may reset one stat; a latch can be used by one row only across all mods (a later row naming it, in any case, is skipped with a Warn naming both mods), and a row latched by its own stat, with a bad `Target` or `When`, or naming a stat or latch that is not a loaded GameStat is skipped (an unresolved UID at Warn or Debug by whether the game or a loaded mod should have supplied it). An unknown key is reported; a key starting with `_` is a comment. The Info line `[StatResets] N reset(s) loaded` counts the issues when there are any. The file is a framework-only marker (`ModManifest.HasFrameworkOnlyMarkers`) and `Development_Tools/Deploy-Mods.ps1` copies it.
- Technical: `Injection/StatResetsTable.cs` (pure, BCL only: `Build` validates and merges every mod's file in load order; `Attempt` is one try at a row, with the latch read, base read, base write and latch write as delegates, and keeps the per-row failure count) and `Injection/StatResetsService.cs` (load phase 5f7 after WarpResolver checks both UIDs against `GameRegistry`; subscribes `TickEvents.DtpTick` and `GameManager.OnGMInitialized` once per process and walks the current row list from both). Replaces Community Mod Chest's and Sirus23 Mod Collection's `Patcher/ComfortFixupPatch.cs`, two independent implementations: CMC's tick timing, verified write, `StatAccess.Modify` and latch-after-write, Sirus23's "the stat's own default" target and run-start timing, both latch UIDs. The line-level diff and why each copy keeps its own timing are in `Documentation/Research/Fleet/APE_Port/W0.10_redundant_code.md` ("As built, Prompt 26"). Gates: `Development_Tools/Tests/Framework-StatResets.Tests.ps1` (31 cases: two fixture mods under `Development_Tools/Tests/Fixtures/Framework_StatResets/`, the attempt order with recorded calls, both migrated rows pinned to the lines and order their deleted patch made; red on two mutant builds), a `StatResets.json` case in `Framework-InjectorSkipUnresolved.Tests.ps1`, `CMC-VanillaBalance.Tests.ps1` check 5 (now reads CMC's row and the table), and the existing harness rows T2.1725 and T2.1717.

- Conflict detector (fleet plan 6.4), on the `[Diagnostics] AuthoringLint` switch. A `GameSourceModify` patch REPLACES a top-level field when it writes the field as a plain key (`JsonUtility.FromJsonOverwrite` overwrites it, a list whole) or as `<Field>WarpData` with WarpType 3 (Reference) or 5 (Modify, which rewrites the existing elements). It APPENDS with `_appendArrays` or WarpType 4 or 6, which never conflicts. Two or more mods replacing one field of one object (by UniqueID, or by name for a non-UID object; each target of a `MatchTagWarpData` / `MatchTypeWarpData` bulk patch counts) give one Warn: `OverrideConflictLint: A and B both replace '<field>' on <object> (A's <file>, B's <file>; applied in that order), so one mod's change is lost or overwritten. Hint: append with "_appendArrays" (or a *WarpData with WarpType 4) instead of replacing the field.` The first 25 conflicts Warn and the rest go to Debug under one counting Warn. A mod `ScriptableObject/CardTabGroup/<name>.json` whose name (case-insensitive) or `TabName.ParentObjectID` matches a vanilla group gets one Warn per file, ending `Hint: declare the group in TagGroups.json, or place blueprints with BlueprintTabs.json, instead of shipping CardTabGroup files.` A comment key such as `"//note"` replaces nothing.
- Technical: `Loading/OverrideConflictLint.cs` (pure: `ReplacedFields`, `RecordPatch`, `Conflicts`, `RecordCardTabGroup`; no disk and no Unity type). `GameSourceModifier.ApplyAll` starts a pass and reports after its loop, and `ApplyPatch` records each applied patch against the object it landed on; `JsonDataLoader.LoadAll` seeds the vanilla groups from the typed cache before any mod object registers (positive instance ids only, as for vanilla CardTags) and records each mod CardTabGroup file; `LoadOrchestrator` reports those in the AuthoringLint phase. Measured offline: over APE 0.1.06 the detector records nine replaced fields on nine vanilla cards (the Flatbow's and Simple Bow's `SpecialDurability1`, the Rustic Barrel's `PassiveEffects`, both raw fish meats' `CardInteractions`, the metal Torc's `DismantleActions`, the Click Mill's `MaxWeightCapacity` and two blueprints' `CardImage`; the bows' `CardInteractions` are appended, WarpType 4) and one of its nine CardTabGroup files (`APE_WaterContainer_Group`, ParentObjectID of vanilla `GpTag_WaterContainer`); over our mods' 46 `GameSourceModify` files, 44 replaced fields and no conflict, and no CardTabGroup file. Gate: `Development_Tools/Tests/Framework-OverrideConflictLint.Tests.ps1` (32 rows; fixtures of two mods on one field and of a vanilla-parented group; 13 eggs contained by `Framework-OverrideConflictLint.Eggs.ps1`, anchors gated by `Framework-OverrideConflictLint-EggAnchors.Tests.ps1`).
- Lamp Oil (fleet plan 5.2, owner decisions K1 and K4, `Documentation/Interop_Registry.md` rows R1 and C13): `CardData/LampOil/Liquid/APE_LQ_LampOil.json` (CT9, without `tag_Oil`, `tag_WildMeat`, `tag_Plateable`, `tag_Cookable`; listed in `TagGroups.json` `GpTag_FW_Oil` `ExtraCards`, as vanilla Liquid Fat is. A `tag_Oil` liquid was tried first and matched the lamps' tag-based bowl-of-oil Refuel before their liquid path: a half bowl gave the full 55.2 fuel and spawned an extra Clay Bowl, registry C13), `CardData/LampOil/Blueprint/APE_Bp_LampOil.json` (registered in `BlueprintTabs.json` under `Tab_1_Survival_Subtab_1_Fire_TabName`), `GameSourceModify/FishMeatFattyRaw.json` and `FishMeatLeanRaw.json` and `ClayBowl.json`, image `CSFFMFW_LQ_LampOil` (vanilla clay bowl recoloured by `Development_Tools/CardArt/liquid_bowl.py`, spec `.art/liquid_bowls.json`), localization rows in both CSVs. The blueprint asks for vanilla Liquid Fat through `RequiredLiquidWarpData` (a card), where Chiwei's copy used a one-card `APE_LiquidCrudeOil_Group` file, so the framework ships no `ScriptableObject/CardTabGroup/` file. The two fish patches APPEND (`CardInteractionsWarpData` with WarpType 4): Chiwei's own patches of these two cards write the plain `CardInteractions` key, which replaces the vanilla list whole. Duplicate UIDs with APE: `JsonDataLoader.FindHostedUidConflicts` skips the framework's card and recipe when another mod ships the same UID, the framework's patches load first (the framework manifest leads the load order) and APE's plain-key replace then lands on a list that already holds the same Mince, so each fish ends with one Mince action and `OverrideConflictLint` reports nothing. Gate: `Development_Tools/Tests/Framework-LampOil.Tests.ps1` (tags, WarpType pairs, append shape, localization parity, packaging; broken and fixed fixtures run first) and harness row T2.2043.
- Stearin Cake (fleet plan 5.3, owner decisions K1 and K4, `Documentation/Interop_Registry.md` row C14): `CardData/LampOil/Item/APE_StearinCake.json` (CT0, ten interactions that name their targets by UID, tags `tag_Preservable` and `tag_Fuel` only: PROVISIONAL, the seven dropped tags are `tag_Feed`, `tag_FeedCarniOmniSmall`, `tag_ProteinsPoor`, `tag_WildMeat`, `tag_Bait`, `tag_FishBaitScraps`, `tag_FishBaitSingle`, each with its consumers in C14), the second `BlueprintResult` (8) of `APE_Bp_LampOil`, `GameSourceModify/GpTag_FatOrWax.json` and `GpTag_WaterproofingAgent.json` (`_appendArrays.IncludedCards`, duplicate-safe, vanilla `Bp_Candle` and `Bp_Flatbow` read the groups), picture `CSFFMFW_StearinCake` (`.art/make_stearin_cake.py` from vanilla's Fat sprite; `ASSET_CREDITS.md`), localization rows in both CSVs. Gate: `Development_Tools/Tests/Framework-StearinCake.Tests.ps1` (kept tag list, append shape, UID-only interactions, registry row names every tag, localization parity; broken and fixed fixtures run first) and harness row T2.2044 (the press makes 8, a cake waterproofs a leaking waterskin, two cakes and twine build the vanilla Candle; watched red with a dropped tag restored and the group patches removed).
- Brine (fleet plan 5.4, owner decisions K2 One Brine and K4, `Documentation/Interop_Registry.md` row R29; numbers from `Documentation/Research/Fleet/APE_Port/W0.8_curing_and_brine.md` Part B): `CardData/Brine/Liquid/APE_LQ_SaltWater.json` (CT9, Chiwei's stats: liquid temperature, Saltiness 0-100 whose OnFull turns it into Concentrated Brine, her seven boil and cool passive effects; tags `tag_Heatable` and the new interop tag `tag_x_Brine`; TradingValue 0, where H&F's 8 made one Salt worth 4800 in a vat) and `APE_LQ_SaltSyrup.json` (her Concentrated Brine as shipped: Dryness 0-8 whose OnFull drops Salt, and a same-container salting effect on `tag_Plateable` food). Her `UsageDurability` block (MaxValue 1000, no `Active`) now states `"Active": false`, identical in effect. `GameSourceModify/Salt.json` is her salt patch, an APPEND to vanilla Salt's interactions (`CardInteractionsWarpData`, WarpType 4): Dissolve in Water (on `LQ_Water` or any `tag_WaterSafe` liquid) and Add to Brine. `TagGroups.json` declares `GpTag_FW_Brine` (`tag_x_Brine`, extra card `APE_LQ_SaltWater`, so APE's untagged copy counts) for slots and liquid checks; Concentrated Brine is not in it. `GameSourceModify/ClayBowl.json` appends the two pictures, `CSFFMFW_LQ_Brine` and `CSFFMFW_LQ_ConcentratedBrine` (`.art/liquid_bowls.json`, `liquid_bowl.py`). Gate: `Development_Tools/Tests/Framework-Brine.Tests.ps1`.
- Brine curing (fleet plan 5.5, owner decisions K1 and K3, `Documentation/Interop_Registry.md` rows R29 and C15; mechanism from `Documentation/Research/Fleet/APE_Port/W0.8_curing_and_brine.md` Part A, numbers its placeholders). Seasoning: `APE_LQ_SaltWater` gains the vanilla "Fry" shape, a `DurabilityTransferEffects` entry "Salting" (`PickTargetsInSameContainer`, target `tag_Plateable`, `TargetSelection` 2, `PerformEvenIfTransferIs0`, zero transfer, `SelfDurabilityChanges` Liquid -0.5 per target per tick, `TargetsAddedSpices` Spice_Salt), so each food's own vanilla "Salt Preservation" effect (spoilage x0.75) applies. Cure: two steps on the vanilla fermentation pattern (Springberries -> Fermenting Springberries -> fermented), all Duration 1, appended to vanilla Clay Bowl's `CookingRecipes` by `GameSourceModify/ClayBowl.json` (`CookingRecipesWarpData`, WarpType 4): "Soak in Brine" transforms Raw Meat (`fe07d4d8...`) or Raw Lean Fish (`272fe32c...`) into `csffmfw_meat_in_brine` / `csffmfw_fish_in_brine` (`TransferSpoilage`, Quality and Meat Type carried, spices kept plus Spice_Salt), and "Cure in Brine" adds 1 Progress ("Curing", 0-192) a tick to those; Progress `OnFull` transforms into `advanced_copper_tools_salt_cured_meat` / `_fish` at spoilage 0. Both recipes need `tag_x_Brine` in the bowl (`RequiredTagsInInventory`, which the game matches against the bowl's liquid) and the bowl's liquid at 100 or more, and pause otherwise. Why two steps and not one Duration-192 recipe: a container keeps the duration of whichever recipe a card was first given (`CookingCardStatus.TargetDuration`, set in `InGameCardBase.AddToCookingRecipes`; vanilla reconciles it only at load, `GameManager` around line 8936), and raw meat in a bowl of water is first given the bowl's 1-tick "Cook" recipe, so a single long recipe would cure in one tick once salt turned the water into brine. Vanilla's Clay Bowl, Clay Basin and Fermentation Bin recipes are all Duration 1 (code-read 2026-10-30, not probed in game). The soaking cards (`CardData/Brine/Item/csffmfw_meat_in_brine.json`, `csffmfw_fish_in_brine.json`): spoilage 240 into vanilla rotten remains, the vanilla Winter, Summer and Salt Preservation effects, a free "Rinse off the Brine" DismantleAction back to the raw card. The cured cards (`CardData/Brine/Item/SaltCuredMeat.json`, `SaltCuredFish.json`) moved from ACT with their UIDs, localization keys and pictures (registry C7 precedent) and gain `SpiceTags` Spice_Salt plus the three effects; no `UidAliases.json` entry is needed, since a save names the same UID, and with ACT 1.18.14 or older installed ACT's copies load instead (`JsonDataLoader.FindHostedUidConflicts`). Concentrated Brine is unchanged and does not cure (it lacks `tag_x_Brine`). With Additional Processing Equipment 0.1.06 or older installed its own `APE_LQ_SaltWater` loads instead of the framework's, and that copy carries neither the tag nor the seasoning, so it neither cures nor salts. Gate: `Development_Tools/Tests/Framework-BrineCuring.Tests.ps1`.
- Metal parts merge (fleet plan 5.1; finding `Documentation/Research/Fleet/APE_Port/W0.6_metal_parts.md` and its As built section; `Documentation/Interop_Registry.md` rows R16, R17, R18 and C7). Defaults built from the finding's choices, each TUNABLE: D1 APE's Blanks alias onto the finished sheet and nail (a Blank passes every ungated slot as a part); D2 no Progress melt on the parts (the framework's `SmeltingRecipes.json` already melts them); D3 the re-smith feature is built (set-up marker, ten once-only `OnStatsChangeActions`, a Smith `CardInteraction`, three cooling passives); D4 the new Quality stat (Special3) and the nail's Metal Quality do not count for trading value (with the flag on, every old sheet's sell value halves); D5 the tin, tin bronze, white bronze and iron heated rows reuse the copper heated picture; D6 Tin Solder Special1 Uses: card default 1 (an old stick is worth exactly one recipe, as before), new sticks 5 through the blueprint's `TransferRules` (`Special1` SetValue 5), one stick per nugget where it made two. Further tunables: the cast sheet's research cost (`BlueprintUnlockTicksCost` 8) and its Smithing quality range (0 to 22), the strikes and starting-quality table per Metal Type in the ten rules, and the cooling rates (-100 always; iron a further -300 unless it sits in a `tag_TemperatureOver1000Container` whose own temperature is 1000 or more). Cards: `CardData/MetalParts/Item/MetalSheet.json` and `CopperNails.json` gain six heated `AlternateNames` rows (`FuelRange` 151-300; the six cold rows now 0-150; `Special4Range` per metal unchanged; pictures `ACT_MetalSheet_*_Heated` and `ACT_MetalNails_*_Heated`, drawn by `.art/make_heated_metal.py` from Chiwei's covered cold pictures because no grant covers her own heated files, `ASSET_CREDITS.md`), Fuel `MaxValue` 300 (was 1300), Usage as a hidden set-up marker, Special1 Strikes and Special3 Quality (default 0), on the nail Special2 Metal Quality (default 0), tags `tag_Heatable`, `tag_ToolShape` and `tag_TraderInterestX2Metal`. `TinSolder.json`: Special1 Uses (Max 5, `ResetWhenLoadedAtZero`, `OnZero` destroy), hidden Special2 50 and Special4 120. Blueprints: `Bp_MetalSheet` and `Bp_BronzeSheet` take `GpTag_HammeringToolHard` (was `GpTag_HammeringToolGeneral`); they and `Bp_CopperNails` gain `ResultInterpolatedDurabilityModifiers` (Skill_Smithing 0-150 to Special3 0-2); new `Bp_CastMetalSheet` (`advanced_copper_tools_bp_cast_metal_sheet`, crucible kept and emptied with `TransferUsage`, mask 448 with `IngredientDurabilityAveragesReplaceResultDurabilities`). Every new stat is `Active`; no part-consuming slot gains a gate on a new stat and no `FilterStackWithDurability` mask gains a bit beyond Special4 (256), so an old save's sheet stays valid in every slot. Save load: a part saved with mask 324 (sheet) or 260 (nail) regenerates its new stats at their defaults; a solder saved with mask -1 regenerates all (measured on a pre-change save, harness row T2.2045). `UidAliases.json` (14 APE IDs, now shipped by `CSFFModFramework.csproj`) applies only while the APE card is absent. The plan asked that heated and cold sheets do not stack: the game piles inventory cards by `CardData` alone (`DynamicLayoutSlot.PileCompatible`), so no mask can keep them apart, and a Fuel bit in a blueprint's stack filter would refuse an otherwise valid mixed stack; the alternate names tell them apart instead. Gates: new `Development_Tools/Tests/Framework-MetalPartsMerge.Tests.ps1` (alias map, heated and cold rows, stack masks, new-stat defaults, the replace flag, the solder slots; planted breaks run first), `ACT-SheetNailMerge.Tests.ps1` rule 1 now counts cold rows only, `ACT-RecipeTextNamesIngredients.Tests.ps1` counts a kept stick that spends a use, `Mods-UniqueIdOnePerMod.Tests.ps1` lists the cast sheet blueprint; harness rows T2.2045 to T2.2049.
- Metal part groups (fleet plan 6.2, `Documentation/Interop_Registry.md` rows R26-R28): `TagGroups.json` declares `GpTag_FW_MetalSheet` (`tag_x_MetalSheet`, extra card `advanced_copper_tools_metal_sheet`), `GpTag_FW_MetalNail` (`tag_x_MetalNail`, `advanced_copper_tools_copper_nails`) and `GpTag_FW_Solder` (`tag_x_Solder`, `act_tin_solder`), and each framework part card names its tag by name in `CardTagsWarpData` (no CardTag file; WarpResolver creates it once). A slot takes a group through `RequiredTabGroupWarpData` with `RequiredTabGroupWarpType` 3, and keeps its `Special4`, mask and `EffectOnIngredient` keys unchanged, because a group widens which CARDS qualify and the stat conditions still run per card (a tagged card whose Special4 is inactive passes every Metal Type gate, so a mod that wants gating ships Special4 as Metal Type). A mod adds its own cards to a group by declaring the same group Name in its own `TagGroups.json` (the declarations merge): Advanced Copper Tools adds its retired `act_iron_sheet` and `act_iron_nail` this way, since `BlueprintAlternates` only patches a slot that names the card, and a group slot no longer does. Guard: `Development_Tools/Tests/Framework-MetalPartGroups.Tests.ps1`.
- Cross-slot matching (fleet plan 6.1). A blueprint declares, as a top-level key of its own JSON or of its `.extras.json` sidecar (`Api.ExtraData`; both are read and their rules apply together): `"MatchAcross": [{ "Stat": "Special4", "Elements": ["0.0", "0.2"] }]`. `Stat` is one of `Spoilage`, `Usage`, `Fuel`, `Progress`, `Special1` to `Special4` (case-insensitive). Each element is `"<stage>.<element>"`, zero-based positions in `BlueprintStages` and that stage's `RequiredElements` (an element has no other identity), or `"<stage>.<uid>"`, the UniqueID of the element's `RequiredCardWarpData` card or the name of its `RequiredTabGroupWarpData` group, which must match exactly one element of that stage. A rule needs at least two distinct slots. Every card in the listed slots must carry the same value of the stat (compared as vanilla's stack filter compares, `Mathf.Approximately`): a card offered to a listed slot is refused when any card already in a listed slot of the current stage differs, a second card of another value in the same listed slot included. A card that lacks the stat reads 0, so it matches only other cards at 0. Earlier stages count only through an element that remembers its cards (`"Remember": true` and not kept by `DontSpend`): vanilla destroys a stage's cards when it completes and keeps only those records (`BlueprintSaveData.PrevStageCards`, which store the stage but not the slot, so a remembered card counts when it fits any listed slot of its stage). A rule that lists an earlier-stage slot without `Remember` gets a load Warn, as does a listed slot that asks for a liquid (the rule compares the card offered, never the liquid inside a container). A malformed reference, an out-of-range stage or element, a name matching no element or several, an unknown `Stat`, a rule left with fewer than two slots, or the key on a card that is not a blueprint each get one Warn naming the blueprint and are dropped; the Info line `[MatchAcross] N rule(s) on M blueprint(s)` counts the issues when there are any. Two elements that require the same card and group are told apart by nothing at runtime, so if one is listed both are. A refusal shows nothing beyond vanilla's own refusal (no highlight, the drop does nothing, AUTO-FILL skips the card; with `VerboseLogging`, one Info line per blueprint, slot, card and value refused on a player or NPC placement names the conflicting slot and its value; the Build button's per-frame check logs nothing). The rule never touches a vanilla blueprint and costs a blueprint without a rule one dictionary miss per slot check; with no rule in any mod nothing is patched.
- Technical: `Injection/MatchAcrossRules.cs` (pure: `Parse`, `Decide`, `Approximately`; BCL only) and `Injection/MatchAcrossService.cs` (load phase 8c after `TagGroupService.Fill`, gated on `AnyDeclared`, which reads `JsonDataLoader.ParsedJsonByUniqueId` and `ExtraDataStore`, so nothing is read from disk; one `Dictionary<CardData, MatchAcrossRule[]>`). It installs a Harmony postfix on `BlueprintElement.CompatibleInGameCard(InGameCardBase, InGameCardBase, bool)` with `ref BlueprintElement __instance` (the struct's private `RequiredCard` and `RequiredTabGroup` read through `AccessTools.StructFieldRefAccess`, matched by reference against the live stage, so a later `BlueprintAlternates` group swap is followed), and prefixes with finalizers on `InGameCardBase.CanReceiveInInventoryInstance(InGameCardBase, bool)` and `DropInInventory(InGameCardBase)` that name the blueprint for the check; outside them the blueprint is the slot card's container, the candidate's own blueprint container, or `GraphicsManager.InspectedCard`. The `DropInInventory` finalizer turns vanilla's `ArgumentOutOfRangeException` (its fallback loop reads slot -1 when its first choice refuses a card another element accepts) into a refusal when a MatchAcross refusal happened in that call. `ExtraDataStore.All` added (read-only enumeration). Finding and as-built notes: `Documentation/Research/Fleet/APE_Port/W0.4_cross_slot.md`. Gates: `Development_Tools/Tests/Framework-MatchAcross.Tests.ps1` (36 rows: the pure rule, every parse branch, the JSON parse of the harness fixture blueprint and of a sidecar fixture under `Development_Tools/Tests/Fixtures/Framework_MatchAcross/`, and planted breaks of the hot-path guards; red 0/36 on the build before this change, and five mutant builds each turned their case red) and harness row T2.2072 (TestHarness 1.7.5 fixture blueprint `csffharness_bp_matchacross`).
- Per-card saved values, `Api.CardState` (fleet plan 6.3, owner decision K5; finding `Documentation/Research/Fleet/APE_Port/W0.5_ingredient_memory.md` and its As built section). `CardState.Set(card, "mymod.origin", 2f)`, `Get(card, name)` (`float.NaN` when the card has none) or `Get(card, name, fallback)`, `Has`, `Remove`, `Names`; `card` is the in-game card (`InGameCardBase`, passed as `object` like `CardUtil`). Prefix names with your mod; names starting `csff.cs.` are the framework's; a name is 1 to 128 characters with no control character; NaN and infinity are refused. `Set` returns false (one warning per cause) with no run in progress: call it from a run (an `ActionRouter` handler, a tick, `GameManager.OnGMInitialized` or later). Carry is opt-in per name: `CardState.DeclareCarry(name, throughTransform, throughBlueprint, onlyIntoResults...)`, where `throughTransform` keeps the value through `CardUtil.TransformCardInPlace` (also `TransformInPlacePreservingStats` and `RemoveCardCleanly`) and through the game's own transforms (cooking, a stat-triggered or button transform, an ingredient's `EffectOnIngredient`), and `throughBlueprint` is a `CardStateMerge` (`None`, `First`, `Min`, `Max`, `Sum`, `Average`) over every consumed ingredient card that holds the value (kept tools do not count), carried across a multi-stage blueprint on the construction site and given to each result card, or only to the results named in `onlyIntoResults`. `CardState.DeclareBlueprintSeed(name, "SpecialDurability3", ingredientUids...)` lets an ingredient with no value give that stat instead. Both declarations are idempotent (declaring again replaces), so a per-run event may call them. An undeclared name stays on its card and a transform drops it. Not carried: a transform the game runs on a card away from the player (it becomes save data, not a card), a liquid poured into another container, ingredients a blueprint gives back, and a stage the player undoes keeps what its ingredients passed to the site. The first consumer is ACT's Large Saw (`act.large_saw.part_quality`), chosen because it is the plan's own example (smithing on the metal parts carried through to the saw) and the smallest one that uses every path: the saw's eight stats are all taken, so its parts' Quality had nowhere to go.
- Technical: `CardStates/CardStateCodec.cs` (pure, BCL only: the id split and join, `NewId`, the sidecar `Format` and `Parse`, `ScanIds`, `TryMerge`, `NamesDroppedByTransform`), `CardStates/CardStateStore.cs` (the run's values, keyed on the `GameManager.CurrentSaveData` object, which the game builds afresh at every run start; the sidecar read and write; the policies), `CardStates/CardStateCarry.cs` and `CardStates/CardStatePatch.cs`. A card's id is a random non-zero 64-bit number in its `DroppedCollections` entry `csff.cs.id` (`Vector2Int` x low half, y high half), which the game saves, restores in `Init` and otherwise ignores. The sidecar `Games/Game_N/CSFFModFramework/<save stem>.cardstate` (a subfolder: the slot rebuild scan takes any top-level file whose path holds `Custom` for a checkpoint) is one value per line, `id TAB name TAB value`, under a header line; a wrong header ignores the file and a bad line is skipped, each with one warning. Save: a prefix and postfix on private `GameLoad.SaveGameDataToFile` with a prefix and postfix on `GameLoad.WriteAllTextWithBackup` capture the exact JSON written; the ids it holds (`ScanIds`) are the cards still in the game, so every save prunes memory and file to them, writes through a temp file, deletes an empty sidecar and sweeps sidecars whose save file is gone. Installed before `SaveStaleCardGuard` compiles the caller. Load: the first call in a run reads the sidecar of the file the run was loaded from; `OnGMInitialized` checks once that a missing sidecar loses nothing (a card on the board with an id makes it warn once). Transforms: `CardUtil.TransformCardInPlace` reads the id before the model swap and hands it back after; the game's transform fires `GameManager.OnCardDestroyed` before it sets `TransformedInto` (correcting W0.5), so the values are captured there and handed on from `Plugin.Update` once `TransformedInto` appears. Blueprints: a prefix and postfix on the compiled `MoveNext` of `InGameCardBase.PerformBlueprintBuild` (first step only) gather and merge while the ingredients are still in the site, keep the merge on the site once the stage moved, and on the final stage give it to cards spawned during the build (`SpawnService.CardSpawned`) whose model is a `BlueprintResult` card. Every hook returns at once while nothing is declared or held. Gate `Development_Tools/Tests/Framework-CardState.Tests.ps1` (40 cases; seven mutant DLLs each red); harness row T2.2075 (save, reload, transform in place, game transform, delete, blueprint, PASS 95/95 on lane rig 2; red against a build whose save hook never writes).

### Fixed

- **A backslash-n in a mod localization CSV now shows as a line break, as it does in vanilla text.** Found by Chiwei: APE wrote `\n` in its descriptions and needed a patch of its own to turn it into a new line, because mod rows reached the game as the two characters backslash and n. The framework now turns a literal `\n` (and `\r\n`, as one line break) into a newline in every value of a mod's `Localization/*.csv`, in both the English and the Chinese column. Vanilla text is untouched: the game already converts its own `\n`, so mod text now matches vanilla. A real line break inside a quoted CSV value works exactly as before, and a value with no escape is unchanged. A lone `\r` is left alone, as in vanilla. There is no way to show a literal backslash-n. No shipped mod text changes: none of our CSVs contains one.
- Technical: `LocalizationLoader.UnescapeModText` runs on each value in `LoadLocalizationDir` (framework and mod folders only), not in `ReadCsvRecords` or `SplitCsvLine`, which also serve `ReadEnglishKeys` and the quote recovery. New spec `Development_Tools/Tests/Framework-LocalizationEscapes.Tests.ps1` with its fixture folder `Fixtures/Framework_LocalizationEscapes`.
- **A sound name that is not a sound in the game is now named in the log, one line per mod.** Chiwei raised that smithing made no sound. A name in a `*SoundsWarpData` list must be a sound the game has (`Smithing`, `WoodAppear`, `Flowing1` and so on); any other name is dropped and the action plays nothing. Before, the framework said so only with `VerboseLogging` on, in one list described as clips still loading and naming no mod. Now each mod with such names gets one Info line in every player's log: `WarpResolver: [<mod>] N sound name(s) match no audio clip, so they play nothing: <names>`; a `GameSourceModify` patch gets its own line naming the patch. On a test install the line listed 1,001 references in nine suite mods (material words such as `Metal`, `Wood` and `Water`) and no real game sound: every base-game sound is already loaded when mod names resolve, `Smithing` included. Those mods now name real sounds in their own releases.
- **The Portal Kit and the framework's metal parts make a sound.** The Metal Sheet, Metal Nail and Tin Solder recipes and the Tin Solder card named `Metal`, and the Portal Kit `Grass`, which are not sounds in the game. They now use the base-game metal and grass sounds. Which sound fits is a taste call and can be tuned.
- Technical: `WarpResolver.Lookup` records the owning mod at each AudioClip miss (`RecordAudioMiss`), and `ResolveAll` prints the lines through the new pure `Data/AudioMissReport.cs` (`MissesByMod`, `FormatLine`) before it clears the set; the old pooled "deferred (bundle-loaded)" Debug line is gone. No deferred re-resolve was built: the plan's late-clip hypothesis (fleet plan 4.1) did not hold on the lane-rig boot (finding `Documentation/Research/Fleet/APE_Port/W0.1_missing_audio.md`; the boot's lines are in `Documentation/Research/Fleet/APE_Port/P12_sound_remap_lane_check.md`). New specs `Development_Tools/Tests/Framework-AudioMissReport.Tests.ps1` and `Development_Tools/Tests/Mods-SoundNamesAreClips.Tests.ps1` (clip list fixture `Fixtures/VanillaAudioClips_EA_0-69e.txt`).

## [2.28.10] - 2026-10-25

### Fixed

- **The Portal Hub's travel buttons follow the game language.** "Travel to Village" and "Travel to Fantasy Forest" stayed in English in Chinese mode (reported by Chiwei). Each button is now "Travel to {world}" in the current language, with the world's own name: 前往村庄, 前往奇幻森林. A mod names its world's text with the new optional `WorldNameKey` in `MapMod.json` (a key in its Localization CSVs); `WorldName` stays the fallback.
- **Every framework setting is described in English and Chinese.** The descriptions in `crispywhips.CSFFModFramework.cfg` and in BepInEx ConfigurationManager now give the English line and then the same text in Chinese (requested by Chiwei).
- Technical: `PortalService.InjectHubTravelDAs` registers each travel button's row with `LocalizationLoader.RegisterDerivedRow` (template `CSFFMFW_Portal_TravelTo`, name from `PortalWorld.WorldNameKey`); a derived row registered before the first localization load is now written by that load instead of warning that its template is missing. New `Util/ConfigText` adds a `Bind(section, key, default, english, chinese)` overload; all 41 settings use it.

## [2.28.9] - 2026-10-22

### Added

- **Card animations can keep soft shadows and glows.** A GIF pixel is either fully clear or fully solid, so a lamp flame drawn with a soft shadow lost the shadow in game (reported by Chiwei). A mod can now ship a folder of PNG frames instead of a GIF, and every frame keeps its full transparency. It plays exactly like a GIF and costs the same while playing, because the framework turns both into the same frames when the game loads.

- **A mod can now ask for "any oil" (or any card with a given tag) in a recipe slot.** Recipes and lamps in the suite now take every oil, including oils from mods you add later, instead of naming one oil. The framework itself provides the shared oil list.

### Fixed

- **Dragging a card no longer freezes the board.** When you started dragging a card (a Flint Knife onto a fish, for example), the cards it could be used on lit up but the dragged card stayed put, and after you let go the highlights and greyed-out cards stayed until you saved and reloaded. The game checks every card on the board when a drag starts, and if one card's data was broken the check stopped there and the drag never really began. Now that one card just shows no action and the drag works as normal. The framework also writes one warning naming that card to `BepInEx/LogOutput.log`, so a report can say which card, from which mod, is at fault (the game itself only writes the error to `Player.log`).

### For mod authors

- PNG frame sequences: put the frames in `Resource/GIF/<GifName>/*.png` (or a sub-folder of a directory listed in `Assets.Gifs`) and name `<GifName>` in `CardData/Gif/*.json` as you would a GIF. Frames play in the numeric order of the last number in each file name (`flame_2.png` before `flame_10.png`); timing comes from an optional `frames.json` in the folder, `{ "DelayMs": 80 }` or `{ "DelaysMs": [80, 80, 120] }`, default 100 ms. A `.gif` of the same name wins. Code: `Gif/GifLoader.cs` (`LoadFrameFolders`), `Discovery/ModAssets.cs` (`ResolveGifFrameFolders`). Guide: `Documentation/CSFF_GIF_Authoring.md`. Gate: `Development_Tools/Tests/Framework-GifPngFrames.Tests.ps1`.
- `Patching/BugFixes/DragStartCrashGuard.cs`: a Harmony finalizer on `InGameCardBase.GetPossibleActionFromPlayerDrag` (no subclass overrides it). Vanilla `GameManager.BeginDragItem` invokes `OnBeginDragItem`, a multicast delegate holding that method for every board card; a throw from one card stopped the invoke and left `InGameDraggableCard.OnBeginDrag` before `Dragged = true`, so `OnEndDrag` never ran and `GameManager.DraggedCard` stayed set. Reproduced on a harness rig (a null planted in a Trout's `CardInteractions`, then a real pointer drag of a Flint Knife) and gone with the guard. Gate: `Development_Tools/Tests/Framework-DragStartCrashGuard.Tests.ps1`. A `DragStartCrashGuard:` warning in your log means one of your cards throws in its drag check; the line names it.
- Tag groups (`Injection/TagGroupService.cs`): a `TagGroups.json` beside `ModInfo.json` declares `[{ "Name", "Label", "LabelKey", "Tags": [...], "ExtraCards": [...], "ExcludeLiquids" }]`. Each Name becomes one `CardTabGroup`, registered before WarpResolver so a `RequiredTabGroupWarpData` (blueprint slot) or `RequiredGroupWarpData` (`LiquidContentCondition`) naming it resolves to it, and filled after GameSourceModify with every loaded card carrying one of the tags (matched by tag name) plus the extra cards; it is filled again once at run start (a `GameManager.Awake` prefix) for cards a content mod registers in its own load postfix. Declarations of one Name from several mods merge. `ExcludeLiquids` drops tag-matched CT9 liquids (an extra card always stays). An extra card that does not resolve is skipped with a Debug line and counted in the Info summary. The label, when given, is the slot's displayed name (`BlueprintElement.GetName` prefers the group's TabName over `RequiredCard`).
- The framework declares two groups: `GpTag_FW_Oil` (every `tag_Oil` card plus vanilla rendered fat `LQ_Fat`, for liquid checks such as refuelling a lamp from a container) and `GpTag_FW_OilIngredient` (every `tag_Oil` card that is not a liquid, for blueprint slots: a liquid in a slot's group lets one unit of liquid from any container fill the slot). A stack in one blueprint slot must be one card kind (`BlueprintElement.CompatibleInGameCard` rejects a second model), so a slot needing two oils cannot take two different oils.

## [2.28.8] - 2026-10-22

### Fixed

- **A starting-location perk from a mod now starts you where it says.** Far Territory's Island Start put you at River Clearing instead of Landfall Strand, because the framework removed the start board from every mod perk at load. That removal exists for perks that carry a base-game board by accident, and those are still cleared; a perk that names a board its own mod ships now keeps it. Harness row T2.1911.
- **Animals from mods no longer show an English description in Chinese.** The popup for a mod animal or person (Harsh Wilds' wisent and bandit, Far Territory's and Sirus23's animals) showed its English name as its description in every language, so a Chinese player read "Wisent" or "Bandit" under the Chinese name. The description now uses the translated name. Harness rows T2.1341 and T2.1334.

### For mod authors

- Animal manifests take an optional top-level `DescriptionLocalizationKey`: the CSV row a generated agent's `AgentDescription` reads. Omitted, it falls back to the manifest's `LocalizationKey` (before, `AgentDescription` had no key and always showed `DisplayName`). The decision is `AnimalManifest.ResolveAgentDescriptionKey`, gated by `Development_Tools/Tests/Framework-AnimalAgentDescription.Tests.ps1` (red on the 2.28.7 build, green on this one). A key with no `SimpEn.csv` row warns once, and the key is ignored with a warning beside `Agent.Ref`.

- `Loading/PerkRelocationService.ClearOverrideEnvironments` keeps a mod perk's `OverrideEnvironment` when it resolves to a `CardTypes.Environment` card in `JsonDataLoader.AllModUniqueIds`; every other override is still set to null, as the Advanced Copper Tools and Herbs and Fungi copies it replaced did. The decision is `PerkRelocationService.ShouldClearOverride`, gated by `Development_Tools/Tests/Framework-PerkOverrideEnvironment.Tests.ps1` (red on the 2.28.7 build, green on this one), which also pins the mod perks that set `OverrideEnvironmentWarpData` (today only `ft_perk_island_start`).

## [2.28.7] - 2026-10-17

### Fixed

- **The animated Portal no longer swells to fill the card.** The moving picture of a placed Portal and its Exit was still on the old cropped canvas, so the card stretched it over its whole face and under the name banner whenever they played (the same problem the still pictures had, reported by Chiwei). They now sit exactly where the still picture does.
- **No more freeze every two in-game hours on a long run.** The game autosaves every two in-game hours, and on an old save that could stall everything for a few seconds. The base game only clears animal tracks in the place you are standing, so every other place you have been kept every track an animal ever left there, long after the tracks ran out, and each autosave wrote them all again. One day-408 save held 47,648 of them, 71% of the file. The framework now drops the tracks that have already run out before each save, the same ones the game would throw away the moment you walked in. Tracks you can still find are untouched. On that save the file went from 29.7 MB to 9.3 MB and each save took half the time. On an old save, the first save after updating does the big cleanup and logs one line saying how many tracks it removed. Thanks to Chiwei for the report and for spotting the "Success!" lines.

### For mod authors

- New `Patching/BugFixes/ExpiredTrackPruner`, a void prefix on `GameLoad.SaveGameByReference`. For every `GameManager.EnvironmentsData` entry it removes each `NPCTrackingInfo` with `TrackLifetime > 0` and `CurrentTickInfo.z - TrackTick >= TrackLifetime`, the test `EnvironmentSaveDataByReference.CheckForTracks` applies before any discovery roll (it removes such a track without raising `OnTrackingAttempt`). Logs Info at 1,000 or more removed, Debug below. Measurements: `Documentation/Benches/FW_Autosave_Tracks_2026-10-17/`. Harness row T2.1910 (red on 2.28.6, green on 2.28.7).

## [2.28.6] - 2026-10-17

### Fixed

- **Washing yourself at a river no longer drains the fuel out of everything around you.** With Herbs and Fungi installed, using "Wash yourself" on a River set the fuel of every card on the board to nothing: firewood and Oak Wood read 0 and did nothing on a fire, and candles burned out and vanished. The base game's wash only ever meant to affect you. The framework's load-time cleanup had been removing a deliberately empty reference from that vanilla action, which turned it into "every card". The cleanup now leaves the base game's own data exactly as it ships. Items already drained in a save stay drained; new wood and candles are safe. Thanks to Banana Monk for the report and the save.

### For mod authors

- `Loading/NullReferenceCompactor` no longer walks vanilla objects (any UniqueID no mod loaded), in either the guided or the full-sweep pass; its Info line counts them as "vanilla object(s) left as shipped, N of them holding nulls", and a Debug line per such object names each kept list (`kept vanilla null(s) on River: DismantleActions[3].ExtraDurabilityModifications[0].AffectedCards (1 of 1)`). Measured with 20 mods installed: the River's wash list is the only vanilla null any of them exposed. Vanilla ships nulls that carry meaning: `ExtraDurabilityChange.AppliesToAllCards` is true for an EMPTY `AffectedCards`/`AffectedTags`, and the River's "Wash yourself" ships `AffectedCards = [null]` with `FuelChange -75` on `AllCardsOnBoard`. Any service that marked the River dirty (here a `DropInjections.json` drop on its "Dig up Mud") exposed it. A `GameSourceModify` patch on a vanilla object now compacts that object itself (`NullReferenceCompactor.CompactVanillaPatch`), keeping every collection that already held a null before the patch, so unresolved refs the patch left are still removed. Harness row T2.1900 (red on 2.28.5, green on 2.28.6).

## [2.28.5] - 2026-10-14

### Fixed

- **Saves keep every board when a mod removes a location.** A mod that removes a location now lists where its players should land instead, and the framework moves the save there: if you saved standing in the removed place you arrive at that one, and the cards you left on the removed location's board are moved onto it, beside what was already there. Before this, when two removed places led to the same spot, one board replaced the other: a test save lost its whole vanilla Mossy Clearing board this way. The removed place's own trees and river copies are left behind, so the spot does not end up with two of each. Advanced Copper Tools 1.18.9 (its caves, to the Waterfall Caves) and Herbs and Fungi 1.14.9 (its Foraging Forest, to the vanilla woods each spot was copied from) are the first to use it.

### For mod authors

- An entry in a mod's `UidAliases.json` that maps a removed **environment** UID to a live environment card now also repairs saves: `Patching/BugFixes/RetiredEnvironmentSaveRepair` folds the removed environment's saved board into the target's (or renames it when the save holds none) before `GameManager.LoadCards` reads it, drops the removed board's travel cards, and rewrites the current and previous environment keys. Only plain (non-instanced) environment keys whose UID is no longer a live card are touched.

## [2.28.4] - 2026-10-14

### Fixed

- **Card pictures sit where they belong again.** In the previous update every item picture was stretched to fill its whole card, sitting high with the name banner over it. The pictures are back in the game's own framing: centred, low on the card, with space above, like the vanilla cards beside them. Thanks to CHIWEI for the report.

## [2.28.3] - 2026-10-14

### Added

- **Card motion layer: NPCs and animals breathe, plants sway and location paintings drift.** A mod lists sprite names in `CardData/Motion/*.json` with a profile (`npc`, `animal`, `plant`, `location`, or its own numbers), and the framework bends that card's picture slightly: no image files and no extra texture memory. It works on cards on the board, the inspection popup, an NPC's portrait (including portraits a mod swaps at runtime) and the picture in an encounter. Cut-out art moves within its own margin; a full card painting moves inside the frame, mostly in the middle where the figure stands, so it never spills over the card's edge. New config `[Visuals] CardMotion` (default on) turns it off, and `CardMotionUpdatesPerSecond` (default 20) sets how often moving cards are redrawn. `CardData/Motion/` is skipped by the card loader like `CardData/Gif/`.
- **The Portal Hub and its Exit are animated:** the swirl turns and its glow pulses.
- **GIF condition sets follow the card while it sits on the board.** A definition with `ConditionSets` is re-checked once a second, so an animation tied to a stat range (a kettle steaming only while hot) starts and stops as the stat crosses it. When no animation applies any more, the card's still picture comes back instead of the last GIF frame staying on screen.
- **`Development_Tools/CardArt/animate_card.py` (repo tool, not shipped)** builds a looping card GIF from a mod's own static art (flame sway, smoke drift, glow, water flow, wheel rotation) from a recipe in `<ModFolder>/.art/<GifName>_gif.json`, and reads the file back to check every frame.

### Fixed

- **A mod's `Resource/GIF` folder ships with the framework build.** The framework project copied only `Resource/Picture`, so a GIF in the framework's own folder never reached a release.

### Documentation

- `CardBackgroundGif`, `DefaultLiquidGif` and `LiquidGifs` are read from a GIF definition but never played; the authoring guide now says so, and says how often condition sets are re-checked.

## [2.28.2] - 2026-10-13

### Added

- **A MapNodes clone can drop tags it inherited from its template.** `"StripEnvTags": ["<CardTag name>", ...]` on a clone node removes those tags from the clone's environment card before the world map indexes it, so a vanilla duty that picks an environment by tag passes the clone by. Game EA 0.69c's wild bees pick a clover or heather clearing by tag and build a Beehive there, and every clone of those clearings answered them. The framework logs one Info line per stripped clone and warns about a listed tag the clone does not carry. Measured on rig 4: the CMC Village left the clover list (7 entries to 6) while the CMC and H&F clearings stayed on it.
- **`BlueprintTabs.json` can declare a new subtab.** A `"NewSubTabs"` list of `{ "Key", "Parent", "DefaultText", "Icon", "After" }` adds a subtab under the main tab whose `TabName.LocalizationKey` equals `Parent` (for example `Tab_Base_TabName`, Survival), placed after the sibling keyed `After` or at the end, with the sprite `Icon` (the parent's icon when that name does not resolve). Blueprints are listed under it by its `Key` like any other tab. A subtab another mod or plugin already built under the same key is adopted, not duplicated: on rig 4, Chiwei's Additional Processing Equipment kept one Cheese Making tab under Survival, and a test-only declaration added a working subtab under Construction.

### Fixed

- **Card swaps work again on EA 0.69c.** The framework could not swap a card's model in place on 0.69c, which broke every mod that does it: CMC's jail bed to tunnel, ACT's Tea Station, H&F's pickle vats and WDI's workshop. If the swap cannot run, the log now warns once.
- **Stats a mod changes now update the actions and gates that read them, on EA 0.69c.** The game now remembers each stat condition's answer until the stat's cache is cleared, and a stat written by a mod never cleared it, so a gate kept its old answer until a reload (the jail's Dig stayed offered with the cell guarded). The framework now clears it after every such write. Modders: `StatAccess.InvalidateConditionCache(stat)` is public for code that writes the field itself.
- **A tame attempt's plain "fail" outcome counts toward the odds.** The game dropped it from the roll, so the real odds were success against fail-with-attack only. The documented split (for example 10/2/8) now applies.
- **The perk starting-item log no longer says an item was equipped when it was not.** An `EquippedCards` entry that cannot go in an equipment slot now logs one warning naming the perk and card (list it under `AddedCards` instead). Item placement is unchanged.
- **Mod cards that borrow a vanilla text key no longer show Chinese in English.** The game has no English text file, so in English every card shows its own default text. A mod card that reused a vanilla key (Chiwei's Additional Processing Equipment names its cheese-press and cutting-board recipes `Fat_CardName`, `CheeseFirm_CardName` and so on) but wrote that default text in Chinese showed Chinese names and descriptions. The framework now uses the vanilla card's English text for that key. Other languages already read the game's own text for these keys and are unchanged; a mod's own CSV row still wins. Gate: `Development_Tools/Tests/Framework-VanillaKeyDefaultText.Tests.ps1`.
- **A blueprint whose tab does not exist yet is no longer listed twice.** The load-time pass sent any blueprint with an unresolved tab key to Survival > Support, so a blueprint whose tab a plugin builds when the blueprint screen opens (Chiwei's Cheese Making tab) also showed in Support once that tab appeared. Re-homing to Support now waits for the pass that runs with the blueprint screen open.
- **Optional values in an appended or patched object now arrive.** The game's optional-value types (`OptionalFloatValue`, `OptionalRangeValue` and kin) have no parameterless constructor, so a WarpType 4/6 append or a GameSourceModify patch that authored one (a `PassiveEffect`'s `SpoilageRateModifier`, a `StatModifier`'s `CannotModifyBeyond`) left it null, which the game reads as off. They are now built the way Unity's own loader builds them, so Chiwei's aging rack ripening effect on Hard Cheese works without that mod's own repair code. Gate: `Development_Tools/Tests/Framework-WarpAppendOptionalValues.Tests.ps1`.
- **GameSourceModify names the patch behind a field it could not apply.** A field missing from the target, or a nested object that could not be created, now warns with the mod, file and target instead of "unknown mod" or a Debug line.
- **The framework's load pass runs before other plugins' load postfixes.** BepInEx loads plugins in GUID order, so a plugin sorting ahead of `crispywhips` (Chiwei's NoQualityDecay, when nothing pulls the framework earlier) read the card list before mod cards were registered and resolved. The `LoadMainGameData` postfix now has first priority.

---

## [2.28.1] - 2026-10-12

- The Copper Nail and Iron Nail blueprints (and WDI's Copper Rivet) now show Chiwei's nail art, the same picture the Metal Nail card uses.
- 19 card pictures are now cropped to their subject and saved as small palette images, as vanilla art is, so items fill their cards like vanilla items do and the pictures take about a sixth of the space.
- **Copy-over updates clean up after themselves.** When you extract a new version over an old folder, the framework moves files the new version no longer ships to `BepInEx/CSFF_Retired/<mod>/<version>/` at startup (moved, never deleted; folders older than 30 days are pruned). It acts only when the release's `ContentManifest.json` matches the mod's version, and refuses with a warning if it would retire more than half the mod's files. Not yet confirmed in a running game.
- **Modders: `UidAliases.json` keeps renamed UniqueIDs working.** Ship `{ "old_uid": "new_uid" }` beside `ModInfo.json`. Any mod's `*WarpData` naming the old UID resolves to the new card, and saves that still name it find the renamed card. An old UID that is still a real card is never shadowed. The save-load half is not yet confirmed in a running game.

---

## [2.28.0] - 2026-09-28

Thanks to Chiwei, whose report is behind this release.

### Added

- **`[Wildlife] BearRaidEscalationDays` (default 0, off).** With `WildlifeRaidsEnabled` on, after this many days in a row with a raid on an open container where you are, the next raid is a brown bear fight instead of another spoiled item. The bear starts at the first idle moment after the day rolls over, never mid-action. A guard that keeps wildlife out of a place (Community Mod Chest's village) stops it. The count resets when you load a save or return to the menu.
- **`[Performance] CompressModSprites` (default false).** Compresses mod pictures to about a quarter of their memory and cache size. Art can look slightly softer. Changing it needs a full quit and relaunch, and the first launch afterwards rebuilds the picture cache (about 30-40 s on the test install). Pictures whose width and height are not both multiples of 4 stay as they were.
- **`[Performance] OffEnvNpcAiThrottle` (default false).** Animals and people outside your location choose their next task every second tick instead of every tick. Their stats and actions still run every tick, and companions are never throttled. The saving is small, roughly 1% of a game tick. Changing it needs a full quit and relaunch.
- **The Metal Sheet, Metal Nail and Tin Solder now ship in the framework.** The three cards and the seven blueprints that make them moved here from Advanced Copper Tools 1.18.0 with the same UniqueIDs, so saves keep every part and researched blueprint. CMC and WDI build with them without needing ACT. If an older ACT still ships them, ACT's copies load instead.
- **Two opt-in diagnostics, both off:** `[Diagnostics] LogFrameTiming` (a frame-time and tick-cost summary every 60 seconds) and `[Diagnostics] LogCatchUpEndState` (the state of cards after a travel replay). Neither changes gameplay.
- **Forage drops can have their own chance in a season.** `"SeasonChance": { "Autumn": 12.0 }` on a `DropInjections.json` drop gives that season its own chance, higher or lower than the drop's `Chance`. A bad season entry is ignored with a warning.
- **Perk starting items can carry real stats.** `AddedCardsStats` and `EquippedCardsStats` beside a perk's `...WarpData` list give named items explicit values, such as `[ { "Card": "<uid>", "SpecialDurability4": 1 } ]`. Without them most vanilla materials start at quality 0 and ID 0 (a Plank of no wood).
- **A smelting recipe can keep the item's metal.** `"InheritMetal": true` in `SmeltingRecipes.json` returns nuggets with the smelted item's own Metal Quality and Metal Type. An explicit `MetalType` still wins for Metal Type.
- **Animal text follows the game language.** The Approach button on every manifest animal now reads a framework text row, so Chinese players see vanilla's wording on the Sirus23 owl and the Harsh Wilds animals. A manifest can set its own wording with `Encounter.ApproachLabelLocalizationKey` and name the enemy with `Encounter.EnemyNameLocalizationKey`.
- **A generated animal fight opens with a title.** The Sirus23 owl's fight opened under a blank strip. It now reads "You see an Owl!" in English and 你看到了猫头鹰！ in Chinese.
- **An animal's raid can be limited to chosen containers.** New optional `ContainerCards`, `ContainerTags` and `ContainerRequired` on an `AffectItems` duty. The loader warns when `InTrapContainers` is false and no container list is given, since that lets the animal take food from the player's own chests. No shipped animal changes.
- **A load-time authoring lint** logs one warning per mod for JSON that loads and then does nothing: an out-of-range flavour `Intensity`, a durability key that does not exist or a block with no `Active`, a `TransferRules` bool no mask backs, a flat `DroppedOnDestroy` or `ProducedCards`, and a ScriptableObject name another mod already holds. It also counts references to another installed mod's card in a structural field, unless the mod declares a hard dependency on it. It only reports. `[Diagnostics] AuthoringLint = false` turns it off.
- **`Api.Npc.MoveTo(npc, envUid)` moves an NPC to an environment by UniqueID.** It builds the destination from the card on every call, so there is no `EnvID` to cache (a cached one reads as the same room for every mod environment). It returns true when the NPC is there afterwards, and false with one warning per cause otherwise.
- **Modders: new C# helpers.**
  - `CardUtil.GrantInRunPerk(perkUid)` grants a perk during a run, and `CardUtil.IsPerkHeld(perkUid)` sees both character-creation and in-run perks.
  - `StatAccess.Resolve`, `Get`, `Set`, `Modify` and `ResolveNpc` read and write a stat by UniqueID through the game's own stat change.
  - `SpawnService.Spawn(uid, statOverrides)` now applies its overrides.
  - `GameQuery.EquippedCards` returns a copy of the worn cards in slot order.
  - `CardUtil.GetLiquidQuantity` and `CardUtil.ModifyLiquid` read and change a container's liquid.
  - `BlueprintAlternates.AddAlternateIngredientIn` adds an alternate ingredient to the blueprints you name only.
  - An `ActionRouter` `AfterWrapped` handler's context carries `Produced` and `ProducedUids`, the cards its action created.

### Changed

- The framework's own stat reads (`StatThreshold` conditions, animal lifecycle and companions) go through `StatAccess` and behave as before.
- The `=== CSFFModFramework Loading Complete ===` log line now names the three slowest load phases.
- Arrival catch-up skips the equipment-slot scan, since no replayed card is equipped. New `[Performance] CatchUpEquipmentScanSkip` (default `true`; `false` restores the vanilla scan). On a small board the saving is too small to measure.
- Pictures loaded by the disk fallback free their CPU copy once on the GPU, saving about 1.5 MB per card image. Most players will see no difference.
- A declarative row that names a UID that does not exist is skipped, logged and counted in its file's summary line. Gates and guards keep the row, since dropping one would open a road or widen a guard.
- **A mod you do not have installed no longer puts warnings in your log.** A missing card from another mod now logs at Debug in `GameSourceModify` and `InjectImprovementInto.json`, with one Info line counting the skips, and the authoring lint skips cases that are normal without a partner mod. On the full suite this removes 42 of CMC's 54 lint reports, and ACT's boot warning for the framework's own metal parts drops from 236 reports to 2.

### Fixed

- **Every mod room shared one saved board.** Mod environments all kept the number 0, so the Miller's Cottage, the Academy, the Apothecary's cabin, the Jail Cell and Far Territory's places shared one saved board with each other and with the vanilla Bear Cave. That is how a bear could turn up inside the Inn or the jail cell. Each mod room now has its own board. Existing saves load normally and each room rebuilds its board on first entry.
- **Things you leave in a mod cave survive a reload.** The framework used to wipe a cave's board when it held more than its own declared cards, so a few heavy stones left behind could delete everything. It now rebuilds only when a declared card is duplicated or another cave's card turns up. Not yet seen in a running game.
- **An encounter guard that names a predator stops that predator's own attack.** On the current game every bear and wolf has its own attack, and no guard ever stopped one, so CMC's village guard did nothing. A guard now reaches an animal's attack when it names the animal (new `AgentUids` list) or the fight (`EncounterUids`). A fight you choose (Approach, a dialog's attack answer, Give Chase) is never stopped, and guards that name neither behave as before. Modders: `EncounterGuards.Register(name, fn, includeAgentStarts: true)` opts a C# guard in. Not yet confirmed in a running game.
- **Loading a save made mid-fight no longer cancels the fight in a guarded place.** Not yet confirmed in a running game.
- **An animal's night attack no longer cancels what you are doing.** The Sirus23 owl and Harsh Wilds lynx used to interrupt an action outright, so a long trip could end with you still where you started. The attack now waits for the action's last tick. Reported by Chiwei.
- **`BearRaidChance` now works.** It looked for an old fight the game never starts and ignored fights started by an animal. It now recognises the brown bear's fight, whether you approach the bear or it comes for you. Fights with people never trigger it, and loading a mid-fight save does not roll it again. Raids are still off by default.
- **The vanilla Animal Enclosure and Chicken Coop no longer lock every action when you enter.** This happened with no mods at all, ending in "I can't do two things at once..." until a restart.
- **A Portal Hub trip no longer leaves you in no environment.** A stat-triggered action on the place you were leaving could wipe the destination. The framework now puts it back.
- **A multiplying rate effect wears off cleanly.** Leaving the reach of an effect such as "Morale drains 25% slower near a Wolf Den" undid the multiply only for spoilage. For every other bar it left the multiplier and also cut the base rate, worse each time. A Sirus23 wolf drained Morale at -1.41 a tick instead of -1. Only mod content is affected.
- **Mod items smelt in a hot vanilla Furnace.** The Furnace's first recipe only heats anything that needs 1100 degrees, so once it passed 1100 an ACT helmet, shield or sheet sat in it forever. Mod recipes now come first. 45 of ACT's 50 smelting rows were affected.
- **An action a mod appends to an existing card keeps its enum settings.** H&F's Collect Maggots left the rotten remains on the board instead of using them up.
- **A mod animal looking for food no longer eats your dog.** A Sirus23 owl could take the Dog Friend, or sheep left outside a pen, at night.
- **A killed animal drops its carcass once, not once per tick.** A Harsh Wilds bandit beaten by the player left 421 extra Fallen Bandits over three days.
- **Card searches find cards that mods add.** `CardUtil.FindCardsWhere` and the other typed lookups returned vanilla cards only, which is why WDI's copper self-smelt quality never applied to WDI's own gear. Modders: a card your code adds to the game's data reaches these lookups only through `GameRegistry.TryAddToAllData`. Not yet seen in a running game.
- **Mod actions play the sounds their JSON names.** About 270 actions across nine mods carry sounds that never played. Not yet confirmed in a running game.
- **Nightly wildlife raids can reach food in vanilla open storage again.** Not yet confirmed in a running game.
- **A perk that equips a container and then its contents fills the container.** H&F's Mushroom Basket perk handed out the mushrooms before the basket. Cards are now equipped in the perk's own order. Not yet confirmed in a running game.
- **With WikiMod installed, stat labels stay English in English mode.** WikiMod translated Quality, Freshness, Temperature and others from a built-in Chinese table whatever the language. That step now runs only when the game is in Chinese. New `[Compatibility] GuardWikiModChineseInEnglish` (default `true`). Not yet seen in a running game.
- **A `PerkEquipped` condition sees a perk granted during the run.** The declarative `PerkEquipped` and `HasPerk` conditions never opened for an in-run perk. Nothing shipped depended on the old answer.
- **`CardData/Gif/*.json` no longer loads as phantom card data.**

---

## [2.27.1] - 2026-09-27

### Fixed

- **The "LEFT TRACKS" log line now prints.** A roaming animal that lays tracks logs where it left them. The line never printed for any species through 2.27.0. The tracks themselves were never affected.

---

## [2.27.0] - 2026-09-26

Three optional fields for mod authors. A mod that does not use them loads as before, and nothing changes for players until a mod ships JSON that uses them.

### Added

- **Smelted gear can come back as the right metal.** A `SmeltingRecipes.json` row may carry `"MetalType"` (above 0 and up to 1000: Copper 100, Tin 120, Iron 200), and the nuggets it returns carry that Metal Type. Before, every smelted item came back as Copper nuggets. A bad value is ignored with a warning.
- **Forage drops can be seasonal.** A `DropInjections.json` drop may carry `"Seasons"` (Spring, Summer, Autumn or Fall, Winter) and then drops only in those seasons. An unknown season leaves the drop year-round with a warning.
- **Roaming animals can depend on a condition.** An `Animals/*.json` manifest may carry `Spawn.Conditions` (the same conditions WorldMap gates use) and `Spawn.ConditionRespawnTicks`. While a condition is false the animal is kept out of the world, which makes a winter-only visitor possible. A manifest whose conditions could never be true is rejected at load with the reason.

### Changed

- Modders: a WorldMap `StatThreshold` condition naming a stat that cannot be read now says so once in the log instead of silently reading false.

## [2.26.12] - 2026-09-26

### Fixed

- **WikiMod's Stomach details no longer vanish past 200 with Community Mod Chest's Giant Stomach.**
  Community Mod Chest adds a Digestion stage above 200 to the base game's Stomach, and the framework
  built that stage with some of its lists left empty in a way the base game never produces. The game
  itself copes; WikiMod does not, and its whole Stomach tooltip failed once you ate past 200. Any
  stage, drop or other entry a mod adds to an existing object is now built exactly as the game would
  build it. Reported by Chiwei.

### Changed

- **For mod authors:** in a `*WarpData` list with WarpType 4 or 6 whose entries are objects, a list
  written as `[]` or left out of an entry now arrives as an empty list rather than as nothing, and a
  list of objects on a field the game keeps as a `List` is now filled in (before, it was dropped).
  Only entries the framework creates are affected; existing base-game objects are never touched.

## [2.26.11] - 2026-09-26

### Fixed

- **An extra pond, river or tree on a mod map tile now disappears when you travel onto that tile.**
  In 2.26.10 that repair only ran when a save loaded with you already standing on the tile, so an
  older save kept its extra copies on every other tile until you happened to reload there. The
  framework's per-arrival check on mod map tiles had in fact never run on travel since it was
  added in 2.25.19; it now runs on every arrival.

### Changed

- **Framework internals, no gameplay change:** the crash guard on travel (the fix for the
  permanent "I can't do two things at once..." lock) is now installed after every other framework
  patch. Installed earlier, it stopped later patches on the travel code from running while you
  travel, which is what switched off the per-arrival check above. The opt-in travel timing
  diagnostic (`TrackingTimingDiagnostics`) is covered by this too.

## [2.26.10] - 2026-09-26

### Fixed

- **Map tiles no longer grow a second pond, river or tree beside their own.** Each mod map tile is
  a copy of a base-game location, and it inherited that location's "create a Pond (or Birch, Alder,
  Willow, River) if it is missing" upkeep. That upkeep looks for the base game's own card, never
  saw the tile's own copy, and planted a base-game one beside it. The inherited upkeep now also
  waits for the tile's own copy to be gone. A save that already has the extra copy heals the first
  time you step onto that tile. This covers Community Mod Chest's Foraging Forest, Stillwater
  Meadow, Clay Shoal, Sodden Hollow, Moss-Grown Clearing, Hunter's Crossing and Sett Warren, and
  Herbs and Fungi's Highland Meadow and Misty Falls. Reported by Chiwei.
- **An empty container slot is no longer reported as a card.** `Api.Inventory.Cards` treated the
  empty slot every container keeps as if it were an item, so a mod reading a container's contents
  saw one card too many, and one "went missing" whenever the game rebuilt its slots. This is what
  made opening the Inn Keeper's chest in Community Mod Chest count as a theft. Real cards still read
  exactly as before.

## [2.26.9] - 2026-09-25

### Changed

- **The Arcane Wayfinder perk and the Portal Kit blueprint are hidden when no installed mod adds a
  portal world.** Worlds come from mods that ship a `MapMod.json` (in this suite: Advanced Copper
  Tools, Community Mod Chest and Herbs and Fungi). Without one, the portal opened onto nothing. With
  any of them installed, nothing changes. Characters that already have the perk, and portals already
  built, are not affected.
- **The framework no longer looks for the vanilla Forge as a smelting target.** Its id was mistyped,
  so the Forge never received mod smelting recipes, and it still does not. Mod items keep smelting at
  900 C in the Furnace, the Bloomery and the mod stations, as before.

### Fixed

- **"Return to Portal" now works after loading a save or restarting the game.** The return point
  used to live only in memory, so after a reload the Exit card could not route anywhere. It also
  carried over between saves in one session, so another save could get an Exit card that sent the
  player to the first save's location. The memory is now cleared on every load, and when it has no
  entry the Exit sends the player to where the save's placed Portal Hub stands.

## [2.26.8] - 2026-09-25

### Fixed

- **A new day could go unnoticed when many hours passed between two of the framework's checks.**
  The framework guessed that a day had started when the time of day jumped forward by more than
  half a day between two checks, so a day that began inside a long stretch handled in one step was
  missed. It now follows the game's own day counter. Things that run once a day include jail
  sentences, the market stall, tree respawns and village crime (CMC), sheep-pen predators (Sirus23),
  wildlife raids, seasonal drops and mod spawn triggers. Spawn triggers now also count every day that
  passed, not just one.
- **Wildlife raids never applied their stress penalty.** The raid looked for game methods that do
  not exist, so the "small stress hit" it describes never happened, and nothing said so. It now
  raises Stress through the same path the game uses for its own stat changes. Raids are off by
  default (`WildlifeRaidsEnabled`).
- **A mod's custom icon on a card's durability or fuel bar was never loaded from the mod's own
  images.** The framework looked for two stat names that do not exist. The other stat bars were
  unaffected.
- **Taming could check or top up the wrong copy of a companion.** After a tame, the framework took
  the first matching card anywhere in the game's card list, which also holds carried cards and
  cards in other areas. With a companion of the same kind already owned, a failed tame could read
  as a success, and the older companion's empty stats could be refilled instead of the new one's. It
  now looks only at the board you are on, and only refills a companion whose stats are all at zero,
  which is how a new one arrives.
- **A malformed WAV file in a mod could freeze the game while loading.** The file is now skipped
  with a warning naming it.
- **For mod authors:** `Api.ContainerSort` never sorted anything, because it looked for inventory and
  stat names the in-game card does not have. It now uses the real ones. No released mod calls it yet.
  The LitJSON stub no longer writes a property name with no value (invalid JSON) when a property's
  getter throws; it skips that property and says so.

### Changed

- **Failures that used to be silent now leave a line in the log.** Errors caught around a game
  method called by name now show the real cause instead of "Exception has been thrown by the target
  of an invocation". A `DropInjections.json`, `SmeltingRecipes.json` or spawn-trigger file with the
  wrong outer shape now says it was skipped. A `*WarpData` key with no valid `*WarpType` beside it, or
  one naming a field that does not exist, is listed in one warning at load (every key in the fleet's
  own mods passes). The LitJSON stub's failures were compiled out of release builds and now reach
  the log. Framework helpers that mods call, such as perk, improvement and unlock checks, warn once
  if a game update renames something they read. The popup and blueprint-screen crash guards now log
  every different cause with its full trace, not just the first one of the session.
- **The check for other mods patching the same game action methods now runs after every mod has
  loaded.** It used to run too early to see any of them. With SkillSpeedBoost or PartnerOverhaul
  installed, the log now shows one warning per patched method. These are notes for those mods'
  authors; nothing is broken.
- `Api.Gate.OncePerDayRollover`'s state field now holds a day number rather than a time-of-day value.
  Callers only pass it back in, so no mod needs to change.

---

## [2.26.7] - 2026-09-25

### Fixed

- **Cards produced by a mod's actions started with every stat at zero.** When a mod card's button,
  drag action or timer produced a new card, the framework had filled in a hidden per-drop value that
  the game only ever leaves empty for its own cards. The game reads a filled-in value as "start the
  new card with these stats", and this one was all zeros, so the new card's freshness, durability,
  fuel, charges and liquid all started at zero instead of the values in its own file. The framework
  now leaves that value empty, so produced cards start with their designed stats. The same pass also
  stopped mod drops that are meant to land inside a container from landing there, and now they do.
  Mods that already correct a new card's stats after it appears, such as Sirus23's companions and
  Water Driven Infrastructure's fish, keep working.
- **Portal travel always took the fallback route on game version 0.68b.** The update added a
  parameter to the game method a portal uses to start travel, so the framework could not find it. It
  fell back to a route that can leave the destination half set up, and logged a warning on every
  click. It now finds the method by its fixed leading parameters and fills in the rest. If a future
  update changes the method again, one warning names the versions it found.
- **A long catch-up that was cut short could age cards in another area up to 16 times too fast.**
  After the catch-up time limit stopped a long replay early, the unused batching stayed switched on.
  The game's separate wake-up of cards in other areas then used it, aging those cards by a whole
  batch on every tick. Batching now applies only to the area it was set up for.
- **GIF card animations never played.** There were three separate faults. The animation hooks were
  only installed if GIF definitions were already loaded, but that check ran before they load. The
  cooking hook pointed at a game method that does not exist. And the frames were drawn underneath
  the card's static picture. All three are fixed, and a reused card picture no longer keeps
  animating the previous card's GIF. No released mod ships a GIF, so no player saw a difference.

---

## [2.26.6] - 2026-09-25

### Fixed

- **Herbs and Fungi's Anti-Nausea Tea blueprint could never unlock, and Stimulant Tea unlocked
  only through the Water Driven Infrastructure mill.** Both wait for the first Dried Ginger or
  Ground Ginseng, which the framework's card-spawned event reports. That event came from the game's
  `GiveCard`, which the game itself only uses in its cheat menu, so it never saw ginger drying or
  ginseng being ground. It now comes from the game's own spawn event, which fires for every card
  the game creates during play. The first Dried Ginger or Ground Ginseng now unlocks its tea.
- **Community Mod Chest's Village Farm kept every season's field.** A map drop that only belongs in
  one season (the flax, turnroot and rye fields) was meant to be removed when its season ended, but
  the removal called a game method that no longer exists, so nothing was removed and the next
  season's field appeared beside the old one. Out-of-season fields are now removed on arrival.
  (The 2026-07 note that this service already used `CardUtil.TryRemoveCard` was wrong; it does now.)
- **Loading a morning save after quitting at night counted as a new day.** The once-a-day timer
  compared the new save's time of day with the last one it saw before the main menu. Now the menu
  resets it. Things that ran on that false day included jail sentences and the market stall (CMC),
  sheep-pen predators (Sirus23) and spawn-trigger day counts.
- **A card that changed into another card could be missed by mods that look cards up through the
  framework**, until some unrelated card entered or left the board: for example, Community Mod
  Chest's market stall could skip its daily sale right after "Set Up Awning" turned it into the
  dressed stall. The lookup now notices a card being replaced, not only the number of cards
  changing.
- **Wildlife raids (off by default) left the spoiled food half-changed**, still showing the old
  picture. The rot now uses the framework's normal card transform. The raid's stress penalty is
  still not applied on this game build; that is a separate fix.
- **The Portal Kit blueprint said it takes cured hide.** It takes Fresh Fur, and now says so
  (English and Chinese).

### Documentation

- README corrected against the code: the NPCAgent section no longer promises automatic spawning
  (that step was removed in 2.15.0; spawning needs an `Animals/*.json` `Ref` or your own
  `GameManager.CreateNPC` call). `SpawnService` no longer claims to apply stat overrides: on this
  game build `Spawn`'s overrides, `OnNextSpawn` and JSON `SpawnStatDefaults` are all dropped. The
  README also now covers every config key, the right game version, the portal Exit card, the smelting
  targets (the vanilla Forge is not one), the load order, and the dependency list (Repeat Action is
  standalone).

## [2.26.5] - 2026-09-23

### Fixed

- **The first trip out of a map with a ForceStay drop threw an error, and the game then stopped
  updating how full each location is for the rest of that session** (the weight bar, and the
  checks and paused rates that read a location's weight). A map node's ConditionalDrops
  entry marked `"ForceStay": true` has its card stop following the player, and the framework did
  that at the start of a run, after the save's cards had already loaded. On the first load after
  starting the game, the save's copy was still registered as a card that follows the player; leaving
  the map left it behind in that list, the game's weight calculation hit it
  (`NullReferenceException` in `GameManager.CalculateEnvWeightsRoutine`, with a crash-report upload
  in `Player.log`) and never ran again until the next load. Community Mod Chest's Village is the
  live case: its Levee is such a drop, so leaving the Village for the first time after launching the
  game did this. The framework now sets it when the game data loads, before any save exists, and if
  a card is ever still set at run start it is also taken out of that list. It was found with the
  test harness; a second load in the same session never showed it, which is why it went unnoticed.

## [2.26.4] - 2026-09-23

### Fixed

- **An action run on a whole stack of cards could do its mod-added part for only the first
  card.** Since game version EA 0.68a runs a stack action's cards one after another without a
  pause, the framework read cards 2, 3 and so on as repeats of the first and skipped the extra
  effect a mod attaches to that action for them. The stack still used up every card. The
  framework now tells the cards of a stack apart, so each one gets its effect, and the same goes
  for a stack of cards dragged onto another card. It was found with the test harness: opening
  three stacked test kits at once produced one kit's contents.
- **GIF animations could never attach to a card.** The GIF service looked up a card's data as a field although the game stores it as a property, so every lookup came back empty, and its durability condition sets read values that do not exist on a card in play. Both now read the real members, and a changed member is reported once in the log instead of failing silently. No released mod ships a GIF, so no player saw a difference.

## [2.26.3] - 2026-09-22

### Changed

- **New artwork for the Portal Kit and the placed Portal.** The kit is now the dormant crystal
  itself rather than a boxed product, and a placed portal is an open vortex, so an unused kit and
  a working portal can be told apart at a glance. Artwork by Chiwei.

## [2.26.2] - 2026-09-19

### Fixed

- **Every action could stop with "I can't do two things at once..." right after an autosave.**
  It happened most often the moment a day passed in a modded village, and only a restart got the
  game moving again. The cause: when a mod removed a card (Community Mod Chest trimming extra
  trees at dawn, the framework trimming doubled terrain on an expansion tile, a Sirus23 sheep
  wandering off or a wolf eating from the ground), the framework's shared removal helper
  destroyed the card but left it on the game's master list of cards. The next autosave tripped
  over that emptied entry, and because the save runs in the middle of the action that ended the
  day, the action never finished and the game stayed "busy" for good. The helper now removes
  cards the way the game itself does, so a removed card leaves every list the game keeps (still
  without dropping any loot of its own). Thanks to Dory22 for the report.
- **A broken card entry can no longer freeze a save.** Just before every save, the framework now
  drops any entry on that master list that points at a card which no longer exists, and logs a
  warning naming it. This also covers the same mistake coming from any other mod, and stops such
  an entry from bringing a removed card back, or duplicating one, when the save is loaded.

## [2.26.1] - 2026-09-18

### Fixed

- **With WikiMod installed, the perk origin tag was missing from the character sheet.** The
  in-run perk row on the Character tab shows icons, and each perk's name is in its hover
  tooltip. WikiMod rewrites that tooltip after the framework had tagged it, so "Swimmer [CMC]"
  read "Swimmer". The framework now tags after other mods, including in WikiMod's tooltip
  layout. Players without WikiMod saw the tag already and see no change.

## [2.26.0] - 2026-09-17

### Added

- **Perk origin tag.** New config `[Perks] ShowModOriginTag`, default `true`: every perk added by
  a mod shows a short tag after its name at character creation and on the character sheet (for
  example "Swimmer [CMC]"), so perks from different mods can be told apart. Vanilla perks are
  never tagged. Display only: the perk's real name, saves and stat reports are unchanged. The tag
  comes from a mod's own `ModInfo.json` (a new optional `"ShortName"` key), or from the initials
  of the mod's name if it has none; every in-house mod's `ModInfo.json` now sets one. Set the
  config to `false` to hide the tags; needs a full quit to desktop and relaunch to take effect.

### Fixed

- **Every mod time window built on `GameQuery.HourOfDay` was running four hours late.** It
  returned hours since the in-game day started, and the in-game day starts at 04:00, not at
  midnight. It now returns the on-screen clock hour, the same one vanilla's own time checks
  use. Consequence for Community Mod Chest: the Professor, the Miller and Weaver, and the
  Apothecary now keep their posted schedules at the times they were meant to, the Shadow Cat and
  Lost Cat prowl at their intended hours, and the framework's own animal activity windows shift
  the same four hours. Nothing about any schedule changed on paper, only when it now actually
  happens.
- **A stat accessor handed a stat's definition instead of its live value used to fail silently.**
  `StatAccess`'s value accessors now log one warning per accessor, naming the mistake, instead of
  quietly returning nothing.

## [2.25.32] - 2026-09-11

### Changed - log verbosity (pre-distribution pass)
- **Three `CardCloneService` per-clone-node lines dropped from Info to Debug**: the
  `AppendExtraDrops: appended N extra drop(s)`, `StripNonLocationDrops: kept N, stripped N`, and
  `stripped N re-spawn action(s)` traces. Each fired once per clone node, so on a load with the
  full mod suite they were 24 of the framework's 68 player-visible Info lines while saying
  nothing a player can act on. `WorldMapInjector`'s existing `prepared N node(s)` line remains
  the Info-level aggregate, and **every failure path in all three methods still logs at Warn**,
  so a real problem (a zero-match strip, an unresolvable extra drop, a failed field walk) is
  unaffected by this change.
- Net effect measured against a real 2-boot `LogOutput.log`: framework Info output with
  `VerboseLogging=false` drops from 68 lines to 44, and no repeating per-item line remains. The
  only multi-line entry left is `WarpResolver: [mod] unresolved: ...`, which is deliberately kept
  at Info because it reports genuinely unresolved references.
- No behavior change. `VerboseLogging=true` still shows every one of these traces, so the
  confirmation path for any open retrospective that relies on them is intact.

## [2.25.31] - 2026-09-11

### Fixed

- **One stale WikiMod patch class was silently killing 23 of WikiMod's 52 patch classes, which is why WikiMod stopped showing card stats on EA 0.67i.** Player report: "wiki mod no longer shows the stats of card". Not a framework bug and not a data bug: `GraphicsManager.AddSlot` changed in 0.67 from `(SlotsTypes, CardData, CardData, int)` to `(SlotsTypes, CardData, CardData, InGameNPCOrPlayer, int)` and became private (`.decomp/GraphicsManager.cs:3302`), while the installed `WikiMod.dll` (3.5.1, targeting the 0.66 line, dated three hours BEFORE the 0.67i `Assembly-CSharp.dll`) still declares `[HarmonyPatch]` against the old 4-arg signature in `WikiMod.GraphicsManagerMod.AddSlotPrefix`. Harmony cannot resolve the target and throws `ArgumentException: Undefined target method` (`Player.log`, every boot).
- **The damage is never one feature, because `Harmony.PatchAll` has no try/catch.** It runs `AccessTools.GetTypesFromAssembly(assembly).Do(type => CreateClassProcessor(type).Patch())`, so the first class that cannot bind aborts the entire enumeration and propagates out of `WikiMod.Plugin.Awake`. Measured on the deployed binary with Mono.Cecil: `GraphicsManagerMod` is type 274 of 582 in metadata order, so **23 of WikiMod's 52 Harmony patch classes never applied** - `InGameCardBaseMod` (the detailed card hover tooltip, i.e. the reported symptom), `TooltipMod`, `HoverTooltipPatches`, `TooltipTextExVisibilityGate`, `InspectionPopupMod`, `NPCInspectionPopupMod`, `InGameStatMod`, `StatDetailsPopupMod`, `StatInfluenceInfoMod`, `StatStatusGraphicsMod`, `WeightBarMod`, `OptionsMenuMod`, `SaveMenuMod`, `QuestJournalElementMod` and nine more - plus every statement after `PatchAll()` in that `Awake` (`EmojiSpriteRuntimeLoader.Initialize` and seven explicit `TryPatchMethod` calls covering ExplorationPopup, TemperatureIndicator, GroupInventoryActionButton and EncounterPopup). WikiMod logs nothing, so the mod simply half-disappears.
- **New `Patching/BugFixes/WikiModPatchAllRescue.cs`:** a finalizer on Harmony's own `PatchClassProcessor.Patch` that, when the failing patch class belongs to the WikiMod assembly, logs one actionable Warn (naming the class, the bind error, how many later WikiMod patch classes the abort would have cost, and the installed WikiMod version) and swallows the exception so `PatchAll` continues to the next type. One class is lost instead of all of its successors. Scope is deliberately narrow: a bind failure in ANY other assembly, ours included, is rethrown untouched, because swallowing those would hide real breakage in code we control. Config `Compatibility/RescueStaleWikiModPatchAll` (default true) turns the rescue off and leaves only the Warn. The guard installs nothing when no `WikiMod.dll` is on disk.
- **Ordering is load-bearing and had to be measured:** BepInEx loads the framework 3rd and WikiMod last (positions 3 and 21 of 21 on this install), and WikiMod's `Awake` runs before the framework's next frame, so this is registered synchronously from `Plugin.Awake` and NOT from the deferred coroutine `WikiModQuickFindFix` uses (which exists because that fix needs WikiMod's own types to be loaded first; this one only needs 0Harmony, which always is).
- **What the rescue does NOT do:** it never re-enables `GraphicsManagerMod` itself, so WikiMod's card-stacking/slot-relocation behaviour is unchanged in both directions. Two measurements bound the risk of restoring the other 23: RefCheck over the live `WikiMod.dll` finds exactly **3 unresolved game members out of 2159** (`AddSlot`, `FindPileForCard`, `MoveCardToSlot`), whose only call sites are `DynamicLayoutSlotStackingMod.TryRelocate`, `ClingyCat.OnCardLoaded` and `EquipTabContent.HandleSlotAction` - none of them in a rescued class - and all 23 rescued classes resolve their declared patch targets against EA 0.67i. The rescue is a stopgap, not a fix: **the real fix is updating WikiMod**, which the Warn says, and which the author's own compatibility manifest supports (`wikimod-config.uuppi.com/config.json` maps mod 3.5.3 to required game 0.0.67.0).
- Gate: `Development_Tools/Tests/Framework-WikiModPatchAllRescue.Tests.ps1`. It checks that Plugin.cs installs the guard, that the finalizer rethrows for non-WikiMod containers, and that both names the guard resolves by STRING (`PatchClassProcessor.containerType` and `.Patch`) exist on the 0Harmony build the framework binds - the last of these being invisible to RefCheck by its own README's admission, since string reflection emits no MemberRef. Both source-shape checks ship a break-and-watch-red control that strips the real line from a throwaway copy of the real file and runs it through the same function the green assertion uses. What no test can see is the game launch itself, filed as `T2.234` (which carries a negative check: with `RescueStaleWikiModPatchAll` off and a full relaunch, the tooltips must disappear again, or their return had another cause). `Mod-Regression.Tests.ps1` gains two `IgnoredTargets` entries, since its scanner reads `AccessTools.Field/Method(typeof(X), ...)` as a game-API dependency and `PatchClassProcessor` is a HarmonyLib type.

## [2.25.30] - 2026-09-09

### Fixed

- **Connection gates were evaluated in the MAIN MENU, where every condition reads false, so every `HideTravelDA` gate flipped LOCKED between runs and stripped its travel DA off process-wide `CardData` (retro `river-bridge-east-click-noop`, `T2.186`).** `ConnectionGateService` re-checks gates on a 5 s `TickEvents.Interval`; that interval is driven by `Plugin.Update` and never stops, and in the menu `MBSingleton<GameManager>.Instance` is C#-null (a destroyed instance fails Unity's `(bool)` check, `FindObjectOfType` finds none), so `IsPerkEquipped` / `IsImprovementBuilt` / `StatThreshold` all returned false while the session-cached `WorldMapData` lookup kept `EvaluateAll` running. CMC's River Bridge gate (`HideTravelDA: true`, `NeighborCt8UID` = River Clearing) strips exactly one DA on that branch - River Clearing's injected East - and never Village Path's West, which is why only the eastbound crossing died. The next run start restored the DA, but AFTER `GameManager.Awake`'s synchronous `LoadCards()` had snapshotted the stripped list into the board's `InGameCardBase.DismantleActions` arrays (`.decomp/GameManager.cs:2437` vs `OnGMInitialized` at `:2674`), and the repairing resync was dropped whenever `GameQuery.IsTransitioning` was true. `ExplorationPopup` draws the compass from the CardModel LIST and dispatches clicks through the cached ARRAY, returning silently on `Length <= _Index`: a button that renders, clicks, and does nothing.
- **Four changes.** (1) `EvaluateAll` returns before evaluating anything without a live `GameManager`; `SealableGateService.OnPoll` (its own 1 s interval) gets the same guard. (2) `ResyncInGameDaCacheIfPresent` defers to a `_pendingResync` set during a transition instead of dropping the request; `EvaluateAll` drains it. (3) New `Patching.BugFixes.TravelDaCacheResync`: a prefix on `ExplorationPopup.Setup` rebuilds a CT8's cached array from its list whenever the two differ (length or element identity) and logs one `Log.Info` `[TravelDaCacheResync]` line per repair - deliberately Info, because that line is the runtime confirmation the retro is waiting on. (4) `WorldMapInjector.BuildTravelProducedCards`' fallback sets `Quantity (1,1)` on the `CardDrop` it creates from scratch (a fresh instance, never the shared template), closing the latent `EnvID.Empty` travel button that branch could emit.
- Gate: `Development_Tools/Tests/Framework-ConnectionGateEvaluation.Tests.ps1`. Every source-shape assertion carries a break-and-watch-red control on a throwaway copy of the REAL file. What no test can see is the in-game click; that stays on `T2.186`, whose recipe now reads the `[TravelDaCacheResync]` line first.

## [2.25.29] - 2026-09-08

### Fixed

- **`Api.ActionRouter` read the two cards of every card-on-card action backwards, and every drag `Cancel` gate in the fleet fired only after the dragged card had already been destroyed (T1.56).** `GameManager.CardOnCardActionRoutine` is `(_Action, _GivenCard, _ReceivingCard, ...)` - GIVEN card first - but the router resolved "first InGameCardBase parameter = receiver", so on that leg `ctx.Card` was the dragged card. That leg applies the given card's own changes first (`ApplyCardStateChange(GivenCardChanges)`; every gated drag in the fleet ships `ModType 3` = Destroy: Sell to a resident, Deposit Currency, Stock the Wood Pile, the sawmill's Cut) and only THEN tail-calls `ActionRoutine(..., _ModifiersAlreadyCollected: true, _GivenCard)` and waits for it. Receiver-keyed handlers therefore never matched on the card-on-card leg and fired on the tail-call leg, which is why 59 of the fleet's 63 handlers "worked" - with the one consequence that a `Cancel` gate refusing a drag (chest cannot afford the sale, account full, no fuel value, mill race dry) ran after the player's card was gone, so a refused Sell / Deposit / Stock / Cut destroyed the item and paid nothing. The two card-unbounded handlers (WDI `MillRaceGate`, CMC `TraitsActionHandler`) fired twice per drag, once with the cards inverted. A bare index swap was built and REVERTED on 2026-08-16 because with correct cards on both legs every receiver-keyed handler fires twice (double Inn / Academy / Copper Chest payouts, double Inn salt, double fishpond stocking, double saw damage) and the per-frame dedup cannot span two legs that yield between them.
- **The fix:** the card-on-card prefix now resolves `_GivenCard` and `_ReceivingCard` by parameter NAME and owns dispatch for those actions, and `ActionRoutine_Prefix` skips the tail-call leg whenever `_ModifiersAlreadyCollected` (also resolved by name) is `true` - the only call site in the game that passes true is that tail-call (`.decomp/GameManager.cs`, re-verified on EA 0.67i). Each drag now dispatches exactly once with the correct cards, and `Before` / `Cancel` run BEFORE the dragged card is consumed, so a refused drag keeps the player's card. `AfterWrapped` timing is unchanged (the card-on-card routine completes only when its tail-call does). If either card name or the marker fails to resolve on a future game build, the routine is left UNPATCHED and drags dispatch once on the `ActionRoutine` leg (correct cards, old timing) with a startup warning naming the unresolved index; there is no path back to a double dispatch or to the inverted read. Fleet handler surface enumerated 2026-09-08: 63 registration sites in 9 mods, 59 receiver-keyed, 2 card-unbounded, 1 hybrid, 51 side-effecting.
- Gate: `Development_Tools/Tests/Framework-ActionRouterDispatch.Tests.ps1`. It loads the built DLL from bytes and drives the router's pure resolution helpers against Add-Type replicas of the decompiled signatures (by-name resolution lands on `_ReceivingCard` = index 2 where the old positional read returned index 1 = `_GivenCard`; the tail-call check passes only for a boxed `true` at the resolved index), pins the decompile premise (exactly one `_ModifiersAlreadyCollected: true` call site, inside `CardOnCardActionRoutine`) whenever `.decomp/` is present, and refuses a stale artifact (assembly version must match `Plugin.cs`). Watched red on a planted inversion of the marker check and green after. What it cannot see is the in-game dispatch itself, which is the fleet drag pass filed as `T1.81`; T1.56 stays as recorded until that pass.

## [2.25.28] - 2026-09-07

### Changed

- **`AlwaysUpdateService` no longer force-sets `AlwaysUpdate = true` on CT2 board fixtures that have nothing to process over time (DG-F1, option (b)).** The flag makes `CardData.IndependentFromEnv` true for any CardType (`.decomp/CardData.cs:1270-1283`), so `ChangeEnvironment` skips the card when the leaving environment's saved card list is rebuilt (`.decomp/GameManager.cs:10244`/`:10263`/`:10282`) and it lives in the global `AllCards` instead. For a processing station that IS the delivery mechanism for background ticking - `ApplyRates` iterates `AllCards` (`:5812`) and `InGameCardBase` gates background work on the flag (`.decomp/InGameCardBase.cs:6165`/`:6214`/`:6225`) - but for a notice board, an exit card or an empty chest it bought nothing while costing unbounded `AllCards` growth (`:10301` never removes them) and making `EnvironmentsData` an unreliable answer to "is this fixture persisted on that board". A card now counts as ticking if any of the eight `DurabilityStat` blocks is Active with a non-zero rate, an active `MinRate`/`MaxRate` clamp or an OnZero/OnFull threshold action; or it declares `PassiveStatEffects`/`PassiveEffects`/`RemotePassiveEffects`/`DurabilityTransferEffects`/`ActiveCounters`; or it has non-zero `MaxLiquidCapacity`. **Measured: 57 of 123 mod CT2 cards keep the flag, 66 no longer get it** - the 66 being exit cards, notice boards, chests, lecterns, beds and trays. Every uncertain read (unreadable CardType, missing reflected field, throwing read) keeps the previous force-true behaviour and warns once per cause, because a station wrongly judged inert is the failure direction with player-visible cost. **Author opt-in, no new schema:** an inert card is left exactly as authored and never forced to `false`, so `"AlwaysUpdate": true` in the card's own JSON keeps background tracking for a fixture that genuinely needs it. Only CT2 is in scope. Existing saves move those 66 cards back into per-environment save data on first load. Gate: `Development_Tools/Tests/AlwaysUpdate-Ct2Scoping.Tests.ps1`, whose data half pins ten real load-bearing ticking cards AND four real inert ones (a predicate that accepted everything would pass the ticking half alone), with five self-demonstrations watched going red. In-game confirmation is tracked as `T2.185`, not yet done.
- **Fixed the deploy pipeline dropping two declarative markers, which is why `FlavourMatrixInjector` and `ModifierPackageInjector` had never executed in any play session.** `Development_Tools/Deploy-Mods.ps1` had no copy step for `FlavourMatrix/` at all and omitted `Modifiers.json` from its root-manifest list - the only two of the seventeen top-level markers `ModDiscovery` detects that no deploy step copied - so a mod shipping either had it silently dropped from every canonical deploy. `Pack-Suite.ps1` was missing `FlavourMatrix/` too (`Modifiers.json` rides its blanket root-`*.json` copy). The existing coverage test derives its expectation from `JsonDataLoader.DirToTypeName`, and neither is a `DirToTypeName` folder, so it was structurally blind to the family and passed throughout. New `Deploy-Mods.Tests.ps1` case derives the expected set from `ModDiscovery.cs` itself, strips comments before matching so a marker named only in a comment cannot satisfy it, and requires a quote/backslash-delimited token so `NotModifiers.json` cannot pass for `Modifiers.json`; three self-demonstrations ship with it. Also added a `-MasterTesting` deploy switch (explicit only, never `-All`/`-Published`) and a `-NoReleaseZip` flag, so the dev-only fixture mod deploys through the canonical script and is still never packaged for distribution.
- **Verification fixtures for N1/N3 now exist** in the dev-only `MasterTesting` mod (`FlavourTag/` x2 + `FlavourMatrix/`, and `GameModifierPackage/` + `Modifiers.json`), with in-game checks filed as `T2.183`/`T2.184`. Two corrections to the prescription they were built from: vanilla's `FlavourMatrix` already defines all 136 pairs of its 17 tags, so a vanilla-only pair is skipped by `HasPair` and would make a working injector look inert; and vanilla's two `GameModifierPackage`s (`EasyMode`, `TestEasyPackage`) both ship `AddedCards: []` and `StartingStatModifiers: []`, so auto-applying either changes nothing observable and the N3 check could never have passed against them.

### Fixed

- **`AnimalValidator` now rejects an `Encounter.Aggression.BaseWeight` that the species' own movement duty always outranks (silent dead attack duty).** Duty selection is winner-take-all, not weighted-random: `InGameNPC.SelectDuty` sorts the eligible duties by weight descending and expands its random-pick group only while the next weight is EQUAL to the top one (`.decomp/InGameNPC.cs` lines 2316-2320), and `MoveDutyAction.CanBePerformed` returns `true` unconditionally for `MovementTypes.Teleport` (`.decomp/MoveDutyAction.cs` lines 252-253), so a teleporting movement duty never yields its slot by becoming undoable either. An aggression duty weighted below it is therefore generated, attached, and eligible on every tick of its window, and is never once selected - with no error, no log, and the duty plainly present in the agent's duty list. M4 hit the identical defect on the feed duty and fixed it by tying `Traps.Bait.DutyWeight` to the movement weight, but the guard was written for that one field only; the aggression check beside it tested `> 0` and nothing else. Both now share `AnimalValidator.HeaviestMovementDutyWeight`, and a tie is accepted because a tie is genuinely selectable.
- **Consequence for Sirus23's owl (fixed in Sirus23 1.20.7):** the owl shipped `Aggression.BaseWeight` 600 against `Movement.PlayerAttraction.BaseWeight` 1e9 from 2.25.0 onward, with the 22-04 attack window sitting entirely inside the 20-06 activity window and no per-day cap on the seek duty. Its night attack could not fire at all, which made the Animal System plan's M5 exit criterion ("owl night attack fires from a *generated* duty into a *generated* encounter") impossible to pass regardless of how the playtest went. The manifest comment beside the value read "will almost never win selection"; the decompile says never.
- Gate: `Development_Tools/Tests/Animals-ManifestHygiene.Tests.ps1` CHECK C. It was watched going red on the real `Sirus23_Mod_Collection/Animals/Owl.json` as it stood at HEAD (via a `git show HEAD:` copy under the scratchpad, so nothing tracked was mutated to stage the failure) and green on the repaired file, plus a `Fixtures/Animals_Hygiene_Broken/Animals/AggressionOutranked.json` reproducing the shipped weights and a `Fixtures/Animals_Hygiene_Clean/Animals/AggressionTied.json` proving an equal weight is not flagged.

## [2.25.27] - 2026-09-06

### Changed

- **Clone-env duplicate-terrain ("second set of trees") investigation: replaced the ambiguous live-trim breadcrumb with a discriminating census. No behavior change; diagnostics only.** New player report 2026-09-06 ("there are starting trees then when you travel to and then from a location a second set of trees spawns") against 2.25.26, i.e. after all three previously-identified links in the chain were fixed. This session deliberately did NOT ship a sixth blind fix: the live log shows the 2.25.22 arrival breadcrumb firing correctly and scoping correctly (`env='cmcEnvVillage'`) but reporting `trimmed=0`, and the player's active save is a fresh day-1 game that has never visited a CMC clone tile (`ChartedEnvironments: []`), so no reproduction exists in any evidence on disk. Root problem with the existing instrumentation: `trimmed=0` reads identically whether (a) no duplicate exists, (b) a duplicate exists but `BuildExpectedMax`'s UID keys never matched the live cards' UIDs, or (c) they matched but `TryRemoveCard` failed - and attempts 1 through 5 were each evaluated against exactly that ambiguous signal, with attempt 5 discovering the removal primitive had been silently inert the entire time. The breadcrumb now appends `envIdx=<UniqueIDIndex> vanillaGate=<...> board=<n> drops=[Name obs/max ...]`, plus `UID-MISMATCH=[...]` and `REMOVE-FAILED=n/m` when either occurs. The highest-value field is `vanillaGate`: vanilla's re-add loop runs **only** when `GameManager.GetExplorableCard(CurrentEnvironment)` returns null (`.decomp/GameManager.cs:10444` returns early otherwise), so that one boolean separates "our trim missed a duplicate" from "the duplicate did not come from `CheckForMissingDefaultCardsInEnv` at all" - the two branches the retrospective's next-attempt plan could not previously tell apart.
- **Mechanism findings from this session's audit (recorded because they narrow the search, not because they produced a fix):** (1) `AlwaysDropUniqueDefaultEnvDrops` is `False` on all 10 vanilla envs CMC clones, so the "guard is bypassed on every arrival" hypothesis is **ruled out** - the re-add is genuinely gated behind `GetExplorableCard` returning null. (2) That gate, and `CardIsOnBoard`'s env filter, both reduce to `EnvID.MatchesEnv` -> `EnvDictKey.Equals`, which compares `CardData.UniqueIDIndex` (an **int**) cached in a `[NonSerialized]` struct field - this is the concrete mechanism behind the retrospective's longstanding but unexplained claim that "EnvID matching is fragile for clone envs", and it means any drift or late assignment of a mod card's `UniqueIDIndex` desynchronizes environment identity wholesale. `CardIsOnBoard` additionally compares `BaseCards[i].CardModel != _Card` by **reference**, so any second CardData instance for the same UID defeats it. (3) The `__envlocal` UID-split hypothesis was independently re-derived and again found sound rather than broken: `CardCloneService.GetEnvLocalVariant` memoizes one variant per original UID per session and re-uses any already registered under that UID, so `BuildExpectedMax`'s keys and live cards' UIDs agree within a run. The census now asserts that at runtime instead of relying on the code reading.

### Fixed (existing saves)

- **The save-data heal pass is now verified rather than assumed, and reports on every boot even when it heals nothing.** Requirement from the user: the fix has to cover saves that already carry doubled terrain, not just prevent new cases. Traced the whole existing-save path against the decompile first, and it holds up: `LoadCards()` (`Awake`, `GameManager.cs:2437`) populates `EnvironmentsData` from the save BEFORE `StartCoroutine(FinishInitializing())` at 2496 fires `OnGMInitialized` at 2674, so `PreCreateCloneEnvSaveData`'s trim genuinely sees real saved boards; and `GetRegularCards` is declared `=> AllRegularCards` (`EnvironmentSaveDataByReference.cs:45`), the backing `List` itself rather than a projection, so `RemoveAt` mutates the entry the game will serialize. **This overturns a suspicion recorded earlier in the same session** that the boot trim ran before save data existed and therefore could never heal anything: line order across two different methods is not execution order, and checking the call sites refuted it. Two real defects remained in how it *reported*: `TrimExcessDefaultDrops` claimed success purely from "`RemoveAt` was called N times" (the identical unverified-claim shape that let the live trim report removals for three releases while `CardUtil.TryRemoveCard` was inert), and the aggregate Info line only fired when `trimmedCards > 0`, so "examined 12 saved boards, all clean" and "never saw this save at all" produced byte-identical logs. Added a post-removal recount off the same mutated list (`STILL-OVER` names any card that survived) and an unconditional `existing-save heal pass: N clone node(s), M with a saved board, trimmed X ...` line, where `M` distinguishes a genuinely-examined save from a boot where `EnvironmentsData` was empty.
- **Measured the player's actual existing saves, and they contain no duplicates: this is the observation that would disprove the data-duplication theory, and it showed up.** Resolved each of the 12 CMC clone nodes' real declared drops (MapNodes.json -> `CloneOfEnvironmentUID` -> the vanilla env card's `DefaultEnvCardDrops`, skipping CT8 exactly as `BuildExpectedMax` does) and compared per-UID counts in every save on disk. Game_0 (day 5) and Game_2 (day 102) each have **all 12 clone tiles visited and saved with zero declared-drop over-counts**; Game_1 (day 408) predates the expansion and has none saved. Earlier in the session only the day-1 throwaway Game_3 had been checked, which was a real gap, and that slot has since been deleted. Consequence: **every diagnostic and every fix across all six attempts counts board cards, so none of them can see a duplicate that is not in the board data** - which is the CLAUDE.md "a check that cannot fail in the way you need it to fail" rule landing on this bug's entire investigation history.
- **Competing explanation now on the table, not yet confirmed: the duplication may be visual slot placement rather than board data.** `Player.log` shows WikiMod 3.5.1 failing to apply a Harmony **prefix on `GraphicsManager.AddSlot`** every boot: `AccessTools.DeclaredMethod: Could not find method for type GraphicsManager and name AddSlot and parameters (SlotsTypes, CardData, CardData, int)` followed by `ArgumentException: Undefined target method for patch method static void WikiMod.GraphicsManagerMod::AddSlotPrefix(GraphicsManager, SlotsTypes, CardData, CardData, Int32&)`. That is a distinct call site from the three `TryRelocate` callers 2.25.25/2.25.26 finalized, it takes `ref int _Index` (i.e. it decides which slot a card lands in), and it is dead on the current game version. A card rendered into two slots would look exactly like "a second set of trees", persist visually for the rest of the session, and be invisible to every count-based check - and it would explain why five mechanically-correct fixes each failed to change what the player saw. **Discriminating test, cheap for the player: reload the save.** The saved boards are provably clean, so a visual duplicate disappears on reload while a data duplicate does not. Not fixed here - filed with evidence rather than patched, since it is a different bug class in a third-party binary and no confirmed manifestation ties it to the trees yet.
- Verified this build rather than trusting "Build succeeded": deployed DLL md5 `4d5ea17c...` matches `bin/Release` byte-for-byte, all new method names resolve in `#Strings` (UTF-8) and all new log literals in `#US` (UTF-16-LE) per the encoding split in root `CLAUDE.md` #6 - including `census=no-declared-drops`, which a peer session reported as absent from the binary and which is in fact present in both the build and the deploy. `Development_Tools/RefCheck` passes: 383 typed game references, 0 unresolved, exit 0, so the new typed calls (`CardData.UniqueIDIndex`, `GameManager.GetExplorableCard`, `MBSingleton<GameManager>.Instance`) all bind against the live EA 0.67i assembly.

## [2.25.26], 2026-09-06

### Fixed

- **2.25.25's WikiMod fix stopped the save-load crash but boards/containers rendered completely empty afterward, player-confirmed via live testing ("everything is empty, nothing to transfer, nowhere to go").** Investigation (live `Player.log`, not just BepInEx's `LogOutput.log`) found WikiMod's `DynamicLayoutSlotStackingMod` has **three** call sites hitting the same stale `GraphicsManager.AddSlot(SlotsTypes,CardData,CardData,int)` signature, and 2.25.25 only patched one (`OnCardLoaded`). The dominant one, `AssignCardPostfix`, a genuine Harmony postfix WikiMod applies to vanilla's own `DynamicLayoutSlot.AssignCard`, threw **801 unhandled `MissingMethodException`s in a single session** (vs. a handful for `OnCardLoaded`). Vanilla's own `AddSlot()`/`AssignCard()` calls (`.decomp/GraphicsManager.cs` lines 2204/2310/2353/2361/2376 etc.) already succeed before this postfix runs, but its own broken call throws unhandled and, being a real Harmony postfix on a vanilla method rather than one of our finalizer-wrapped methods, propagates out of `AssignCard` back into whatever vanilla loop is restoring multiple saved cards' slot assignments, aborting it after the first card. That's the actual mechanism behind the empty boards: the loop that visually (and likely data-wise, depending on what else that loop does per iteration) places cards into their slots never gets past card #1. A third call site, `OnCardSpawned`, fires for newly spawned/created cards during ordinary play (not just load), so it's an ongoing hazard for the rest of a session, not a one-time load artifact. Extended `WikiModQuickFindFix` with finalizer patches on both `AssignCardPostfix` and `OnCardSpawned`, matching the existing `OnCardLoaded` treatment (swallow `MissingMethodException`, log capped at 5). Built clean; not yet re-verified in-game, needs a fresh load of the same affected save to confirm boards/containers now populate. **Mechanism correction (same day, via a peer session's Mono.Cecil IL scan of the live WikiMod 3.5.1 DLL):** none of the three methods calls `GraphicsManager.AddSlot` directly, all three are callers of one shared private helper, `DynamicLayoutSlotStackingMod.TryRelocate`, which contains the single actual stale call site. Mono's own runtime stack traces never showed this (consistent with `TryRelocate` being inlined), so this session's own investigation described it as "three call sites" rather than "three callers of one call site", the fix and its boundary (patch the callers, not the inlined callee) are unaffected, only the explanation was imprecise. The same scan found exactly these three callers and no fourth entry point on the deployed DLL, and separately flagged two more of WikiMod's stale-`GraphicsManager`-overload call sites (`ClingyCat.OnCardLoaded` → `MoveCardToSlot`, `PlayerInfoUI.EquipTabContent.HandleSlotAction` → `FindPileForCard`) with zero observed occurrences in `Player.log`, documented in the retro, not patched, since there's no confirmed manifestation to fix against yet.
- **Diagnostic note for future sessions**: BepInEx's `LogOutput.log` alone under-reported this bug, it only shows exceptions that pass through our own `Util.Log` calls or through Unity's own `[Error : Unity Log]` prefix for genuinely unhandled exceptions bubbling all the way to the engine, and in this case actually did NOT show the `AssignCardPostfix` exceptions at all in the copy first inspected. The raw Unity `Player.log` (`%USERPROFILE%\AppData\LocalLow\WinterSpring Games\Card Survival - Fantasy Forest\Player.log`) carries full stack traces for every unhandled exception including ones BepInEx's own log formatting doesn't surface, and was the only way this second call site was found. Also useful this session: the game's own save-slot metadata (`Games\Game_N\GameInfo.json`, `HasData`/`CharacterName` per slot) let the actual on-disk save state be checked directly, confirmed the player's real saves (Game_0/1/2) were untouched and intact throughout, ruling out on-disk data loss as a competing explanation before writing this fix.

### Changed

- **Game-update refresh for EA 0.67i.** Vanilla JSON delta is 0 against 0.67h (not one game data
  file changed), but the game code did change, so `lib/Assembly-CSharp.dll` was refreshed from the
  live binary, the `Api.VanillaIds` registry regenerated (no card added, removed or renamed), and
  the `CSFF-JsonData_Current` junction plus `CURRENT_VERSION.txt` repointed to
  `CSFF-JsonData_EA_0-67i`.
- **Every in-house project rebuilt from clean against the refreshed reference: 16/16 Release
  builds, 0 errors, 0 warnings.** Forced `-t:Rebuild` rather than an incremental build: an
  incremental `dotnet build` can skip the compile step entirely and still report success, so the
  compile-time signature check the game-update rule asks for never actually runs.
- **The NSTRIP GAP was measured rather than assumed, and it is narrower than previously recorded.**
  Only 4 projects bind the plain `Assembly-CSharp.dll`, so a rebuild cannot signature-check the 9
  that bind the months-stale `Assembly-CSharp-nstrip.dll`. Those 9 were checked from the opposite
  direction, by reading each built DLL's `AssemblyRef`/`MemberRef` metadata: the same table the
  runtime resolves against, and the one whose failure raises `MissingMethodException`. 547 typed
  game references across 6 mods all resolve against live 0.67i, and the other 8 mods emit no typed
  game reference whatsoever (they reach the game only via this framework and string-based Harmony
  reflection), so a stale NStrip reference cannot break them at runtime. Note the NStrip DLLs carry
  the assembly identity `Assembly-CSharp` despite the different filename, so a typed call in one of
  those mods WOULD have surfaced as such a reference; none did. The gap constrains the API surface
  visible while authoring those mods, not runtime behaviour on this version. Tool:
  `Development_Tools/RefCheck/`.
- **The same scan over the deployed plugin folder independently reproduced this version's WikiMod
  finding.** Of 18 deployed plugin DLLs, WikiMod is the only one carrying unresolved game
  references, and it carries exactly three: `GraphicsManager::AddSlot(SlotsTypes,CardData,CardData,int)`
  (the crash the finalizers above cover) plus `FindPileForCard` and `MoveCardToSlot`, the same two
  additional stale sites the peer session's Mono.Cecil IL scan flagged, reached here from PE
  metadata by an unrelated tool. Every other plugin, in-house and third-party, resolves clean
  against 0.67i. This doubles as the gate demonstration required before trusting a new check: run
  against WikiMod the check goes red on a known-real break, so its green on our own mods is
  meaningful rather than vacuous.

## [2.25.25], 2026-09-06

### Fixed

- **Loading an old save with WikiMod installed threw `MissingMethodException: DynamicLayoutSlot GraphicsManager.AddSlot(SlotsTypes,CardData,CardData,int)` on every single card, breaking the load entirely, player report, "old save is completely broken on load."** WikiMod's `DynamicLayoutSlotStackingMod.OnCardLoaded` (hooked into `GameManager.AddCard`'s deserialization coroutine via `WikiMod.GameManagerMod.HandleCardLoaded`, so it runs once per card in the save) has a compiled call site targeting a `GraphicsManager.AddSlot(SlotsTypes,CardData,CardData,int)` overload that no longer exists on this game version, a later game update inserted an `InGameNPCOrPlayer` parameter and made `AddSlot` private (decompile-confirmed, `GraphicsManager.cs:3302`). This is the same "compiled against a stale `Assembly-CSharp.dll`" bug class documented in root `CLAUDE.md`'s Game-Update Reference Refresh rule, except the stale binary is WikiMod's own third-party DLL and can't be rebuilt from this repo. Extended `WikiModQuickFindFix` with a fourth defensive patch: a Harmony finalizer on `WikiMod.DynamicLayoutSlotStackingMod.OnCardLoaded` that swallows `MissingMethodException` (logged, capped at 5 messages) so WikiMod just skips its dynamic-layout-slot-stacking hook for that card instead of aborting the surrounding coroutine, save load now proceeds normally. Built clean; not yet verified in-game (needs the reporting player's save + WikiMod installed to confirm the load completes and no other WikiMod feature depends on this hook having run).

## [2.25.24], 2026-09-01

### Changed

- **Game-update refresh for EA 0.67e** (game skipped 0.67d). Regenerated the embedded `Api.VanillaIds` registry from the `CSFF-JsonData_EA_0-67e` extraction: one new card entry (`Bp_YarnFromTwine`, the new Spindle yarn-from-twine blueprint), zero removals or renames; all 6 curated groups resolved unchanged. Refreshed `lib/Assembly-CSharp.dll` from the updated game binary (game code changed in this patch) and rebuilt clean, no signature breaks in the framework's direct typed calls. Mod-compat audit of the vanilla data diff (90 semantically changed objects out of 29,248 files) found no mod-referenced GUID removed or repointed in a breaking way: `Flint` still exists (only removed from swamp clearing drop tables), and the Primeval Wolf enchant / Water Spirit blessing GUID changes are vanilla bug fixes to references no mod shares.

## [2.25.23], 2026-08-28

### Fixed

- **Traveling via a Portal Hub could land the player in the wrong environment and strand a following companion behind, if the player had been through a save-reload (e.g. entering/exiting an instanced construction interior like a cabin build site) earlier that session, player report 2026-08-27, "traveling from within a cabin causes the map to break."** Root cause: `PortalService.RegisterHubTravelHandlers()`/`RegisterHubExitHandler()` run on every `GameManager.OnGMInitialized` fire, which, per `SealableGateService.Initialize`'s already-documented note, is NOT a once-per-process event; it re-fires on every run start within the process, observed here as three `AutoSave.json` reloads in one session. Unlike every other `OnGMInitialized`-driven framework service (`SealableGateService`, `CompanionService`), these two methods registered a fresh `ActionRouter` handler on each fire with no deregistration of the previous batch, `ActionRouter.Register` is purely additive, so after 3 fires the shared Portal Hub card carried 3 duplicate handlers per destination button. One click then invoked `StartEnvironmentTravel` 3 times synchronously within the same dispatch, each call reassigning `GameManager.NextEnvironment` and starting its own `AddCard` coroutine, the exact "two maps overlap" corruption class `PrepareNextEnvironment`'s doc comment already describes (2026-08-24 portal-arrival board-overlap fix), observed here as the board showing a different environment's cards while the location card still read the clicked destination, with a followed companion left behind in the environment the player departed from. Fixed by tracking each call's registered handlers and unregistering the previous batch before adding new ones, the same pattern `CompanionService.Reset()` already uses for its own re-registration hazard. Built clean; not yet verified in-game.

## [2.25.22], 2026-08-27

### Fixed

- **`CardUtil.TryRemoveCard` silently removed nothing, the actual remaining cause of "still doubling up" after 2.25.21.** `DestroyCard(bool)` is the only card-removal method that exists on this game version (`RemoveFromGame`/`DestroyCardFromInventory`, also probed, are absent) and it is a Unity coroutine (`IEnumerator DestroyCard(bool _NoDelay)` on `InGameCardBase`). `TryRemoveCard` located it correctly but invoked it with a bare `MethodInfo.Invoke`, for a compiler-generated coroutine method, that only constructs the state machine object and returns it immediately; none of the method's body (unslotting via `CurrentSlot.RemoveSpecificCard`, `CardVisuals.OnLogicDestroyed`, passive-effect/stat-modifier cancellation) runs until something drives it with `MoveNext()`. Every real vanilla call site wraps it in `StartCoroutine`/`StartCoroutineEx` (decompile-confirmed, `GameManager.cs` ~8445, ~9866), `TryRemoveCard`'s naked `Invoke` discarded the returned enumerator, so the call always returned `true` (no exception) while the card silently stayed exactly where it was. This made `TryRemoveCard` a no-op everywhere it's used: `WorldMapInjector.TrimExcessDefaultDropsLive` (the 2.25.21 live-trim fix for doubled clone-env terrain, this is why it never visibly worked even once wired to the correct live collection), CMC's `TreeRespawnPatch` excess-tree trim, and Sirus23's `SheepPenPatch` (predation/escape removal) and `WolfTickPatch` (starvation death, morale departure, auto-feed consumption), all four call sites were silently non-functional. Fixed by starting any `IEnumerator` result as a real coroutine on the GameManager singleton (a `MonoBehaviour` via `MBSingleton<GameManager>`), matching vanilla's own usage; `StartCoroutine` runs synchronously up to the method's first `yield`, which in `DestroyCard` is after the unslot/visual-destroy step, so the card disappears immediately from the caller's perspective. Built clean; not yet verified in-game. See `Documentation/Retrospectives/worldmap-clone-duplicate-terrain.md`.
- **Added an Info-level breadcrumb** (`WorldMapInjector: live trim arrival check, env='<uid>' trimmed=<n>`) on every arrival at one of a mod's clone envs (not just when a trim occurred), so a live session can directly confirm the `CheckForMissingDefaultCardsInEnv` postfix fires and scopes correctly, addressing Open Unknown #1 in the same retrospective. Scoped to clone-env arrivals only to avoid log spam on ordinary vanilla travel.

## [2.25.21], 2026-08-27

### Fixed

- **The 2.25.19 live-trim postfix for doubled clone-env terrain (Ponds/Pine Trees/etc.) didn't actually fix it, player report 2026-08-27: "still doubling up... one set then when you enter a tile and leave a tile a second set appears."** Root cause: the postfix called `TrimExcessDefaultDrops`, the same function `PreCreateCloneEnvSaveData` uses at boot time, but that function reads/writes the env's SAVED `EnvironmentSaveDataByReference` entry via `GetEnvSaveData`. That's correct for the boot-time caller (the player isn't standing in the env yet, so the saved entry is what `LoadCardSet` restores on next visit), but wrong for a postfix firing while the player is CURRENTLY in that env: `CheckForMissingDefaultCardsInEnv`'s over-add runs through `GameManager.AddCard`, which mutates the LIVE board (`GameManager.AllCards`) directly (decompile-confirmed, `GameManager.cs` ~8303-8320), the current env's saved entry is a stale snapshot that's only resynced FROM the live board when `ChangeEnvironment` saves it on leave. So the old live-trim postfix silently edited a copy that never contained the new duplicate, and that stale edit was then overwritten (duplicate included) the moment the player left anyway, the visible extra tree on screen was never touched. Fixed by adding `WorldMapInjector.TrimExcessDefaultDropsLive`, which trims straight off `Api.GameQuery.CardsInPlayerEnv()` (the same live collection `AddCard` populates) using `CardUtil.TryRemoveCard`, the same live-card idiom already used elsewhere in the framework (`SealableGateService`, `ConditionalDropService`, `PortalService`) and in CMC's own `TreeRespawnPatch`. The boot-time `PreCreateCloneEnvSaveData` trim is unchanged (still correct for its own save-data context). Built clean; not yet verified in-game.

## [2.25.20], 2026-08-25

### Added

- **`WildlifeStuckDiagnostics` (opt-in, off by default), `[Diagnostics] LogWildlifeStuck = true`.** Watches live vanilla Bear/Wolf/WolfPack/PrimevalWolf agents and logs how many consecutive DTP ticks each stays in the same environment, to confirm and localize player reports of wildlife getting permanently stuck on mod-injected WorldMap trail nodes with no way back to a vanilla environment. Root cause is unconfirmed between `WorldMapData.MapDict` pathfinding staleness (see `WorldMapInjector.RebuildPathfindingLookup`'s doc comment, that fix targets NPCDuty's A* pathfinding specifically; whether vanilla wildlife AI shares the same MapDict-backed call is unverified) and a possible edge/exit-seeding gap on modded trail nodes. Logs raw facts only; does not change any behavior. Confirmed there is no fire/torch-aversion mechanic anywhere in the codebase, a player's torch workaround has no basis in current code.

## [2.25.19], 2026-08-25

### Fixed

- **WorldMap clone environments (e.g. CMC's map expansion tiles) could still show doubled forage terrain, two Ponds, two Pine Trees, two Small Pine Trees, after a player's first visit, even after the 2.25.10 fix.** Root cause: `WorldMapInjector.TrimExcessDefaultDrops` (2.25.10) only runs from `PreCreateCloneEnvSaveData`, which fires once per boot (`OnGMInitialized`). Most players don't restart the game the instant they first step onto a new expansion tile, so the vanilla `CheckForMissingDefaultCardsInEnv` over-add (documented in `TrimExcessDefaultDrops`'s doc comment) stayed doubled on the board for the rest of that play session, the boot-time trim could only clean it up on the NEXT launch (player report 2026-08-25: "when you travel from a tile for the first time a second set of trees spawns"). Added a postfix on `GameManager.CheckForMissingDefaultCardsInEnv` (`WorldMapInjector.ApplyLiveTrimPatch`, registered in `Plugin.Awake`) that re-runs the same trim immediately after the vanilla coroutine finishes, scoped to whichever clone env the player just arrived in, the duplicate is now corrected within the same visit it appeared, not just retroactively on the next boot. No-ops (near-zero cost, one `_prepared` scan) for every non-clone env and skips the wrap entirely for the whole session when no mod ships any clone nodes. Built clean; not yet verified in-game.

## [2.25.18], 2026-08-25

### Added

- **Catch-up-tick performance, Phase 3 of `Documentation/Plans/CSFFModFramework/CatchUp_Performance_Plan.md`: K-chunked tick batching, the biggest lever in the plan.** New `[Performance] CatchUpBatchTicks` (default 16, `CatchUpBatchMinTicks=96` floor below which batching doesn't bother arming) groups a catch-up replay's elapsed ticks into chunks of up to K ticks each instead of replaying every tick individually, and scales/repeats the per-tick work to match, composes with the existing `CatchUpTickCap`/chain-discount/budget-clamp extensions from Phases 1-2. Expected: a capped 1344-tick replay measured at 4.4-6.2s drops to an estimated ~0.8-1.1s; a 15-hop severely-stale chain drops from ~60s toward ~12-16s. New file: `CatchUpTickBatching.cs`, eight `SafePatcher` hooks, all double-gated on an armed-this-hop flag plus `GameManager.IsCatchingUp` so scaled/repeated work cannot leak into ordinary gameplay ticks or action-driven durability changes:
  - `ChangeEnvironment` hand-off (via `CatchUpTickCap.ChangeEnvironment_Prefix`, after its own cap/chain-discount decision): clamps `LastUpdatedTick` to `now − numChunks` so vanilla's own catch-up loop runs `numChunks` times instead of the full elapsed-tick count, with per-chunk sizes precomputed (remainder-distributed so they sum exactly to the replayed window).
  - `ApplyRates` prefix advances a per-hop chunk cursor; postfix tops up non-`Updated` env tick-counters by the chunk's extra ticks (vanilla's own per-call `+1` under-crawls by `K−1` per chunk otherwise, card-attached counters are unaffected, they already jump straight to their live value).
  - `ChangeCardDurabilities` prefix scales all 9 rate arguments by the chunk size, gated on the catch-up call site's unique flag combination (`_Feedback:false, _SortSlot:false, _LiquidConcentrationPreservation:true`, every other call site in `GameManager` passes `true,true`), durability decay is linear+clamp with edge-triggered `OnZero`/`OnFull` flags, so this is arithmetically exact including boundary-crossing events, just quantized to the chunk boundary instead of the exact sub-tick.
  - `UpdateCookingRecipes` prefix forwards the chunk size as `_TimePoints`, cooking already has a native per-tick-fidelity batch loop (`UpdateCardCooking`), so this preserves exact completion counts and even saves the per-tick scratch-card churn.
  - `UpdateTransferEffects` prefix-skip + re-entrancy-guarded wrapper that re-invokes the method once per real tick in the chunk (its `_TimePoints` parameter does NOT batch named transfer effects, an invocation-scoped dedup list means one call with K would yield only one transfer instead of K), yields through every inner enumerator, never a bare drain (memory: `reference_synchronous_coroutine_drain_freeze`).
  - `FadeFlavours`/`FadeSpices`/`UpdateProducedLiquids` postfixes repeat the call `K−1` extra times, re-entrancy guarded, free for the ~99% of cards with no flavours/spices/produced liquids thanks to each method's own early-out guard. **`UpdateProducedLiquids` needed one more discriminator than the other two**: unlike `FadeFlavours`/`FadeSpices` (each exactly one call site), it has three reachable call sites within a single per-card catch-up pass, the direct end-of-block call plus two nested calls via `ApplyPassiveEffect` (reachable through `ChangeCardDurabilities`'s internal `UpdatePassiveEffects` call, and through `UpdatePassiveEffectStacks`'s durability-scaling rescale branch). Multiplying all three independently would over-produce liquid by up to K× on any card with both `CurrentProducedLiquids` and a rescaling passive effect. Fixed before shipping (caught by a concurrent-session cross-check, independently re-verified against the decompile) by bracketing both nested sources with a shared flag spanning their full execution (an `IEnumerator`-wrapping postfix for the coroutine-based `ChangeCardDurabilities`, a plain prefix/postfix pair for the synchronous `UpdatePassiveEffectStacks`), the repeat-multiplier only applies when neither nested source's window is active, which is always true by the time the direct call fires (both nested sources complete synchronously before it, in the catch-up no-real-yield case this whole design already relies on).
  - `CatchUpBudgetClamp`'s tick-floor (`CatchUpMinTicks`, from Phase 1) now counts real-tick-equivalents instead of raw `ApplyRates` call counts, moved from a prefix to a postfix on `ApplyRates` (Harmony guarantees all prefixes on a method run before any postfix, so this reliably observes the chunk size `CatchUpTickBatching`'s own prefix just set, with no ordering race between the two classes' patches) and increments by `CatchUpTickBatching.CurrentChunkTicks` (1 when batching is off). Without this, K=16 batching would silently make the 384-tick floor unreachable (~84 calls per capped hop instead of ~1344), and the budget clamp would quietly stop doing anything the moment both phases were active together.
  - **Fidelity cost, bounded and documented:** mid-window rate recomputation (a fire dying mid-chunk, a cooker running past fuel exhaustion) becomes piecewise-constant at K-tick granularity, up to `K−1` ticks (4 in-game hours at the default K=16) of timing slop per transition, strictly smaller than the 34–405 days `CatchUpTickCap` already discards wholesale on any capped hop, and not player-detectable per the plan's empirical census (`RepeatActionOnZero`/`OnFull` and `RestrictToSpecificValues`-with-nonzero-rate usage are both effectively zero across vanilla + fleet content). `CatchUpBatchTicks=0` disables batching entirely (exact today's per-tick behavior); every hook soft-fails via `SafePatcher` (a failed patch just leaves batching permanently unarmed, not a crash).
  - Not yet build-verified in-game, built clean (0 warnings/errors) against the framework's own compile-time `Assembly-CSharp.dll`; needs a play session per the plan's own Phase 3 verification steps (compare-mode durability diff at `CatchUpBatchTicks=0` vs `16`, and a `LogTrackTiming` capture confirming the measured capped-hop CPU drop) before treating the estimated gains as confirmed.

## [2.25.17], 2026-08-25

### Added

- **Catch-up-tick performance, Phase 2 of `Documentation/Plans/CSFFModFramework/CatchUp_Performance_Plan.md`: `HasCardEquipped` catch-up verify pass (log-only, diagnostic, not the short-circuit itself).** Every card the catch-up loop processes already passed `ApplyRates`'s `!IndependentFromEnv` guard, and an equipped card is `IndependentFromEnv` by definition, so `CharacterScreen.HasCardEquipped` should provably return `false` for every card queried during `GameManager.IsCatchingUp`, and short-circuiting it there would remove ~27,000 linear equipment-slot scans per catch-up tick on the measured heavy save. Per the plan's own explicit gate (and CLAUDE.md's "diagnostics before fixes" rule), this ships the verify pass FIRST, not the short-circuit: new `[Performance] LogCatchUpEquipmentScanHits` (default `true`) postfixes `HasCardEquipped` and logs an Info line only on the case that would make a short-circuit wrong, a `true` result observed while `IsCatchingUp` is true. One play session with zero hits is the ship gate for the actual short-circuit in a follow-up build. New file: `CatchUpEquipmentScanSkip.cs`.

## [2.25.16], 2026-08-25

### Added

- **Catch-up-tick performance, Phase 1 of `Documentation/Plans/CSFFModFramework/CatchUp_Performance_Plan.md`: chain discount + wall-clock budget clamp on `CatchUpTickCap`.** Both compose with the existing tick cap and touch no per-tick cost by themselves.
  - **Chain discount** (`[Performance] CatchUpChainCapTicks=672`, `CatchUpChainWindowSeconds=180`): when `ChangeEnvironment`'s catch-up cap clamps twice within 180 real seconds (a burst of hops through long-unvisited environments), the second and later hops in that burst use a smaller 672-tick cap instead of the full 1344, directly targets the "~60s to walk a 15-hop stale chain" complaint. Session-local only (a static real-time timestamp); never touches save data. Set either to 0 to disable.
  - **Wall-clock budget clamp** (`[Performance] CatchUpBudgetMs=2000`, `CatchUpMinTicks=384`): bounds a single catch-up replay by elapsed real time instead of always paying the same fixed tick-count worst case, a plain (non-`IEnumerator`) prefix on the private `GameManager.ApplyRates` stub raises `EnvironmentsData[env].LastUpdatedTick` once the replay has run past the budget AND simulated at least `CatchUpMinTicks`, which the loop's own tick-bound re-read (`.decomp/GameManager.cs:10238/10240`) then reads on its next iteration to stop the loop after the in-flight tick. The 384-tick floor guarantees raw meat/fish/fruit/milk/cooked meat (all ≤300-tick saturation windows) always fully rot regardless of machine load. `CatchUpBudgetMs=0` disables.
  - `CatchUpTickCap.ChangeEnvironment_Prefix` now installs even when `CatchUpTickCap` itself is set to 0 (previously it skipped patching entirely in that case), both new extensions above are independently toggleable via their own configs and need to keep receiving the per-hop hand-off regardless of whether the hard tick cap is enabled. New file: `CatchUpBudgetClamp.cs`.
  - Never lowers `LastUpdatedTick` (would repeat a tick number and double-apply cooking via `UpdateCookingRecipes`'s equality-dedup guard), same hard rule the existing cap already follows.

## [2.25.15], 2026-08-25

### Added

- **Catch-up-tick performance diagnostics (Phase 0 of `Documentation/Plans/CSFFModFramework/CatchUp_Performance_Plan.md`).** `TrackingTimingDiagnostics` (opt-in via `[Diagnostics] LogTrackTiming`) now also: times `GameManager.LoadCardSet` and `GameManager.UpdatePassiveEffects` per `ChangeEnvironment` call (both can fire more than once per travel) and logs an `AllCards` census broken down by owning mod, with `AlwaysUpdate`/`IndependentFromEnv` counts per mod, built to test whether `AlwaysUpdateService`'s blanket `AlwaysUpdate=true` on every mod card is inflating `AllCards` on heavily-modded saves (the leading candidate for the "removing mods restores travel speed" player report).

### Fixed

- **`CatchUpTickCap.cs`'s config description and header comment overclaimed "spoilage saturates well within 14 days."** True for 70% of vanilla spoilage carriers (raw food ≤3.1d, cooked ≤7d, dried meat 8.8d, bread/cave timers 10.4-11.2d, all fully saturate inside the 1344-tick default), false for the other 30%: long-shelf-life preserved goods (hard cheese 60d, hardtack/grains/wine 120d) advance only partially by design, which no finite cap could avoid. Rewrote both to state the actual saturation bands with concrete examples, and to explicitly document why the default should not be lowered or made staleness-tiered (both evaluated and rejected, see the plan doc's cap-tuning findings).
- **`SpriteTextureCache` held a ~700MB `bundle.bin` buffer in memory for the entire play session with no consumer after load.** `_bundleBuffer`/`_bundleIndex` are now released (`ReleaseBundleBuffer`) once `TryWriteBundle` reaches any of its three exit paths, `SpriteLoader.LoadAll` (the sole `TryLoad` caller) has always finished by the time that phase runs, and any in-flight bundle write already captured its own independent reference to the buffer via a method parameter, so releasing the static field doesn't affect it. Per-file `.sc` cache remains as a graceful fallback for any hypothetical future `TryLoad` call.

## [2.25.14], 2026-08-25

### Fixed

- **Portal Hub "Return to Portal" could re-corrupt the same environment-key class the 2.25.6 `PrepareNextEnvironment` fix closed, if the Portal Hub was used from INSIDE an instanced interior** (Cabin/Cellar/Coop/Enclosure, mines, attics, anywhere `InstancedEnvironment:true`). `StartEnvironmentTravel(recordReturn:true)` only recorded the departure environment's bare UID; on return, `StartReturnTravel` rebuilt the destination via `new EnvID(CardData)`, whose ctor guard nulls `MainEnvCard` outright for an instanced target with no accompanying parent chain (`EnvID.cs`: "Cannot create env ID for an instanced environment without more information!"), `AddCard` then keyed the interior with no parent chain, the same malformed-`EnvironmentsData`-key corruption as the original report, just on the way back in instead of on the way out.
  - Added `GameQuery.CurrentEnvironmentStringDictionaryKey`, reading `EnvID.StringDictionnaryKey` (not just the bare `MainEnvCard.UniqueID` `CurrentEnvironmentUniqueId` already reads), identical to the UID for a non-instanced environment, but additionally encodes the `ParentEnvs` chain for an instanced one.
  - `StartEnvironmentTravel` now records this full key (`_returnEnvKeyByArrival`, renamed from `_returnEnvByArrival`) instead of the bare UID.
  - `StartReturnTravel` reconstructs the departure `EnvID` via `new EnvID(recordedKey)`, the exact string-key round-trip vanilla itself uses for `CurrentEnvironmentKey` at save/load, instead of looking up a UID and rebuilding from scratch, and bails via the existing "can't return yet" popup if the key fails to resolve.
  - `PrepareNextEnvironment` gained an optional `presetEnvId` parameter so this already-correct `EnvID` (complete with its restored `ParentEnvs` chain) is applied to `GameManager.NextEnvironment` verbatim on the return leg, instead of being rebuilt from the bare card (which is what nulled it in the first place). The outbound leg (traveling TO a registered mod world, always non-instanced) is unaffected, it still builds a fresh `EnvID` per-destination exactly as before.
  - Built clean (0 warnings/errors); not yet verified in-game (no post-2.25.14 portal trip from an instanced interior has been logged).

## [2.25.13], 2026-08-24

### Fixed

- **The Portal Hub System's "Return to Portal" exit card (`csffmfw_hub_exit`) could appear in a save that never built or used a Portal Hub at all** (player report 2026-08-24: "the exit appeared in a save where I never had or used a portal"). Root cause: `PortalService.InjectExitCardsIntoModHubs` unconditionally seeded the exit card into EVERY registered mod world's `DefaultEnvCardDrops` at load time (baked into a board's first-ever generation regardless of how the player got there), and the mid-game safety net `EnsureHubExitOnArrival` re-spawned it on ANY visit to a registered world, including a fresh save loaded already standing in a mod's home-base world, or simply walking in normally. Neither path checked whether the player had actually traveled there via a Portal Hub.
  - Removed `InjectExitCardsIntoModHubs` and its `DefaultEnvCardDrops`/`HubPortalInjector` seeding entirely, the exit is no longer baked into any world's default board content.
  - `EnsureHubExitOnArrival` now only spawns the exit when the current environment has a recorded entry in the same session-scoped `_returnEnvByArrival` dictionary that `StartEnvironmentTravel(recordReturn:true)` writes the instant the player clicks an outbound "Travel to [World]" button, i.e. only when this specific arrival was the actual result of a portal trip this session. This mirrors the gate `StartReturnTravel` already used to decide where the button sends the player back, so the exit now only ever exists where clicking it would actually do something.
  - The exit remains a temporary, decaying card (unchanged from 2.25.9): `SpoilageTime` despawns it 24 in-game hours after it spawns. Any exit already baked into an existing save from a prior version will decay away on its own via that same timer, no forced removal needed.
  - Removed the now-dead `WorldMapInjector.IsCloneEnvNode`/`CloneNodeHasOwnExit` helpers and `Injection/HubPortalInjector.cs`, which existed solely to support the removed unconditional seeding. Built clean (0 warnings/errors); not yet re-verified in-game.

## [2.25.11], 2026-08-24

### Fixed

- **`TrackingTimingDiagnostics` (`[Diagnostics] LogTrackTiming`, the tool armed to investigate `thicketpine-north-loadtimes-2026-08-24`) never once logged a `CheckForTracks` line, despite reporting itself "enabled" and despite `ChangeEnvironment` logging normally on every travel.** Root cause: `GameManager.EnvironmentsData` is `Dictionary<EnvDictKey, EnvironmentSaveDataByReference>`, the diagnostic patched `EnvironmentSaveData.CheckForTracks` instead, a same-named, same-signature but otherwise unrelated class (no shared base type) that live gameplay never calls. `SafePatcher.TryPatch` reported success because it found and patched a real method, just the wrong class, so the gap was completely silent (no warning, no error) until a fresh 2026-08-24 diagnostic session logged 10 `ChangeEnvironment` entries and 0 `CheckForTracks` entries back to back. Retargeted the patch at `EnvironmentSaveDataByReference`. Also tagged both `CheckForTracks` and `ChangeEnvironment` log lines with the destination environment's `EnvDictKey`/`DictionaryKey` (mirroring `CatchUpTickCap`'s proven `__instance.NextEnvironment` read), the prior log format had no way to attribute any entry to a specific environment unless it happened to also trip `CatchUpTickCap`'s own separate log line, which was the reason the first diagnostic capture couldn't be conclusively read. Built clean (0 warnings/errors); not yet re-verified against a fresh play session.

## [2.25.10], 2026-08-24

### Fixed

- **WorldMap clone environments (e.g. CMC's map tiles) could show doubled forage terrain, two Ponds, two Pine Trees, two Small Pine Trees, etc. on the same board** (player report: "across all of the CMC map tiles we have double trees and ponds"). Root cause: all three of those vanilla cards are `UniqueOnBoard:true`, and vanilla's own `GameManager.CheckForMissingDefaultCardsInEnv` (fires on every environment arrival) re-adds any `UniqueOnBoard` default-drop card whose location check reads as "missing", its early-out relies on `GetExplorableCard` matching the CT8 by `EnvID`, the same environment-identity machinery already documented elsewhere in this class as fragile for clone envs. When that early-out mis-fires once (first visit), a second, independently-tagged copy of every `UniqueOnBoard` default drop gets added; because the fresh copy is correctly tagged, later visits pass the check and no further copies accumulate, leaving the board permanently at exactly double. Added `WorldMapInjector.TrimExcessDefaultDrops`, run once per boot for every clone node: caps each of the node's own `DefaultEnvCardDrops` UIDs (post-clone, post-`ExtraDropUIDs`-append) at its declared max quantity, removing only the excess copies and leaving everything else on the board (improvements, player-dropped items, other terrain) untouched, heals existing contaminated saves and self-corrects on every future boot regardless of what triggers the over-count. Built clean; not yet verified in-game.

## [2.25.9], 2026-08-24

### Added

- **The Portal Hub System's "Return to Portal" exit card (`csffmfw_hub_exit`) now despawns 24 in-game hours (96 daytime points) after it appears, instead of sitting on the board indefinitely.** Added a `SpoilageTime` decay stat (`RatePerDaytimePoint: -1`, `HasActionOnZero` → destroy) to the card's JSON, covering the normal `DefaultEnvCardDrops` board-seed spawn path. The mid-game recovery spawn path (`PortalService.EnsureHubExitOnArrival` → `SpawnService.Spawn`) goes through `GameManager.GiveCard`, which is confirmed in this codebase to sometimes leave a spawned card's durability stats at 0 regardless of its JSON default (companion/perk-spawn precedent), a 0-init here would have self-destructed the exit on the very next decay tick instead of after 24 hours. Fixed by explicitly re-initializing `SpoilageTime` to 96 immediately after spawn, synchronously (before any DTP tick can evaluate the zero-check), via `CardUtil.SetDurability`. A diagnostic log line was also added for the "already present" branch to confirm the board-seed path is behaving correctly. Built clean; not yet verified in-game.

## [2.25.8], 2026-08-24

### Fixed

- **The "Return to Portal" exit card silently did nothing when clicked with no player-facing feedback of any kind.** `PortalService._returnEnvByArrival` is a session-scoped dictionary that only records a return trip when the player clicks an outbound "Travel to [World]" button from a physically-built Portal Hub; it is never persisted and starts empty every session. A player standing in a registered mod world (e.g. their home base) who had NOT yet used an outbound Portal Hub trip this session, including immediately after loading a save while already there, would see the "Return to Portal" exit card do nothing at all on click: the no-op was previously logged only via `Log.Warn`, invisible in-game (2026-08-24 player report: "tried to use the portal exit but it won't work"). Fixed: both no-op branches of `StartReturnTravel` now also show `GraphicsManager.Instance.MessagePopup`, the same "can't do that right now" mechanism vanilla itself uses, explaining that the exit only remembers a return trip after traveling OUT through a placed Portal Hub this session. Does not change the underlying session-only tracking (that remains the documented, deliberate design), only closes the silent-failure gap.

## [2.25.7], 2026-08-24

### Added

- **`Reflect.IsAlive(object)`**, validates a cached reflection-held reference (e.g. a cached `InGameNPC`) without the Unity-destroyed-object pitfall (a destroyed `UnityEngine.Object` is NOT C#-null under a bare `object`-typed `!= null` check, see CLAUDE.md §Harmony Patching Pitfalls). Added to support content mods caching a resolved NPC reference across ticks instead of re-scanning `GameManager.AllNPCs` every poll; first consumer: `Community_Mod_Chest` 1.68.1's NPC scheduler performance pass.

## [2.25.6], 2026-08-24

### Fixed

- **Portal Hub travel (both the outbound "Travel to [World]" buttons and the "Return to Portal" exit) could leave two environments' boards rendered simultaneously ("map overlap" in the top-left corner) and, in one report, left unrelated board state corrupted after a later save/reload (a player's own home structure vanished, and the Village became unenterable again).** Confirmed via decompile: every vanilla travel call site (`GameManager.ProduceCards`'s `TravelToPreviousEnv`/`TravelTarget` handling, and the `ExplicitTravelToEnv` path) wholesale-reassigns `GameManager.NextEnvironment = travel`, a freshly built `EnvID`, immediately before adding the destination environment card. `PortalService`'s two reflection-based travel paths (`TryStartAddCardFromSource`, and the `GiveCard` fallback it shares the bug with) skipped that step and relied entirely on `AddCard`'s own internal `NextEnvironment.SetMainEnvCard(_Data)`, which only overwrites the `MainEnvCard` half of the struct, `NextEnvironment.ParentEnvs` (and its cached `EnvDictKey`, which factors `ParentEnvs` into the lookup key regardless of whether the destination is itself instanced) was left stale from whatever environment the player had most recently really transitioned through. A stale parent-chain riding into the new `NextEnvironment` produces a lookup key that doesn't match the destination's real persisted board, which is consistent with both the transient double-render and the deeper corruption. Fixed: both reflection paths now reset `GameManager.NextEnvironment` to a fresh `EnvID` for the destination (mirroring vanilla) before invoking `AddCard`/`GiveCard`. Built clean; not yet re-verified in-game, see `Documentation/Retrospectives/portal-hub-env-overlap-2026-08-24.md`.

## [2.25.5], 2026-08-24

### Fixed

- **`BlueprintContainerSaveLoadFix.RestoreModBlueprintStates` mapped researched/purchasable blueprint state backwards.** `BlueprintModelState` has no `Purchased`/`Researched` member (vanilla: `Available, Purchasable, Locked, Hidden`, confirmed via `GameManager.SetBpAvailable`/the `PurchasableBlueprintCards` branch). The fallback code tried to parse those nonexistent names and always fell through to an int fallback of `2` = `Locked` for UIDs found in `FinishedBlueprintResearch`/`ResearchedBlueprintCards` (i.e., blueprints the player had actually finished researching), while UIDs only in `PurchasableBlueprintCards`/`AvailableBlueprintCards` (visible but not yet researched) got mapped to the real `Available` value. Net effect, whenever this retroactive backfill pass actually had to write a state (primary `FinishInitializing` restore missed it): a genuinely-researched mod blueprint would re-lock on load, and an unresearched-but-visible one would appear fully unlocked, exactly the "blueprint research resets" failure class this subsystem exists to prevent. Latent in the reproduction log that surfaced it (0 UIDs hit the researched branch that session), but a live bug in shared framework code affecting every mod with blueprints. Fixed: map researched UIDs to `Available` and purchasable-only UIDs to `Purchasable`, using the real enum member names directly.
- **Third-party mods iterating `NPCAction.NPCStatModifications` unguarded could NRE.** Same defect class as the existing `DroppedCards` fix (no C# field initializer + no JSON block → hard `null` after `JsonUtility.FromJsonOverwrite`), different field, different consumer: WikiMod 3.3.1's `EnvironmentManager.ApplyNPCRespawnMultiplier` does `action.NPCStatModifications.Length` with no null-guard, caught by WikiMod's own safe-call wrapper (non-fatal) but logging a `[Error : WikiMod]` for every affected NPCAgent on every load. Confirmed via `ilspycmd` decompile of the installed `WikiMod.dll` against a player's `LogOutput.log`, which showed the crash for CMC's Apothecary/InnKeeper/Miller/Professor/Weaver and Sirus23's WildOwl, all 33 of their `AgentActions` entries genuinely omit `NPCStatModifications` (nothing to lose; a plain empty-array backfill is correct). `NPCActionDroppedCardsRepair` now also backfills this field to `Array.Empty<NPCStatInstantModifier>()` when null.

## [2.25.4], 2026-08-23

### Fixed. Animal Modding System: two `EncounterBuilder` bugs reported by a Sirus23 player

- **A Ref-path species with no manifest `Encounter` section had its own hand-authored Approach/combat encounter silently replaced by the vanilla duck.** `EncounterBuilder.Resolve`'s last-resort fallback (`Combat_EncounterDuck`) triggered any time `ApproachButton` was at its schema default (`true`) and no `Encounter.Ref`/generation fields were authored, including for a `Agent.Ref` species that already has its own correct encounter wired at the agent-JSON level. `AnimalAssetFactory.ApplyApproachButton` then unconditionally overwrote the agent's real Approach button with this duck fallback. Symptom (reported by a player, confirmed against Sirus23's `Animals/Fox.json`, which has no `Encounter` section): fighting the tamable Wild Fox showed the vanilla duck, and the fox could never actually be killed, the duck encounter's `EnemyDefeatedEffects` targets the vanilla duck's own NPCStat, not `wildfox_stat_blood`, so the real agent's Blood/Exists never reached zero. Fixed: `Resolve` now leaves a Ref-path agent's own encounter untouched (returns `null`) when the manifest authors no `Encounter.Ref`/generation, the duck fallback is reserved for the fully-generated-agent path, which has no encounter of its own to fall back on.
- **The generated-Encounter path never set `Encounter.EncounterImage`**, unlike a hand-authored Encounter JSON (which always carries `EncounterImageWarpData`), the combat popup rendered a blank enemy icon for any species on the generated path. Symptom (reported by a player): Sirus23's Wild Owl (the only species currently using generation) is missing its combat icon. Fixed: `EncounterBuilder.BuildGenerated` now resolves an `EncounterImage`, reusing the species' own portrait sprite (`m.Sprite` on the fully-generated path, or the Ref-path agent's already-resolved `AgentImage`).

## [2.25.3], 2026-08-22

### Fixed

- **`SealableGateService.IsChallengeCardCleared` permanently softlocked any MultiHit durability gate whose final hit didn't land on an exact `0.0` float.** Repeated `-1.0` `UsageChange` hits (e.g. 3.0 → 2.0 → 1.0 → 0.0 over three separate action calls) accumulate floating-point rounding error, confirmed via diagnostic logging on a real player's Snow Drift dig: the third hit left `CurrentUsageDurability` at `1.735985E-06`, a tiny positive residue, not exactly zero. The check was `<= 0f`, so the gate never registered the challenge card as cleared even though it was visually/functionally empty, the associated road/passage stayed locked forever, no matter how many times the player dug/chopped. Changed to a small epsilon tolerance (`<= 0.01f`). This is a shared helper, every MultiHit `SealableGates` entry in the fleet (ACT's collapsed-wall salt/copper/iron/tin/quarry gates, CMC's Deadfall and Snow Drift gates) carried the same latent bug; this fixes all of them at once, not just the one that got caught.
- **Added a poll-driven self-healing backstop for MultiHit marker gates** so a card already stuck at a near-zero (but not `<= 0f`) durability reading from the bug above reopens its gate automatically on the next 1-second poll tick, without requiring the player to perform one more action on it. Deliberately does not treat "challenge card not found" as cleared during the poll (only an actual low-durability reading counts), `GameQuery.CardsInPlayerEnv()` only sees the player's current board, so "not found" during an unrelated tick usually just means the player walked away, not that the card was destroyed.

## [2.25.2], 2026-08-17

### Fixed. CRITICAL: Animal System `Encounter`/`Aggression` manifest section was never parsed

`Animals/AnimalSchema.cs`'s `Encounter` block only ever read `Ref`/`ApproachButton` from the JSON , 
`BodyTemplate`, `Blood`, `Size`, `Awareness`/`Cover`/`Stealth`, `Passive`, `ForceFight`, and the
entire `Aggression` sub-block were silently discarded regardless of what a manifest specified (9
`CS0649` "field never assigned" compiler warnings on a clean rebuild confirmed zero read sites for
any of them anywhere in the framework). Net effect: `Encounter` *generation* could never activate
from any manifest, and the `Aggression` scheduled-attack duty could never attach, both silently,
because the log lines documenting each "skip" case are themselves gated on the same always-false
flags. Every manifest requesting encounter generation (the Owl, as of its M5 conversion) fell back
to the vanilla `Combat_EncounterDuck` instead. Added the missing parse block; framework rebuilds
clean (0 warnings, was 9). Found via a routine rebuild during the M3–M6 acceptance/polish pass, before
any in-game testing, see `Documentation/Plans/CSFFModFramework/Animal_System_Plan.md` § M5.

### Changed. Animal System log-level rebalancing

Diagnostics now track verification status again: promoted M5/M6 attempt-time lines
(`CompanionService`, `TameInteractionBuilder`, `EncounterBuilder`) from `LogDebug` to `LogInfo` (these
milestones remain unverified in-game, matches the convention M3/M4 already followed); demoted
confirmed-in-game M0/M2 lines (`SpawnRegistrar`, `AnimalLifecycleTicker`) from `LogInfo` to `LogDebug`
(verified since 2026-07-11/21).

### Added

- `Documentation/CSFF_Patterns.md` § Adding a Roaming Animal, schema overview, the `Ref`/
  `CustomDuties` escape hatches, and cross-milestone debugging-cycle invariants, closing the
  cookbook's remaining front-matter gap (M3–M6 subsections already existed).
- README.md § Declarative Animal System, the framework's own README previously had no section
  describing this capability at all despite it being complete through M6.

### Tooling

- `Development_Tools/Audit-Mod-Preflight.ps1` now scans a content mod's `Animals/*.json` for
  `Card`/`GiveCard` producer references (trap catch results, carcass drops, tame companions), closes
  a false-positive class where the Animal System's framework-injected, cross-mod acquisition paths
  (e.g. a snare catch card mirrored into a vanilla trap's inventory at load time) were invisible to
  static per-mod JSON scanning and flagged CRITICAL "no acquisition path".

---

## [2.25.1], 2026-08-16

### Fixed. Animal System M4 (traps), from an adversarial review of 2.24.0

Six defects, four of which made the trap loop non-functional rather than merely wrong. None would
have produced an error or a log line in play; the symptom would have been "nothing happened".

- **The generated feed duty could never be selected, so no trap could ever fire.** Duty selection
  is NOT weighted-random: `InGameNPC` sorts duties by weight descending and picks uniformly only
  among those tied at the very top (`InGameNPC.cs:2121-2144`). A feed duty weighted below a
  concurrently-selectable movement duty is therefore never chosen at all. `AnimalValidator` now
  rejects `Traps.Bait.DutyWeight` below the species' heaviest movement duty, and the shipped owl
  ties at 1e9 instead of sitting at 9e8.
- **A standalone trap-type reset action zeroed the stamp before the catch action read it.** On the
  springing tick the engine runs `CheckForActions()` twice, once right after the stat stamp
  (`GameManager.cs:4364`, reached because `InGameNPCStat.ApplyInstantModifier` schedules a sweep
  for any non-zero delta) and again only after `CurrentActionRequest` is assigned
  (`GameManager.cs:4396`). Any `Repeat` action is eligible in that first pass, so the reset won the
  race and every trap-type gate evaluated out of range. Vanilla ships the same pattern and has the
  same race, so mirroring it was not an option. The catch action now clears its own stamp inline,
  and a stamp left by a FAILED roll is cleared by `AnimalLifecycleTicker` on the framework tick,
  outside the engine's action sweep.
- **An all-zero-weight collection set degrades to a uniform lottery, not to "no drop".**
  `GameManager.cs:7594-7599` short-circuits `TotalValue == 0` to `Random.Range(0, length)`,
  ignoring all weights, so a missed gate silently randomised the catch card across every trap
  type. The fallback collection now carries a non-zero base weight (vanilla's carcass-base-100
  layout), making the out-of-range read deterministic.
- **`MoveTiming` defaulted to `MoveBeforeOtherEffects` on the catch action.** The agent was
  relocated to the Spirit World before the drop was computed, so the catch card was registered
  against the wrong environment while its container was still the trap. Now
  `MoveAfterOtherEffects`, matching every vanilla agent action that both drops and moves.
- **The derived trap-container tag set included a generic storage tag** carried by ~30 vanilla
  cards (Basket, ClayJar, ClayStoragePot, ClothSack, CookingPot, Shelf, …). Because the feed
  action destroys what it selects, a hungry animal would have deleted food out of the player's
  storage. The derivation now intersects the triggered traps as well and drops any tag carried by
  a non-trap card.
- **The catch action's respawn-timer refill was a structural no-op.** `AnimalLifecycleTicker`'s
  kill-respawn path keys on blood, which a trapped agent never loses, and forces the timer back to
  0 on the next tick. Removed; `AnimalValidator` now requires `Spawn.SuppressWhileCardOnBoard` on
  a trappable species, which is the only respawn path that keys on `exists`.

### Also

- `CannotPerformWhileInCombat` on the catch action set to false (vanilla's value), true silently
  consumed the bait and produced nothing; `CollectionUses` matched to vanilla's `(0,0)`;
  `TriggerInteractors` joining now filters to the action whose `TriggerActionInAgent` actually
  routes the catch; catch cards are mirrored only after the species has successfully joined a trap
  and only for trap types it opted into; the `AgentTrapType` by-name lookup is cross-checked
  against the by-GUID instance the trap cards stamp; an author-declared `AgentTrapType` whose range
  is too small to hold the stamp is now an Error instead of a silent clamp; a feed duty running
  ungated by hunger is now a Warn instead of a suppressed Debug.

---

## [2.25.0], 2026-08-16

### Added

- **`Animals/TameInteractionBuilder.cs` + `Animals/CompanionService.cs` (Animal System M6)**, a
  declarative `Interactions` section in an `Animals/<Species>.json` manifest now generates a
  skill-gated attempt-interaction (e.g. Tame) with no mod-side C#: `BaitCards`/`BaitTags` present
  compiles a drag-bait `CardOnCardAction` (`NPCAgent.DragAndDropActions`), otherwise a click-button
  `DismantleCardAction` (`NPCAgent.DismantleActions`, `AlwaysShow: true` set automatically). Success
  and fail are resolved entirely by the engine's own native weighted `CardsDropCollection` selection
  over `ProducedCards`, a Success collection with an optional skill-scaled
  `StatsDropChanceModifiers` bonus (saturating, not collapsing, past the configured skill cap) vs.
  Fail collections, one of which can carry `DroppedEncounter` to turn `OnFail.AttackChance`% of
  fails into a real fight. No custom RNG anywhere in the builder.
- **`Companion` schema section**, paired with `Interactions[].OnSuccess.GiveCard`, drives a new
  `CompanionService` that watches for a successful roll (via `Api.ActionRouter`
  `AfterWrapped`, `CardPredicate`-matched against the species' live `InGameNPC.AssociatedCard`) to
  retire the wild agent (synchronous `GameManager.MoveNPC`, closing the Attempt-12
  interactivity gap) and init the freshly-spawned companion's zeroed durability stats to full
  (`GameManager.GiveCard` is `void`, so no spawn-time override can otherwise apply). An optional
  `Flee` reaction relocates the wild agent on any failed attempt. Author guide:
  `Documentation/CSFF_Patterns.md` § Adding a Roaming Animal → Tame + companion.
- Sirus23's Wild Owl now drives its entire tame/companion flow from `Animals/Owl.json`, the
  hand-authored "Attempt to Tame" `DragAndDropAction` in `NPCAgent/Agent_WildOwl.json` and the
  owl-specific `WildOwlLifecyclePatch.cs`/`CompanionHuntPatch.cs` C# (tame retirement + stat init)
  are gone; zero owl-specific mod C# remains for tame/companion.

---

## [2.24.0], 2026-08-16

### Added

- **`Animals/TrapIntegrator.cs` (Animal System M4)**, a declarative `Traps` section in an
  `Animals/<Species>.json` manifest now makes a modded animal catchable by the four vanilla land
  traps, with no mod-side C#. The framework stamps the six trap NPCStats onto the agent, generates
  its `"Interact with a Trap"` catch action (alive-vs-carcass chosen by weighted collections gated
  on the `AgentTrapType` stamp) plus a paired trap-type reset action, mirrors the catch cards into
  the Triggered traps' inventory filters, and generates a feed duty so the animal actually takes
  bait. Author guide: `Documentation/CSFF_Patterns.md` § Adding a Roaming Animal → Traps + bait.
- **`AffectItems` duty-action type**, un-blocked in `AnimalValidator` and compiled by
  `DutyBuilder` into a real `AffectItemsDutyAction` (`SimpleCardChange` + `Destroy`, v1). Destroying
  bait is what raises the `RemoveItemFromInventory` trigger the vanilla traps listen for.

### Notes on the shared-vanilla mutation

`TrapIntegrator` is the only place the animal system writes to shared vanilla data. Every write is
append-only and idempotent by object identity, scoped to just the trap types a manifest opts into
(an unlisted or immune type is never touched), and fail-soft per trap. Tag identities, the
trap-container tag and the bait pool, are derived off the LIVE trap cards at load rather than by
name: obfuscated export names are not stable across game versions (the container tag recorded as
`Image_7173` under EA 0.65h does not exist in 0.66h). If derivation fails the phase logs one Error
and skips traps rather than throwing.

### Corrections to prior research (verified against EA 0.66h)

- There are **six** trap NPCStats, not seven: `AgentTrapType`, `AgentTrapCunning`, and four
  per-type variants.
- `AgentTrapType`'s own in-game doc string is wrong for two traps, the cards stamp LogTrap **30**
  and PitTrap **40**, the reverse of what the stat describes. Card values are authoritative.
- The catch-card filter mirror is **required, not precautionary**: the drop path checks the
  destination container (`NPCAction.ToAction` → `GameManager.AddCard` → `GetIndexForInventory` →
  `CanReceiveInInventory` → `CompleteInventoryFilter.SupportsCard`). An unmirrored catch card
  silently lands on the board instead of in the trap, vanilla itself has this bug with
  `PartridgeTiedMale`.

### Known gap

Feeding consumes bait but does not reset `AgentSatiation`: the `SimpleCardChange` path builds a
throwaway "Consume" `CardAction` carrying only `ReceivingCardChanges`, so it has no NPC-stat hook.
Deferred design decision, see the M4 section of
`Documentation/Plans/CSFFModFramework/Animal_System_Plan.md`.

---

## [2.23.7], 2026-08-16

### Added

- **`ModifierPackageInjector`** (`Injection/ModifierPackageInjector.cs`), standalone,
  character-independent activation for `GameModifierPackage`. A mod ships `Modifiers.json` in its
  root (`{ "AutoApplyPackages": ["<GameModifierPackage UID>"] }`) and the listed packages are
  applied to EVERY new game regardless of which character the player selects, the missing path for
  challenge / total-conversion mods, which previously had to ship a whole `PlayerCharacter` just to
  carry an `EasyPackage`. Implemented as a Harmony postfix on **`MainMenu.StartGame(int)`**, which
  is where vanilla creates and fills `GameManager.CurrentModifierPackages`
  (`.decomp/MainMenu.cs:1362-1363`) immediately before the new-game scene load; appending there
  rides vanilla's own one-shot application of `StartingStatModifiers` (inside
  `InitializeStatsAndActions()`, `GameManager.cs:2984`, called from `Awake` at `:2385`, not
  directly in `Awake`) and `AddedCards` (`InitializeModifierPackages`, `GameManager.cs:3466`,
  reached directly from `Awake`), plus the existing save
  round-trip, with no reimplementation. A paired prefix captures the list reference so the postfix
  fires exactly once, `StartGame` is a multi-step state machine that returns early on every pass
  but the last. Packages already present (e.g. the character's own `EasyPackage`) are never
  double-added. Adds the `HasModifiers` mod-manifest flag (also folded into
  `HasFrameworkOnlyMarkers` for ModLoader coexistence detection, consistent with every other
  framework-exclusive declarative file). Self-no-ops (zero patch installed) when no mod ships a
  resolvable `Modifiers.json`. **In-game unverified**, no mod ships `Modifiers.json` yet.

### Fixed (documentation)

- **Cookbook coverage for both `GameModifierPackage` activation paths** , 
  `Documentation/CSFF_Patterns.md` gained "GameModifierPackage, character-linked (existing, no code
  needed)" and "GameModifierPackage, standalone auto-apply (`Modifiers.json`)". The character-linked
  path (`PlayerCharacter.EasyPackageWarpData` → Easy Package toggle at character creation) was fully
  functional before this release and needed no framework code, the gap was purely that it had never
  been documented or exercised. The new sections trace both paths end to end (load → selection →
  `MainMenu.StartGame` → `GameManager.Awake`'s one-shot apply → save round-trip) and state the
  auto-apply path's boundaries: new games only, no player opt-in/opt-out UI, additive with the
  character-linked path.
- **Adversarial review pass (same day)** caught and fixed: an unresolvable `"Stone"` vanilla card
  reference in the cookbook's only worked example (root CLAUDE.md §Vanilla Item References, vanilla
  refs need the GUID, not a human-readable name; corrected to the real `StoneSmall` GUID), a
  mis-cited `MainMenu` method name, an incomplete `StartingStatModifiers` gate description, and a
  README section self-contradicting the new cookbook content. See
  `Documentation/Plans/CSFFModFramework/Audit_Remediation_Plan.md`'s Promotion Log for the full list.
  (That plan was retired 2026-09-11; its closure record is now
  `Documentation/Design/CSFFModFramework_Audit_Remediation_As_Built.md`, and the full original text
  stays reachable via `git log --follow` on the old path.)

---

## [2.23.6], 2026-08-16

### Added

- **`FlavourMatrixInjector`** (`Injection/FlavourMatrixInjector.cs`), activates
  `FlavourSystemRules.FlavourMatrix`, the vanilla flavour-synergy pairwise table, which was
  unreachable from JSON: `FlavourSystemRules` is a plain scene-scoped `ScriptableObject` (not
  `UniqueIDScriptable`, not in `DataBase.AllData` at load time), reached only through the single
  Inspector-wired `GameManager.FlavourRules` field, the same class of problem as `StatListTab`
  (root CLAUDE.md §GameSourceModify). A new `GameManager.InitializeStatsAndActions` Harmony
  postfix (mirroring `Community_Mod_Chest/Patcher/StatTabInjectionPatch.cs`) resolves declarative
  `<ModFolder>/FlavourMatrix/*.json` files (one synergy pair per file: `TagA`/`TagB` FlavourTag
  UIDs + a `Synergy` value) once at load time and appends each pair idempotently every boot.
  Self-no-ops (zero patch installed) when no mod ships `FlavourMatrix/*.json`. Adds the
  `HasFlavourMatrix` mod-manifest flag (also folded into `HasFrameworkOnlyMarkers` for ModLoader
  coexistence detection, consistent with every other framework-exclusive declarative file).

### Fixed (documentation)

- **Cookbook coverage for four previously-undocumented loaded-but-dormant SO types** , 
  `Documentation/CSFF_Patterns.md` gained "Shipping a CookingRecipeGroup", "Shipping a
  BookmarkGroup", "Shipping a ConstructionCardGroup", and "Shipping a FlavourTag" (+ the
  FlavourMatrix synergy-pair subsection above). A ground-truth decomp trace found three of these
  four types (`CookingRecipeGroup`, `BookmarkGroup`, `ConstructionCardGroup`) **self-activate with
  zero injector code**, vanilla's own `GameManager.InitializeStatsAndActions()` already collects
  every loaded instance from `DataBase.AllData` (`.decomp/GameManager.cs:2693-2820`); only the
  FlavourMatrix synergy table (above) needed engine work. Closes the N1/N2 Near-Term ideas
  (`.audit/ideas.md` "From Deferred Specs" #2/#3), see the dated resolution note there for the
  full finding.

---

## [2.23.5], 2026-08-16

No dedicated entry was recorded when this version shipped (a concurrent session's Animal-system
work landed the same day, per `.audit/ideas.md`'s "v2.23.5 landed the same day" note), left as a
placeholder rather than silently skipping the version number in this file's history.

---

## [2.23.4], 2026-08-16

### Changed

- **Portal Hub diagnostics promoted `Log.Debug` → `Log.Info`** (investigating the still-open
  T2.63/T2.77 portal-return failures, two prior fix rounds retested FAIL in-game). Now visible
  in a normal player log: `PortalService.InjectExitCardsIntoModHubs` per-world skip/outcome
  lines, the `_returnEnvByArrival` record-on-travel write, hub-travel click + travel-path lines,
  exit-handler registration, and `HubPortalInjector.AppendCardDrop`'s idempotent-skip reason.
  The "Return to Portal" no-op warning now names the current env UID and the recorded arrival
  keys. `HubPortalInjector` also gained `Log.Warn` breadcrumbs on its three previously fully
  silent false-return paths (CardData type unresolved, `CardDrop.DroppedCard` field unresolved,
  `AppendCardDrop` reflection-guard). No behavior change, instrumentation only.

## [2.23.2], 2026-08-15

### Added

- **Opt-in `BlueprintSearchDiagnostic`** (`[Diagnostics] LogBlueprintSearchMisses`, off by
  default), logs, once per UID, why a mod blueprint that appears fine under its own
  crafting-journal tab is missing from the journal's Search box: no
  `GameManager.BlueprintModelStates` entry for the card instance, vs. not present in any
  `BlueprintTabs[].IncludedCards`. Added to investigate a 2026-08-15 fleet-wide report of this
  symptom; no root cause identified yet.

### Fixed

- **CardPresence `SealableGates` (H&F's forest-trail model) could permanently softlock a player
  who entered the gated area through the Portal Hub.** Sealed/open state was evaluated per
  `DirectionalGates` side against a single watch env, and the challenge card only seeded on the
  envs listed in `SeedOnEnvUIDs`, a portal player who landed behind the gate without ever
  visiting the seed env found every exit sealed and nothing anywhere to clear (unseeded
  deliberately defaults to sealed). Cleared state is now **gate-wide**: the gate is open while
  the `ClearedTransformInto` card is present at ANY of its watch/seed envs (owner env included),
  so one clearance from either side opens every side at once. Seeding now also skips while the
  gate is cleared anywhere, so a blocker card can no longer spawn next to an already-open path;
  once the cleared card's native regrowth timer transforms it back, the gate re-seals and
  seeding re-arms as before. Mods should list BOTH sides of the gated connection in
  `SeedOnEnvUIDs` so a player on either side always has a physical card to clear.

### Technical

- **Refreshed vanilla reference data to EA 0.66h.** Extracted
  `Documentation/GameData/CSFF-JsonData_EA_0-66h/` (28,859 files, +96 vs. 0.66g), regenerated
  `Resources/VanillaIds.json` from it, and repointed the `CSFF-JsonData_Current` alias.
  `lib/Assembly-CSharp.dll` refreshed to the live 0.66h binary and rebuilt clean (0 errors/0
  warnings). Patch-note review (Rain Cistern demolish, NPC sleep/travel UI fix, NPC clothing
  weight fix, NPC-worn indicator, Partner Enclosure cleaning, Cave Clean Duty, Quiver blueprint
  tab move) confirmed zero required mod JSON/C# changes.

## [2.23.1], 2026-08-14

### Fixed

- **NPCDuty pathfinding (`MoveDutyAction`'s `MoveToPlayer`/`MoveToSpecificEnvironment`) could
  never route an NPC into, out of, or through ANY mod-injected WorldMap node, for the entire
  session**, root cause of CMC's long-open "recruited Partner never crosses into a mod WorldMap
  node" report (e.g. refusing to cross a freshly-built river bridge into village territory), and
  equally affecting every other mod's Duty-driven movement onto a modded node (e.g. WDI's
  Grinding Mill duty). `WorldMapData.MapDict`, the dictionary `WorldMapData.GetPathNonAlloc`'s
  A* search actually queries, is built once by `GameManager.FinishInitializing` calling
  `InitializeMapDictionnary()` EARLY (immediately after save data loads), purely from
  `WorldMapData.Environments` as it stood at that moment. `WorldMapInjector.InjectIntoWorldMap`
  (this framework's own node/edge injection) only runs LATE, at `GameManager.OnGMInitialized` , 
  `WorldMapData` isn't loaded into memory any earlier, so every mod node landed in `Environments`
  AFTER the pathfinding lookup was already snapshotted without it. Player-driven travel was never
  affected (a travel DA click reads `CardData.DismantleActions`/`GetTravelDestination` directly,
  no A* involved), which is why the bug was invisible to every travel-DA-based playtest.
  `WorldMapInjector.RebuildPathfindingLookup` now re-runs `InitializeMapDictionnary()` immediately
  after node injection completes, then replays `LoadInstancedEnvironments` with the current save's
  data (instanced envs load earlier and aren't part of the base `Environments` list, so the rebuild
  would otherwise silently drop them, `LoadInstancedEnvironment` is itself idempotent, so the
  replay is side-effect-free). Runs once per process, exactly when needed: subsequent same-process
  game loads re-run vanilla's own `InitializeMapDictionnary()` against an `Environments` list that
  already carries the mod nodes permanently, so no further rebuild is necessary.

## [2.23.0], 2026-08-14

### Fixed

- **A hand-built environment improvement now opens its `ImprovementBuilt`-gated map connection
  the moment the final construction stage completes**, no more walking to another tile and
  back (or waiting) before the new travel direction becomes clickable. Root cause was
  two-layered (Documentation/Retrospectives/river-bridge.md. CMC River Bridge → Village Path):
  1. `ConnectionGatePatch` only hooked `InGameCardBase.CompleteImprovement()`, which is the
     insta-complete path (perk pre-builds, the SpawnCard auto-complete queue). A player-built
     improvement advances through `InGameCardBase.SetBlueprintStage(int)`
     (`BlueprintConstructionPopup` → `IncreaseBlueprintStage`) and never calls
     `CompleteImprovement`, so no gate re-evaluation ever fired at hand-build completion. The
     patch now postfixes BOTH paths; the stage postfix also replays vanilla's own idempotent
     `GM.StartBuildingImprovement` registration so `CurrentlyBuiltImprovements` is persisted
     correctly at the exact completion moment (survives an immediate save/quit).
  2. `CardUtil.IsImprovementBuilt` read only the persisted `CurrentlyBuiltImprovements` list,
     whose vanilla semantics is "present / being built" (registered at construction START,
     re-synced only at `InGameCardBase.Init()` on env re-entry), wrong in both directions:
     it could open a gate before construction finished, or keep it locked until the player
     left and re-entered. While the player is standing in the queried env, the live
     improvement card's `BlueprintData.CurrentStage >= BlueprintSteps` is now authoritative
     (every matching instance is checked, per the UniqueOnBoard duplicate-instance rule); the
     persisted list remains the fallback for non-current envs. Save-safe: improvements are
     exempt from `BlueprintSaveData`'s stage clamp, so a completed stage survives reload.
  Consumers inherit the corrected semantics: `ConnectionGateService`/`ConditionalDropService`
  `ImprovementBuilt` conditions and CMC's `ProfessorSchedulePatch` bridge check now mean
  "fully built", not "construction started".

## [2.22.6], 2026-08-14

### Fixed

- **"Return to Portal" could send the player to the wrong environment after visiting two
  different mod hubs in the same session.** `PortalService`'s return-trip mechanism tracked the
  departure environment in a single shared `_returnEnvUid` static field, written on every
  outbound Portal Hub trip regardless of which mod hub the player was traveling to. A player who
  visited mod hub A, then mod hub B, then clicked the "Exit" card back in hub A got routed to
  hub B's departure point (whichever trip was most recent), not hub A's own departure point.
  Replaced with a `Dictionary<string, string>` keyed by arrival environment UID, so each mod
  hub's exit card now looks up its own recorded departure point independently. Found via a
  2026-08-13 playthrough report ("portal hub return button did not work as expected").
  Walk-in arrivals and post-reload sessions still show the pre-existing "no return recorded"
  no-op, that limitation is unchanged and by design (see `PortalService.cs` class doc).

## [2.22.5], 2026-08-14

### Fixed

- **Load-time field init no longer throws ~8,000 caught `MissingMethodException`s per load.**
  `JsonDataLoader.CreateInstanceSafe` and `PassiveEffectNormalizer.InitializeNullFields` blindly
  called `Activator.CreateInstance` on every serializable class field, including game types with
  no parameterless constructor (`DurabilityStat`, `OptionalIntValue`, `DynamicLayoutSlot`, all
  `Optional*`), each call threw, was caught, and left the field null, which is exactly what
  skipping does. Both init plans now probe for a parameterless ctor once per type
  (`ReflectionCache.HasParameterlessCtor`) and skip the impossible ones. Behavior is identical;
  the throw storm and its ~8,600 VerboseLogging breadcrumb lines (a measurable share of the
  `JsonDataLoader` phase time, ~1ms per logged line observed 2026-08-14) are gone.
- **`WorldMapInjector.ResolveDeferredCloneRefs` no longer costs seconds on large installs**
  (8.5s observed with the full mod suite, 2026-08-14). The clone-UID prefilter scanned the entire
  mod JSON corpus with `IndexOf(..., OrdinalIgnoreCase)` per clone UID. Mono's OrdinalIgnoreCase
  IndexOf is char-by-char, ~20× slower than Ordinal. Both sides are now lowered once and scanned
  Ordinal (UIDs are ASCII, so results are identical).
- **`WikiModQuickFindFix` no longer burns its 120-frame deferred retry on full all-assembly type
  scans when WikiMod isn't installed** (~240 scans + 240 VerboseLogging lines per load). Retries
  now short-circuit unless a new assembly has loaded since the last attempt, type lookups can
  only change when one does.

- **`WarpResolver.Lookup` could not resolve a `*WarpData` GUID into a field declared as a shared
  base type that holds a `UniqueIDScriptable` instance polymorphically at runtime**, e.g.
  vanilla `NPCDutyOrDutyTagRef.Target` is declared bare `ScriptableObject` (a union of
  `NPCDuty`/`NPCDutyTag`), not `NPCDuty` directly. The GUID-lookup branch was gated on
  `typeof(UniqueIDScriptable).IsAssignableFrom(targetType)`, which is false when `targetType` is
  the *parent* class rather than `UniqueIDScriptable` or a subtype, so a `CompatibleNPCDuties[].
  TargetWarpData` GUID fell straight through to the name-keyed lookup path and silently never
  resolved (zero log output beyond the generic unresolved-refs summary). `Lookup` now also tries
  `GameRegistry.GetByUid` for any `ScriptableObject`/`UnityEngine.Object`-typed field that isn't
  itself a `UniqueIDScriptable` subtype, before falling back to name-based resolution, a 32-char
  hex GUID never collides with a real SO `.name`, so this is purely additive. First surfaced by
  WaterDrivenInfrastructure 1.10.7's Forge/Workshop `PartnerDuty_Firekeeping` marking (see
  `Documentation/Plans/Fleet/Duties_Ownership_Plan.md`), caught by adversarial review before ship.

## [2.22.4], 2026-08-14

### Fixed

- **Placing/building a card could still permanently lock every action with "I can't do two
  things at once...", even with the 2.20.6 `ChangeEnvironmentCrashGuard` in place.** That fix
  only covered `GameManager.ChangeEnvironment`'s call into `WorldMapData.AddInstancedEnv`, but
  vanilla has several other unguarded call sites, confirmed in the wild via
  `GameManager.ProduceCards` (the coroutine that spawns a card's crafted/built output),
  triggered by placing a Rain Cistern Kit. Same underlying vanilla bug: `AddInstancedEnv` throws
  an unhandled `ArgumentException` when two independently-registered instanced environments both
  compute the default map Coordinates `(0,0,0,0)` in one session, aborting whichever coroutine
  called it mid-flight and leaving `GameManager.RootAction` stuck forever. Added
  `Patching/BugFixes/AddInstancedEnvCrashGuard.cs`, a Harmony finalizer on `AddInstancedEnv`
  itself instead of on any one caller, covers `ChangeEnvironment`, `ProduceCards`, and every
  other current or future call path in one place, with the same graceful-skip outcome as the
  2.20.6 fix (the colliding env just doesn't get pre-registered that time).

## [2.22.3], 2026-08-13

### Changed

- **Hardening: `Api.ActionRouter`'s wrapped-action coroutine can no longer strand the game in a
  permanent action-lock.** `RunWrapped` drove the wrapped game coroutine with a bare
  `while (original.MoveNext()) yield return ...`, if the underlying game action threw partway
  through, the exception propagated out of the wrapper uncaught, the same failure shape already
  fixed once for `GameManager.ChangeEnvironment` (`ChangeEnvironmentCrashGuard`, 2.20.6): the
  coroutine never reaches the point where the game clears `RootAction`, so `PerformingAction`
  stays true forever and every later action shows "I can't do two things at once..." with no
  recovery short of quitting. `RunWrapped` now steps `MoveNext()` manually with a try/catch
  outside the `yield` (required. C# iterators cannot `yield` inside a try block that has a
  `catch`), logs the route/action/card at `Error` level, and ends the coroutine gracefully
  instead of propagating. `After` handlers are skipped when the wrapped action didn't complete
  cleanly, since their contract assumes success. No known reproduction yet, added as defensive
  hardening while investigating a CMC player report of an unexplained "can't go anywhere" lock.

## [2.22.2], 2026-08-12

### Fixed

- **`SpawnLocation > 0` ("outdoor only") spawn triggers still fired inside caves and building
  interiors.** `TriggerService`'s outdoor gating checked only `GameQuery.IsInInstancedEnvironment`,
  which covers player-built instanced structures (cabin, mud hut, cellar, enclosure, mine, coop)
  but not plain (non-instanced) CT4/CT8 boards tagged as caves or indoor spaces, walk-in caves and
  village-style building interiors. Reported via Sirus23's wild sheep/ram spawn triggers
  (`sh_tgr_wild_sheep_spawn`, `sh_tgr_wild_male_sheep_spawn`) still spawning underground and indoors.
  New `GameQuery.IsInIndoorOrCaveEnvironment` checks the current environment's `CardTags` against
  the known indoor/cave tag set (`tag_Cave`, `tag_EnvCaveSystem`, `tag_EnvIndoors`,
  `tag_Env_BearCave`, `tag_Env_WolfCave`); new `GameQuery.IsOutdoors` combines both checks.
  `TriggerService` now gates on `IsOutdoors` instead of `!IsInInstancedEnvironment` alone, fixes
  every mod's outdoor-only `CardData/Trigger/*.json` entry, not just Sirus23's.

## [2.22.1], 2026-08-11

### Fixed

- **`ImprovementBuilt` connection gates (and SealableGates marker reads) silently stopped matching
  an environment once the player had left it.** `GameManager` re-adds an env's `EnvironmentsData`
  entry with a names-annotated `DictionaryKey` (`AddNamesToEnvKey`, e.g.
  `"2b19b942…(Env_River_ClearingOak_RiverClearing)"`) when the player leaves the env, but
  `CardUtil.IsImprovementBuilt`, `CardUtil.MarkImprovementBuilt`, and
  `SealableGateService.IsTargetEnvEntry` compared the bare env UID ordinally against that field
  (the entry's other match paths never fire: `EnvironmentID` doesn't exist on
  `EnvironmentSaveDataByReference`, and the dictionary is keyed by `EnvDictKey` structs, not
  strings). Result: a hand-built River Bridge recorded correctly in `CurrentlyBuiltImprovements`
  never unlocked the Community Mod Chest River Clearing → Village Path connection, the East
  compass slot stayed a red X with zero log output. The same mismatch made SealableGates marker
  *reads* (`IsMarkerSet`/`ReadMarkerDay`/`FindMarkerEntry`) miss save-loaded entries, a plausible
  contributor to the recurring "dug-open gates re-seal after reload" family. New
  `CardUtil.EnvKeyMatchesUid` normalizes the entry key with the engine's own
  `UniqueIDScriptable.RemoveNamesFromEnvKey` before comparing; all three call sites now use it.
  Perk-gated (`PerkEquipped`) connections were never affected, which is why the Village Pathfinder
  travel path passed earlier playthrough testing while the hand-build path had never worked.

## [2.22.0], 2026-08-11

### Fixed

- **`AlwaysUpdateService` only skipped forcing `AlwaysUpdate=true` on mod-authored CT4/CT8 (env/
  explorable) cards; it never corrected one shipped with `AlwaysUpdate=true` in the first place.**
  A mod-authored env node with that flag true is `IndependentFromEnv`, so `ChangeEnvironment`
  re-homes it onto the player instead of leaving it behind, the same travel-softlock precondition
  `CardCloneService` already force-corrects for cloned nodes at clone time (Community Mod Chest
  shipped 7 interior CT8 locations with `AlwaysUpdate:true` for a month before the data was
  hand-fixed). `AlwaysUpdateService.EnableAll` now actively forces `AlwaysUpdate=false` on any
  mod-authored CT4/CT8 card found with it true, logging one `LogInfo` per corrected card so a
  mis-authored env node is visible at load. Vanilla cards and non-env mod cards are unaffected.
- **`PortalService` could strand a player with no way back after teleporting to a clone-env world
  that is also a registered portal destination.** The hub-exit skip for clone-env worlds (added so
  ACT's mining caves, which carry their own map-travel exit, don't get a redundant return card) applied
  to every clone env, including Community Mod Chest's `cmcEnvVillage`, a `MapMod.json` portal
  destination whose only route back toward vanilla is gated behind the river bridge or a trait perk.
  New `WorldMapInjector.CloneNodeHasOwnExit` distinguishes clone envs that already have their own
  authored way out (a `VanillaExits` compass exit, or a `Connections` entry to a non-clone
  environment) from clone envs whose only connections lead to sibling clone nodes. `PortalService`
  now seeds the `csffmfw_hub_exit` return card only into the latter. ACT's mining-cave portal
  behavior is unchanged, it already has its own exit and is unaffected by the narrowed skip.

## [2.21.3], 2026-08-09

### Fixed

- **`WorldMapInjector.PreCreateCloneEnvSaveData`'s old-save reseed logic no longer discards
  `CurrentlyBuiltImprovements` when it force-removes a clone env's `EnvironmentsData` entry.**
  That field is where `SealableGateService`'s Marker model stores "cleared" state for every gate
  whose `MarkerEnvUID` is the env being reseeded (e.g. ACT's Tin Cave hub, which owns the marker
  for the Copper/Iron/Tin/Quarry cave-in walls). Three of the function's four contamination
  heuristics, the zero-card check, the stale-Exit-card check, and the `StripLegacyBoardUIDs`
  check, removed and recreated the entry outright with no awareness of that field, silently
  un-marking every already-dug passage sharing the hub and reproducing "cave connections/tunnels
  collapse again after reload" even on saves where the 2.21.1-era `GetSealableGateSlack` guard
  (which only covered the fourth, count-based heuristic) had never fired. Fix snapshots
  `CurrentlyBuiltImprovements` before any removal and restores it onto the recreated entry,
  independent of which heuristic triggered the reseed.

## [2.21.2], 2026-08-09

### Fixed

- **`ModManifest.HasFrameworkOnlyMarkers` now recognizes a `GameSourceModify/` bulk-match patch
  (`MatchTagWarpData`/`MatchTypeWarpData`) as framework-exclusive content.** A `ModLoaderVerison`-tagged
  mod using this framework extension, real Pikachu ModLoader/ModCore's own GameSourceModify only
  supports single-UID targeting, was being skipped by `ModDiscovery`'s coexistence check whenever an
  actual Pikachu loader was also installed, on the assumption that loader owned it. Reported via a
  Nexus comment: a third-party freshness/spoilage-rate mod's `tag_Preservable`-wide patch only ever
  affected vanilla items, never any content-mod item, because it was never loaded by the framework at
  all in that configuration. The detection flag (`HasGSMTagOrTypeMatch`) already existed for an
  unrelated load-order optimization but was never wired into the reclaim check.

## [2.21.1], 2026-08-09

### Added

- **New `SealTrigger`/`GateConditions` type `"Always"`**, unconditionally true, for a `SealableGates`
  entry that must be sealed by default for every player rather than only once a perk is equipped.
  Added because ACT's cave walls and H&F's forest trail were gated on `PerkEquipped`, which meant
  the passage was silently wide open for any player (including on an existing save that installs
  the mod) who never took the associated perk, the perk was never actually required to dig through
  the wall (that's tool-tag gated on the `CardInteraction` itself), only to make the wall exist at
  all. `Documentation/CSFF_Reference.md` §WarpData/gate condition table unaffected, see
  `Documentation/CSFF_Map_Travel_System.md`.

## [2.21.0], 2026-08-09

### Added

- **`CatchUpTickCap` performance patch, fixes the long "Not Responding" freeze when traveling
  to a location not visited in a long time on old saves.** Vanilla `GameManager.ChangeEnvironment`
  replays its per-game-tick simulation step (`ApplyRates`) once for every tick (15 in-game
  minutes) elapsed since the destination environment was last visited, with no upper bound, in a
  single synchronous frame. Measured on a Year-4 save via `TrackingTimingDiagnostics`: a location
  ~405 in-game days stale replayed 38,891 catch-up ticks at ~1.9 ms each, a 73-second hard
  freeze on one travel (CPU scaled linearly with tick count; card count was flat across fast and
  slow travels, ruling out the load/classification passes). New Harmony prefix on
  `ChangeEnvironment` clamps the destination's `LastUpdatedTick` so at most
  `[Performance] CatchUpTickCap` ticks are re-simulated (default `1344` = 14 in-game days;
  `0` restores vanilla unbounded behavior). Elapsed time beyond the cap is skipped, not
  simulated, plant/tree growth is unaffected (vanilla jumps card-attached counters straight to
  the live value on the first catch-up tick); only rate-driven decay beyond the 14-day window is
  lost, and perishables fully spoil well within it. Logs one Info line whenever the cap engages.

## [2.20.7], 2026-08-08

### Fixed

- **The Portal Hub System's "Return to Portal" button never appeared inside any registered mod
  hub** (CMC Village, ACT Metal Mines, H&F Foraging Forest). `csffmfw_hub_exit.json`'s Exit DA
  used vanilla `TravelToPreviousEnv: true`, which only produces cards when the CURRENT
  environment has a populated `ParentEnvs` chain (i.e. is an instanced env reached by an actual
  travel transition), every registered hub destination is a normal non-instanced WorldMap node,
  so `CardAction.WillProduceCards()` always evaluated false there, and with `DaytimeCost: 0` and
  no other qualifying field, `WillHaveAnEffect()` also returned false, the button was silently
  invisible, zero log output, on every single portal trip since the feature shipped. Fixed by
  tracking the player's environment explicitly: `PortalService.StartEnvironmentTravel` now
  records the departure env UID before each outbound "Travel to [WorldName]" trip
  (`_returnEnvUid`, session-scoped), and a new `RegisterHubExitHandler` / `StartReturnTravel`
  drives the return trip through the same env-travel mechanism when "Return to Portal" is
  clicked. `csffmfw_hub_exit.json` now uses `AlwaysShow: true` instead of the non-functional
  `TravelToPreviousEnv`.

## [2.20.6], 2026-08-08

### Fixed

- **Entering/exiting a building could permanently lock every action with "I can't do two
  things at once..." until the game was fully restarted.** Vanilla `WorldMapData.AddInstancedEnv`
  throws an unhandled `ArgumentException` when two independently-registered instanced
  environments (e.g. a player-built cabin/mine/mud-hut construction site) both compute the
  default map Coordinates `(0,0,0,0)` in the same session. `GameManager.ChangeEnvironment`
  calls `AddInstancedEnv` synchronously from its own coroutine, so the unhandled throw aborted
  `ChangeEnvironment` mid-flight and never reached the code that clears `GameManager.RootAction`
 , leaving the action-lock (`GameManager.PerformingAction`) stuck `true` forever. Added a
  Harmony finalizer (`Patching/BugFixes/ChangeEnvironmentCrashGuard.cs`) on
  `ChangeEnvironment`'s MoveNext that swallows this specific exception and logs full diagnostics,
  so the coroutine ends gracefully (the colliding env just doesn't get pre-registered that time,
  same graceful-skip vanilla already uses elsewhere in `WorldMapData`) instead of permanently
  locking the player out of every action.

## [2.20.5], 2026-08-07

### Fixed

- **Mod-injected localization (CMC, etc.) stayed in Chinese even after switching the game's
  Language option to English.** `LocalizationLoader.GetLanguageSuffix()` detected the active
  language by reflecting `LocalizationManager.CurrentLanguage` and checking whether its
  `.ToString()` contained `"Chinese"`/`"Cn"`, but that field/property is an **`int` index** into
  `Languages[]` (0=English, 1=简体中文 in vanilla EA 0.66b), so a value's string form (`"0"`, `"1"`)
  can never contain those substrings. Detection silently fell through every time to a
  `CheckOptionsJson()` fallback that reads `Options.json` off disk, which the game only rewrites
  when the Options menu closes (`OptionsMenu.OnDisable → GameLoad.SaveOptions`), not when
  `ApplyLanguage()` fires `LocalizationManager.SetLanguage`. So mod strings kept loading from
  whatever language was last *saved* to disk instead of the live selection, while vanilla UI text
  (read directly from the game's own live `CurrentTexts` dict) switched correctly, the mismatch
  reported as "options say English but mod cards/dialog show Chinese." Fixed by comparing the
  reflected `int` value directly (`langIndex == 1 ? "Cn" : "En"`) instead of string-matching its
  `ToString()`, so `LocalizationLoader.ReloadForLanguage()` (postfixed onto
  `LocalizationManager.LoadLanguage`) now agrees with the live in-game language on every switch,
  with no scene-reload or Options.json save required.

---

## [2.20.4], 2026-08-07

### Fixed

- **P4 (recurrence, now closed): `lib/Assembly-CSharp.dll` was still the EA 0.66 binary while the
  installed game had moved to EA 0.66b** (2026-08-06 23:20 update; confirmed via the game's own
  displayed version string as a lettered patch, not the major 0.67 bump first suspected, see
  memory `project_game_version`). Refreshed `lib/Assembly-CSharp.dll` to the live 0.66b binary
  (MD5 `197c590e6279de914dd68c76fc61d69d`) and regenerated `.decomp/` (939 files). Clean rebuild,
  0 errors/0 warnings, every compile-time-bound `GameManager` member the framework calls directly
  (`Awake`, `InitializeStatsAndActions`, `AllBlueprintModels`) still compiles, and every
  string-targeted reflection/`SafePatcher` patch target (`GameLoad.LoadMainGameData`,
  `BlueprintModelsScreen.Show`/`Toggle`, `ExplorationPopup.Setup`, `LocalizationManager.LoadLanguage`,
  `NPCInspectionPopup.SetupActions`, `GameManager.ChangeEnvironment`/`GiveCard`, etc.) was confirmed
  present by name in the fresh decompile. Consistent with 0.66b's small +21-file delta (no
  schema/GUID churn), no signature breaks found this time, unlike the 0.65→0.66 jump (v2.19.1).

---

## [2.20.3], 2026-08-07

### Fixed

- **Chinese localization never shipped for the framework's own strings** (Portal Hub, Portal Kit, Arcane Wayfinder perk). Created `Localization/SimpCn.csv` with all 13 rows.
- **`CSFFMFW_BpPortalKit_CardDescription` had an unquoted comma in `SimpEn.csv`**, so the CSV parser split it into three columns, the extra fragment (" sealed with animal fat. Assembles a portable Portal Hub kit.") was silently dropped, truncating the description shown to English-mode players. Quoted the field.

---

## [2.20.2], 2026-08-06

### Fixed
- **`ConnectionGates.LockConditions` was never read from JSON.** 2.20.0 added the
  `LockConditions` field to `ConnectionGateDefinition` and the any-met-forces-LOCKED evaluation
  in `ConnectionGateService.BuildCondition`, but `WorldMapLoader.ParseConnectionGates` only ever
  parsed `"GateConditions"`, so a gate authored with `LockConditions` in `WorldMap/MapNodes.json`
  loaded with an empty list and the lock silently never applied. `ParseConnectionGates` now reads
  both keys through a shared `ParseGateCondition` helper (also reused by `SealTrigger`, which had
  a third copy of the same five-field read). First consumer: CMC's `cmcStatVillageCrime`
  banishment gate.

## [2.20.1], 2026-08-06

### Fixed
- **`WorldMapInjector.ResolveDeferredCloneRefs()` now also re-walks non-UID ScriptableObjects**
  (`DialogLine`, `DialogScene`, `WeaponMove`, ...). Previously it only re-resolved `*WarpData`
  references on UID-keyed `CardData` cards after WorldMap clone nodes were created, so a dialog
  `Conditions.RequiredEnvironmentWarpData` pointing at a clone env UID (e.g.
  `cmcEnvVillageFarm`/`cmcEnvVillage`/`cmcEnvForagingForest`/`cmcEnvVillagePath`) never resolved , 
  `RequiredEnvironment` stayed null, and `GeneralCondition.ConditionsValid` treats a null
  `RequiredEnvironment` as an unconditional pass. Symptom: multiple env-gated dialog answers
  sharing near-identical text (CMC Professor's "What is this place?", one per map node) all
  appeared simultaneously regardless of the player's actual location. See root `CLAUDE.md`
  §Debugging Discipline and memory `reference_worldmap_clone_ref_deferred_resolve`.

## [2.20.0], 2026-08-06

### Added
- **`NPCCharacterPerk` JSON loading** (`NPCCharacterPerk/*.json`). The type is a
  `UniqueIDScriptable` via `CompletableObject` (same chain as `CharacterPerk`/`Objective`) and
  registers through the standard path. Unblocks shared-chassis NPC designs, one `NPCAgent`
  plus per-variant personality perk bundles, mirroring vanilla's Partner presets (first consumer:
  CMC Village Guards; closes that plan's R12).
- **`ConnectionGates.LockConditions`** (`WorldMap/MapNodes.json`): conditions that force a gate
  LOCKED when met (any one → locked), overriding `GateConditions`. Lets a negative axis (e.g. a
  crime/notoriety `StatThreshold`) close a connection an improvement/perk gate would otherwise
  hold open, without registering a second, conflicting gate on the same `ConnectionUID`.
- **Mid-run connection-gate re-evaluation**: gates now also re-evaluate on a 5 s
  `TickEvents.Interval` (state-change-guarded, no work unless a gate actually flips).
  Previously gates were only evaluated at run start and on improvement completion, so a
  `StatThreshold`/`Season`/`PerkEquipped` change mid-run did not take effect until reload.

## [2.19.1], 2026-08-06

### Fixed
- **Recompiled against the actual EA 0.66 game assembly** (`lib/Assembly-CSharp.dll` was still the
  EA 0.65-era binary, the "Prepping for EA-0.66" commit only bumped version strings and shipped
  unrelated fixes, it never replaced the compile-time reference DLL). Rebuilding against the real
  EA 0.66 assembly surfaced two genuine signature breaks in the Animal system:
  - **`InGameNPCStat.SetStatValue(float)` is no longer public.** EA 0.66 made it a private
    `IEnumerator SetStatValue(float, NPCStatModifierTypes)`. `AnimalLifecycleTicker.cs`'s 11 direct
    stat writes (exists/blood/respawn-timer sets) now go through the public
    `SetStatValueFromEditor(float)` wrapper instead, despite the name, it carries no editor-only
    behavior (confirmed by decompile: it's a one-line `StartCoroutine(SetStatValue(value,
    NPCStatModifierTypes.Permanent))` forwarder), so it's the correct runtime replacement.
  - **`NPCAgentSpawnSettings.SpawnedAgent` is no longer a public field.** `SpawnRegistrar.cs`'s
    spawn-queue injection (dedup check + new-entry construction) now goes through reflection
    (`AccessTools.Field`) on the boxed struct instead of direct field access, the public `GetAgent`
    property can't be used as a substitute since it has no setter and falls back to a preset's
    `TemplateAgent`, which isn't the semantics the dedup check needs.
  - Both were confirmed by an actual `dotnet build` failure against the correct EA 0.66 DLL (13
    compile errors), not by static signature diffing alone. Release build now succeeds with 0
    errors, 0 warnings against the real EA 0.66 assembly.
  - **Runtime verification still pending**, a clean compile confirms these two call sites, not
    every Harmony `[HarmonyPatch(typeof(...))]` target elsewhere in the framework. Launch the game
    with this build and check `LogOutput.log`/`Player.log` for `HarmonyLib` patch-apply exceptions
    or `MissingMethodException` during plugin `Awake` before treating the framework as fully
    EA-0.66-verified.

---

## [2.19.0], 2026-08-05

### Added
- **`SealableGates`/`ConnectionGates` gain a `"Season"` condition type.** `GateConditions[].Type`/
  `SealTrigger.Type` now accepts `"Season"` (`UID` = a season name, "Spring"|"Summer"|"Autumn"|
  "Winter", case-insensitive), compared against `GameQuery.CurrentSeason`. Built for Community
  Mod Chest's winter-sealed Village roads, but usable by any mod wanting a connection or
  challenge gate to key off the current season.

### Fixed
- **A `SealableGates` gate whose `SealTrigger` goes false could stay showing LOCKED forever.**
  Every trigger shipped before now was monotonic (`PerkEquipped`/`ImprovementBuilt` only ever go
  false→true once in normal play), so `SealableGateService.OnPoll` skipping a gate's entire body
  once its trigger read false never mattered, nothing else was still calling
  `ConnectionGateService.EvaluateAll()` to pick up the change. A `"Season"` trigger legitimately
  flips true→false→true every year, and without a fix, a road nobody dug through before the
  season ended would never reopen (short of a full game restart). `OnPoll` now tracks each gate's
  trigger-active state across ticks and forces one final `EvaluateAll()` on a true→false
  transition. No behavior change for existing monotonic-trigger gates.
- **`SealableGates`' `ResealCondition: {"Type":"TimerRegrowth"}` could never actually reseal
  within one continuous play session.** `CheckResealTimer` early-returned on
  `state.ClearedThisSession` before reaching its own elapsed-day math, and that flag is only
  ever reset on a full game restart, making the reseal permanently unreachable after the first
  clear unless the player reloaded a save. (This path had zero production usage until this
  release, which is why it was never caught.) Removed the redundant early-return (the elapsed-day
  check already covers "too soon to reseal" on its own) and reset `ClearedThisSession` plus the
  gate's `SeedRequestedEnvUIDs` entries when a reseal fires, so the challenge card can be
  reseeded next time the trigger reactivates.

---

## [2.18.2], 2026-08-02

### Fixed
- **Cleared cave passages no longer re-collapse after all veins are depleted.** The old-save
  cleanup in `WorldMapInjector.PreCreateCloneEnvSaveData` ("stale Exit-card fix") wiped a clone
  env's entire `EnvironmentsData` entry, including `CurrentlyBuiltImprovements` where
  `SealableGateService` stores permanent "wall cleared" markers, whenever no expected
  ExtraDrops (veins) were found in the saved board. This correctly handled pre-strip old saves
  that contained inherited Exit cards but no vein cards; however it also fired for legitimately
  fully-depleted caves (all veins mined out), erasing the cleared-passage markers and causing
  all collapsed rock walls to respawn on the next load. Fix: the stale-Exit wipe now additionally
  requires at least one `StripLegacyBoardUIDs` card to be present in the entry before removing
  it, confirming it is genuinely a contaminated old-save rather than a depleted-but-valid cave.

---

## [2.18.1], 2026-08-02

### Fixed
- **`EncounterGuards/*.json` now supports environment-based suppression (`GuardEnvironmentUids`).**
  The loader previously recognized only `GuardCardUids` and silently skipped any guard file
  lacking that field (logging `missing GuardCardUids, skipped`). Community Mod Chest's
  `CMC_VillageNoWildlife.json` uses environment UIDs to suppress wildlife inside village
  environments, so its guard was never registered, village wildlife suppression was inert.
  A guard is now valid with either `GuardCardUids` or `GuardEnvironmentUids` (or both, evaluated
  as OR); the predicate suppresses a wildlife encounter when the player stands in a listed
  environment (via `GameQuery.CurrentEnvironmentUniqueId`), still respecting the `EncounterUids`
  filter and `SuppressChance`.

---

## [2.18.0], 2026-07-27

### Added
- **Declarative bulk trading-value repricing (`TradingValues.json`)**, a mod may ship a flat
  JSON object map of `CardData` UniqueID → number in its mod root; the new
  `Injection/TradingValueInjector` (LoadOrchestrator phase 5i-a3) writes each value onto
  `CardData.TradingValue` at load. Built because vanilla leaves ~65% of items/liquids at
  `TradingValue: 0`, which NPCs trade as "free". Values apply unconditionally (listed cards are
  retuned even if already priced); keys starting with `_` are ignored (comments); negative
  values are rejected with a Warn; a UID priced by two mods logs a Warn and the later mod in
  load order wins; UIDs not found in the registry are Debug-logged and skipped (a fleet price
  table may cover an optional sibling mod). Runs before `GameSourceModifier`, so a targeted
  `GameSourceModify/` patch still overrides a bulk price. `TradingValues.json` also counts as a
  framework-only marker for `ModManifest.HasFrameworkOnlyMarkers` (mistagged-mod reclaim).

## [2.17.2], 2026-07-27

### Fixed
- **NPC-interaction button text overflowing its border** (Talk/Trade/Commissions row in
  `NPCInspectionPopup`, and `DialogsPopup` answer buttons). These buttons ship with TextMeshPro
  auto-sizing disabled, so any label wider than the button's authored width clipped past the
  border instead of shrinking to fit. New `Patching.BugFixes.NPCButtonTextFit` postfixes
  `TooltipButton.Setup`, `DialogAnswerButton.Setup`, and `NPCInspectionPopup.SetupActions` to
  enable TMP shrink-to-fit auto-sizing the first time each button's text component is seen
  (`fontSizeMax` = the button's original authored size, so already-fitting text is visually
  unchanged). `TooltipButton.Setup` underlies every `IndexButton`-family button in the game, so
  this covers the same overflow class fleet-wide, not just the two NPC popups. Requires a new
  `Unity.TextMeshPro.dll` reference (already shipped in `lib/`, now wired into the csproj).

---

## [2.17.1], 2026-07-21

### Changed
- **`ConnectionGateService` now logs a `Warn` when a gate with `HideTravelDA: true` flips to
  unlocked while stripped travel DAs sit in its restore cache but `RestoreDAOnUnlock` is false.**
  This configuration shows the map connection but leaves the compass slot as a permanent red X
  (slot exists, no travel action) for the rest of the game process, almost always a
  `MapNodes.json` authoring error, and previously completely silent. Found via CMC's Village
  Path gate (River Clearing → East red X despite built bridge + Pathfinder perk). The doc
  example in the service header no longer models `"RestoreDAOnUnlock": false`.

---

## [2.17.0], 2026-07-19

### Fixed
- **Game froze solid (Not Responding) when loading a save that contains a blueprint container with a missing contained-blueprint card** (e.g. CMC 1.21.0 Miller/Alchemist content). `BlueprintContainerSaveLoadFix.ProcessOneCard` reflect-invoked vanilla `GameManager.SpawnDefaultContainedBlueprints` and drained the returned `IEnumerator` with a synchronous `while (iter.MoveNext()) {}`. That vanilla coroutine is not a bounded computation, when a contained blueprint is actually missing it schedules a real Unity coroutine (`StartCoroutineEx(AddCard(...))`) and then `while (CoroutineController.WaitForControllerList(...)) yield return null;`, a wait that can only resolve across real frames. A synchronous drain never yields to Unity, so `AddCard` never advances and `MoveNext()` returns true forever, a deterministic infinite spin, not a race. Rewrote `ProcessOneCard` to yield through the enumerator step-by-step (`yield return iter.Current`) so Unity processes frames between steps. Confirmed fixed in-game by the user 2026-07-19 (same save, same content, loads and responds normally). Retrospective: `Documentation/Retrospectives/blueprint-container-save-load-freeze.md`; memory `reference_synchronous_coroutine_drain_freeze`.

### Changed
- **Vanilla QuestLog auto-injection (`QuestInjector`) is now hard-gated OFF by default.** A mod shipping `Quests.json` will NOT attach any `QuestLog` to `PlayerCharacter.Quests` unless the player explicitly sets `Quests/EnableQuestInjection = true` in the framework's BepInEx config. This exact path caused a user-confirmed blueprint research reset on save load in CMC 1.7.0 and the root cause was never diagnosed (`Documentation/Retrospectives/questinjector-blueprint-reset-risk.md`). Previously the injector ran and attached whenever a manifest was present, emitting only a warning; it now refuses to attach and logs why. `CharacterRosterInjector` (a separate, lower-risk surface with no incident history) is unchanged.

---

## [2.16.4], 2026-07-16

### Fixed
- **Clone-node location cards whose JSON referenced other clone UIDs (blueprint gates, contained blueprints, improvements) resolved those refs to null**, because the clone env/location pair is created during `WorldMapInjector.PrepareAll`, after `WarpResolver` has already walked all JSON. Symptom: a clone location card showing an empty "Have :" tooltip line (a blueprint availability gate that never resolved) and clone-referencing fields silently staying null. Added a `WorldMapInjector.ResolveDeferredCloneRefs` LoadOrchestrator phase that runs immediately after `WorldMapInjector` and re-walks the deferred JSON refs for cards keyed by clone UIDs registered this run, filling the reference fields WarpResolver couldn't. Reference-token (WarpType 3) only. Add cases are handled by the dedicated `ImprovementInjector`. Memory: `reference_worldmap_clone_ref_deferred_resolve`.

---

## [2.16.3], 2026-07-16

### Fixed
- **`InjectImprovementInto.json` could never target a mod map node's own location card**: the
  ImprovementInjector load phase ran before `WorldMapInjector.PrepareAll` created the clone
  env/location pairs, so a `TargetEnvUID` naming a clone CT8 (e.g. CMC's `cmcLocVillage`) was
  always "not found in registry, skipped". The phase now runs after map-node preparation
  (5i-a2); vanilla CT8 targets are order-insensitive and unaffected.

---

## [2.15.2], 2026-07-16

### Fixed
- **`CardUtil.GetDurability`/`SetDurability` never worked for `UsageDurability`**: the JSON stat name mapped to a nonexistent `CurrentUsage` runtime member (the real `InGameCardBase` field is `CurrentUsageDurability`), so reads returned NaN and writes silently failed. Player-visible fallout fixed by this: the CMC Academy's Armorer course never charged its 100 tuition enrollment fee (its progress lives on `UsageDurability`), and Sirus companion thirst initialization on spawn was a no-op.

---

## [2.14.1], 2026-07-12
*(Covers framework releases since the last published release on 2026-06-23.)*

### Added
- **Declarative animal system foundation**: mods can now ship `Animals/*.json` manifests that the framework validates and turns into generated NPC agents, with config gating and run-start spawn registration. This is the first milestone of the animal pipeline: schema loading, validation, generated agents, lifecycle templates, model-card inventory safety, and deferred-section warnings for not-yet-implemented animal features.
- **JSON-only non-UID ScriptableObject support**: `ScriptableObject/<Type>/*.json` assets such as `WeaponMove`, `DamageType`, and `CardTag` are now registered by name so WarpData can resolve them. This unblocks JSON-authored custom attacks and other non-UID assets.
- **`GameSourceModify` support for non-UID targets**: JSON patches can now modify existing vanilla or modded non-UID objects by name, allowing in-place edits to shared `WeaponMove`, `DamageType`, `CardTag`, and similar assets.
- **Shared utility APIs**: added `Api.BlueprintAlternates`, `Api.CardFinder`, `Api.StatAccess`, and `Api.RecipeInjector` so content mods no longer need to duplicate reflection-heavy helpers for alternate ingredients, runtime card lookup, stat access, or station recipe injection.
- **Perk group opt-out**: `"CharacterPerkPerkGroup": "None"` keeps runtime-only perks out of character creation instead of forcing them into the Situational tab.

### Changed
- **Portal Hub flow redesigned**: the Portal Kit is now portable and can be placed anywhere in the vanilla world; mod worlds use isolated portal environments with auto-injected exit cards instead of a fixed River Clearing entrance.
- **WorldMap gate handling hardened**: connection gates now support precise edge toggling, travel DA strip/restore, run-start re-evaluation, and framework-owned declarative gates used by ACT and H&F.
- **Mod discovery is more forgiving**: framework-format mods that accidentally carry Pikachu `ModLoaderVerison` fields are reclaimed when they also ship framework-only marker files such as `BlueprintTabs.json`, `MapMod.json`, `WorldMap/MapNodes.json`, or `Animals/*.json`.
- **Loader coexistence logging improved**: non-UID name collisions now distinguish benign external-loader duplicates from real same-pass mod collisions.

### Fixed
- **NPC actions with no drops no longer crash** when converted to game actions; null `DroppedCards` arrays are backfilled before WarpResolver.
- **Blueprint container save/load handling no longer synchronously drains coroutines**, avoiding load freezes around station-contained blueprints.
- **WorldMap node injection no longer double-seeds or loses run-start location cards** in the covered gate and portal scenarios.
- **Framework-format third-party mods no longer silently lose blueprint tabs** just because Pikachu ModLoader or ModCore is installed.

### Technical
- Load orchestration now includes the animal phase, NPCAction drop repair, declarative improvement injection, sealable gates, shared recipe injection, and expanded vanilla ID resources.
- ACT, H&F, WDI, CMC, and Sirus integrations were progressively moved onto shared framework services, reducing duplicated mod-local Harmony and reflection code.

---

## [2.11.1], 2026-07-05

### Fixed
- **Framework-format mods mistagged with Pikachu `ModLoaderVerison` are no longer skipped.** `ModDiscovery.DiscoverMods` now checks whether a `ModLoaderVerison`-tagged mod ships framework-exclusive declarative content (`BlueprintTabs.json`, `SmeltingRecipes.json`, `DropInjections.json`, `InjectImprovementInto.json`, `WorldMap/MapNodes.json`, `EncounterGuards/*.json`, `Quests.json`, `Characters.json`, `MapMod.json`) before deciding to skip it in favor of an installed Pikachu ModLoader/ModCore. Mods with framework-only markers are loaded through the framework's own pipeline instead, `ForeignInstanceReconciler` neutralizes the resulting duplicate `UniqueIDScriptable` instances ModLoader creates for them. Fixes third-party mods (e.g. DurosCoinage's `BlueprintTabs.json`) whose blueprint tabs silently never appeared because the mod was entirely skipped by the framework despite being authored for it.

---

## [2.8.0], 2026-06-21
*(Covers versions 2.2.0 → 2.6.0 → 2.7.x → 2.8.0, since v2.0.8)*

### Added
- **Portal Hub System**: A new **Portal Kit** item can be placed anywhere to erect a Portal Hub, a standing stone that opens a gateway to worlds added by installed mods. Pack it up and move it at any time.
- **Arcane Wayfinder perk**: A free starting perk that grants a Portal Kit at run start. Available immediately for all runs.
- **WorldMap node injection**: Mods can now add fully functional new locations to the world map with their own environments, resources, and travel connections, appearing alongside vanilla map nodes.
- **Clone-based map environments**: Mods can clone vanilla biomes (oak groves, pine clearings, caves, etc.) as new locations, inheriting trees, resources, and ambience.
- **Quest support**: Mods can now ship quest lines that appear in the journal and integrate with the standard objective/reward system.
- **Custom character support**: Mods can add selectable player characters that appear in the character-select screen.
- **SelfTriggeredAction support** *(v2.2.0)*: Mods can ship stat-gated events, seasonal triggers, blueprint unlocks, and perk grants without any C# code, activated automatically each run.
- **Encounter guards**: Mods can now suppress specific wildlife encounters in designated areas (e.g. no bear attacks inside a protected grove).
- **SpawnStatDefaults**: Mod items can declare initial stat values (starting durability, metal type, etc.) applied every time they are spawned, no per-mod C# postfix needed.

### Fixed
- **Blueprint research no longer resets on save/load** when Pikachu ModLoader or ModCore is installed alongside framework mods. ModLoader was creating duplicate card instances that caused the game to lose track of researched blueprints, the ForeignInstanceReconciler now guarantees the framework's instances are canonical.
- **Travel popup no longer crashes with WikiMod installed** alongside mods that add WorldMap locations. WikiMod's internal error is now caught so travel buttons stay functional.
- **Clone-environment location cards no longer follow the player** between maps when the cloned template had `AlwaysUpdate: true`.
- **Mod-added travel direction buttons no longer show a red ✗ all night** and activate only at dawn, inherited light/stamina stat gates are now stripped from injected travel actions.
- **Modded map node environments no longer cause the world map to break** when node UIDs contained underscores. UIDs now use camelCase, fixing silent save-data match failures.
- **DefaultEnvCardDrops from clone templates no longer re-spawn every entry** into a modded area, follower drops from the template are neutralized so board state persists correctly.

### Technical
- Tier 1 utility API (`Api.Reflect`, `Collections`, `Inventory`, `Gate`, `LocalizedStringBuilder`, `VanillaIds`) available to mod authors for common reflection and data-access patterns.
- Tier 2 runtime services (`Api.ActionRouter`, `SpawnService`, `TickEvents`, `EncounterGuards`, `ContentModPlugin`), mod actions, spawns, and timed events no longer require per-mod Harmony patches on game coroutines.
- Type loading hardened against `ReflectionTypeLoadException` from third-party assemblies, a bad DLL no longer aborts framework startup *(v2.2.0)*.
