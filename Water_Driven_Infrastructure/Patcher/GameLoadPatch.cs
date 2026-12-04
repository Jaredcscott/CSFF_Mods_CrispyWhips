using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using BepInEx.Logging;
using CSFFModFramework.Api;

namespace WaterDrivenInfrastructure.Patcher
{
    public static class GameLoadPatch
    {
        private static ManualLogSource Logger => Plugin.Logger;
        static readonly BindingFlags InstanceFlags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

        public static void ApplyPatch(Harmony harmony)
        {
            try
            {
                var gameLoadType = ReflectionMiss.GameType(AccessTools.TypeByName("GameLoad"), "GameLoad", "WDI's load-time setup (kiln recipes, mill race improvements, smelting tags) never runs");
                var loadMainGameDataMethod = ReflectionMiss.Require(AccessTools.Method(gameLoadType, "LoadMainGameData"), gameLoadType, "LoadMainGameData", "WDI's load-time setup (kiln recipes, mill race improvements, smelting tags) never runs");
                var postfixMethod = AccessTools.Method(typeof(GameLoadPatch), nameof(LoadMainGameData_Postfix));
                var postfix = new HarmonyMethod(postfixMethod)
                {
                    after = new[] { "crispywhips.CSFFModFramework" }
                };
                harmony.Patch(loadMainGameDataMethod, postfix: postfix);
            }
            catch (Exception ex)
            {
                Logger?.LogError($"[GameLoadPatch] Failed to apply patches: {ex}");
            }
        }

        static void LoadMainGameData_Postfix()
        {
            try
            {
                if (!BepInEx.Bootstrap.Chainloader.PluginInfos.ContainsKey("crispywhips.CSFFModFramework"))
                {
                    Logger?.LogError("[WDI] CSFFModFramework is not installed. WDI requires it to load card data. " +
                        "Install CSFF_Mod_Framework into BepInEx/plugins/. Stations and improvements will not function.");
                    return;
                }

                var gameLoadType = AccessTools.TypeByName("GameLoad");
                if (gameLoadType == null)
                {
                    Logger?.LogError("[WDI] GameLoadPatch: 'GameLoad' type not found via AccessTools.TypeByName — game update may have renamed it. Stations and improvements will not function.");
                    return;
                }

                var gameLoad = UnityEngine.Object.FindObjectOfType(gameLoadType);
                if (gameLoad == null)
                {
                    Logger?.LogError("[WDI] GameLoadPatch: no 'GameLoad' instance found in scene at postfix time. Stations and improvements will not function.");
                    return;
                }

                var dataBase = AccessTools.Field(gameLoadType, "DataBase")?.GetValue(gameLoad);
                if (dataBase == null)
                {
                    Logger?.LogError("[WDI] GameLoadPatch: 'GameLoad.DataBase' is null at postfix time. Stations and improvements will not function.");
                    return;
                }

                var allDataObj = AccessTools.Field(dataBase.GetType(), "AllData")?.GetValue(dataBase);
                var allData = allDataObj as IEnumerable;
                if (allData == null)
                {
                    Logger?.LogError("[WDI] GameLoadPatch: 'DataBase.AllData' is null or not enumerable at postfix time. Stations and improvements will not function.");
                    return;
                }

                CopyKilnRecipesToForge(allData, Logger, "water_sawmill_forge_placed");
                CopyKilnRecipesToForge(allData, Logger, "water_sawmill_workshop_placed");
                CopyKilnRecipesToForge(allData, Logger, "water_sawmill_workshop_placed_expanded");
                InjectGreenstonePowderSmeltRecipe(allData, Logger, "water_sawmill_forge_placed");
                InjectGreenstonePowderSmeltRecipe(allData, Logger, "water_sawmill_workshop_placed");
                InjectGreenstonePowderSmeltRecipe(allData, Logger, "water_sawmill_workshop_placed_expanded");
                InjectSmeltingContainerIronTag(allData, Logger);
                SuppressWaterDrivenReadyPopups(allData, Logger);
                InjectMillRaceImprovements(allDataObj as IList, allData, Logger);
                DetectSharedMetalParts(allData, Logger);
                InjectBronzeGearAlternates(allData, Logger);
                InjectVanillaGrindablesIntoMillFilter(allData, Logger);

                Logger?.LogDebug("[WDI] GameLoadPatch: LoadMainGameData postfix completed (kiln recipes, greenstone smelt, smelting container tags, mill race improvements, shared metal parts detection, bronze gear alternates, mill grindables filter).");
            }
            catch (Exception ex)
            {
                Logger.LogError($"[WDI] Error in GameLoadPatch LoadMainGameData postfix: {ex.InnerException?.ToString() ?? ex.ToString()}");
            }
        }

        // WDI has no hard dependency on AdvancedCopperTools (root CLAUDE.md WDI/ACT Decoupling). This runs
        // ActCompat.Detect once (cached for ActionInterceptPatch's Workshop craft output, InjectBronzeGearAlternates
        // and BathtubPlumbingPatch). It no longer adds fastener alternates: since WDI 1.12.3 every WDI recipe names
        // the shared Metal Nail, Metal Sheet and Tin Solder that CSFFModFramework 2.28.0 ships, and WDI's own Cast
        // Copper and Iron Rivets, Alloy Solder and Cast Sheets are retired (they reforge themselves into the shared
        // cards within a tick, so no slot needs to accept them). A nail slot takes a Metal Nail of any metal, as the
        // rivet slots took either rivet before (Chiwei's Nexus report, 2026-10-05).
        static void DetectSharedMetalParts(IEnumerable allData, ManualLogSource logger)
        {
            ActCompat.Detect(allData);
            if (!ActCompat.MetalPartsPresent)
            {
                logger?.LogWarning("[WDI] The shared Metal Nail (advanced_copper_tools_copper_nails) is not loaded, so CSFFModFramework is older than 2.28.0: WDI's recipes and Workshop crafts need its Metal Nail, Metal Sheet and Tin Solder. Update CSFFModFramework.");
            }
        }

        // Bronze gears (plan feature 23, Open question 18's default: gears only, no stat bonus). With ACT loaded, a
        // Bronze Gear stands in for the copper gear of the same size in every WDI recipe that takes one, the Water
        // Wheel and the Overshot Wheel included (the copper gears appear in no other mod's blueprints). The check is
        // IsInstalled, never MetalPartsPresent: the framework ships the Metal Nail, so MetalPartsPresent is true
        // without ACT, and a bronze alternate there would offer a gear no journal entry can make. The tab entry for
        // the two cast blueprints has its own IsInstalled gate in BronzeGearTabPatch. ActCompat.Detect has run in
        // DetectSharedMetalParts before this is called.
        static void InjectBronzeGearAlternates(IEnumerable allData, ManualLogSource logger)
        {
            if (!ActCompat.IsInstalled)
            {
                logger?.LogDebug("[WDI] Bronze gear alternates: Advanced Copper Tools is not loaded; copper gears only.");
                return;
            }
            BlueprintAlternates.AddAlternateIngredient(allData, "water_sawmill_copper_gear_large", "water_sawmill_bronze_gear_large", "WDI Large Copper Gear / Large Bronze Gear");
            BlueprintAlternates.AddAlternateIngredient(allData, "water_sawmill_copper_gear_small", "water_sawmill_bronze_gear_small", "WDI Small Copper Gear / Small Bronze Gear");
        }

