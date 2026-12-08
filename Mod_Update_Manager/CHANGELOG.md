# Mod Update Manager: Changelog

All notable changes to this mod are documented here.
Format follows [Keep a Changelog](https://keepachangelog.com/en/1.0.0/).

---

## [2.1.83] - 2026-12-07

### Changed

- **Refreshed the embedded mod suite for Fantasy Forest EA 0.70c.** Embeds CSFF Mod Framework 2.29.6 (cards that mods hand over with set qualities, such as a log's wood or a nugget's metal, arrive with them again on EA 0.70), Partner Overhaul 1.1.11 (the Partner's Fire Keeping finds its fuel again on EA 0.70c) and Harsh Wilds 0.11.14 (butchering its carcasses while hollow gives the extra drops again on EA 0.70c). Every suite mod is rebuilt against EA 0.70c; beside them, unchanged: Herbs and Fungi 1.14.26, Advanced Copper Tools 1.18.19, Water Driven Infrastructure 1.13.4, Community Mod Chest 1.70.6, Homestead Perks 1.3.12, Repeat Action 2.2.7, Quick Transfer 1.9.8, Skill Speed Boost 1.11.4, Far Territory 0.1.18, Forest Lore 0.1.11, Utility Belt 0.1.13 and Sirus23 Mod Collection 1.22.17.

---

## [2.1.82] - 2026-12-07

### Changed

- **Refreshed the embedded mod suite with Community Mod Chest 1.70.6.** Its Herbalism course gives its forage bonus again on Fantasy Forest EA 0.70 (a graduate's herbs and mushrooms come in double about one time in four), and the Inn Account holds up to 1500, so a gold or silver nugget is no longer cut down to 500. Beside it, unchanged: CSFF Mod Framework 2.29.5, Herbs and Fungi 1.14.26, Advanced Copper Tools 1.18.19, Water Driven Infrastructure 1.13.4, Homestead Perks 1.3.12, Repeat Action 2.2.7, Quick Transfer 1.9.8, Skill Speed Boost 1.11.4, Partner Overhaul 1.1.10, Harsh Wilds 0.11.13, Far Territory 0.1.18, Forest Lore 0.1.11, Utility Belt 0.1.13 and Sirus23 Mod Collection 1.22.17.

---

## [2.1.81] - 2026-12-06

### Changed

- **Refreshed the embedded mod suite with the 2026-12-06 releases.** Embeds Herbs and Fungi 1.14.26 (the Drying Tray finishes herbs and mushrooms, and Death Cap can be dried), Advanced Copper Tools 1.18.19 (the Tea Blending Station takes tea ingredients only), Homestead Perks 1.3.12, Quick Transfer 1.9.8, Far Territory 0.1.18 (Forest Lore's Standing Stones appear in every new run), Utility Belt 0.1.13 and Sirus23 Mod Collection 1.22.17, beside the unchanged CSFF Mod Framework 2.29.5, Repeat Action 2.2.7, Skill Speed Boost 1.11.4, Water Driven Infrastructure 1.13.4, Community Mod Chest 1.70.5, Partner Overhaul 1.1.10, Harsh Wilds 0.11.13 and Forest Lore 0.1.11.

---

## [2.1.80] - 2026-12-04

### Fixed

- **Fantasy Forest EA 0.70b: Mod Update Manager, and every mod beside it, works again with the standard BepInEx settings.** EA 0.70b moved the game to a newer Unity, which removes the object BepInEx keeps every mod on as the game starts, unless BepInEx is set to hide it. Every mod then loaded without an error and was switched off a moment later: its changes to the game were undone and nothing it does each frame ran, so this window and its update checks never appeared. This version hides that object itself (what BepInEx's own `HideManagerGameObject = true` setting does).
- Technical: `Plugin.Awake` sets `gameObject.hideFlags = HideFlags.HideAndDontSave` first (the same line the framework 2.29.5 and the standalone mods carry; one plugin doing it keeps all of them alive).

### Changed

- **Refreshed the embedded mod suite with the EA 0.70b repairs.** Embeds CSFF Mod Framework 2.29.5, Repeat Action 2.2.7, Quick Transfer 1.9.7, Skill Speed Boost 1.11.4, Water Driven Infrastructure 1.13.4, Partner Overhaul 1.1.10 and Utility Belt 0.1.12, which carry that fix (the framework also stops the "Field not found: UIVertex.uv0" errors), beside the unchanged Herbs and Fungi 1.14.25, Advanced Copper Tools 1.18.18, Community Mod Chest 1.70.5, Homestead Perks 1.3.11, Harsh Wilds 0.11.13, Far Territory 0.1.17, Forest Lore 0.1.11 and Sirus23 Mod Collection 1.22.16, now built against EA 0.70b's own Unity libraries.

---

## [2.1.79] - 2026-12-03

### Changed

- **Refreshed the embedded mod suite for Fantasy Forest EA 0.70b.** Embeds CSFF Mod Framework 2.29.4, Herbs and Fungi 1.14.25, Advanced Copper Tools 1.18.18, Water Driven Infrastructure 1.13.3, Community Mod Chest 1.70.5, Homestead Perks 1.3.11, Repeat Action 2.2.6, Quick Transfer 1.9.6, Skill Speed Boost 1.11.3, and the pre-release Partner Overhaul 1.1.9, Harsh Wilds 0.11.13, Far Territory 0.1.17, Forest Lore 0.1.11, Utility Belt 0.1.11 and Sirus23 Mod Collection 1.22.16. All fifteen are newer than the ones 2.1.78 carried: the EA 0.70b repairs (renamed tool groups, run-start setup that now finishes over several frames, removed vanilla cards), and the framework keeps gold, silver and lead out of mod any-metal slots; each mod's own changelog lists what changed.
- Technical: when the update list's version comparison cannot read a version string, the log now says so with a warning, once per cause, instead of a debug line hidden by BepInEx's default log level. `ModComparisonView.cs`: the two version-parse fallbacks (versions behind, major update) go through `ReportParseFallback`, which writes one `LogWarning` per method and exception type for the session; what the list shows is unchanged. Owner call D21 (2026-12-02), plan item 1.1.2, audit G2. Gate: `Development_Tools/Tests/MUM-ComparisonWarnOnce.Tests.ps1`.

## [2.1.78] - 2026-11-18

### Changed

- **Refreshed the embedded mod suite.** Embeds CSFF Mod Framework 2.29.3, Herbs and Fungi 1.14.21, Advanced Copper Tools 1.18.17, Water Driven Infrastructure 1.13.2, Community Mod Chest 1.70.3, Homestead Perks 1.3.10, Repeat Action 2.2.5, Quick Transfer 1.9.5, Skill Speed Boost 1.11.2, and the pre-release Partner Overhaul 1.1.8, Harsh Wilds 0.11.12, Far Territory 0.1.16, Forest Lore 0.1.10, Utility Belt 0.1.10 and Sirus23 Mod Collection 1.22.15. Eleven of the fifteen are newer than the ones 2.1.77 carried; each mod's own changelog lists what changed.

## [2.1.77] - 2026-11-11

### Fixed

- **The "Tested: EA" line under a changelog rates the build again.** On EA 0.69e the game reports its version as "EA_beta_0.69e", which the line could not read, so it never said whether a mod was tested on your build and never warned when it was tested on an older one.
- Technical: `CompatibilityChip.BuildPattern` takes the first MAJOR.MINOR anywhere in the string (was anchored at the start, with an optional "EA " prefix); `Compare("0.69", "EA_beta_0.69e")` read Unknown. Found by the NetRig harness scenario T2.371; gate `Development_Tools/Tests/MUM-CompiledLogic.Tests.ps1` (three EA_beta_0.69e cases, watched red on the old pattern).

### Changed

- **Refreshed the embedded mod suite.** Embeds CSFF Mod Framework 2.29.2, Herbs and Fungi 1.14.19, Advanced Copper Tools 1.18.16, Water Driven Infrastructure 1.13.1, Community Mod Chest 1.70.2, Homestead Perks 1.3.10, Repeat Action 2.2.5, Quick Transfer 1.9.4, Skill Speed Boost 1.11.2, and the pre-release Partner Overhaul 1.1.7, Harsh Wilds 0.11.11, Far Territory 0.1.15, Forest Lore 0.1.10, Utility Belt 0.1.9 and Sirus23 Mod Collection 1.22.14. The framework adds `Api.NpcDuties`, `EnvPreCreate.json`, `FrameworkEvents.RunStarted`, `Api.Npc.RegisterMoveGuard` and `Api.Localized`, a setting that hides the Portal Kit blueprint, and turns the off-screen card throttle off by default; Water Driven Infrastructure and Community Mod Chest need this framework, which the suite carries. Community Mod Chest's Garden Trellis and Hunting Stand show in the journal again after the Miller's thanks; Water Driven Infrastructure's kits refund their Metal Nails; the Harsh Wilds package no longer carries leftover golden hind files.

## [2.1.76] - 2026-10-30

### Changed

- **Refreshed the embedded mod suite.** Embeds CSFF Mod Framework 2.29.0, Herbs and Fungi 1.14.18, Advanced Copper Tools 1.18.15, Water Driven Infrastructure 1.12.17, Community Mod Chest 1.69.26, Homestead Perks 1.3.10, Repeat Action 2.2.4, Quick Transfer 1.9.3, Skill Speed Boost 1.11.2, and the pre-release Partner Overhaul 1.1.7, Harsh Wilds 0.11.10, Far Territory 0.1.14, Forest Lore 0.1.9, Utility Belt 0.1.8 and Sirus23 Mod Collection 1.22.12. The framework now hosts Lamp Oil, the Stearin Cake, Brine and Concentrated Brine (salt dissolves in water, and brine cures meat and fish), metal sheets and nails that heat up and come out better under a hard hammer, a cast metal sheet, and a Tin Solder stick that lasts five recipes; a sheet, nail or solder from another mod fits the same recipe slots. The Homestead and Founders kits and the one-time Comfort reset now run in the framework, so Community Mod Chest, Homestead Perks and Sirus23 Mod Collection need framework 2.29.0, which this suite carries. Actions that made no sound in several suite mods now play a base-game sound. Advanced Copper Tools adds Metal Gloves and one Large Saw for every metal; Forest Lore's Homestead keeps everything stored in it when a save loads; a repeated pour leaves the drink in a locked bottle alone; the Metallurgy course hands over the one Metal Sheet recipe.

## [2.1.75] - 2026-10-29

### Changed

- **Refreshed the embedded mod suite.** Embeds CSFF Mod Framework 2.28.10, Herbs and Fungi 1.14.17, Advanced Copper Tools 1.18.14, Water Driven Infrastructure 1.12.16, Community Mod Chest 1.69.25, Homestead Perks 1.3.9, Repeat Action 2.2.3, Quick Transfer 1.9.2, Skill Speed Boost 1.11.2, and the pre-release Partner Overhaul 1.1.6, Harsh Wilds 0.11.9, Far Territory 0.1.13, Forest Lore 0.1.8, Utility Belt 0.1.7 and Sirus23 Mod Collection 1.22.11. Fixes from player reports: the Grinding Mill's Grind All gives powders the quality grinding by hand would (herbs no longer come out at 0, ore powder no longer random), the Portal Hub's travel buttons follow the game language (Chinese included), every framework setting is described in English and Chinese, a Pouch bought from a trader holds powders like a crafted one once its salt is out (the salt now comes out beside the pouch), the Wearable Metal Pan goes on a campfire or any other lit fire the copper kettle does, and Community Mod Chest's Market Stall and Town Wood Pile quote the real prices and a full stall stops selling until you collect. Also in this suite: a Market Stall sale or robbery really takes the item out of the game, and Far Territory's island draws Card Survival: Tropical Island's own art, used with its developers' permission.

## [2.1.74] - 2026-10-24

### Changed

- **Refreshed the embedded mod suite.** Embeds CSFF Mod Framework 2.28.9, Herbs and Fungi 1.14.15, Advanced Copper Tools 1.18.13, Water Driven Infrastructure 1.12.14, Community Mod Chest 1.69.22, Homestead Perks 1.3.9, Repeat Action 2.2.3, Quick Transfer 1.9.2, Skill Speed Boost 1.11.2, and the pre-release Partner Overhaul 1.1.6, Harsh Wilds 0.11.9, Far Territory 0.1.12, Forest Lore 0.1.8, Utility Belt 0.1.7 and Sirus23 Mod Collection 1.22.11. The framework stops a broken card from freezing the board when you drag it and lets a mod's recipe ask for any oil. Advanced Copper Tools merges each armor piece into one card per piece whatever the metal, adds tin, tin bronze and white bronze shields, and its lamps take liquid oil (so does Community Mod Chest's Ceramic Lamp). Herbs and Fungi's herbal oils are no longer food. Water Driven Infrastructure's iron parts melt back into iron. Far Territory's traps say how often they catch, and Ginger Warmth is gone.

## [2.1.73] - 2026-10-22

### Changed

- **Refreshed the embedded mod suite.** Embeds CSFF Mod Framework 2.28.8, Herbs and Fungi 1.14.14, Advanced Copper Tools 1.18.12, Water Driven Infrastructure 1.12.13, Community Mod Chest 1.69.21, Homestead Perks 1.3.9, Repeat Action 2.2.3, Quick Transfer 1.9.2, Skill Speed Boost 1.11.2, and the pre-release Partner Overhaul 1.1.6, Harsh Wilds 0.11.9, Far Territory 0.1.11, Forest Lore 0.1.8, Utility Belt 0.1.7 and Sirus23 Mod Collection 1.22.10. Text fixes only: Community Mod Chest's stockpiles and jail ration are described as their pictures show them, Advanced Copper Tools' Tea Station names its Heavy Stones, Sirus23's Ferret says it eats cooked, boiled and dried meat as well as raw, and three mod list descriptions (Advanced Copper Tools, Herbs and Fungi, Homestead Perks) are brought up to date.

## [2.1.72] - 2026-10-22

### Changed

- **Refreshed the embedded mod suite.** Embeds CSFF Mod Framework 2.28.8, Herbs and Fungi 1.14.13, Advanced Copper Tools 1.18.11, Water Driven Infrastructure 1.12.13, Community Mod Chest 1.69.20, Homestead Perks 1.3.8, Repeat Action 2.2.3, Quick Transfer 1.9.2, Skill Speed Boost 1.11.2, and the pre-release Partner Overhaul 1.1.6, Harsh Wilds 0.11.9, Far Territory 0.1.11, Forest Lore 0.1.8, Utility Belt 0.1.7 and Sirus23 Mod Collection 1.22.9. A starting-location perk from a mod now starts you where it says, mod animals show a translated description in Chinese, Repeat Action no longer pours from a container you locked with Utility Belt and Quick Transfer leaves a locked card you click where it is, your Partner drinks from a Stream when Partners Drink From Lakes And Streams is on, Harsh Wilds lets you take down the Beast Totem, Forest Lore's deer at the Deer Lick can now be hunted, Sirus23's mouse raids no longer stop while the owl is on your board and a stocked Sheep Feeder keeps its feed when picked up, and Advanced Copper Tools, Herbs and Fungi, Community Mod Chest, Water Driven Infrastructure and Harsh Wilds get new or redrawn pictures.

## [2.1.71] - 2026-10-19

### Changed

- **Refreshed the embedded mod suite.** Embeds CSFF Mod Framework 2.28.7, Herbs and Fungi 1.14.12, Advanced Copper Tools 1.18.10, Water Driven Infrastructure 1.12.12, Community Mod Chest 1.69.19, Homestead Perks 1.3.7, Repeat Action 2.2.2, Quick Transfer 1.9.1, Skill Speed Boost 1.11.1, and the pre-release Partner Overhaul 1.1.5, Harsh Wilds 0.11.8, Far Territory 0.1.10, Forest Lore 0.1.7, Utility Belt 0.1.5 and Sirus23 Mod Collection 1.22.8. Homestead Perks' Well can finally be built, Herbs and Fungi adds herb grow bags for winter, Water Driven Infrastructure adds a Retting Pit and an Irrigation Channel, Community Mod Chest adds the Skylit Cave escape, a guarded crossing and Academy courses that teach a skill, Harsh Wilds adds the Lynx Cloak and a Dragon Charm, Far Territory has you build the way home from the island and no longer freezes when you boil sea water, Forest Lore adds a Deer Lick at the Mud Springs, Sirus23's fox helps you forage and its owl keeps the mice down, Utility Belt's worn tool mark no longer marks food and firewood, and Partner Overhaul adds an opt-in Ember Pot and expedition stories and makes "Talk about..." reachable from "Talk with".

### Fixed

- **The old copy of a mod you updated no longer stays in `BepInEx/mum_work/old` after you restart.** Windows does not let a running game delete a mod file it has loaded, so the copy an Apply replaced could not be removed until the game closed. Before, it stayed until you next updated that same mod. Now Mod Update Manager deletes it the next time the game starts. If the game closed partway through an update and the mod's own folder is missing, the old copy is moved back into `plugins` instead, so the mod is not lost.

## [2.1.70] - 2026-10-17

### Added

- **Update the whole suite by downloading only Mod Update Manager.** Replace Mod Update Manager with a newer one and start the game: the window opens on Install & Update with every suite mod you have that the new release updates already ticked, so one Apply Updates press finishes the job. Mods you do not have are never ticked.
- **Mod Update Manager tells you when a newer one is out.** An update check now also asks Nexus about Mod Update Manager's own page, in the same request it already sends. When a newer one is out, the top line of Install & Update says so with a Download button, and it leaves a small note in `BepInEx/config/` for the new one, which reads it on its first start and also tells you about any mod Nexus has newer than even the new release carries.

### Changed

- **Refreshed the embedded mod suite.** Embeds CSFF Mod Framework 2.28.7, Herbs and Fungi 1.14.11, Advanced Copper Tools 1.18.10, Water Driven Infrastructure 1.12.11, Community Mod Chest 1.69.18, Homestead Perks 1.3.6, Repeat Action 2.2.2, Quick Transfer 1.9.1, Skill Speed Boost 1.11.1, and the pre-release Partner Overhaul 1.1.4, Harsh Wilds 0.11.7, Far Territory 0.1.9, Forest Lore 0.1.6, Utility Belt 0.1.4 and Sirus23 Mod Collection 1.22.7. Long runs no longer freeze for a few seconds at every autosave, washing yourself at a river no longer empties the fuel of every card on the board, Herbs and Fungi's raw breads no longer bake into spoiled bread and four of its mushrooms show their Cook icon again, Far Territory's Brackwater Mouth and Driftwood Shore no longer get a blank Stone Pile, Far Territory adds swamp fever with a Cinchona Decoction to wear it down, fish gutting, cooked island food, salt boiled from sea water and an Island Start perk, and lit lanterns, candles, braziers, the cooking cauldron, the Portal and the Water Basin no longer swell over the card while their animation plays.

### Fixed

- **Deleting the profile you last compared with clears that comparison from the Settings tab.** Saving over it clears it too, since the saved snapshot is new.

## [2.1.69] - 2026-10-15

### Changed

- **Refreshed the embedded mod suite.** Embeds CSFF Mod Framework 2.28.5, Herbs and Fungi 1.14.9, Advanced Copper Tools 1.18.9, Water Driven Infrastructure 1.12.10, Community Mod Chest 1.69.17, Homestead Perks 1.3.5, Repeat Action 2.2.2, Quick Transfer 1.9.1, Skill Speed Boost 1.11.1, and the pre-release Partner Overhaul 1.1.3, Harsh Wilds 0.11.6, Far Territory 0.1.7, Forest Lore 0.1.5, Utility Belt 0.1.3 and Sirus23 Mod Collection 1.22.6. Advanced Copper Tools and Herbs and Fungi no longer add their own caves and forest clearings now that Far Territory covers that ground: their items come from vanilla places instead, and a save made inside one of the removed places loads at the vanilla place it was built from. Most mods also get a balance pass that brings their numbers closer to vanilla's.

---

## [2.1.68] - 2026-10-14

### Changed

- **Refreshed the embedded mod suite.** Embeds Herbs and Fungi 1.14.7, Advanced Copper Tools 1.18.7, Far Territory 0.1.5 and Sirus23 Mod Collection 1.22.4; every other suite mod is unchanged from 2.1.67. Spoilage now shows the bacteria icon and drying the hammer icon, as vanilla food does; berries, mushrooms and herbs taste of something when eaten straight, not only from a bowl; and meat dries at a quarter of the speed on the Herbs and Fungi Drying Tray (about a day for Bird Meat).

---

## [2.1.67] - 2026-10-14

### Changed

- **Refreshed the embedded mod suite.** Embeds CSFF Mod Framework 2.28.3, Herbs and Fungi 1.14.6, Advanced Copper Tools 1.18.6, Water Driven Infrastructure 1.12.8, Community Mod Chest 1.69.15, Homestead Perks 1.3.3, Repeat Action 2.2.2, Quick Transfer 1.9.1, Skill Speed Boost 1.11.1, and the pre-release Partner Overhaul 1.1.2, Harsh Wilds 0.11.4, Far Territory 0.1.4, Forest Lore 0.1.4, Utility Belt 0.1.3 and Sirus23 Mod Collection 1.22.3. The new versions keep the location cards still: people and animals still breathe and plants still sway. Herbs and Fungi 1.14.6 also stops Hemp Butter, raw pasties and a few other foods from rotting at once when they are made from an older ingredient.

---

## [2.1.66] - 2026-10-14

### Changed

- **Refreshed the embedded mod suite.** Embeds CSFF Mod Framework 2.28.3, Herbs and Fungi 1.14.5, Advanced Copper Tools 1.18.5, Water Driven Infrastructure 1.12.7, Community Mod Chest 1.69.14, Homestead Perks 1.3.3, Repeat Action 2.2.2, Quick Transfer 1.9.1, Skill Speed Boost 1.11.1, and the pre-release Partner Overhaul 1.1.2, Harsh Wilds 0.11.3, Far Territory 0.1.3, Forest Lore 0.1.3, Utility Belt 0.1.3 and Sirus23 Mod Collection 1.22.3. The new versions of Water Driven Infrastructure, Far Territory and Community Mod Chest make the animated water in their card art calmer: about half the speed and less strong.

---

## [2.1.65] - 2026-10-14

### Changed

- **Refreshed the embedded mod suite.** Embeds CSFF Mod Framework 2.28.3, Herbs and Fungi 1.14.5, Advanced Copper Tools 1.18.5, Water Driven Infrastructure 1.12.6, Community Mod Chest 1.69.13, Homestead Perks 1.3.3, Repeat Action 2.2.2, Quick Transfer 1.9.1, Skill Speed Boost 1.11.1, and the pre-release Partner Overhaul 1.1.2, Harsh Wilds 0.11.3, Far Territory 0.1.2, Forest Lore 0.1.3, Utility Belt 0.1.3 and Sirus23 Mod Collection 1.22.3. The new versions bring animated card art and subtle card motion, which need the framework 2.28.3 bundled here.

---

## [2.1.64] - 2026-10-13

### Changed

- **Refreshed the embedded mod suite.** Embeds CSFF Mod Framework 2.28.2, Herbs and Fungi 1.14.4, Advanced Copper Tools 1.18.4, Water Driven Infrastructure 1.12.5, Community Mod Chest 1.69.12, Homestead Perks 1.3.2, Repeat Action 2.2.2, Quick Transfer 1.9.1, Skill Speed Boost 1.11.1, and the pre-release Partner Overhaul 1.1.2, Harsh Wilds 0.11.2, Far Territory 0.1.1, Forest Lore 0.1.2, Utility Belt 0.1.2 and Sirus23 Mod Collection 1.22.2.
- **The suite is described as 15 mods.** The mod description, the README and the feature list said 9; the Install & Update tab has listed 15 rows since the six pre-release mods joined.
- **Utility Belt's row names what it bundles:** Repeat Action, Quick Transfer and Skill Speed Boost. The README says the same.
- **Disk cost of keeping previous versions, re-measured for all 15 mods:** about 232 MB (231,828,844 bytes, without the framework's `SpriteCache`, measured 2026-10-13), of which Far Territory is 73.6 MB. The old figure was about 131 MB for nine mods.

### Fixed

- **More failures leave a log line.** A failed conflict scan, a failed install step, and a few path or folder checks now write a line naming the mod or path. Nothing about what is installed or how an install proceeds changed.

---

## [2.1.63] - 2026-10-11

2.1.62 was built but never published on Nexus, so its changes are listed here with this release.

### Added

- **Six newer mods in the Install & Update tab.** Forest Lore, Far Territory, Harsh Wilds, Partner Overhaul, Sirus23 Mod Collection and Utility Belt now have rows labelled **(Pre-release)**. They install like any other suite mod, and Apply adds the CSFF Mod Framework when it is missing or older. Utility Belt includes its own Repeat Action; with both installed, BepInEx runs only the newer copy.
- **A Sort button on My Mods.** **Sort:** cycles Name (the default), Update status first, Endorsements and Author. Favorites stay on top in every order, and your choice is remembered between sessions. It sends nothing to Nexus.
- **NEW chips and a History button on My Mods rows.** A row shows **NEW: old to new** when a mod's installed version changed since the game last started, until you press **Mark all as seen**. **History** lists a mod's recorded changes, up to 20, with the date and whether they came from the startup scan or a suite Apply. The first start after updating records what is installed and shows nothing.
- **Read-only profiles in Settings.** Save your installed mods under a name, list saved profiles, and compare one with the current install (missing, extra, older, newer). A profile is a small text file you can copy to a friend. Profiles install and remove nothing.
- **"Loaded?" status and a load-order list.** Each My Mods row says whether BepInEx loaded a plugin from that mod's folder and, with the framework installed, whether it loaded the mod's data from there. **Show load order** on the Conflicts tab lists the loaded plugins. An unreadable list shows "unknown", never "not loaded".
- **The window speaks Chinese when the game does.** The whole window, status line and per-mod messages come from `Localization/SimpCn.csv` in a Chinese game. A line the window font cannot draw is shown in English instead of empty boxes. English players see no change.
- **An Endorse button on My Mods rows (opt-in).** Turn on `EnableEndorseButton` (off by default) and, with an API key set, rows with a Nexus ID get an **Endorse** button. It asks "Endorse (mod name) on Nexus with your account?" first, and only **Yes** sends one request that endorses that mod with your Nexus account. The mod's test suite checks the request it builds, and mutation testing shows each check failing when its rule is broken. Not yet seen working against Nexus or in a running game.
- **A "New and updated" filter on My Mods (opt-in).** With `EnableNexusDiscovery` on, it lists the most recently updated CSFF mods on Nexus that you do not have, with an **Open Nexus Page** button. It makes one list request when you first open it in a session and again on **Refresh**, never at startup. `DiscoveryFeedSize` (1 to 50, default 10) sets how many it asks for and shows. Not yet seen in a running game.
- **"Tested: EA x.y" under a mod's changelog.** When a mod's Nexus release notes have a "Compatible with" line naming a game build, the newest one shows under the changelog: green for your game version or newer, orange when older. It repeats what the author wrote; nothing is tested.
- **Confirmed conflicts.** Two plugin DLLs that register the same BepInEx plugin ID are found by reading the DLLs and listed first as `[Same plugin GUID]`. The name-based hints are muted and marked "(heuristic - check manually)".
- **Saving your Nexus API key checks it.** Save now shows "Key accepted", "Key rejected" or "Could not reach Nexus" under the field, instead of a bad key failing later on every row. The key is saved either way, and Nexus's reply is never read, saved or shown.
- **The README lists exactly what leaves your machine.** A Network section names each request, when it is sent and what it carries.
- **The Install & Update tab shows Mod Update Manager's own line,** with its version and a **Nexus page** button. It updates only from its Nexus page and cannot replace its own file; newer suite versions arrive inside each new release.
- **The "?" panel shows the bundled mod's own description,** read from inside Mod Update Manager, so it matches each bundle. `DetailsMaxChars` (default 2500) cuts long text with a pointer to the Nexus page.
- **A suite mod installed under another folder is seen before Apply adds a second copy.** A suite mod found in a folder like `plugins/Herbs_And_Fungi_1-14-0/Herbs_And_Fungi/` reads `[Installed elsewhere]` with that folder. Apply skips it and neither Select button picks it, because two copies can mix code and data from different versions.
- **A suite mod that needs another one brings it along.** Ticking Community Mod Chest also installs Advanced Copper Tools and the framework, whichever is missing or older than the bundled copy. The row is ticked for you, with a **Clear** button that says what will happen if you leave it out. If the framework fails, nothing after it is touched; if another mod fails, the mods that need it are skipped and **Retry failed** selects them again. Not yet seen in a running game.
- **A note when the installed framework is older than this bundle's.** The tab says so when your framework is older than the one packed into this release while some content mods are current, and points at the framework's row. It is a note only; nothing is selected for you.
- **Keep the previous version, and Roll back (off by default).** `KeepPreviousSuiteVersion` makes Apply keep the copy it replaces in `BepInEx/mum_work/kept/`, out of the game's reach. A row with a kept copy shows `[Previous: <version>]` and a **Roll back** button. `KeptVersions` (1 to 3, default 1) sets how many are held. Measured at 131,396,835 bytes for all nine suite mods on a developer install (2026-10-01, without `SpriteCache`); 2.1.64 re-measures it for all 15. The mod's test suite builds kept copies, prunes, rolls back and refuses made-up bad paths on scratch folders, and mutation testing shows each check failing when its rule is broken; a rollback in a
  running game has not been checked yet.
- **An update check asks Nexus once, and can run without an API key.** One public request now names every mod being checked, with no key. Only a mod it cannot settle is asked about separately, which needs a key. A mod it cannot settle is never shown as up to date, and a hidden or removed mod is offered no update. **Check for updates without an API key** (`UsePublicEndpointWithoutKey`, off by default) lets a player with no key check too. Not yet seen in a running game.
- **Every request says what is asking,** with `Application-Name: Mod_Update_Manager` and `Application-Version` headers, as Nexus's API policy asks.

### Changed

- **Refreshed the embedded mod suite.** Embeds CSFF Mod Framework 2.28.0, Herbs and Fungi 1.14.1, Advanced Copper Tools 1.18.1, Water Driven Infrastructure 1.12.2, Community Mod Chest 1.69.6, Homestead Perks 1.3.1, Repeat Action 2.2.1, Quick Transfer 1.9.0, Skill Speed Boost 1.11.0, and the pre-release Partner Overhaul 1.1.0, Harsh Wilds 0.10.0, Far Territory 0.1.0, Forest Lore 0.1.0, Utility Belt 0.1.1 and Sirus23 Mod Collection 1.22.0. Some of these mods' newest changelog sections were still marked Unreleased when packed, so they are embedded under the version shown; each mod's own changelog lists everything up to it. Among the larger changes:
  - Herbs and Fungi: Chaga and Chaga Tea, Plant Ginseng, Plant Yarrow and Plant Peanuts blueprints, spent mushroom logs that give back wood, teas that dose you once when you drink them, and immune boosts that wear off instead of stacking.
  - Advanced Copper Tools: an Iron Large Saw, a Copper Shield, panning for stream tin, copper fires that behave like fires, any lamp oil for the lantern, brazier and oil flask, and sheets that keep the metal they were made from.
  - Community Mod Chest: friendship with the Miller, the Weaver and the Apothecary (chatting, trading and gifts), evenings at the Inn, new pigments and dyeable garments, and the Miller and Weaver keeping their Inn evenings and Academy afternoons.
  - Quick Transfer: a Tag Filter and a Prioritize Most Spoiled option.
  - CSFF Mod Framework: three new options for mod authors. No suite mod uses them yet, so play is unchanged.

  Water Driven Infrastructure 1.11.3, Homestead Perks 1.2.4, Repeat Action 2.1.6 and Skill Speed Boost 1.10.6 are re-embedded at the same versions as 2.1.61.

### Fixed

- **Status lines from the update check now show in Chinese in a Chinese game.** They stayed English because the font check ran outside the moment Unity allows it. The font is now read once when the window first draws. English players see no change. Not yet seen in a running Chinese game.
- **Apply Updates never leaves a mod half-replaced.** Each mod is unpacked and checked in a staging folder, and the installed copy is swapped out only once the new one is complete. A file held open by another program or locked by antivirus now leaves your installed copy exactly as it was, and says so. `[Install Incomplete]` now means only the rare case where the mod's folder could not be put back; your previous copy is kept and the next Apply restores it.
- **The update's working folders are outside `BepInEx/plugins/`.** A half-unpacked copy left inside `plugins/` would have been loaded and listed as a second copy of the mod. Staging and replaced copies now live in `BepInEx/mum_work/`, where nothing loads them. If a folder cannot move between the two (for example when `plugins` is a link to another drive), that session unpacks inside `plugins/` instead and the log says so once. Leftovers from earlier builds are cleaned up the next time that mod is applied.
- **Apply Updates no longer freezes the game while it installs.** Installing all nine suite mods used to stop the game drawing for 1.7 to 4.8 seconds on a busy machine. Apply now works a few files at a time, the window keeps drawing and the status line says what it is doing. A batch takes a little longer on the clock. A game closed partway still leaves either the old copy or the new one, whole.
- **A rate-limited update check is retried once by itself,** after five seconds. Only a second refusal needs the Re-check Rate-Limited button.
- **Mapping rows that only repeat the built-in list are removed.** Rows earlier versions wrote into `ModUpdateManager_Mappings.json` overrode the built-in list, so a later correction to it would not have reached you. Rows you set to a different ID, and rows for mods the list does not know, are kept.
- **The window opens by itself at most once per session, and a check no longer moves you to another tab.** Only the startup check can open it, and only when it finds an update. `OpenWindowOnUpdates` (on by default) turns even that off.
- **A version whose release notes hold square brackets is no longer missing from the changelog panel.** The panel used to skip any version with a `[` or `]` in a note. Escaped characters in Nexus replies, such as a curly apostrophe or a quotation mark, are now read correctly too.
- **A mod that failed in an Apply can be retried without restarting the game.** The restart banner now shows **Retry failed (N)**, which applies the failed rows again. A mod whose installed copy is newer than the bundled one, or whose bundled copy cannot be read, is still skipped.
- **Check for Updates now really asks Nexus.** The Check for Updates and Re-check Rate-Limited buttons could answer from the 24-hour cache, so a release from this morning did not show. Both now always ask Nexus, which spends API quota even when the cache holds an answer. The startup and background checks still use the cache when `CachingEnabled` is on.

## [2.1.61] - 2026-09-26

### Changed

- **Refreshed the embedded mod suite with CSFF Mod Framework 2.26.12.** Thanks to Chiwei, whose
  report is behind the fix: with WikiMod installed, its Stomach details no longer vanish once a
  Giant Stomach character (Community Mod Chest) eats past 200.

  The other eight suite mods are re-embedded at the same versions as 2.1.60.

## [2.1.60] - 2026-09-26

### Changed

- **Refreshed the embedded mod suite with Advanced Copper Tools 1.16.10.** Thanks to Chiwei,
  whose report is behind both fixes:
  - Vanilla fires keep their own capacity again (Campfire 600, Fireplace 1200, Fire Pit 2400,
    Oven 1200). Up to 1.16.9 Advanced Copper Tools raised every fire to 2580, gave the Sauna
    Stove an inventory that took food, and turned the Hearth's two slots into a weight
    inventory.
  - The Copper Cauldron weighs 1200 like the Clay Cauldron, so it needs a Fireplace or a Fire
    Pit and the Oven refuses it; a full Copper Tea Kettle needs a Fireplace, Fire Pit or Oven.
  - A pile of mixed Metal Sheets (and Stove Top Molds, shaped pan heads and Copper Nails) can be
    opened, so you can pick the bronze sheet a recipe needs.

  The other eight suite mods are re-embedded at the same versions as 2.1.59. Advanced Copper
  Tools' own changelog has the full list.

## [2.1.59] - 2026-09-26

### Changed

- **Refreshed the embedded mod suite.** Re-embeds CSFF Mod Framework 2.26.11, Community Mod Chest
  1.68.45, Advanced Copper Tools 1.16.9, Herbs and Fungi 1.13.7, Water Driven Infrastructure
  1.11.3, Skill Speed Boost 1.10.6 and Repeat Action 2.1.6. With them:
  - Community Mod Chest's trait rebalance by Chiwei, the new Giant Stomach trait, village
    interiors that work like a cabin room, and a fireplace you can build in the Jail Cell.
  - Opening the Inn Keeper's chest no longer counts as theft.
  - Mod map tiles no longer grow a second pond, river or tree, and one an older save already has
    disappears when you travel onto that tile.
  - "Return to Portal" works after loading a save or restarting the game, and GIF card
    animations play.
  - Dismantling a Drying Stack or Drying Tray (Herbs and Fungi), or packing up a market stall or
    the outfit wardrobe (Community Mod Chest), no longer destroys what is on or in it.
  - Copper nuggets from self-smelting copper items get the forge's quality floor (Water Driven
    Infrastructure).
  - A perk's starting skill bonus is no longer multiplied by your XP settings (Skill Speed Boost).
  - Repeated group actions count flavour, spices and time the way the game's own button does
    (Repeat Action).

  Homestead Perks and Quick Transfer are re-embedded at their current versions. Each mod's own
  changelog has the full list.

### Fixed

These change Mod Update Manager's own behaviour.

- **"Quit Game (then relaunch from Steam)" now relaunches Card Survival.** The button shown after
  a suite install asked Steam to run app 1413240, which is not this game, so Steam tried to start
  something else while the game quit. It now uses the game's own id, 2868860.
- **"Select All" then "Apply Updates" no longer downgrades a mod.** A mod whose installed version
  is newer than the copy bundled in Mod Update Manager (for example one you updated from Nexus
  after this Mod Update Manager was released) shows `[Up to Date]`, but Select All still selected
  it and Apply replaced it with the older bundled copy. Apply now leaves such a mod as installed,
  and does the same for a row whose bundled copy could not be read (`[Unknown]`). Reinstalling the
  same version still works, as a repair. The done line lists what was skipped and the log says why.
- **The done line is shown after an install that needs a restart.** When at least one mod
  installed, the restart banner hid the "Done: N installed, M failed" line, so a failure in the
  same batch never showed. It now appears under the banner.
- **A bundled mod that cannot be extracted no longer deletes the installed copy.** Apply cleared
  the mod's folder before reading the bundled archive, so an archive it could not read (missing,
  truncated, or compressed in a way the in-game reader does not support) left the folder empty.
  The whole archive is now checked first, and nothing is deleted unless all of it can be
  extracted. A missing bundled archive is now logged as an error; before, it showed only in the
  status line.
- **`[Install Incomplete]` now also catches a file that landed short.** The check after extracting
  confirmed each file existed but not its size, although its own description said it caught
  zero-length files. It now compares every file's size with the bundled copy.
- **An update check can no longer hang for the rest of the session.** Nexus requests had no
  timeout, so one that never answered kept the check running forever: the Check for Updates button
  stayed greyed out and background checks stopped, with nothing in the log. Requests now give up
  after 30 seconds and count as a failed check.
- **Checking for updates no longer fills your mappings file.** Every successful check copied that
  mod's Nexus ID into `ModUpdateManager_Mappings.json`, rewriting the file each time. Entries there
  override the built-in list of known mods, so a correction to that list in a later version would
  never have reached you. The Settings tab's Current Mappings now holds only the ones you add; rows
  that earlier versions added automatically stay until you remove them there.
- **Community Mod Chest, Homestead Perks and Sirus23 Mod Collection are now checked for updates.**
  The built-in list of known Nexus mods stopped before these three were published, and none of
  them names its Nexus page in its own `ModInfo.json`, so the My Mods tab listed them as Unmapped
  and never told you about a new version. They are now recognised automatically.
- **The README's compatibility line now reads EA 0.68.** It named the 0.68a hotfix after the game
  had moved to 0.68b. Mod Update Manager runs on both, so the line now names the game version
  without a hotfix letter.

## [2.1.58] - 2026-09-23

### Changed

- **Refreshed the embedded mod suite.** Re-embeds Herbs and Fungi 1.13.6 and Quick Transfer
  1.8.1. With them:
  - The ground King Oyster card no longer has a hole through the middle of its mushroom pile.
  - Quick Transfer leaves a warning in the log when it has to skip a transfer because it cannot
    read the clicked card, instead of skipping silently.

  The other seven suite mods are re-embedded at their current versions. No change to Mod Update
  Manager's own behaviour.

## [2.1.57] - 2026-09-23

### Changed

- **Refreshed the embedded mod suite.** Re-embeds CSFF Mod Framework 2.26.5. With it:
  - Leaving the Community Mod Chest Village for the first time after starting the game no longer
    throws an error, and the game keeps updating how full each location is for the rest of the
    session (the weight bar, and the checks and paused rates that read it).

  The other eight suite mods are re-embedded at their current versions. No change to Mod Update
  Manager's own behaviour.

## [2.1.56] - 2026-09-23

Thanks to Chiwei, whose question about the Herbalism graduate led to the Community Mod Chest fix
in this update.

### Changed

- **Refreshed the embedded mod suite.** Re-embeds CSFF Mod Framework 2.26.4 and Community Mod
  Chest 1.68.41. With them:
  - The Herbalism graduate now really doubles your foraging. It never had.
  - A guard who sees you attack another guard reacts straight away instead of at its next turn.
  - The framework runs a mod's extra effect for every card of a stack action, not only the
    first. No card in the released mods offered such a stack button, so no player lost anything.
  - The credits in the bundled Community Mod Chest and framework READMEs and art credits now
    name Chiwei.

  The other seven suite mods are re-embedded at their current versions. No change to Mod Update
  Manager's own behaviour.

## [2.1.55] - 2026-09-23

Thanks to Chiwei, whose reports and trait designs are behind the Community Mod Chest
changes in this update.

### Changed

- **Refreshed the embedded mod suite** (this entry also covers the unpublished 2.1.53 and 2.1.54
  repacks). Re-embeds Community Mod Chest 1.68.39. With it:
  - Trait conditions such as Nyctophobia and Nightcrawler's Sunlight Exposure now always match what
    a reload would show.
  - Nightcrawler's sun works again: it had been reading a base-game stat that stays at zero all day.
  - Spiritually Troubled and Harmonious follow Chiwei's design.
  - Abundant Growth no longer starts you with seeds.

  All nine suite mods were rebuilt against the base game's EA 0.68a update. Herbs and Fungi carries
  a repaired card image. The other suite mods are re-embedded at their current versions.

## [2.1.52] - 2026-09-22

### Changed

- **Refreshed the embedded mod suite.** Re-embeds CSFF Mod Framework 2.26.3 and Community Mod Chest
  1.68.38, both carrying new artwork by Chiwei: 37 perk icons and 16 trait-status icons that
  replace borrowed vanilla sprites, plus new Portal Kit and placed Portal art. Community Mod Chest
  1.68.38 also fixes a wedge at character creation for the Deadly Disease trait. The other seven
  suite mods are re-embedded unchanged.

## [2.1.51] - 2026-09-19

### Changed

- **Refreshed the embedded mod suite.** Re-embeds CSFF Mod Framework 2.26.2, Community Mod Chest
  1.68.36, Herbs & Fungi 1.13.5 and Skill Speed Boost 1.10.5 after their latest deploy. The other
  five suite mods are embedded at the same versions as 2.1.50. No change to Mod Update Manager's
  own behaviour.

---

## [2.1.50] - 2026-09-19

### Changed

- **Refreshed the embedded mod suite for the Nightcrawler trait.** Community Mod Chest 1.68.36 is
  re-embedded: a new character-creation trait built from Chiwei's Nightcrawler design,
  replacing the retired Sensitive Skin. The other eight suite mods are embedded at the same
  versions as 2.1.49. No change to Mod Update Manager's own behaviour.

---

## [2.1.49] - 2026-09-19

### Changed

- **Refreshed the embedded mod suite.** Re-embeds CSFF Mod Framework 2.26.2 (fixes actions
  permanently freezing with "I can't do two things at once..." right after an autosave),
  Community Mod Chest 1.68.35 (trait rework), Herbs & Fungi 1.13.5 and Skill Speed Boost 1.10.5,
  which had moved ahead of the 2.1.48 embed. The other five suite mods are embedded at the same
  versions as 2.1.48. No change to Mod Update Manager's own behaviour.

---

## [2.1.48] - 2026-09-18

### Changed

- **Refreshed the embedded mod suite with new card art.** Three mods are re-embedded:
  - **Community Mod Chest 1.68.32:** fifteen cards that were showing another object's picture now
    have their own.
  - **Advanced Copper Tools 1.16.8:** Salt-Cured Meat has its own picture.
  - **Herbs & Fungi 1.13.4:** Truffle Butter, Hemp Stalks and the Apothecary Shelf have their own
    pictures.

  The other six suite mods are embedded at the same versions as 2.1.47. No change to Mod Update
  Manager's own behaviour.

---

## [2.1.47] - 2026-09-18

### Changed

- **Refreshed the embedded mod suite.** Community Mod Chest 1.68.31 is re-embedded: the Miller's
  Inn, Academy and Cottage portraits now show the same man as his village portrait, each set in the
  room that location's card shows. The other eight suite mods are embedded at the same versions as
  2.1.46. No change to Mod Update Manager's own behaviour.

---

## [2.1.46] - 2026-09-18

### Changed

- **Refreshed the embedded mod suite.** Herbs and Fungi 1.13.3 is re-embedded with finished art for
  five cards that had been showing a placeholder, and Homestead Perks 1.2.4 now tags its perks
  "[HSP]" under CSFF Mod Framework 2.26.0's perk origin tag instead of falling back to "[HP]". The
  other seven suite mods are embedded at the same versions as 2.1.45. No change to Mod Update
  Manager's own behaviour.

---

## [2.1.45] - 2026-09-18

### Changed

- **Refreshed the embedded mod suite.** Advanced Copper Tools 1.16.7 and Water Driven
  Infrastructure 1.11.2 are re-embedded. Both releases only shrink their standalone downloads and
  correct their README version history; neither changes gameplay. The other seven suite mods are
  embedded at the same versions as 2.1.44. No change to Mod Update Manager's own behaviour.

---

## [2.1.44] - 2026-09-18

### Changed

- **Refreshed the embedded mod suite.** Community Mod Chest 1.68.30 is re-embedded with revised art
  for the Miller and Weaver at-home portraits and both Village Home Sign faces. Five of its images,
  and oversized art in Advanced Copper Tools and Water Driven Infrastructure, were also brought down
  to the 512-wide size every other card uses. Herbs and Fungi 1.13.2 picks up the Drying Kit perk's
  missing `EquippedCardsWarpType` key. The suite ZIPs were already packaged at reduced resolution,
  so this does not change Mod Update Manager's own download size. No change to its behaviour.

---

## [2.1.43] - 2026-09-17

### Changed

- **Refreshed the embedded mod suite.** Community Mod Chest 1.68.30 is re-embedded without the
  temporary trait diagnostics tracer, which only ran when a debug setting was switched on, so
  players see no difference. The other eight suite mods are embedded at the same versions as
  2.1.42. No change to Mod Update Manager's own behaviour.

---

## [2.1.42] - 2026-09-17

### Changed

- **Refreshed the embedded mod suite.** The Install & Update tab now installs CSFF Mod Framework
  2.26.0 (mod perks show which mod they come from, e.g. " [CMC]", at character creation and on
  the character sheet; NPC and animal schedules keyed to the hour of day now run at their intended
  clock times), Community Mod Chest 1.68.30 (Agoraphobia, Lunacy, Sensitive Skin, Insomniac,
  Drunkard, Lactose Intolerant and Seasonal Allergies now do what their descriptions say; Sinker
  and Swimmer affect swimming; the Aid perks hold their bonus), Herbs & Fungi 1.13.2 and Skill
  Speed Boost 1.10.4. No change to Mod Update Manager's own behaviour.

---

## [2.1.41] - 2026-09-15

### Fixed

- **`PluginMetadataReader`'s CustomAttribute-row parser could silently miss a real `[BepInPlugin]`/
  `[BepInDependency]` declaration with zero diagnostic trail.** A malformed metadata row hit a bare
  `catch { continue; }` (no log call), which read exactly like "this DLL doesn't declare that
  attribute" - indistinguishable from a genuine absence. Found by `/audit-mod`'s D17 check
  (silent-catch-on-a-reflection-path) against the Conflicts tab's Dependencies sub-section, added
  since the last code-quality pass. Now counts skipped rows and logs one aggregated
  `LogDebug` breadcrumb per scan (`"skipped N malformed CustomAttribute row(s) in '<dll>'"`) instead
  of staying silent - no behavior change, Debug-level only, invisible under BepInEx's default log
  filter. Audit re-run clean: 0 CRITICAL, 1 WARNING remaining (a cosmetic display-name fallback with
  no data-loss risk); both recurring-bug-class gates (`EmbeddedZipCurrency.Tests.ps1`,
  `Deploy-Mods.Tests.ps1`) re-verified green against the current 9-mod bundle.

---

## [2.1.40] - 2026-09-13

### Changed

- **Refreshed the embedded mod suite bundle so Community Mod Chest 1.68.24 includes the Town
  Achievement Board.** 2.1.39's copy of CMC 1.68.24 was packed before the board's return landed
  under that same version number (the known gap noted under 2.1.39). The board is back in the
  Village Inn with all eleven achievements, each marked unclaimed or earned and with a running
  count on the multi-part ones, and has not yet been played in-game. The Jail Cell and the Village
  Hall Boards room also gain the room descriptions they were missing. Bundled versions, read back
  from the embedded ZIPs: CSFF Mod Framework 2.25.32, Herbs & Fungi 1.13.0, Advanced Copper Tools
  1.16.6, Water-Driven Infrastructure 1.11.1, Community Mod Chest 1.68.24, Homestead Perks 1.2.3,
  Repeat Action 2.1.5, Quick Transfer 1.8.0 and Skill Speed Boost 1.10.2. No change to this mod's
  own code.

## [2.1.39] - 2026-09-12

*(Rollup entry, added 2026-09-13: 2.1.38 (2026-09-11) and 2.1.39 (2026-09-12) were embedded-suite
refreshes and version-string steps with no changes to this mod's own code. The bundled versions
below were read back from the 2.1.39 embedded ZIPs rather than inferred.)*

### Changed

- **Refreshed the embedded mod suite bundle.** Against 2.1.37: CSFF Mod Framework
  2.25.30 -> 2.25.32, Water-Driven Infrastructure 1.11.0 -> 1.11.1, and Community Mod Chest
  1.68.23 -> 1.68.24. The other six are unchanged: Herbs & Fungi 1.13.0, Advanced Copper Tools
  1.16.6, Homestead Perks 1.2.3, Repeat Action 2.1.5, Quick Transfer 1.8.0 and Skill Speed Boost
  1.10.2. The changes a player is most likely to notice: with WikiMod 3.5.1 installed on EA 0.67i,
  one outdated WikiMod patch no longer takes 23 of its other patches down with it, so its card
  stat tooltips should return (framework 2.25.31, not yet confirmed in-game); the suite writes far
  fewer lines to `LogOutput.log` at load (framework 2.25.32, Water-Driven Infrastructure 1.11.1);
  four Community Mod Chest cards that drew with no art, including the spring ford flood and the
  autumn deadfall blocking the road, now show their images; and two CMC recipe unlock hints that
  named a material the recipe never needed now name what it actually wants (CMC 1.68.24). Each
  mod's own CHANGELOG.md carries the full list.
- **Known gap in 2.1.39's copy of Community Mod Chest 1.68.24:** it was packed before the Town
  Achievement Board's return landed under that same version number, so the CMC inside 2.1.39 does
  not include the board. 2.1.40 carries it.

## [2.1.37] - 2026-09-10

*(Rollup entry, added 2026-09-11: 2.1.33, 2.1.34, 2.1.36 and 2.1.37 were embedded-suite refreshes
and version-string steps with no changes of their own, so every change below first shipped in
2.1.35 (2026-09-09). The bundled versions under "Changed" are the suite as it stands in 2.1.37,
read back from the embedded ZIPs rather than inferred.)*

### Added

- **Dependency validator in the Conflicts tab** (N6,
  `Documentation/Plans/Mod_Update_Manager/Audit_Remediation_Plan.md`). A new "Dependencies"
  sub-section flags any `[BepInDependency]` declared by an installed plugin whose target GUID is
  not among the installed `[BepInPlugin]` GUIDs. Hard dependencies are listed first and labelled
  distinctly from soft ones, because the consequences differ: BepInEx refuses to load a plugin
  whose hard dependency is missing, while a missing soft dependency only means the dependent
  loads without that integration. A declared minimum version is shown when the declaration
  carries one. The section renders nothing when every declared dependency resolves, and the whole
  sub-section is gated behind the existing `ShowConflictWarnings` setting like the rest of that
  tab.

  The declarations are read directly out of each DLL's **CLI metadata tables**
  (`PluginMetadataReader.cs`): a hand-written PE -> CLI header -> `#~` table walk that resolves
  `CustomAttribute` rows and decodes their `#Blob` fixed arguments. Nothing is loaded, executed,
  or locked - `Assembly.LoadFrom` on arbitrary third-party plugin DLLs would run their module
  initializers, pin the files for the process lifetime, and is exactly the stability regression a
  utility mod must not introduce; `System.Reflection.Metadata` is not available on net48 under
  the game's Mono runtime and shipping it was out of scope. Only the metadata region is buffered,
  never the whole file: the reference plugins tree holds 55.3 MB of DLL bytes but just 2.4 MB of
  metadata, most of the difference being this mod's own embedded suite ZIPs. Every failure mode
  is soft and per-DLL - a native, packed, or unreadable DLL logs at Debug and is skipped, and the
  scan can never throw into the tab.

  Two details that are easy to get wrong and are handled explicitly: a `[BepInDependency("guid")]`
  argument is **not** an IL string literal, so it lives in the `#Blob` heap as a UTF-8 SerString
  and not in the UTF-16-LE `#US` heap (byte-verified against `Herbs_And_Fungi.dll`: one UTF-8
  occurrence, zero UTF-16-LE); and `BepInDependency` has two constructors, so hard/soft is decided
  from the ctor's parameter KINDS rather than argument position - the `(string, string)` overload
  is a minimum-version form that BepInEx treats as a hard dependency, not a flags value.

  Measured against the live BepInEx tree with the built assembly: 37 DLLs read (25 plugins,
  12 core), 0 unreadable, 21 installed plugin GUIDs, 19 dependency declarations across 13 plugins,
  in ~180 ms for a cold scan; the result is cached and invalidated on mod rescan, never recomputed
  per frame. That scan found one genuinely unsatisfied declaration on the reference install:
  WikiMod declares a soft dependency on `ModCore`, but the installed Pikachu ModCore registers as
  `Pikachu.CSFF.ModCore`, so WikiMod's declaration never resolves and BepInEx does not order the
  two. In-game confirmation of the rendered sub-section is routed to `/playthrough-test-plan`.

- **"Re-check Rate-Limited" button** (N5, `Documentation/Plans/Mod_Update_Manager/Audit_Remediation_Plan.md`).
  A mod whose most recent Nexus check hit HTTP 429 is now marked with a new
  `InstalledModInfo.RateLimited` flag - set only on that specific outcome (never derived from
  the "Rate limited - try again later" display string), and cleared the moment that mod's next
  check succeeds. The My Mods tab now shows a banner with a count and a "Re-check Rate-Limited"
  button whenever any row carries the flag; clicking it re-runs the same staggered 0.5s-apart
  check used by "Check for Updates", but scoped to only the rate-limited subset - every other
  mod's last result is left untouched. `UpdateChecker`'s per-mod network loop was factored out
  into a shared `RunChecksCoroutine` so the full check and this filtered re-check can't drift
  apart. This is distinct from the separate Medium-Term "429 auto-backoff" idea, which is not
  built here and stays in `Documentation/Ideas/Mod_Update_Manager/IDEAS.md`. Forcing a real 429
  requires hammering the Nexus API and was not attempted; verification is that the button is
  correctly gated on the flag and re-runs only the flagged rows - routed to
  `/playthrough-test-plan` for an in-game pass.

- **Search filter persists across window close/reopen** (N4,
  `Documentation/Plans/Mod_Update_Manager/Audit_Remediation_Plan.md`). The My Mods tab's search
  filter is now saved to the existing mod-preferences file as a reserved `_searchFilter` key
  alongside the per-mod ignore/favorite/notes entries, and restored when the window is
  re-initialized - previously it was a session-only field, reset to empty every time the window
  was closed (F3) and reopened. Saved on every edit and on Clear, mirroring how favorites/notes
  already persist.

- **Suite-install completeness verification** (N2, `Documentation/Plans/Mod_Update_Manager/Audit_Remediation_Plan.md`).
  `ModSuiteExtractor.Extract` now walks the ZIP entry list a second time after extracting and
  confirms every non-directory entry actually exists on disk, instead of reporting success on
  the strength of the copy loop finishing with no exception thrown. A missing file logs each
  path at `LogWarning`, logs a summary at `LogError`, and returns `false` with an
  `[Install Incomplete]` status message and count. The Install & Update tab's per-mod badge now
  shows `[Install Incomplete]` (reusing the existing error label style) instead of silently
  reverting to `[Up to Date]` on the next version-status refresh - `SuiteVersionReader.RefreshAll`
  recomputes that badge from `ModInfo.json` alone, so completeness is now tracked as a separate
  `SuiteModEntry.LastInstallIncomplete` flag that refresh does not touch. The positive path (a
  clean install still shows the success badge) is unchanged.

- **Stale-framework banner** (N7, `Documentation/Plans/Mod_Update_Manager/Audit_Remediation_Plan.md`).
  The My Mods tab now renders a distinct banner at the top (alongside the existing rate-limited
  banner) when the installed CSFF Mod Framework (Nexus ID 30) is behind the newest version
  already known from the normal per-mod update check - no new network call. It names the
  installed and available versions and points the player at the "All"/"Updates Available"
  filters to update it. Uses `VersionComparer.NeedsUpdate` (never a string compare) and renders
  nothing when the framework is not installed, has not been checked yet, the last check failed,
  or it is already current. Localized key `Mod_Update_Manager_FrameworkStale` added to both
  `SimpEn.csv`/`SimpCn.csv` for parity, though (like the rest of this mod's OnGUI strings) the
  banner text itself is not yet routed through the game's localization dictionary.

### Changed

- **Refreshed the embedded mod suite bundle** to the fleet releases current as of 2026-09-10
  (bundled versions read back from the embedded ZIPs, not inferred): CSFF Mod Framework
  2.25.23 -> 2.25.30, Community Mod Chest 1.68.16 -> 1.68.23, Herbs & Fungi 1.10.16 -> 1.13.0,
  Advanced Copper Tools 1.16.3 -> 1.16.6, Water-Driven Infrastructure 1.10.19 -> 1.11.0,
  Quick Transfer 1.7.7 -> 1.8.0, Repeat Action 2.0.2 -> 2.1.5, and Skill Speed Boost
  1.9.7 -> 1.10.2. Homestead Perks is unchanged at 1.2.3. The changes a player is most likely
  to notice: a refused drag-and-drop no longer destroys the dragged card and pays nothing
  (framework 2.25.29), travel buttons that rendered and clicked but did nothing now work
  (2.25.30), installing Community Mod Chest no longer makes Advanced Copper Tools' Copper Sheet
  blueprint impossible to research and stall 21 downstream recipes (CMC 1.68.17), the Iron
  Fishing Rod no longer breaks on its first cast (CMC 1.68.18), and Herbs & Fungi ingredients
  now actually contribute flavour in stews, where 91 entries meant as "strong" had been inert
  (H&F 1.13.0). Quick Transfer, Repeat Action and Skill Speed Boost each gained a batch of
  opt-in settings. Each mod's own CHANGELOG.md carries the full list, including which entries
  its authors marked as not yet confirmed in-game.

### Fixed

- **Suite install no longer orphans a locked file silently** (`ModSuiteExtractor.cs`, finding G2
  of the 2026-09-07 `/code-quality` pass). The pre-extract wipe loop caught a failed
  `File.Delete` at `LogDebug`, which BepInEx suppresses by default, then continued and still
  reported the mod installed successfully - so a stale JSON left behind by a locked file could
  keep a live UniqueID in the plugin folder and produce the duplicate-UniqueID class of bug
  (blueprint research resets, crafted items rejected) with nothing in the log. The catch now
  logs at `LogWarning`, matching `SuiteVersionReader`'s handling of the same failure class in
  this mod. Cardinality is bounded by the file count of the one folder being wiped.
  Recorded here rather than in `.audit/` because this mod gitignores that folder.

### Documentation

- **Player-facing text corrections** (no code change), closing the three open audit Warnings
  plus the N3 row of `Documentation/Plans/Mod_Update_Manager/Audit_Remediation_Plan.md`:
  the `ModInfo.json` Description now names the Install & Update suite installer, which is the
  flagship feature and was absent from the player-facing blurb; `README.md`'s compatibility
  label moves off the stale EA 0.65 to EA 0.67i; `FEATURES_IMPLEMENTED.md` calls the bundle
  9 mods rather than 8 (`SuiteModRegistry.All` and `Pack-Suite.ps1` both list 9); and
  `README.md`'s feature list now enumerates the shipped four-tab layout
  (Install & Update / My Mods / Conflicts / Settings) instead of the pre-2.1.5 flat tab set.

## [2.1.32] - 2026-08-31

*(Rollup entry, added retroactively 2026-09-01: versions 2.1.25-2.1.31 (2026-08-24 to 2026-08-30)
shipped as suite-refresh and version-string steps with no changelog entries, under placeholder
commit messages. This entry covers the full jump from 2.1.24; the 2026-09-01 fleet feature audit
flagged the gap.)*

### Changed

- **Refreshed the embedded mod suite bundle** to the fleet releases current as of 2026-08-31
  (bundled versions read back from the embedded ZIPs, not inferred): Community Mod Chest
  1.68.1 -> 1.68.16 (NPC movement/scheduler fixes, notably partners no longer stranded when the
  player is indoors), CSFF Mod Framework 2.25.7 -> 2.25.23 (notably the `TryRemoveCard`
  coroutine-drive fix in 2.25.22 - reflection-resolved card removal previously succeeded silently
  without removing anything, affecting WorldMap live-trim, CMC tree respawn, and Sirus23 sheep-pen/
  wolf upkeep - plus WorldMap clone-environment drop trimming and travel catch-up batching),
  Advanced Copper Tools 1.16.1 -> 1.16.3 (encounter-path performance pass), and Herbs & Fungi
  1.10.14 -> 1.10.16 (forage-table double-counting fix + `ForageDropDensityScale` config). The
  other five bundled mods are unchanged from 2.1.24: Quick Transfer 1.7.7, Repeat Action 2.0.2,
  Skill Speed Boost 1.9.7, Water-Driven Infrastructure 1.10.19, Homestead Perks 1.2.3.

---

## [2.1.24] - 2026-08-24

### Changed

- **Refreshed the embedded mod suite bundle** to pick up two fleet releases that shipped after the 2.1.23 repackage: Community Mod Chest 1.68.1 (Quiet Village character perk : stands down the Watch and keeps NPCs home : plus an NPC scheduler performance pass) and CSFF Mod Framework 2.25.7 (fixes a Portal Hub travel map-overlap/board-corruption bug introduced upstream, adds the `Reflect.IsAlive` helper CMC's scheduler pass relies on). The other 7 bundled mods (Advanced Copper Tools, Herbs & Fungi, Quick Transfer, Repeat Action, Skill Speed Boost, Water-Driven Infrastructure, Homestead Perks) are unchanged from 2.1.23.

---

## [2.1.23] - 2026-08-23

### Changed

- **Repackaged the embedded mod suite bundle** used by the Install & Update tab : refreshed all 9 embedded suite ZIPs with each mod's latest release as of 2026-08-23: Advanced Copper Tools 1.16.1, Community Mod Chest 1.67.6, Herbs & Fungi 1.10.14, Quick Transfer 1.7.7, Repeat Action 2.0.2, Skill Speed Boost 1.9.7, Water-Driven Infrastructure 1.10.19, Homestead Perks 1.2.3, and CSFF Mod Framework 2.25.3 : replacing the versions bundled since 2.1.18/2.1.22. Embedded DLL payload grew from ~38.6 MB to ~39.6 MB.

---

## [2.1.22] - 2026-08-16

### Added

- **Homestead Perks joins the suite** : the Install & Update tab now lists a 9th installable/updatable mod alongside the existing 8: Homestead Perks (thirteen character-creation perks granting placeable structure kits : Homestead, Cabin, Mud Hut, Well, Cellar, Log Bed, Furnace, Forge, Oven, Rain Cistern, Tanning Pit, Pit Trap, and Path kits), registered in the Content category with its own embedded suite ZIP.

Versions 2.1.19–2.1.21 that preceded this were intermediate version-string-only steps with no independent content; this entry covers the full jump from 2.1.18.

---

## [2.1.18] - 2026-08-11

### Changed

- **Repackaged the embedded mod suite bundle** used by the Install & Update tab : refreshed all 8 embedded suite ZIPs with each mod's latest release as of 2026-08-09: Community Mod Chest 1.46.4 (new village WorldMap nodes), Advanced Copper Tools 1.15.7, Herbs & Fungi 1.10.9, Quick Transfer 1.7.6, Skill Speed Boost 1.9.6, Water-Driven Infrastructure 1.10.5, Repeat Action 2.0.1, and CSFF Mod Framework 2.21.3. Installing or updating via the suite tab no longer extracts stale copies (embedded DLL payload grew from ~35 MB to ~39.8 MB). This repackage shipped as 2.1.16; versions 2.1.17 and 2.1.18 that followed (2026-08-09 to 2026-08-11) are version-string-only rebuilds with no further bundle or code changes.

---

## [2.1.15] - 2026-08-07

### Fixed

- **Chinese localization never shipped.** The `.csproj` had no `Content Include` for `Localization/*.csv`, so `bin/Release/Localization/` was empty regardless of what existed in source : and the two Chinese strings that did exist were stranded in `SimpEn.csv`'s unused 3rd column (the loader reads `SimpEn.csv` only in English mode). Added the `Localization\*.csv` content item and created `Localization/SimpCn.csv` with both rows.

---

## [2.1.14] - 2026-08-04

### Fixed

- **Suite-ZIP version-read failures were logged at Debug level**, invisible under BepInEx's default log filter, even though the README's Troubleshooting section explicitly points users at `LogOutput.log` for this exact case ("Install & Update tab shows 'Unknown' status for every mod"). `SuiteVersionReader.cs` now logs these failures at Warning, so the documented troubleshooting step actually surfaces something.

### Changed

- `FEATURES_IMPLEMENTED.md` and `IMPLEMENTATION_SUMMARY.md` (internal dev docs) refreshed to reflect the Install & Update suite installer shipped in v2.1.5 : both had drifted stale and still described it as unshipped/planned.

---

## [2.1.9] - 2026-07-12

### Fixed

- **Embedded suite ZIPs were missing several content-folder types**, so mods installed via the "Install & Update" tab loaded incomplete. The packaging script (`Pack-Suite.ps1`) only copied `CardData`, `CharacterPerk`, `Localization`, `GameStat`, `WorldMap`, and `EncounterGuards`. It now copies the full set that the production deploy uses : adding `PerkGroup`, `ScriptableObject`, `Animals`, `NPCAgent`, `NPCStat`, `NPCDuty`, `Encounter`, `GameSourceModify`, and `Data`. This restores Water-Driven Infrastructure's mill-race map linkages (`Data/MillRaceMapEdges.json`) and any companion/NPC action data that the previous bundle silently dropped.
- Re-packaged all suite ZIPs against current mod builds, so the bundled CSFF Mod Framework now includes the latest companion-related fixes (e.g. the `NPCAgentActivationService` `UnityEngine.Object` guard). Installing the framework via MUM no longer breaks Sirus23 Mod Collection companions.

---

## [2.1.5] - 2026-07-12

### Added

- **Install & Update tab** (now the default tab on open) : one-click install or update of the entire crispywhips in-house mod suite (CSFFModFramework, Advanced Copper Tools, Herbs & Fungi, Water-Driven Infrastructure, Community Mod Chest, Repeat Action, Quick Transfer, Skill Speed Boost). Each mod's ZIP is embedded directly inside the MUM DLL : no internet connection or manual download required. Per-mod rows show installed vs. bundled version and a status badge (`[Up to Date]` / `[Update Available]` / `[Not Installed]`). **Select Out of Date / Not Installed** or **Select All** and then **Apply Updates** extracts chosen mods to `BepInEx/plugins/`, preserving the framework's `SpriteCache/`. A restart-required banner (with a one-click game-quit button) appears after applying. Sirus23 Mod Collection is not part of this bundle.
- `MiniZip.cs` : minimal custom ZIP reader for Mono compatibility. `System.IO.Compression` is unavailable in the game's runtime; suite ZIPs are packed with no-compression (`Stored` method) so this reader only needs to parse ZIP structure and copy bytes.
- `ModSuiteExtractor.cs` : extraction engine; reads entries from `MiniZip`, maps paths, and writes files to the plugins directory.
- `SuiteModRegistry.cs` : registry of mods in the bundle: folder name, display name, bundled-resource key, Nexus ID.
- `SuiteVersionReader.cs` : reads version metadata from the `ModInfo.json` embedded inside each suite ZIP so the UI can compare installed vs. bundled versions without extracting.

### Changed

- **Tab layout restructured**: "Install & Update" is now tab 0 (default). "My Mods" tab gains an inline filter toolbar : All / Updates Available / Up to Date / Unmapped : replacing the old separate tabs for each filter state. Analytics moved into the Settings tab.
- Startup log is now silent unless an error occurs; reduced Info noise on clean loads.

---

*Previous release: v2.1.1 (2026-06-23)*
