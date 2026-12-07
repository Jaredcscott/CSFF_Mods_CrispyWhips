# Utility Belt - Changelog

All notable changes to this mod are documented here.

## [0.1.13] - 2026-12-06

Utility Belt now carries Quick Transfer 1.9.8; Repeat Action 2.2.7 and Skill Speed Boost 1.11.4 are unchanged.

### Fixed

- **Loading a save no longer writes a false "a member was renamed" warning to the log.** Quick Transfer 1.9.8 treats an undo batch from the run you left as ended instead of warning about it; the Undo Key behaves as before. Details are in Quick Transfer's changelog under 1.9.8.

## [0.1.12] - 2026-12-04

Utility Belt now carries Repeat Action 2.2.7, Quick Transfer 1.9.7 and Skill Speed Boost 1.11.4, which carry the same fix; details are in their own changelogs under those versions.

### Fixed

- **Fantasy Forest EA 0.70b: Utility Belt, with the mods it carries, works again with the standard BepInEx settings.** EA 0.70b moved the game to a newer Unity, which removes the object BepInEx keeps every mod on as the game starts, unless BepInEx is set to hide it. Every mod then loaded without an error and was switched off a moment later: its changes to the game were undone and nothing it does each frame ran. This version hides that object itself (what BepInEx's own `HideManagerGameObject = true` setting does), which keeps every BepInEx mod you run working, not only this one.
- Technical: `Plugin.Awake` sets `gameObject.hideFlags = HideFlags.HideAndDontSave` first. Without it the manager object is destroyed after "Chainloader startup complete", each plugin's `OnDestroy` runs (`UnpatchSelf`) and `Update`, `OnGUI` and plugin-hosted coroutines stop. Measured 2026-12-04 on a test copy of EA 0.70b with every suite mod and stock settings: no mod logged anything after the chainloader and the test harness never answered in 153 s; with the object hidden the framework ran on and the harness answered in 15 s.

## [0.1.11] - 2026-12-03

Utility Belt now carries Repeat Action 2.2.6, Quick Transfer 1.9.6 and Skill Speed Boost 1.11.3; details are in their own changelogs under those versions.

### Fixed

- **Fantasy Forest EA 0.70: Extra Carry Weight works again.** EA 0.70 gave the game's carry-limit method an extra optional setting, so Utility Belt no longer found it and left the extra weight off, with a warning.
- Technical: `Capacity.cs` finds `GameManager.ChangeStatMinMaxValues(InGameStat, Vector2, TemporaryStatApplication _Application = null)` by its two leading parameter types with any optional tail and pads the `Invoke` arguments.

## [0.1.10] - 2026-11-18

### Fixed
- **A broken translation now shows in the log.** When a translated Utility Belt text (the 12-hour clock, a readout, a Store Products In notice, the carry weight line) has placeholders that do not match the English one, Utility Belt falls back to English as before, and now says so as a warning, once for each text, which the default log keeps. It used to write a debug line the default log hides.
- Technical: `OverlayText.Format` logs the malformed-placeholder fallback with `LogWarning`, latched per key (`_malformedTemplateKeys`); it was an unlatched `LogDebug`. Audit W1 (modwide code-quality). Gate: `Development_Tools/Tests/UtilityBelt-OverlayTextFallbackLog.Tests.ps1` (source-shape; watched red on the pre-fix file).
- **Quick Transfer (bundled): a broken translation is reported once, not on every frame,** and holding Plus or Minus to change an amount writes the settings file once, when you let go. Utility Belt now carries Quick Transfer 1.9.5; details are in Quick Transfer's own changelog under 1.9.5.

## [0.1.9] - 2026-11-11

### Fixed
Utility Belt now carries Quick Transfer 1.9.4 and Repeat Action 2.2.5.

- **Quick Transfer: Prioritize Most Spoiled takes the whole older stack first.** An older stack of three or more could leave its third card behind while fresher cards moved in its place.

### Added

- **Repeat Action: a run stops when a wild animal arrives** (`Stop When An Animal Arrives`, on by default). The run stops before its next repeat when a wild animal walks onto the board where you are, so it is still there when you look up.

## [0.1.8] - 2026-10-30

### Fixed
Utility Belt now carries Repeat Action 2.2.4, Quick Transfer 1.9.3 and Skill Speed Boost 1.11.2.

- **Repeat Action: a repeated pour no longer takes the drink out of a bottle you locked.** 0.1.7 meant to leave a locked container's liquid alone, but the game also lists the liquid as a card of its own, and through that entry the lock was missed. A liquid now takes its container's lock either way. The liquid you picked by hand is still used.
- **Quick Transfer: a broken translation now shows in the log** as a warning instead of a hidden debug line.

## [0.1.7] - 2026-10-22

### Fixed
Utility Belt now carries Quick Transfer 1.9.2, Repeat Action 2.2.3 and Skill Speed Boost 1.11.2.

- **Quick Transfer: a card you locked stays put when it is the card you click.** A modifier+click (or the Transfer Hotkey) on a locked card used to move that card along with the batch. Now the locked card stays and the rest of the batch moves as usual.
- **Repeat Action: a repeat no longer pours from a container you locked.** When a repeated pour's source ran dry, the next pick could be the water inside a waterskin you had locked, because the lock is on the waterskin, not the water. The water in a locked container is now left alone.
- **Skill Speed Boost (for modders):** when clearing the EA 0.69 skill cache fails, the log now names the real error instead of the reflection wrapper's.

## [0.1.6] - 2026-10-20

### Added
- `Display > Never Follow Cards` (off by default): a card row no longer scrolls by itself to a card that was just made, picked up, dropped, taken out of a container or moved by Quick Transfer, so you keep your place in a long row. Bookmarks and the game's own find-a-card links still scroll to the card. Display only. The idea comes from Never Follow Card for Card Survival: Tropical Island.

## [0.1.5] - 2026-10-19

### Fixed
- `Display > Show Worn Tool Mark` no longer marks food and firewood. Raw meat, fish, berries and other foods that can be dried, and wood, showed the cracked mark from the moment you picked them up, because the game uses the same bar for their drying or fragrance. Leather (flexibility) and tied animals (thirst) were caught the same way. The mark now goes only on tools, clothing and other gear that wears out with use.

- If the container filter ever fails while a container opens, the log now says so once, as a warning. It used to write the error at a level the game hides by default, so a broken filter left no trace in a bug report.

## [0.1.4] - 2026-10-17

### Added
Every new option is off, or has no key, until you set it.

- `Hotkeys > Sort Hand Row` and `Hotkeys > Sort Base Row` re-order your item bar or the base row the way Sort Container does: each press steps through freshest first, highest Quality first, then back to the order before your first press. Locked and pinned cards keep their places, empty item-bar slots stay at the end, and the new order is kept when you save.
- `Hotkeys > Trash Card` trashes the one card under the pointer, exactly as its trash button does. It never trashes a pinned card, a card the game will not let you trash, or a card you locked.
- `Display > Show Carry Weight`: hover the weight bar beside your item bar to read what you carry against your limit, in numbers. The limit includes Extra Carry Weight.
- `Display > Show Worn Tool Mark` and `Worn Tool Threshold` (25 percent): a small cracked mark on a tool whose Usage is below the threshold.
- `Display > Container Filter` and `Hotkeys > Focus Container Filter`: a search box in an open container's window shows only the slots whose card name holds what you type. While the box has the cursor, game and Utility Belt keys stay quiet.
- `Hotkeys > Pin Blueprint` and `General > Pinned Blueprints`: pin a blueprint to show it first in its tab and in Search, with a small pin mark. Pins are kept for every save; research is unchanged.

### Changed
- Sort Container now remembers where each container is in its cycle until you load a save or start a run. Closing a container, opening another and coming back carries on from the same step instead of starting at freshest again. There is no option for this.

## [0.1.3] - 2026-10-14

### Added
- `Card Size`: each of eight card rows (location, base, hand, blueprint, open container, equipment, trade inventory, trade offer) can be `Normal`, `Smaller` (one row of smaller cards; `Smaller Size`, 0.7 by default), `TwoRows` (two rows of half-size cards) or `TwoRowsWhenCrowded` (two rows only while the row holds more cards than `Crowded Above`, 9 by default). Every row is `Normal` by default. Two rows use the game's own multi-row layout, and a row set back to `Normal` returns to exactly how the game drew it. This replaces the Card Size Reduce mod and its ModCore requirement.
- `Capacity > Extra Hand Slots` (0, 3, 6 or 9; 0 by default) adds slots to your item bar from the next load.
- `Capacity > Extra Carry Weight` (0, 3000, 6000 or 9000; 0 by default) raises the most weight you can carry, straight away and on every run. Nothing is saved, so turning it off puts the limit back.

### Notes
- While Card Size Reduce is installed, these options stay off and the log says so once.

## [0.1.2] - 2026-10-12

Version number only. Everything new since the last Nexus release (0.1.0) is listed under 0.1.1 below.

## [0.1.1] - Unreleased

### Added
- Quick Transfer and Skill Speed Boost are now included, each under its own name and settings, so nothing the standalone mods installed is replaced. Both need CSFF Mod Framework, as the standalone mods do.
- Skill Speed Boost's Area Familiarity XP bonus is on out of the box, as in the standalone. To keep XP vanilla, delete `Skill_Speed_Boost.dll` from `Utility_Belt/`.
- `Accessibility > Hide Rain And Snow Effects` (off by default) hides the falling rain and snow while you are outside. The weather, its sound, its tint and its effect on your character stay as they were.
- `Display > Clock Format` (`TwentyFourHour` by default, or `TwelveHour`) shows the main clock as "9:45p" instead of "21:45". Save-slot times and the log stay 24-hour.
- `Hotkeys > Cycle Equipped Containers` (backquote by default) opens your next worn bag, sack or sheath, wrapping back to the first. `Open Equipped Container 1` to `5` (off by default) open one directly.
- Item lock: `Hotkeys > Lock Toggle` (`L` by default). Rest the pointer on a card in an open container and press the key to lock it; a small padlock appears. Take out all items, Quick Transfer batches and Repeat Action runs leave locked cards alone, and dragging by hand still works. Locks are saved per save slot, and a card that turns into another card loses its lock. Other mods can check a lock through `Utility_Belt.LockApi.IsLocked(object card)`.
- Sort Container: `Hotkeys > Sort Container` (`O` by default). Each press re-orders the open container: freshest food first, then highest Quality, then back to the original order. No card leaves the container, and locked cards keep their slots. It does nothing in small built-in inventories, cooking containers, fixed-slot stations or containers holding a saved recipe.
- `Display > Show Capacity And Warmth Readouts` (off by default) adds one line to a card's Info tab: a container's weight (and liquid, for bowls, jars and pots) against its capacity, or a bed or cover's warmth while sleeping.
- `Equipment > Quickswap When Equipping` (off by default): equipping into a full slot swaps with the worn card, which goes back where the new one came from. It works for your own drag or double-click only.
- `Display > Show Sealed Mark` (off by default) draws a small red wax seal on a sealed container's card. `Display > Sealed Cards` lists which cards count as sealed (the Sealed Storage Pot, the placed Sealed Storage Pot and the Sealed Fermentation Bin by default); add a modded container's ID to mark it too.
- `Character > Show Randomise Button` (on, and it does nothing until pressed) adds a **Randomise** button under Submit on the character-creation perk screen. Each press re-rolls your perks within your difficulty band, one perk per group, unlocked perks only. Skin, hair, eyes, start place and start season are left alone.
- `RepeatAction > Auto-Pull Materials` (off by default): when a repeat is refused because a card it needs in your hand sits in a chest or bag where you are, one is taken into your hand and the repeat tries once more. The base game's example is the Composite Bow's Train, which needs a Simple Arrow in hand.
- `RepeatAction > Store Products In` (off by default), with `Hotkeys > Pick Store Container` (`V`): hover a container and press `V`, and everything a Repeat Action run makes goes into it as each repeat finishes. When it is full, storing stops with a notice and the run carries on. The container is forgotten when you change place.
- `RepeatAction > Equip Spare Tool On Break` (off by default): when a tool you wear breaks mid-run (worn Leather Gloves while harvesting nettles), a spare that does the same job is put on and the run carries on. Repeat Action's own spare-tool setting only covers tools you drag.

### Changed
- The included Repeat Action, Quick Transfer and Skill Speed Boost are now the current builds (2.2.2, 1.9.1 and 1.11.1). Repeat Action's new options (presets, recorded sequences, refuel from a pinned action) are listed on its own page.
- Utility Belt applies Harmony patches for the first time (weather, clock, Info tab, equip and character creation), and Repeat Action, Quick Transfer and Utility Belt find each other by reflection, so none depends on another being installed.

## [0.1.0] - 2026-10-01

### Added
- Repeat Action is included: its own build ships beside `Utility_Belt.dll` under its own GUID, so it replaces nothing and shares the standalone's settings.
- The scaffold: the host plugin loads and prints its one startup line. No features.
- `Diagnostics > Log Module Sources` (default off): when on, logs once at startup which file Quick Transfer, Repeat Action and Skill Speed Boost each loaded from, or that one is not installed.