        static void CopyKilnRecipesToForge(IEnumerable allData, ManualLogSource logger, string targetForgeUid)
        {
            try
            {
                const string KILN_UID = "d7d2831f33ccf184e9b09f8411339948";

                object kilnCard = null;
                object forgeCard = null;

                foreach (var entry in allData)
                {
                    if (!(entry is UniqueIDScriptable scriptable))
                        continue;
                    if (scriptable.UniqueID == KILN_UID) kilnCard = scriptable;
                    else if (scriptable.UniqueID == targetForgeUid) forgeCard = scriptable;
                    if (kilnCard != null && forgeCard != null) break;
                }

                if (kilnCard == null)
                {
                    logger?.LogError("[CopyKilnRecipes] Kiln card not found");
                    return;
                }
                if (forgeCard == null)
                {
                    logger?.LogError($"[CopyKilnRecipes] WDI forge card not found: {targetForgeUid}");
                    return;
                }

                var recipesField = kilnCard.GetType().GetField("CookingRecipes", InstanceFlags);
                if (recipesField == null)
                {
                    logger?.LogError("[CopyKilnRecipes] CookingRecipes field not found");
                    return;
                }

                var kilnRecipes = recipesField.GetValue(kilnCard) as Array;
                if (kilnRecipes == null || kilnRecipes.Length == 0)
                {
                    logger?.LogError("[CopyKilnRecipes] Kiln has no CookingRecipes");
                    return;
                }

                var forgeRecipesField = ReflectionMiss.Field(forgeCard.GetType(), "CookingRecipes", InstanceFlags, $"the Kiln recipes are not copied into {targetForgeUid}");
                if (forgeRecipesField == null) return;

                var forgeRecipes = forgeRecipesField.GetValue(forgeCard) as Array;
                var elemType = recipesField.FieldType.GetElementType();
                int existingLen = forgeRecipes?.Length ?? 0;

                var recipesToCopy = new List<object>();
                for (int i = 0; i < kilnRecipes.Length; i++)
                {
                    var kilnRecipe = kilnRecipes.GetValue(i);
                    bool alreadyCopied = false;
                    for (int j = 0; j < existingLen; j++)
                    {
                        if (ReferenceEquals(forgeRecipes.GetValue(j), kilnRecipe))
                        {
                            alreadyCopied = true;
                            break;
                        }
                    }

                    if (!alreadyCopied)
                        recipesToCopy.Add(kilnRecipe);
                }

                if (recipesToCopy.Count == 0)
                {
                    logger?.LogDebug("[CopyKilnRecipes] WDI Forge already has all Kiln recipes");
                    return;
                }

                // Combine: existing forge recipes (greenstone smelting etc.) + missing kiln recipes
                var combined = Array.CreateInstance(elemType, existingLen + recipesToCopy.Count);
                if (forgeRecipes != null && existingLen > 0)
                    Array.Copy(forgeRecipes, combined, existingLen);
                for (int i = 0; i < recipesToCopy.Count; i++)
                    combined.SetValue(recipesToCopy[i], existingLen + i);

                forgeRecipesField.SetValue(forgeCard, combined);

                logger?.LogDebug($"[CopyKilnRecipes] Copied {recipesToCopy.Count} Kiln recipes into {targetForgeUid} (total: {combined.Length})");
            }
            catch (Exception ex)
            {
                logger?.LogError($"[CopyKilnRecipes] Error: {ex.InnerException?.ToString() ?? ex.ToString()}");
            }
        }

        static void SuppressWaterDrivenReadyPopups(IEnumerable allData, ManualLogSource logger)
        {
            try
            {
                if (allData == null)
                    return;

                var targets = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
                {
                    "water_sawmill_placed",
                    "water_sawmill_placed_expanded",
                    "water_sawmill_grinding_mill_placed",
                    "water_sawmill_forge_placed",
                    "water_sawmill_workshop_placed",
                    "water_sawmill_workshop_placed_expanded"
                };

                int cardsPatched = 0;
                int recipesPatched = 0;

                foreach (var entry in allData)
                {
                    if (!(entry is UniqueIDScriptable scriptable))
                        continue;

                    if (!targets.Contains(scriptable.UniqueID))
                        continue;

                    cardsPatched++;

                    // Extra guard: only show card popups while equipped (these are location cards, so this silences board spam).
                    SetBoolMember(scriptable, "OnlyShowPopupsWhenEquipped", true);

                    var recipesObj = GetMemberValue(scriptable, "CookingRecipes") as IEnumerable;
                    if (recipesObj == null)
                        continue;

                    foreach (var recipe in recipesObj)
                    {
                        if (recipe == null)
                            continue;

                        // Primary suppression flag used by cooking completion notifications.
                        if (SetBoolMember(recipe, "HideResultNotification", true))
                            recipesPatched++;

                        // Keep notification type neutral when available.
                        SetIntMember(recipe, "Notification", 0);
                    }
                }

                if (cardsPatched > 0)
                {
                    logger?.Log(BepInEx.Logging.LogLevel.Debug,
                        $"Suppressed ready popups on {cardsPatched} water-driven cards ({recipesPatched} recipes).");
                }
            }
            catch (Exception ex)
            {
                logger?.Log(BepInEx.Logging.LogLevel.Error, $"SuppressWaterDrivenReadyPopups failed: {ex.InnerException?.ToString() ?? ex.ToString()}");
            }
        }

        static object GetMemberValue(object instance, string memberName)
        {
            if (instance == null || string.IsNullOrEmpty(memberName))
                return null;

            var type = instance.GetType();
            var field = type.GetField(memberName, InstanceFlags);
            if (field != null)
                return field.GetValue(instance);

            var property = type.GetProperty(memberName, InstanceFlags);
            if (property != null && property.CanRead)
                return property.GetValue(instance, null);

            // Neither a field nor a property of that name: a rename, not "this card has none".
            if (property == null)
                ReflectionMiss.Warn(type, memberName, "the load-time setup that reads it is skipped for this card");
            return null;
        }

        static bool SetBoolMember(object instance, string memberName, bool value)
        {
            if (instance == null || string.IsNullOrEmpty(memberName))
                return false;

            var type = instance.GetType();
            var field = type.GetField(memberName, InstanceFlags);
            if (field != null && field.FieldType == typeof(bool))
            {
                field.SetValue(instance, value);
                return true;
            }

            var property = type.GetProperty(memberName, InstanceFlags);
            if (property != null && property.CanWrite && property.PropertyType == typeof(bool))
            {
                property.SetValue(instance, value, null);
                return true;
            }

            // A member of that name with another type is not a rename and stays silent.
            if (field == null && property == null)
                ReflectionMiss.Warn(type, memberName, "the ready popups of the water-driven stations are not silenced");
            return false;
        }

        static bool SetIntMember(object instance, string memberName, int value)
        {
            if (instance == null || string.IsNullOrEmpty(memberName))
                return false;

            var type = instance.GetType();
            var field = type.GetField(memberName, InstanceFlags);
            if (field != null && field.FieldType == typeof(int))
            {
                field.SetValue(instance, value);
                return true;
            }

            var property = type.GetProperty(memberName, InstanceFlags);
            if (property != null && property.CanWrite && property.PropertyType == typeof(int))
            {
                property.SetValue(instance, value, null);
                return true;
            }

            // A member of that name with another type (CookingRecipe.Notification is an enum) is not a
            // rename and stays silent.
            if (field == null && property == null)
                ReflectionMiss.Warn(type, memberName, "the ready popups of the water-driven stations are not silenced");
            return false;
        }

        // WarpResolver does not resolve CompatibleCards/DroppedCard inside CookingRecipes elements.
        // This method mirrors what SmeltingRecipeInjector does: set the fields directly on the recipe.
        static readonly HashSet<string> _greenstoneWarned = new HashSet<string>();
        static void WarnGreenstoneOnce(string cause, string msg)
        {
            if (_greenstoneWarned.Add(cause)) Plugin.Logger?.LogWarning(msg);
        }

        static void InjectGreenstonePowderSmeltRecipe(IEnumerable allData, ManualLogSource logger, string stationUid)
        {
            try
            {
                const string GREENSTONE_POWDER_UID = "492ba87119393c1448fb6d320e371b65";
                // Vanilla's own powder smelt (GreenstonePowder Progress.OnFull, EA 0.68b): the powder TRANSFORMS into one
                // Metal Nugget carrying its Quality as Metal Quality, and drops one Greenstone Slag. The recipe JSON mirrors
                // that. It used to destroy the powder and drop 1-2 Unfinished Metal Bars (6-12 nuggets) whose Metal Quality
                // read the destroyed powder and came out 0 (Nexus report 2026-09-18).
                const string METAL_NUGGET_UID = "4b0f4937a5ecb90499428c8c10288afc";
                const string GREENSTONE_SLAG_UID = "efde4db74f8cb194e9ad7cd014bfd7d6";

                object stationCard = null, greenstonePowder = null, metalNugget = null, slag = null;
                foreach (var entry in allData)
                {
                    if (!(entry is UniqueIDScriptable s)) continue;
                    if (s.UniqueID == stationUid) stationCard = s;
                    else if (s.UniqueID == GREENSTONE_POWDER_UID) greenstonePowder = s;
                    else if (s.UniqueID == METAL_NUGGET_UID) metalNugget = s;
                    else if (s.UniqueID == GREENSTONE_SLAG_UID) slag = s;
                }

                if (stationCard == null) { logger?.LogError($"[GreenstoneSmelt] {stationUid} not found"); return; }
                if (greenstonePowder == null || metalNugget == null || slag == null)
                { logger?.LogError("[GreenstoneSmelt] Required card(s) not found (powder, Metal Nugget or Greenstone Slag)"); return; }

                var recipesField = ReflectionMiss.Field(stationCard.GetType(), "CookingRecipes", InstanceFlags, $"Smelt Greenstone is not repaired on {stationUid}");
                var recipes = recipesField?.GetValue(stationCard) as Array;
                if (recipes == null || recipes.Length == 0) return;

                var recipeType = recipes.GetType().GetElementType();
                if (recipeType == null) return;

                var ccField = ReflectionMiss.Field(recipeType, "CompatibleCards", InstanceFlags, "Smelt Greenstone is not repaired");
                var ctField = ReflectionMiss.Field(recipeType, "CompatibleTags", InstanceFlags, "the Smelt Greenstone repair cannot tell a Kiln clay recipe from its own and may rewrite one");
                var dropsField = ReflectionMiss.Field(recipeType, "Drops", InstanceFlags, "Smelt Greenstone drops no slag");
                var ingredientChangesField = ReflectionMiss.Field(recipeType, "IngredientChanges", InstanceFlags, "Smelt Greenstone may leave the powder unchanged");
                if (ccField == null) { logger?.LogError("[GreenstoneSmelt] CompatibleCards field not found"); return; }

                for (int i = 0; i < recipes.Length; i++)
                {
                    var recipe = recipes.GetValue(i);
                    if (recipe == null) continue;

                    var cards = ccField.GetValue(recipe) as Array;
                    var tags = ctField?.GetValue(recipe) as Array;

                    // Skip recipes that have CompatibleTags (Kiln clay recipes) or have cards for something else
                    if (tags != null && tags.Length > 0) continue;

                    bool hasGreenstonePowder = false;
                    bool hasOtherCard = false;
                    if (cards != null)
                    {
                        for (int j = 0; j < cards.Length; j++)
                        {
                            var c = cards.GetValue(j) as UniqueIDScriptable;
                            if (c == null || string.IsNullOrEmpty(c.UniqueID)) continue;
                            if (c.UniqueID == GREENSTONE_POWDER_UID) hasGreenstonePowder = true;
                            else hasOtherCard = true;
                        }
                    }
                    if (hasOtherCard) continue; // belongs to another recipe (WheelbarrowBucket etc.)

                    // Set CompatibleCards = [GreenstonePowder] if not already resolved
                    if (!hasGreenstonePowder)
                    {
                        var elemType = ccField.FieldType.IsArray
                            ? ccField.FieldType.GetElementType()
                            : typeof(UniqueIDScriptable);
                        var cardArr = Array.CreateInstance(elemType ?? typeof(UniqueIDScriptable), 1);
                        cardArr.SetValue(greenstonePowder, 0);
                        ccField.SetValue(recipe, cardArr);
                    }

                    // The powder turns into the nugget in place (IngredientChanges is a Transform). CardStateChange is a
                    // struct, so it is read, set and written back by value.
                    if (ingredientChangesField != null)
                    {
                        object changes = ingredientChangesField.GetValue(recipe);
                        var transformField = changes?.GetType().GetField("TransformInto", InstanceFlags);
                        if (transformField != null)
                        {
                            if (!ReferenceEquals(transformField.GetValue(changes), metalNugget))
                            {
                                transformField.SetValue(changes, metalNugget);
                                ingredientChangesField.SetValue(recipe, changes);
                            }
                        }
                        else WarnGreenstoneOnce("transform-field", "[GreenstoneSmelt] CardStateChange.TransformInto not found; Smelt Greenstone may leave the powder unchanged");
                    }
                    // A missing IngredientChanges field was reported by ReflectionMiss at the lookup above.

                    // Fix DroppedCard references in Drops (also unresolved by WarpResolver)
                    if (dropsField != null)
                    {
                        var drops = dropsField.GetValue(recipe) as Array;
                        if (drops != null && drops.Length >= 1)
                        {
                            var dropType = drops.GetType().GetElementType();
                            var dcField = dropType?.GetField("DroppedCard", InstanceFlags);
                            if (dcField != null)
                            {
                                // Drop 0: the Greenstone Slag, the recipe's only drop (the nugget is the transformed powder).
                                var d0 = drops.GetValue(0);
                                if (d0 != null)
                                {
                                    if (!ReferenceEquals(dcField.GetValue(d0), slag))
                                    { dcField.SetValue(d0, slag); drops.SetValue(d0, 0); }
                                }
                                else WarnGreenstoneOnce("drop0-null", $"[GreenstoneSmelt] {stationUid} recipe[{i}] drop 0 is null; Smelt Greenstone drops no slag");
                            }
                            else WarnGreenstoneOnce("dc-field", "[GreenstoneSmelt] CardDrop.DroppedCard field not found; Smelt Greenstone drop not set");
                        }
                        else WarnGreenstoneOnce("no-drops", $"[GreenstoneSmelt] {stationUid} recipe[{i}] has no Drops; Smelt Greenstone drops no slag");
                    }
                    // A missing Drops field was reported by ReflectionMiss at the lookup above.

                    if (recipeType.IsValueType) recipes.SetValue(recipe, i);
                    logger?.LogDebug($"[GreenstoneSmelt] Fixed Smelt Greenstone recipe[{i}] on {stationUid}");
                }
            }
            catch (Exception ex)
            {
                logger?.LogError($"[GreenstoneSmelt] Error: {ex.InnerException?.ToString() ?? ex.ToString()}");
            }
        }

        // Creates one CardData clone per real world-map edge and registers it before
        // GameManager scans AllData for unlockable EnvImprovement cards.
        static void InjectMillRaceImprovements(IList allDataList, IEnumerable allData, ManualLogSource logger)
        {
            const int CARD_TYPE_ENVIRONMENT = 4;
            const int CARD_TYPE_LOCATION    = 8;
            const int CARD_TYPE_IMPROVEMENT = 10;

            var wdiUIDs = new HashSet<string>(StringComparer.Ordinal)
            {
                "water_sawmill_mill_race_north",
                "water_sawmill_mill_race_south",
                "water_sawmill_mill_race_east",
                "water_sawmill_mill_race_west",
            };

            Type cardDataType = null;
            foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
            {
                try { cardDataType = asm.GetType("CardData"); if (cardDataType != null) break; }
                catch (Exception ex) { logger?.LogDebug($"[MillRaceInject] GetType(\"CardData\") failed on {asm.GetName().Name}: {ex.InnerException?.Message ?? ex.Message}"); }
            }
            if (cardDataType == null)
            { logger?.LogError("[MillRaceInject] CardData type not found"); return; }

            var cardTypeField        = ReflectionMiss.Field(cardDataType, "CardType",               InstanceFlags, "the Mill Race improvements are not injected, so no station can be watered away from a river");
            var envImprovementsField = ReflectionMiss.Field(cardDataType, "EnvironmentImprovements", InstanceFlags, "the Mill Race improvements are not injected, so no station can be watered away from a river");
            var oppositeRoadField    = ReflectionMiss.Field(cardDataType, "OppositeRoad",            InstanceFlags, "a Mill Race clone keeps its template's opposite road, so a hop may not link back");
            if (cardTypeField == null || envImprovementsField == null)
            {
                logger?.LogError("[MillRaceInject] Required CardData fields missing");
                return;
            }

            var cardSlotType      = envImprovementsField.FieldType.IsArray
                ? envImprovementsField.FieldType.GetElementType() : null;
            var cardSlotCardField = ReflectionMiss.Field(cardSlotType, "Card", InstanceFlags, "the Mill Race improvements are not injected, so no station can be watered away from a river");
            if (cardSlotType == null || cardSlotCardField == null)
            {
                logger?.LogError("[MillRaceInject] Setup failed (EnvironmentImprovements slot type missing)");
                return;
            }

            // UniqueID is on UniqueIDScriptable — try public field then non-public setter property.
            var uidFieldInfo = typeof(UniqueIDScriptable)
                .GetField("UniqueID", BindingFlags.Public | BindingFlags.Instance);
            System.Reflection.PropertyInfo uidPropInfo = null;
            if (uidFieldInfo == null)
                uidPropInfo = typeof(UniqueIDScriptable)
                    .GetProperty("UniqueID", BindingFlags.Public | BindingFlags.Instance);
            if (uidFieldInfo == null && uidPropInfo == null)
            { logger?.LogError("[MillRaceInject] UniqueID not found on UniqueIDScriptable"); return; }

            // RegisterID is private on UniqueIDScriptable (EA 0.68b), so it is reached by reflection:
            // WDI compiles against the plain game Assembly-CSharp, not a publicized (NStrip) copy.
            var registerIdMethod = AccessTools.Method(typeof(UniqueIDScriptable), "RegisterID", Type.EmptyTypes);
            if (registerIdMethod == null)
            { logger?.LogError("[MillRaceInject] UniqueIDScriptable.RegisterID not found (reflection miss); mill race clones not injected"); return; }

            var wdiTemplates        = new Dictionary<int, CardData>();
            var explorableLocations = new Dictionary<string, CardData>(StringComparer.Ordinal);
            var environmentCards    = new Dictionary<string, CardData>(StringComparer.Ordinal);

            foreach (var entry in allData)
            {
                if (!(entry is UniqueIDScriptable uid)) continue;
                if (!cardDataType.IsInstanceOfType(entry)) continue;

                var rawCT = cardTypeField.GetValue(entry);
                int ct    = rawCT is Enum ? Convert.ToInt32(rawCT) : (rawCT is int iv ? iv : -1);

                if (ct == CARD_TYPE_IMPROVEMENT && wdiUIDs.Contains(uid.UniqueID))
                {
                    int direction = GetIntMember(entry, "RoadDirection", -1);
                    if (direction >= 0 && !wdiTemplates.ContainsKey(direction))
                        wdiTemplates[direction] = (CardData)entry;
                }
                else if (ct == CARD_TYPE_ENVIRONMENT)
                    environmentCards[uid.UniqueID] = (CardData)entry;
                else if (ct == CARD_TYPE_LOCATION)
                    explorableLocations[uid.UniqueID] = (CardData)entry;
            }

            if (wdiTemplates.Count == 0)
            { logger?.LogError("[MillRaceInject] WDI improvement templates not found — ensure mod JSON is deployed"); return; }

            if (allDataList == null)
            { logger?.LogError("[MillRaceInject] DataBase.AllData is not an IList; clone cards cannot enter the unlockable scan"); return; }

            logger?.LogDebug($"[MillRaceInject] Phase 1: wdiDirs={wdiTemplates.Count}, explorableLocs={explorableLocations.Count}, allDataBefore={allDataList.Count}");

            var mapEdges = MillRaceMapEdgeProvider.Load(logger, explorableLocations);
            if (mapEdges.Count == 0)
            {
                logger?.LogError("[MillRaceInject] Static map had no valid edges; mill race improvements were not injected");
                return;
            }

            InjectMillRaceEdgesFromStaticMap(
                allDataList,
                wdiTemplates,
                explorableLocations,
                environmentCards,
                mapEdges,
                envImprovementsField,
                oppositeRoadField,
                cardSlotType,
                cardSlotCardField,
                uidFieldInfo,
                uidPropInfo,
                registerIdMethod,
                logger);
        }

        private static void InjectMillRaceEdgesFromStaticMap(
            IList allDataList,
            Dictionary<int, CardData> wdiTemplates,
            Dictionary<string, CardData> explorableLocations,
            Dictionary<string, CardData> environmentCards,
            List<MillRaceMapEdge> mapEdges,
            FieldInfo envImprovementsField,
            FieldInfo oppositeRoadField,
            Type cardSlotType,
            FieldInfo cardSlotCardField,
            FieldInfo uidFieldInfo,
            PropertyInfo uidPropInfo,
            MethodInfo registerIdMethod,
            ManualLogSource logger)
        {
            try
            {
                MillRaceNetwork.Reset();

                int patched = 0, clonesCreated = 0, allDataAdded = 0, oppositesLinked = 0;
                int fallbackPatched = 0, fallbackClones = 0;
                int skippedMissingLocation = 0, skippedDirections = 0, skippedDuplicates = 0, fallbackDuplicates = 0;
                var clonesByRoute = new Dictionary<string, CardData>(StringComparer.Ordinal);
                var patchStates = new Dictionary<CardData, LocationPatchState>();
                var linkedSourceDirections = new HashSet<string>(StringComparer.Ordinal);
                // Locations that actually appear as an endpoint of a validated map edge — i.e.
                // real outdoor mill-race-network locations. The fallback pass below (fills in
                // unlinked directions) must be scoped to THIS set, not every CT8 explorable card,
                // or indoor locations (building interiors, which are CardType 8 too) get all four
                // directions of Mill Race improvements injected despite having no water/travel
                // relevance whatsoever.
                var locationsInNetwork = new HashSet<string>(StringComparer.Ordinal);

                foreach (var edge in mapEdges)
                {
                    if (!wdiTemplates.TryGetValue(edge.Direction, out var template))
                    { skippedDirections++; continue; }
                    if (!explorableLocations.TryGetValue(edge.SourceLocationUid, out var sourceLocation) ||
                        !explorableLocations.TryGetValue(edge.DestinationLocationUid, out var destinationLocation))
                    { skippedMissingLocation++; continue; }
                    if (!environmentCards.TryGetValue(edge.SourceEnvUid, out var sourceEnvironment) ||
                        !environmentCards.TryGetValue(edge.DestinationEnvUid, out var destinationEnvironment))
                    { skippedMissingLocation++; continue; }

                    MillRaceNetwork.RegisterLocation(sourceLocation, edge.SourceEnvUid, sourceEnvironment);
                    MillRaceNetwork.RegisterLocation(destinationLocation, edge.DestinationEnvUid, destinationEnvironment);

                    locationsInNetwork.Add(edge.SourceLocationUid);
                    locationsInNetwork.Add(edge.DestinationLocationUid);

                    var routeKey = RouteKey(edge.SourceLocationUid, edge.Direction, edge.DestinationLocationUid);
                    linkedSourceDirections.Add(SourceDirectionKey(edge.SourceLocationUid, edge.Direction));
                    if (clonesByRoute.ContainsKey(routeKey))
                    { skippedDuplicates++; continue; }

                    if (!patchStates.TryGetValue(sourceLocation, out var patchState))
                    {
                        var existing = envImprovementsField.GetValue(sourceLocation) as Array ?? Array.CreateInstance(cardSlotType, 0);
                        patchState = new LocationPatchState(existing);

                        for (int k = 0; k < existing.Length; k++)
                        {
                            var slot = existing.GetValue(k);
                            if (slot == null) continue;
                            var slotCard = cardSlotCardField.GetValue(slot);
                            if (slotCard is UniqueIDScriptable slotUid)
                                patchState.PresentUIDs.Add(slotUid.UniqueID);
                        }

                        patchStates[sourceLocation] = patchState;
                    }

                    var cloneUID = $"{template.UniqueID}_{FNV1aHex(edge.SourceLocationUid + "_" + edge.Direction + "_" + edge.DestinationLocationUid)}";
                    if (patchState.PresentUIDs.Contains(cloneUID))
                    { skippedDuplicates++; continue; }

                    var clone = UnityEngine.Object.Instantiate(template);
                    clone.name = cloneUID;
                    if (uidFieldInfo != null) uidFieldInfo.SetValue(clone, cloneUID);
                    else uidPropInfo?.GetSetMethod(nonPublic: true)?.Invoke(clone, new object[] { cloneUID });
                    oppositeRoadField?.SetValue(clone, null);
                    registerIdMethod.Invoke(clone, null);

                    allDataList.Add(clone);
                    allDataAdded++;
                    clonesByRoute[routeKey] = clone;

                    var slotObj = Activator.CreateInstance(cardSlotType);
                    cardSlotCardField.SetValue(slotObj, clone);
                    patchState.NewSlots.Add(slotObj);
                    patchState.PresentUIDs.Add(cloneUID);

                    MillRaceNetwork.RegisterEdge(new MillRaceNetwork.EdgeRecord
                    {
                        CloneUid = cloneUID,
                        CloneCard = clone,
                        SourceLocationUid = edge.SourceLocationUid,
                        SourceEnvironmentKey = edge.SourceEnvUid,
                        DestinationLocationUid = edge.DestinationLocationUid,
                        DestinationEnvironmentKey = edge.DestinationEnvUid,
                        Direction = edge.Direction
                    });

                    patched++;
                    clonesCreated++;
                }

                foreach (var locationEntry in explorableLocations)
                {
                    var sourceLocationUid = locationEntry.Key;
                    if (!locationsInNetwork.Contains(sourceLocationUid))
                        continue;
                    var sourceLocation = locationEntry.Value;

                    for (int direction = 0; direction <= 3; direction++)
                    {
                        if (linkedSourceDirections.Contains(SourceDirectionKey(sourceLocationUid, direction)))
                            continue;
                        if (!wdiTemplates.TryGetValue(direction, out var template))
                            continue;

                        if (!patchStates.TryGetValue(sourceLocation, out var patchState))
                        {
                            var existing = envImprovementsField.GetValue(sourceLocation) as Array ?? Array.CreateInstance(cardSlotType, 0);
                            patchState = new LocationPatchState(existing);

                            for (int slotIndex = 0; slotIndex < existing.Length; slotIndex++)
                            {
                                var slot = existing.GetValue(slotIndex);
                                if (slot == null) continue;
                                var slotCard = cardSlotCardField.GetValue(slot);
                                if (slotCard is UniqueIDScriptable slotUid)
                                    patchState.PresentUIDs.Add(slotUid.UniqueID);
                            }

                            patchStates[sourceLocation] = patchState;
                        }

                        var cloneUID = $"{template.UniqueID}_{FNV1aHex(sourceLocationUid + "_" + direction + "_unlinked")}";
                        if (patchState.PresentUIDs.Contains(cloneUID))
                        {
                            fallbackDuplicates++;
                            continue;
                        }

                        var clone = UnityEngine.Object.Instantiate(template);
                        clone.name = cloneUID;
                        if (uidFieldInfo != null) uidFieldInfo.SetValue(clone, cloneUID);
                        else uidPropInfo?.GetSetMethod(nonPublic: true)?.Invoke(clone, new object[] { cloneUID });
                        oppositeRoadField?.SetValue(clone, null);
                        registerIdMethod.Invoke(clone, null);

                        allDataList.Add(clone);
                        allDataAdded++;

                        var slotObj = Activator.CreateInstance(cardSlotType);
                        cardSlotCardField.SetValue(slotObj, clone);
                        patchState.NewSlots.Add(slotObj);
                        patchState.PresentUIDs.Add(cloneUID);

                        fallbackPatched++;
                        fallbackClones++;
                    }
                }

                foreach (var kvp in patchStates)
                {
                    var patchState = kvp.Value;
                    if (patchState.NewSlots.Count == 0)
                        continue;

                    var existing = patchState.ExistingSlots;
                    var newArray = Array.CreateInstance(cardSlotType, existing.Length + patchState.NewSlots.Count);
                    Array.Copy(existing, newArray, existing.Length);

                    for (int i = 0; i < patchState.NewSlots.Count; i++)
                        newArray.SetValue(patchState.NewSlots[i], existing.Length + i);

                    envImprovementsField.SetValue(kvp.Key, newArray);
                }

                foreach (var edge in mapEdges)
                {
                    var routeKey = RouteKey(edge.SourceLocationUid, edge.Direction, edge.DestinationLocationUid);
                    if (!clonesByRoute.TryGetValue(routeKey, out var clone))
                        continue;

                    var oppositeRouteKey = RouteKey(edge.DestinationLocationUid, OppositeDirection(edge.Direction), edge.SourceLocationUid);
                    if (!clonesByRoute.TryGetValue(oppositeRouteKey, out var oppositeClone))
                        continue;

                    oppositeRoadField?.SetValue(clone, oppositeClone);
                    MillRaceNetwork.SetOpposite(clone.UniqueID, oppositeClone.UniqueID);
                    oppositesLinked++;
                }

                logger?.LogDebug($"[MillRaceInject] Static map done — edges={mapEdges.Count}, linkedPatched={patched}, linkedClones={clonesCreated}, fallbackPatched={fallbackPatched}, fallbackClones={fallbackClones}, allDataAdded={allDataAdded}, allDataAfter={allDataList.Count}, opposites={oppositesLinked}, skippedMissingLocation={skippedMissingLocation}, skippedDirs={skippedDirections}, duplicates={skippedDuplicates}, fallbackDuplicates={fallbackDuplicates}");
                MillRaceNetwork.LogRegistrySummary();
            }
            catch (Exception ex)
            {
                logger?.LogError($"[MillRaceInject] Static map injection failed: {ex.InnerException?.ToString() ?? ex.ToString()}");
            }
        }

        private sealed class LocationPatchState
        {
            public readonly Array ExistingSlots;
            public readonly HashSet<string> PresentUIDs = new HashSet<string>(StringComparer.Ordinal);
            public readonly List<object> NewSlots = new List<object>();

            public LocationPatchState(Array existingSlots)
            {
                ExistingSlots = existingSlots;
            }
        }

        private static int GetIntMember(object instance, string memberName, int fallback)
        {
            var value = GetMemberValue(instance, memberName);
            if (value is int intValue) return intValue;
            if (value is Enum enumValue) return Convert.ToInt32(enumValue);
            return fallback;
        }

        private static string RouteKey(string sourceUid, int direction, string destinationUid)
        {
            return $"{sourceUid}:{direction}:{destinationUid}";
        }

        private static string SourceDirectionKey(string sourceUid, int direction)
        {
            return $"{sourceUid}:{direction}";
        }

        private static int OppositeDirection(int direction)
        {
            switch (direction)
            {
                case 0: return 1;
                case 1: return 0;
                case 2: return 3;
                case 3: return 2;
                default: return -1;
            }
        }

        // Ensures the WDI forge/workshop have the VANILLA tag_SmeltingContainerIron SO in their CardTags.
        // WarpResolver resolves the human-readable "tag_SmeltingContainerIron" string, but if the vanilla
        // SO's runtime .name is the obfuscated asset name "LayoutElement_6968" (not the human-readable form),
        // WarpResolver creates a NEW SO that won't match the reference MetalNugget PE1 checks at runtime.
        // PE1 drains FuelCapacity at -300/DTP when the item is NOT in a container tagged with this SO.
        // Net heat balance without this fix: Kiln +200 - PE1 300 - PE3 100 = -200/tick → iron never heats.
        // Fix: extract the actual SO from MetalNugget's PE1 RequiredNOTContainerTags and inject it.
        // The Grinding Mill's inventory filter ships with AcceptedTags tag_Millable only. Vanilla DOES
        // put that tag on some grindables (measured 2026-10-02: Greenstone, Greenstone Slag, the three Bog
        // Irons, Rye Grains, Edible Acorns and Charcoal), but not on the rest, and it marks all of its
        // grindables (wheat/rye grains, acorns, bone splinters, charcoal, ...) through a CardInteraction
        // triggered by tag_GrindingTool / tag_HammeringToolGeneral with a milling action name — the same
        // detection HandleGrindAllInner uses. Mirror that detection here and append every such grindable
        // to the mill filter's AcceptedCards so those items can enter the mill inventory and be picked up
        // by Grind All (grain→flour, bone splinters→bonemeal). The filter is a struct, so the changed copy
        // must be stored back into the mill (plan defect B: until 2026-10 it never was).
        static void InjectVanillaGrindablesIntoMillFilter(IEnumerable allData, ManualLogSource logger)
        {
            try
            {
                const string MILL_UID = "water_sawmill_grinding_mill_placed";
                object mill = null;
                var grindables = new List<object>();

                foreach (var entry in allData)
                {
                    if (!(entry is UniqueIDScriptable s)) continue;
                    if (s.UniqueID == MILL_UID) { mill = s; continue; }
                    if (HasGrindingToolInteraction(s)) grindables.Add(s);
                }

                if (mill == null) { logger?.LogError("[MillFilter] grinding mill placed card not found"); return; }
                if (grindables.Count == 0) { logger?.LogWarning("[MillFilter] no grindable cards detected — filter unchanged"); return; }

                var filterField = mill.GetType().GetField("InventoryFilter", InstanceFlags);
                var filter = filterField?.GetValue(mill);
                if (filter == null) { logger?.LogError("[MillFilter] InventoryFilter not found on mill"); return; }

                var acceptedField = filter.GetType().GetField("AcceptedCards", InstanceFlags);
                if (acceptedField == null) { logger?.LogError("[MillFilter] AcceptedCards field not found on InventoryFilter"); return; }

                var existing = acceptedField.GetValue(filter);
                int added = 0;
                if (existing is IList list && !acceptedField.FieldType.IsArray)
                {
                    var present = new HashSet<object>();
                    foreach (var e in list) if (e != null) present.Add(e);
                    foreach (var g in grindables)
                        if (!present.Contains(g)) { list.Add(g); added++; }
                }
                else
                {
                    var merged = new List<object>();
                    var present = new HashSet<object>();
                    if (existing is Array old)
                        foreach (var e in old) { if (e != null) { merged.Add(e); present.Add(e); } }
                    foreach (var g in grindables)
                        if (!present.Contains(g)) { merged.Add(g); added++; }
                    var elemType = acceptedField.FieldType.GetElementType();
                    if (elemType == null) { logger?.LogError("[MillFilter] AcceptedCards is neither IList nor array"); return; }
                    var arr = Array.CreateInstance(elemType, merged.Count);
                    for (int i = 0; i < merged.Count; i++) arr.SetValue(merged[i], i);
                    acceptedField.SetValue(filter, arr);
                }

                // CardFilter is a STRUCT: GetValue boxed a COPY, so every change above landed on the copy and the
                // mill's own filter kept AcceptedCards [] (measured 2026-10-02, plan defect B). Store it back.
                filterField.SetValue(mill, filter);

                int accepted = acceptedField.GetValue(filterField.GetValue(mill)) is ICollection stored ? stored.Count : -1;
                if (accepted < grindables.Count)
                    logger?.LogWarning($"[MillFilter] the mill's filter holds {accepted} accepted card(s) after the write-back, fewer than the {grindables.Count} grindables found; the filter write did not take");
                else
                    logger?.LogDebug($"[MillFilter] accepted {added} grindable card(s) into the Grinding Mill inventory filter ({accepted} in all)");
            }
            catch (Exception ex)
            {
                logger?.LogError($"[MillFilter] error: {ex.InnerException?.ToString() ?? ex.ToString()}");
            }
        }

        static bool HasGrindingToolInteraction(object cardData)
        {
            try
            {
                // CT0 items only — locations/liquids/blueprints never belong in the mill.
                // Every UniqueIDScriptable in AllData passes through here, and only a CardData has a CardType:
                // its absence on any other type is the normal negative, on a CardData it is a rename.
                var ctField = cardData.GetType().GetField("CardType", InstanceFlags);
                if (ctField == null && cardData is CardData)
                    ReflectionMiss.Warn(cardData.GetType(), "CardType", "no vanilla grindable is added to the Grinding Mill's inventory filter");
                if (ctField == null || Convert.ToInt32(ctField.GetValue(cardData)) != 0) return false;

                var ciField = ReflectionMiss.Field(cardData.GetType(), "CardInteractions", InstanceFlags, "no vanilla grindable is added to the Grinding Mill's inventory filter");
                var interactions = ciField?.GetValue(cardData) as IList;
                if (interactions == null) return false;

                foreach (var ci in interactions)
                {
                    if (ci == null) continue;
                    var compat = ReflectionMiss.Field(ci.GetType(), "CompatibleCards", InstanceFlags, "no vanilla grindable is added to the Grinding Mill's inventory filter")?.GetValue(ci);
                    var tags = ReflectionMiss.Field(compat?.GetType(), "TriggerTags", InstanceFlags, "no vanilla grindable is added to the Grinding Mill's inventory filter")?.GetValue(compat) as IList;
                    if (tags == null) continue;
                    // The trigger tag is shared by every hammer job, so the action must also be a milling one
                    // (ActionInterceptPatch.MillActionNames): a cast's "Break" is not a grindable.
                    if (!ActionInterceptPatch.IsMillActionName(ActionInterceptPatch.ReadInteractionActionName(ci))) continue;
                    foreach (var t in tags)
                    {
                        var name = (t as UnityEngine.Object)?.name;
                        if (name == "tag_GrindingTool" || name == "tag_HammeringToolGeneral") return true;
                    }
                }
                return false;
            }
            catch (Exception ex)
            {
                // Silent false here would drop EVERY vanilla grindable from the mill filter.
                Logger?.LogDebug($"[MillFilter] HasGrindingToolInteraction reflection failed: {ex.InnerException?.Message ?? ex.Message}");
                return false;
            }
        }

        // Injects the vanilla identity-matched SO for BOTH container tags metal items check by
        // reference: tag_SmeltingContainerIron (from MetalNugget's iron-gated PassiveEffects —
        // drains FuelCapacity/Temperature -300/DTP outside a proper iron container) AND the
        // general tag_SmeltingContainer (from MetalBarUnfinished's "Lose Smelting if not in /
        // not hot enough smelting container" PassiveEffects — drains Progress/"Smelted" whenever
        // this identity check fails). WarpResolver resolves the human-readable tag string by
        // name; if the vanilla SO's runtime .name is an obfuscated asset name (changes across
        // game builds — was "LayoutElement_6968"/"TextMeshProUGUI_6687" under EA 0.64f, now
        // "PulsingOutline_7771"/"PulsingOutline_7769" under EA 0.66i), WarpResolver creates a
        // NEW SO that won't match the reference these vanilla PassiveEffects check by identity.
        // Only the iron tag had this fix before — the general tag was never injected, so a
        // vanilla Unfinished Wrought Iron Bar sitting in the WDI forge never registered as
        // "in a smelting container" and its Smelted (Progress) stat only ever drained.
        static void InjectSmeltingContainerIronTag(IEnumerable allData, ManualLogSource logger)
        {
            try
            {
                const string METAL_NUGGET_UID = "4b0f4937a5ecb90499428c8c10288afc";
                const string METAL_BAR_UNFINISHED_UID = "b92071e54dac7e54db99b48794e737ad";
                var wdiForgeUids = new HashSet<string>
                {
                    "water_sawmill_forge_placed",
                    "water_sawmill_workshop_placed",
                    "water_sawmill_workshop_placed_expanded"
                };

                object metalNugget = null;
                object metalBarUnfinished = null;
                var wdiForges = new List<object>();

                foreach (var entry in allData)
                {
                    if (!(entry is UniqueIDScriptable s)) continue;
                    if (s.UniqueID == METAL_NUGGET_UID) metalNugget = s;
                    else if (s.UniqueID == METAL_BAR_UNFINISHED_UID) metalBarUnfinished = s;
                    else if (wdiForgeUids.Contains(s.UniqueID)) wdiForges.Add(s);
                }

                if (wdiForges.Count == 0) { logger?.LogError("[IronSmelt] WDI forge/workshop not found"); return; }

                if (metalNugget == null)
                {
                    logger?.LogError("[IronSmelt] MetalNugget not found");
                }
                else
                {
                    var ironTag = FindContainerTagSO(metalNugget, requireIronGate: true, logger, "IronSmelt");
                    if (ironTag == null)
                    {
                        logger?.LogError("[IronSmelt] tag_SmeltingContainerIron SO not found in MetalNugget PassiveEffects");
                    }
                    else
                    {
                        var tagRuntimeName = (ironTag as UnityEngine.Object)?.name ?? "?";
                        if (!tagRuntimeName.Contains("Iron") && !tagRuntimeName.Contains("6968")
                            && !tagRuntimeName.Contains("1000") && !tagRuntimeName.Contains("Temperature")
                            && !tagRuntimeName.StartsWith("PulsingOutline"))
                        {
                            logger?.LogError($"[IronSmelt] Extracted SO '{tagRuntimeName}' does not look like tag_SmeltingContainerIron — aborting injection");
                        }
                        else
                        {
                            InjectContainerTag(wdiForges, ironTag, tagRuntimeName, "tag_SmeltingContainerIron", logger);
                        }
                    }
                }

                if (metalBarUnfinished == null)
                {
                    logger?.LogError("[IronSmelt] MetalBarUnfinished not found");
                }
                else
                {
                    var generalTag = FindContainerTagSO(metalBarUnfinished, requireIronGate: false, logger, "IronSmelt");
                    if (generalTag == null)
                    {
                        logger?.LogError("[IronSmelt] tag_SmeltingContainer SO not found in MetalBarUnfinished PassiveEffects");
                    }
                    else
                    {
                        var tagRuntimeName = (generalTag as UnityEngine.Object)?.name ?? "?";
                        InjectContainerTag(wdiForges, generalTag, tagRuntimeName, "tag_SmeltingContainer", logger);
                    }
                }
            }
            catch (Exception ex)
            {
                logger?.LogError($"[IronSmelt] Error: {ex.InnerException?.ToString() ?? ex.ToString()}");
            }
        }

        // Scans a vanilla card's PassiveEffects for a container-tag identity check
        // (RequiredNOTContainerTags, fallback RequiredContainerTags) and returns the SO.
        // requireIronGate disambiguates which tag to pick when a card (like MetalBarUnfinished)
        // carries PassiveEffects for BOTH the iron-specific and the general container tag:
        // true = only consider PEs gated to iron (Special4Range == [200,200]); false = only
        // consider PEs with no metal-type gate (the general tag every metal type shares).
        static object FindContainerTagSO(object cardObj, bool requireIronGate, ManualLogSource logger, string logPrefix)
        {
            var passiveEffectsField = ReflectionMiss.Field(cardObj.GetType(), "PassiveEffects", InstanceFlags, "the vanilla smelting container tag cannot be found, so iron never heats or smelts in the Water-Driven Forge and Workshop");
            var passiveEffects = passiveEffectsField?.GetValue(cardObj) as Array;
            if (passiveEffects == null || passiveEffects.Length == 0)
            {
                logger?.LogDebug($"[{logPrefix}] {(cardObj as UniqueIDScriptable)?.UniqueID}: no PassiveEffects");
                return null;
            }

            var peType = passiveEffects.GetType().GetElementType();
            var conditionsField = ReflectionMiss.Field(peType, "Conditions", InstanceFlags, "the vanilla smelting container tag cannot be found, so iron never heats or smelts in the Water-Driven Forge and Workshop");
            if (conditionsField == null) return null;

            for (int i = 0; i < passiveEffects.Length; i++)
            {
                var pe = passiveEffects.GetValue(i);
                if (pe == null) continue;
                var conditions = conditionsField.GetValue(pe);
                if (conditions == null) continue;
                var condType = conditions.GetType();

                if (IsIronGatedCondition(condType, conditions) != requireIronGate) continue;

                var reqNotField = ReflectionMiss.Field(condType, "RequiredNOTContainerTags", InstanceFlags, "the vanilla smelting container tag may not be found, so iron may never heat or smelt in the Water-Driven Forge and Workshop");
                var notTags = reqNotField?.GetValue(conditions) as Array;
                if (notTags != null && notTags.Length > 0 && notTags.GetValue(0) != null)
                    return notTags.GetValue(0);

                var reqField = ReflectionMiss.Field(condType, "RequiredContainerTags", InstanceFlags, "the vanilla smelting container tag may not be found, so iron may never heat or smelt in the Water-Driven Forge and Workshop");
                var tags = reqField?.GetValue(conditions) as Array;
                if (tags != null && tags.Length > 0 && tags.GetValue(0) != null)
                    return tags.GetValue(0);
            }

            return null;
        }

        // A PE's container-tag check is "iron-gated" when its ReceivingRequiredDurabilityRanges
        // .Special4Range == [200,200] (Metal Type == iron exactly). MetalBarUnfinished carries
        // both an iron-gated pair (PE0/PE1, tag_SmeltingContainerIron) and an ungated pair
        // (PE3/PE4, general tag_SmeltingContainer) — this is how FindContainerTagSO tells them apart.
        static bool IsIronGatedCondition(Type condType, object conditions)
        {
            const string consequence = "an iron-gated passive effect cannot be told from an ungated one, so the wrong smelting container tag may be injected into the Water-Driven Forge and Workshop";
            var rrdrField = ReflectionMiss.Field(condType, "ReceivingRequiredDurabilityRanges", InstanceFlags, consequence);
            var rrdr = rrdrField?.GetValue(conditions);
            if (rrdr == null) return false;

            var s4Field = ReflectionMiss.Field(rrdr.GetType(), "Special4Range", InstanceFlags, consequence);
            var s4 = s4Field?.GetValue(rrdr);
            if (s4 == null) return false;

            var xField = ReflectionMiss.Field(s4.GetType(), "x", InstanceFlags, consequence);
            var yField = ReflectionMiss.Field(s4.GetType(), "y", InstanceFlags, consequence);
            if (xField == null || yField == null) return false;

            float x = Convert.ToSingle(xField.GetValue(s4));
            float y = Convert.ToSingle(yField.GetValue(s4));
            return Math.Abs(x - 200f) < 0.01f && Math.Abs(y - 200f) < 0.01f;
        }

        // Appends/replaces `tagSO` (identified by its vanilla runtime name `tagRuntimeName`) on
        // every forge's CardTags, by reference — mirrors the reference-then-name-then-append
        // resolution `InjectSmeltingContainerIronTag` originally used for the iron tag alone.
        static void InjectContainerTag(List<object> wdiForges, object tagSO, string tagRuntimeName, string tagLabel, ManualLogSource logger)
        {
            foreach (var forge in wdiForges)
            {
                var uid = (forge as UniqueIDScriptable)?.UniqueID ?? "?";
                var cardTagsField = forge.GetType().GetField("CardTags", InstanceFlags);
                if (cardTagsField == null) { logger?.LogError($"[IronSmelt] CardTags field not found on {uid}"); continue; }

                var cardTags = cardTagsField.GetValue(forge) as Array;
                int existingLen = cardTags?.Length ?? 0;

                // Check for exact reference match first
                for (int i = 0; i < existingLen; i++)
                {
                    if (ReferenceEquals(cardTags.GetValue(i), tagSO))
                    {
                        logger?.LogDebug($"[IronSmelt] {uid}: already has vanilla {tagLabel} SO by reference — no change needed");
                        goto nextForge;
                    }
                }

                // Look for a same-name SO to replace (WarpResolver created wrong instance)
                for (int i = 0; i < existingLen; i++)
                {
                    var t = cardTags?.GetValue(i) as UnityEngine.Object;
                    if (t != null && t.name == tagRuntimeName)
                    {
                        cardTags.SetValue(tagSO, i);
                        logger?.LogDebug($"[IronSmelt] {uid}: replaced wrong '{tagRuntimeName}' instance with vanilla {tagLabel} SO at index {i}");
                        goto nextForge;
                    }
                }

                // Not present at all — append
                {
                    var elemType = cardTagsField.FieldType.GetElementType() ?? typeof(UnityEngine.Object);
                    var newTags = Array.CreateInstance(elemType, existingLen + 1);
                    if (cardTags != null && existingLen > 0)
                        Array.Copy(cardTags, newTags, existingLen);
                    newTags.SetValue(tagSO, existingLen);
                    cardTagsField.SetValue(forge, newTags);
                    logger?.LogDebug($"[IronSmelt] {uid}: appended vanilla {tagLabel} SO '{tagRuntimeName}'");
                }

                nextForge:;
            }
        }

        // FNV-1a hash → 8-char lowercase hex. Deterministic across runs (no GetHashCode).
        private static string FNV1aHex(string s)
        {
            uint h = 2166136261u;
            foreach (char c in s) { h ^= (uint)c; h *= 16777619u; }
            return h.ToString("x8");
        }

    }
}
