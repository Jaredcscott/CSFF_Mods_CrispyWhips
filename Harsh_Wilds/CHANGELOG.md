# Changelog

## 0.11.14 (2026-12-08)

### Fixed

- **Fantasy Forest EA 0.70c: butchering a Harsh Wilds carcass while hollow gives its extra drops again.** EA 0.70c removed the hidden Hollowness Status stat and moved vanilla's carcasses to the now-visible Hollowness level. The lynx, lindwurm, frost demon, lake beast, musk ox, wisent and white wisent carcasses still read the removed stat. They now read the new one with vanilla's own ranges, the same change the game made to its own carcasses.
- Technical: 32 drop-chance `StatsModifiers` in eight `CardData/Item/hw_*carcass*.json` files move from `HollownessStatus` (`4d45348916ae6d047b2d5209cc086a83`) to `HollownessLevel` (`850468f601ecb5d4881ccf2a0a08249f`), with input ranges 4-10 to 672-11520 and 8-10 to 5372-11520 (outputs unchanged), matching all 112 vanilla modifiers in the EA 0.70c extraction.

## 0.11.13 (2026-12-03)

### Fixed

- **Fantasy Forest EA 0.70: the threat switches, the RaidPressure dial and the four run-start guards apply again.** EA 0.70 made the game's run setup finish over several frames, so these would have run before the setup instead of after it: the switchboard before the threat stats it switches exist, and the bandit theft, crop blight, heron raid and incense rite guards before the data they check is in place. The switches also need CSFF Mod Framework 2.29.4, which repairs the stat writes they go through on EA 0.70.
- Technical: `Patcher/Switchboard.cs`, `BanditTheftGuard.cs`, `BlightSpreadGuard.cs`, `HeronRaidGuard.cs` and `IncenseRiteGuard.cs` register through `Patcher/InitStatsHook.cs` (new) patches the compiled `MoveNext` of `GameManager.InitializeStatsAndActions` (a `private IEnumerator` since EA 0.70b, `private void` through 0.69e) and runs each registered hook once, on the call that returns false, which is where the old postfix ran; a postfix on the method itself now runs before its body. It falls back to a plain postfix where the method is still void. Gate: `Development_Tools/Tests/Framework-IteratorBuilderPostfix.Tests.ps1` (watched red on the pre-fix files).

- **The crop blight's advice names garlic water only.** Fantasy Forest EA 0.70b removed vanilla Fungicide (and its blueprint); the garden plot's "Apply Fungicide" now takes Garlic Water alone. The blight's status text, its config switch description and this README no longer tell you to use fungicide.
- **The Blood, Dragon, Goat and Lynx charms, the Spirit Mask and the Beast Totem can be built again on EA 0.70.** The game renamed the sharp-knife tool group `GpTag_SharpKnife` to `GpTag_SharpCuttingTool` at EA 0.70a, so each recipe's knife slot named a group that no longer exists and no tool fitted it. The six blueprints now name the new group; harness rows T2.1805 and T2.1814 follow.
- **The Restless Dead event has its picture again on EA 0.70.** The game removed the `Skull` sprite it drew; it now draws vanilla's `Skull&Bones`. Gate: `Development_Tools/Tests/Sprite-NameResolves.Tests.ps1`.

### Changed

- **The read-me now says the screen darkens during an eclipse's quarter hour of total darkness.** It said whether the screen dims was unmeasured; a test run measured it: the screen darkens at totality only, and the hour around it lowers only the Light. Nothing in the game changed.

## 0.11.12 (2026-11-18)

### Changed

- **Seventeen cards that borrowed a base-game picture have their own.** The Cleansing Smudge, the Witchfire (unlit, lit and burnt out), the Moon Basin, the Fairy King and Queen, the Silver Pool, the Way Up, the Moon Realm and the Underworld are newly drawn, and the three brew recipes now show their brew.
- Technical: eleven new files in `Resource/Picture/` (`hw_exorcism_smudge`, `hw_witchfire`, `hw_witchfire_lit`, `hw_witchfire_spent`, `hw_moon_basin`, `hw_fairy_king`, `hw_fairy_queen`, `hw_moon_exit`, `hw_underworld_exit`, `hw_moon_realm`, `hw_underworld`) and `CardImageWarpData` on 17 card files (audit minor m5). `hw_witchfire_spent` is the base game's `Witchstone_Dust_Dead` heap recoloured grey. The Ancestor Enchantment keeps the cairn's picture.
- **Laying out a blueprint from this mod now makes the same sound a base-game blueprint does.** Twenty-five of the mod's blueprints (the charms, coats, brews, bug traps and ritual objects, the cairn, the Moon Basin and the threshold among them) appeared without a sound; the spirit rites, the grove blessing and the Tooth Puller already had one. Building them is unchanged: the build and the finished card sound as they did. Not yet heard in a running game.
- Technical: the 25 files in `CardData/Blueprint/` that had neither key gain `WhenCreatedSoundsWarpData: ["SticksAppear"]` and `WhenCreatedSoundsWarpType: 3` (audit minor m3). That is the base game's own convention: in the EA 0.69e export every blueprint except three developer test cards carries exactly that clip. In the game code the field is the card-appearance sound (`SoundManager.PlayNewCardSounds`), not a build sound; `BuildSounds` is untouched and still falls back to the construction popup's default. Gate: `Development_Tools/Tests/HarshWilds-BlueprintCompletionSound.Tests.ps1`.

### Fixed

- **The Fairy Stone has a picture.** The stones the Fairy Ring, the Faerie Realm and the Fairy King give showed as a blank card, in your pack and on the Threshold Stone alike, because the base game ships that card with no art. It is now drawn as a pale stone with a hole worn through it. Not yet seen in a running game.
- Technical: `Resource/Picture/hw_fairy_stone.png` and `GameSourceModify/563078cfd4356834f960cdd2e3085b3f.json`, which sets `CardImageWarpData` on the base game's cut `NOT_USED_FairyStone` (audit CRITICAL C2). `Development_Tools/Tests/Art-ArtlessVanillaGrant.Tests.ps1` now pins that card, watched red without the patch.
- The Wisent Coat's Armor stat (the number shown on the character panel) read +15 while the coat's actual torso protection in a fight was 10, same as the Lynx and Musk Ox Coats and the base game's own coats. The two numbers come from separate fields (`PassiveEffects`' display stat and `ArmorValues.TorsoArmor`) that every other armor piece in this mod, and every base-game coat checked, keeps equal; the Wisent Coat's display number is now 10 to match (module audit, HarshWilds objects).

## 0.11.11 (2026-11-11)

### Changed

- Now requires CSFFModFramework 2.29.1 or later (was 2.28.0). The on-screen notices read their text through the framework's `Api.Localized`, which older frameworks do not have.
- Technical: `Patcher/HwNotice.cs`'s `Show` now reads its line through the framework's `Api.Localized.Text`, and the mod's own `Lookup` (reflection on `LocalizationManager.CurrentTexts`) is removed (fleet plan section 10, W0.10 row 5). Same current-language-with-English-fallback behaviour. Gate: `Development_Tools/Tests/Framework-Localized.Tests.ps1`.

### Fixed

- The `[Threats] Wolverine` setting's description now names the White Wisent carcass too. The wolverine already came to one; only the description left it out.

## 0.11.10 (2026-10-30)

### Changed

- **Actions that were silent now make a sound.** Chiwei raised that smithing made no sound. The cause was 1 sound reference in this mod naming sounds the game does not have (`Metal`), so those actions and newly made cards played nothing. Each now names a base-game sound: making the Tooth Puller uses the metal sound. Which sound goes with which action is a matter of taste and can be tuned.
- Technical: every name in a `*SoundsWarpData` list is now a base-game AudioClip, remapped by `Development_Tools/SpriteCheck/remap_sound_names.py` from one table (fleet plan 4.1, Prompt 12; finding `Documentation/Research/Fleet/APE_Port/W0.1_missing_audio.md`). The table is a taste call and tunable. `Development_Tools/Tests/Mods-SoundNamesAreClips.Tests.ps1` fails on any name that is not a clip.

## 0.11.9 (2026-10-21)

### Added

- **Take Down the Beast Totem.** The totem gains a **Take Down** button (15 minutes): it comes down and gives back one Wood and two Bones; the twine is spent. Before, removing it returned nothing.

### Changed

- **A Bug Trap works only in the camp where you are.** It thins the biting insects while you are in the camp it stands in, as a campfire does. Before, a trap left in another camp kept working on you wherever you were, and traps in several camps added up. It still runs out after about a day whether you stay or not.

- **A lindwurm gives 150 meat, as first intended.** Butchering one now gives about 150 Raw Meat at any Butchering skill, up from about 75, plus its fat, bones, Very Large Fresh Skin and Lindwurm Fang as before. The 0.11.6 notes promised 150, but the game paid 75 (its two meat drops split one amount by skill rather than adding up); the drops are now set so the total really is 150. A carcass already on the board butchers to the new amount.

- **New pictures for ten cards that borrowed one.** Mistletoe, the Bug Trap and the Spent Bug Trap, the Lynx Spirit, the White Wisent carcass (whole, bled and skinned), the Lindwurm Fang, the Dragon Charm, the Lynx Cloak and the Wolverine at the Kill now have art of their own. Before, they showed base-game pictures (Frostleaf, Resin, the Earth spirit, the cow, a bone hook, an amulet) or another Harsh Wilds card's (the Lynx Coat, the wolverine raid). The Lynx Spirit's rites and events and the Mistletoe, Bug Trap and Dragon Charm recipes show the new pictures too.

- **Redrawn pictures in the base game's plain style.** The Goat and Lynx Charms, the Chewing Stick, the Goat Spirit and the Beast Totem have new pictures drawn the way the base game draws its own cards, in place of the earlier glossy ones. The two charms are now plain carved bone pendants on a cord, matching the new Dragon Charm, and the Goat and Lynx Spirits are drawn like the base game's animal spirits: the animal in the forest, painted in its spirit colour. The Chewing Stick is now a plain twig.

### Fixed

- **Only your own foraging bites you.** A companion foraging a marked thicket for you could roll a foraging bite against you, with its notice, while you did nothing. Now only a thicket forage you do yourself rolls.
- **A smithing burn is announced only once the burn is really there.** The burn notice and log line now wait for the burn wound to appear; if it never does, nothing is announced and one warning goes to the log.
- Quieter, clearer log: the threat switch and raid pressure lines print once per game session instead of on every load, the heron's line for a game without Water-Driven Infrastructure no longer reads as an error (a real fault in the heron's check is now a warning), and two silent failure paths (the threat switches, the notice's Chinese text) now leave a warning.

## 0.11.8 (2026-10-17)

### Added

- **The Lynx Cloak.** A light leather cloak (Tailoring > Leather, Leatherworking 10) between the Reed Coat and the Lynx Coat: warmth +6, Torso armour 4, half the Lynx Coat's Climbing and Ambush Aid while your mind is open (4.2 each), and half the weight. Its numbers are first guesses, and its card art is the Lynx Coat's for now.
- **A lindwurm trophy and a Dragon Charm.** Butchering a lindwurm now also gives one Lindwurm Fang, on top of its meat and other cuts. The fang is the key ingredient of the new Dragon Charm (Magic > Implements; the recipe appears once you have bound the Dragon Spirit; it also takes bones and twine). Worn at the neck, the charm gives a small, lowest-level Alertness Aid for about four weeks, the same scale as the Lynx, Goat and Blood Charms. The fang and the charm use stand-in pictures for now.
- **The wolverine comes to a big kill.** In winter, a Musk Ox, Wisent or White Wisent carcass left on the ground may draw it, at most once a day. **Drive it off** (half an hour, tiring and stressful, and it may bite you) or **Let it feed** (the carcass keeps for less time, and one already going off may be spoiled outright). It uses the same `Wolverine` switch as the trapline raid, which is unchanged. The chances and costs are first guesses, not yet balanced against play.

### Changed

- **A third use for Fairy Stones.** The Fairy Ring gains **Leave a Fairy Stone in the Ring**: drag a Fairy Stone onto it (15 minutes) and it is used up and Willpower rises by 30 at once, half what the Fairy King charges for two stones. The Threshold Stone's offering is unchanged. The 30 is a placeholder number, not yet tuned against play.

### Fixed

- **Binding a spirit no longer succeeds by luck.** The Lynx, Goat, Blood and Dragon Spirits could be bound at any Beast Affinity, about one try in two thousand, because a loader default gave the "granted" outcome a small weight of its own. Now, as in the base game, binding can only succeed once your Beast Affinity or Insight is high enough.
- Correction to the 0.11.6 notes: butchering a lindwurm gives about 75 meat, not 150. The game did not change; the number in those notes was wrong.

## 0.11.7 (2026-10-15)

### Changed

- **The Tooth Puller is now a pair of metal tongs.** Its recipe (Survival > Medical) takes one Heated Metal Bar of any metal instead of Bones and Twine. It still works only on a Rotten Tooth and lasts three pulls.

### Fixed

- **The selkie can now appear on Far Territory's Driftwood Shore.** The shore only counted as a card lying in your base or on the board, never as the place you were standing in, so the selkie never rose there. Now she can, at night, out in the open, at most once every three days.

## 0.11.6 (2026-10-15)

A balance pass to keep Harsh Wilds' rewards in step with the base game. The threats are unchanged.

### Fixed

- The Mud Volcano's **Shield yourself** can now splash you (60 of 100), and the Nixie's and Selkie's **Hold fast** now really decides between resisting and being drawn in (40 to 60); before, the splash and both of those outcomes never happened.
- **The Lynx, Musk Ox and Wisent Coats now protect you in a fight.** They carried an Armor bonus but none of the armour a base-game coat has, so a hit to the torso went straight through. Each now has Torso armour 10, as the Bear and Wolf Coats do, and wears like them.
- **Fairy Stones have a use.** The stones from the Fairy Ring, the Faerie Realm and the Fairy King did nothing. Drag one onto the Threshold Stone (**Offer a Fairy Stone**) and its offering lasts about six days instead of three.

### Changed

- **Musk oxen are a winter treat, not a larder.** A carcass gives about 62 meat (was about 75), a stag's and a third for the harder fight, and a killed ox returns after about 30 days (was about 14). The herd is still three.
- **Beast Brew and Earth Brew build affinity at the Sacred Oak's pace:** +0.5 a tick (was +2), so a draught gives about 24 over half a day (was 96). Each now takes 8 hours to research (was 2).
- **Athame rites:** Let Blood gives Beast Affinity +100 (was +150); beside lit incense +150 (was +250). Call Rain beside incense thickens the clouds by 300 (was 350). Every incense rite now burns up one point of that incense's fuel.
- **Coats match their base-game tier:** the Lynx Coat's Climbing Aid and Ambush Aid are halved to 8.4 each, the size of the Wolf Coat's two aids, and the Musk Ox Coat warms +7.5 (was +10), as the Bear Coat does. The Wisent Coat is unchanged.
- **The lindwurm pays like a large beast:** its Butcher now gives 150 meat (was 20), about what a bear gives.
- The README describes a gentler setup: the switches to turn off for the forest's powers without its harshest surprises.

## 0.11.5 (2026-10-14)
- Fixed: **card pictures sit where they belong again.** In the previous update every item picture was stretched to fill its whole card, sitting high with the name banner over it. The pictures are back in the game's own framing: centred, low on the card, with space above. Thanks to CHIWEI for the report.
- Removed: the **golden hind**, its **Blessing of the Golden Hind** and the `[Threats] GoldenHind` switch. The base game's White Deer (game 0.69c) covers the same ground, so we no longer add a rare deer of our own (Chiwei's report). A hind already in a save is gone after a full restart; a blessing card already in your inventory can no longer be used.

## 0.11.4 (2026-10-14)
- Change: the Faerie Realm no longer drifts; location motion is off for now. The people, animals and spirits still breathe.

## 0.11.3 (2026-10-14)
- New: the shaman, the bandits and the frost demon breathe; the lynx, musk ox, wisent, lake beast, lindwurm, the event animals and the spirits breathe too, on their cards and in their encounters; the Faerie Realm drifts slowly. Needs CSFF Mod Framework 2.28.3.

## 0.11.2 (2026-10-13)
- Fix: spirit sickness no longer keeps rolling for good after one angry spirit. It now rolls once a day only while the angry Lynx, Goat or Blood Spirit card is actually waiting. A save made mid-anger on an earlier build stops rolling until a spirit is angered again.
- Fix: the crop blight now spreads for its full two days. After its first spread it did almost nothing, because a spread that fell due in the middle of a wait, craft or walk was scaled down to zero. It now lands about eight spreads over two days, as the README says. Checked in a test harness, not yet in real play.
- Fix: the Fallen Bandit now weighs 3000, about a grown man with his pack. It weighed 6000, twice a bear carcass.

## 0.11.1 (2026-10-13)
- Fix: a dance in the fairy ring now gives the dancing plague one time in two, as promised. It was two in three.
- Fix: burnt-out Witchfire ash can now be got rid of with **Scatter the Ash** (no time). It had no action and could not be trashed.
- Docs: the mod description now counts four afflictions, describes spirit sickness and the dancing plague, and says the Threshold Stone lowers the odds of all four fair-folk threats.

## 0.11.0 (2026-10-12)
- New: the **Faerie Realm**, the mod's first place beyond the forest. **Enter the Ring** at a fairy ring, at night under a full moon (no time), and you stay up to four hours before the ring sends you home to its grove. **Step Back Through the Ring** takes you home at once. No raid rolls for your food while you are away, Harsh Wilds animals cannot attack you there, and the base game's wildlife still can. **Wander the Moonlit Meadow** (two hours) finds Fairyweed, and by chance Spirit Mushrooms, Mistletoe or a Fairy Stone. New `[Threats] FaerieTricks` switch (default on): about hourly, one in five, **Pixie-Led** costs 10 Stamina and never keeps you from going home. Checked in a test harness, not yet in real play.
- New: the **Moon Realm** and the **Underworld**, with the Faerie Realm's rules and a three-hour stay. Build a **Moon Basin** (Magic > Shrines; a clay bowl and two small stones; only beside a Moon Stone) and **Step into the Moonlight** at night under a full moon. A Stone Cairn's **Descend Beneath the Cairn** goes down at night. With Forest Lore, its Ancient Cairn offers **Go Down the Tomb Stair** too. **Search the Silver Shallows** finds feathers, moon moss, Niter Crystals or Flint. **Search the Barrow Halls** finds Bones, Ash, Bird Bones or a Sulphurous Stone. New switches `MoonGlamour` (**Moonstruck**, adds 20 Stress) and `RestlessDead` (**The Restless Dead**, costs 14 Stamina and adds 12 Stress), both default on. Checked in a test harness, not yet in real play.
- New: the **Fairy King** and **Fairy Queen** hold court in the Faerie Realm. **Speak with the King** or **Speak with the Queen** offers one bargain each, once a run, and only while you can pay. The King gives two Fairy Stones for 60 Willpower. The Queen takes away 40 Stress and gives a sprig of Mistletoe for 16 Stamina. A realm entered before this update gets them on the next visit. Checked in a test harness, not yet in real play.
- New: **casting bones** (Magic > Implements; three Bones and a Charcoal, 30 castings). **Cast the Bones** drops a card saying whether the eagle, the black bear, both or neither can come for your food within a day. The reading is always true, though a raid it names may still not come. It says nothing about the wolverine, the heron or world events. Not yet confirmed in a running game.
- New: the **athame**, a ritual knife (Magic > Implements; a Bone Knife, charcoal and twine) that also butchers and has 40 uses. **Let Blood** (an hour) gives you an Arm Laceration wound and Beast Affinity +150, fading by itself, and is refused while an arm wound is open. **Call Rain** (two hours, once every two days) thickens the clouds so the weather refreshes at once, likely but not certain to rain. A lit Herbs and Fungi Incense Bundle or a lit Community Mod Chest Incense, Heather or Juniper Burner nearby adds a stronger button for each rite; without those mods only the base buttons appear. Not yet confirmed in a running game.
- New: the **wolverine**, a fourth raid, behind a new `[Threats] Wolverine` switch (default on). In winter, at most once every three days, a "Wolverine at the Traps" card may appear when a sprung trap stands in your place (about one chance in twenty per sprung trap). **See what it takes** removes one Fox, Badger, Boar, Doe, Stag or Wolf Carcass, or a tied Boar, from a placed structure there, so a catch kept in a placed chest or shelf can be taken too. Small game is the eagle's, so a visit can find nothing. It is not covered by `RaidPressure`.
- New: the **wandering shaman**, a trader with no switch. He comes to the Green Glade on the eighth day of every season for one day. He restocks with dried spirit mushrooms, dried fairyweed, dried fly agaric, the three spirit charms and winter mistletoe, sold at half again their worth. Once you have bound a spirit, he teaches one calling for a spirit you have not bound yet, once a run. The charms and mistletoe now have a trading value, so no trader hands them over for nothing. Not yet confirmed in a running game.
- New: the **selkie**, a fourth fair-folk night threat, behind a new `[Threats] Selkie` switch (default on) and only with Far Territory installed. At night on Far Territory's Driftwood Shore she may come ashore and sing. Turn away (Courage helps) or follow, and you stay soaked and cold for about four hours. A Threshold Stone offering lowers her odds. Not yet confirmed in a running game.
- New: the **lindwurm**, a fifth rare beast, behind a new `[Threats] Lindwurm` switch (default on). About one day in a hundred and twenty, one lairs in the Great Cave for about a week and a half and never leaves it. In the cave it can come for you once a day and fights harder than a bear. Its carcass is butchered in one go and holds a spirit: **Release the Spirit** gives Beast Affinity, and its Summoning Ritual binds the **Dragon Spirit** (Strength and Alertness Aid), which joins Magic > Calling Rituals. Not yet confirmed in a running game.
- New: the **lake beast** and the **frost demon**, two more rare beasts, behind new `[Threats] LakeBeast` and `FrostDemon` switches (default on). About one day in sixty, a lake beast comes to the lake and its banks for about three days. At night it can come for you on a bank, once a night, and fights as hard as a bear. On about one winter evening in fifteen, a frost demon comes down to the northern hills until about 05:00 and can hunt you out of doors there, once a night, with Frostnip and Frostbite for bites. Each leaves a carcass.
- New: **fair folk**, three rare night threats behind new `[Threats] Banshee`, `Nixie` and `WildHunt` switches (default on), and a **Threshold Stone**. The banshee keens at night while you bleed badly. The nixie sings on 27 river and lake banks; follow it and you stay soaked and cold for about four hours. The Wild Hunt rides on a winter night for about five hours, adding stress outdoors and sometimes bruising you. The Threshold Stone (Magic > Shrines; a heavy stone and three small ones) takes an offering of salt, a flatbread, honeycomb or cheese curds and lowers all these odds for about three days. Not yet confirmed in a running game.
- New: the **fairy ring**, found by foraging (about 3 percent a forage) in seventeen oak and birch places. It works in saves you already have, and only one stands on a board. **Pick Toadstools** (an hour) gives two or three fly agaric, and one time in twelve a Fairy Stone, once every two days. **Dance in the Ring** is offered at night only. Not yet confirmed in a running game.
- New hazard: the **dancing plague**, behind a new `[Threats] DancingPlague` switch (default on). A dance in the ring at night may leave you unable to stop. For about four hours you lose stamina and food energy faster, up to eight if two take hold. It wears off by itself, or **Burn the Smudge to Break the Dance** ends it at once at a lit fire. Switching it off hides Dance in the Ring. Not yet confirmed in a running game.
- New hazard: **spirit sickness**, behind a new `[Threats] SpiritSickness` switch (default on). When a Lynx, Goat or Blood Spirit you called is angered, a daily roll may leave you spirit-sick, in three stages that lower Focus by 10, 20 and 30 and raise stress. It never fades by itself. Cure it with the **Cleansing Smudge** (Magic > Rituals; bog myrtle and Dry Juniper Needles): **Burn the Smudge** at a lit fire takes off a stage. Not yet confirmed in a running game.
- New: the **Stone Cairn** and the **Ancestor Spirit** (Magic > Shrines; three heavy stones, then twelve stones; one to a place). Keep a vigil of about a day at the cairn and the Ancestors answer. Then its Blessing gives Courage and less Loneliness for a day or so, and the **Ancestor Enchantment** puts their essence into an enchantable item. Unlike the West Stone's blessing, it gives no combat armour and does not wear down your mental structure. Not yet confirmed in a running game.
- New: **ritual objects**, made on purpose. A **Spirit Jar** keeps a spirit's essence. A **Spirit Mask** raises Beast Affinity while your mind is open. **Lynx, Goat and Blood Charms** each hold half their spirit's gift. **Lynx, Musk Ox and Wisent Coats** (Tailoring > Leather, Leatherworking 15) give warmth, armour and their beast's help. A **Beast Totem** raises Beast Affinity at camp. Not yet confirmed in a running game.
- Changed: the bandit no longer takes Roasted Pine Nuts or Roasted Acorns, so he can take seven travel foods, not nine. Recipes in other mods use those items.
- Changed: 25 card pictures are now cropped to their subject, like the base game's art, and take about a sixth of the space. The Beast, Earth and Muscle brews now show a clay bowl filled in each brew's own colour. New art for the Black Bear and Eagle events, the Chewing Stick and the bandit's body.

## 0.10.0 (2026-10-10)
- New: the **white wisent**, behind a new `[Threats] WhiteWisent` switch (default on; it also needs `Wisent`). About one day in forty, at noon, a rare albino wisent comes to the wisent's glades for about four days. It never attacks first. Its carcass gives Beast Affinity +100 on **Release the Spirit**, where other wild carcasses give +25. It uses the cow's picture for now.
- New: the **golden hind**, behind a new `[Threats] GoldenHind` switch (default on). About one day in sixty, one visits the same glades by day for about three days. It runs from you and cannot be fought. **Follow the Hind** (Tracking sets the chance) earns a **Blessing of the Golden Hind**: Foraging Aid and Escape Aid at their top for a day or so, and the hind leaves. It uses the doe's picture for now.
- New: **Mistletoe** and a **Bless the Grove with Mistletoe** rite. In winter, foraging an oak grove or oak clearing may give a sprig (about 8 percent a forage), and it works in saves you already have. The rite (Magic > Rituals) spends one Mistletoe in place of a Spirit Acorn. The acorn rite still works. Both use the Frostleaf picture for now.
- New hazard: Forest Lore's **mud volcano erupts**, behind a new `[Threats] MudVolcano` switch (default on). With Forest Lore installed, while you stand outdoors by its mud volcano, a roll (at most every 12 hours, about one in five) may bring an eruption. **Shield yourself** ends it. An eruption always adds 30 Filth and burns you about two times in five.
- New: the lynx can be **caught in a log trap**, leaving a Trapped Lynx you butcher like the carcass. Deadfalls, snares and pit traps do not work on it, and the two blood moon lynxes cannot be trapped.
- Changed: switching `[Threats] Lynx` back on now returns the lynx about a week later, not at once. A save already past its first week sees no change.
- New: the **Lynx Spirit**, **Goat Spirit** and **Blood Spirit**, on the base game's own spirit system. A lynx carcass now carries a Summoning Ritual, as a fox carcass does. The Goat Spirit builds only beside a goat you keep, and the Blood Spirit only while much blood has been spilled lately. Once bound, each is called again from Magic > Calling Rituals and lasts about a day. They have no switch. Not yet confirmed in a running game.
- New: **brews and witchfire**. **Beast Brew**, **Earth Brew** and **Musclebrew** are researched in Magic > Rituals and made from a bowl of clean water. Each lasts about half a day: the first two raise Beast or Earth Affinity faster, and Musclebrew makes muscle grow sooner. **Witchfire** (Survival > Fire) gives light for 12 hours without fuel, then burns out. Not yet confirmed in a running game.
- Changed: white fringes left by background removal are gone from the Adder! picture and from the Wisent, Musk Ox and their carcass pictures.
- Docs: the README no longer says the lynx never wakes you. A lynx that arrives while you sleep starts its fight, and the fight ends the sleep.

## 0.9.0 (2026-10-09)
- New hazard: **smithing burns**, behind a new `[Threats] SmithingBurns` switch (default on). Finishing one of 30 smithing recipes with Smithing under 40 and bare hands gives about a one in seven chance of a Fire Burn wound. Leather gloves, fur mittens or Smithing 40 prevent it. It rolls only for your own builds.
- New hazard: **foraging bites**, behind a new `[Threats] ForageBites` switch (default on). Outside winter, foraging one of 25 thicket places may leave you insect-bitten, about one forage in four unprotected. Shoes, gloves and a Large Cloth or Hoodie together cut that to about a tenth. Leggings make no difference.
- New: the **Bug Trap**, a counter to the insect plague. Two recipes in Survival > Support (one Cold Resin or one Cold Tar each) make a stick you set down in camp. It lowers the bug population while it stands, then is used up after about a day and becomes a Spent Bug Trap. It works whether or not the plague switch is on. It uses the base game's resin picture for now.
- Changed: the black bear and the eagle now wake you when a raid comes while you sleep or nap. Your sleep ends one quarter hour later with the raid's card waiting. A roll that comes to nothing wakes no one.
- New config setting `[Tuning] RaidPressure` (`Low`, `Normal`, `High`; default `Normal`). It changes how often the eagle, black bear and heron come. `Normal` is the game as before. It does not cover the world events, the animals or the bandit. A change needs a full restart.
- Changed: the bandit's button now reads **Confront** instead of Approach (in Chinese, 对峙). The animals keep Approach.

## 0.8.0 (2026-10-05)
- New world event: the **algae bloom**, behind a new `[Threats] AlgaeBloom` switch (default on). In summer, after three dry days or during a drought, about one day in six brings one. For about three days rivers and lakes turn green and only minnows bite: perch, eel, trout, char, pike and sturgeon cannot be caught. Water stays safe to drink, funnel traps are unaffected, and Water-Driven Infrastructure's fishponds are left alone. Not yet confirmed in play.
- New world event: the **cold snap**, behind a new `[Threats] ColdSnap` switch (default on). In mid-spring and mid-autumn, about one day in eight brings one. For about two days the base temperature falls by 10, so nights, mornings and evenings reach the freezing state. Ponds do not freeze. Whether it changes how cold you feel, or turns rain to snow, is unconfirmed.
- Changed: the **eclipse** now has a totality. For one quarter hour at the peak the light falls to Very Dark, so tasks that need light are refused then. The outer quarter hours are as before.
- New threat: the **adder**, behind a new `[Threats] Adder` switch (default on). In summer, 09:00 to 18:00, outdoors in 24 open or rocky places, an **Adder!** card may appear. **Grit your teeth** gives a Bite Wound and about four hours of venom (+30 pain, rising stress). Leather Shoes cut the odds to about one in eleven, Bark Sandals to about one in seven.
- New raid: the **heron**, behind a new `[Threats] Heron` switch (default on). It needs Water-Driven Infrastructure. Outside winter, while you stand by one of its filled or stocked fishponds, a heron may come. Each visit lowers that pond's Minnow by 2 and Perch by 1, never the Pike. Not yet confirmed in a real summer.
- Docs: the README now lists the UniqueIDs other mods may rely on, and says how a guard from another mod can stop a Harsh Wilds fight.
- Changed: the black bear's larder is wider. It also takes Honeycomb, and with Advanced Copper Tools Salt-Cured Meat, and with Sirus23's Mod Collection Sheep Cheese, Aged Sheep Cheese and Smoked Cheese. Honey kept in a rack is now at risk.
- Changed: counterplay for both raids now matches. A tame dog on the board also keeps the eagle away. A burning campfire or fire pit makes the black bear less likely. With Sirus23's Mod Collection, a tamed wolf deters both raids and a tamed fox the eagle.
- Changed: the black bear no longer counts food lying loose on the ground. Only food in a store or container raises its odds. Food in a basket set down on the ground still raises the odds but is out of its reach.
- Changed: the lynx stays out of a new run for its first week, and no blood moon rolls in that week either. A save already past its first week sees no change.
- Changed: the eagle reads the world. Spilled blood draws it, fading over about two weeks, and Heavy or Torrential Rain grounds it.
- Changed: three musk oxen in winter, not one. Each roams the northern clearings on its own, so you may meet one, two or all three. `[Threats] MuskOx = false` still removes all of them.
- Fix: a killed lynx, wisent, musk ox or bandit came back within hours instead of after its respawn time (a week for the lynx and bandit, two weeks for the wisent and musk oxen). A killed one now stays gone until its respawn time. An animal hurt in a fight it survives also stays hurt until then.
- Fix: the eagle and the heron now come for the first time after about two weeks, not 16 or 17 days.

## 0.7.0 (2026-10-01)
- New afflictions: two small ones, each a visible status with an icon and an alert at each of three stages, each behind its own `[Threats]` switch (both default on). Neither gets better on its own. Every chance, number and length is a first guess that has not been balanced against play.
- **Fleas and lice**: you can pick them up by sleeping or napping with an Improvised Bed, Improvised Shelter or Hideout in the room (about 1 sleep in 10) or a Bedroll or Log Bed (about 1 in 20), by being very dirty (Filth 250 or more, about 1 day in 8), and by keeping a Dog Friend, or with Sirus23's Mod Collection a tamed wolf or fox (about 1 day in 20 each). Each hit moves you up one of three stages (Flea Bites, Fleas, Infested): Comfort down by 10, 25 and 40, and stress building faster by 0.25, 0.5 and 1.0 every quarter hour. Cure them by staying clean (Filth 100 or less: a quarter of a stage every six hours), with the smoke or rub of bog myrtle or juniper or Bug Repellent Salve (4 every quarter hour while the base game's protection lasts), or with the new Herbal Wash (bog myrtle, dry juniper needles and a kept Clay Bowl; "Wash with Herbs" takes off a stage and a half and 100 Filth). With Herbs and Fungi installed, drag one of its herbs onto the Herbal Wash for "Wash with Herb Infusion", which clears them completely.
- **Tooth decay**: it comes from eating enough honeycomb or sugar to reach the game's "tired of eating sweet things" level (about 1 time in 3 each time you reach it), from eating a lot of fruit in a short time (about 1 in 6), and from plain time (about 1 day in 60). Three stages, Sore Tooth, Toothache and Rotten Tooth: Pain up by 30, 60 and 90 (on its own it stays below the base game's first Pain band, but it adds to any pain you already have) and stress building faster by 0.25, 0.5 and 0.75 every quarter hour. A new Chewing Stick (one Willow Twigs; "Chew" takes off half a stage and is used up) treats it, and with Herbs and Fungi installed a herb dragged onto it takes off a whole stage. A new Tooth Puller (Bones and Twine, three uses) offers "Pull the Bad Tooth" only in the worst stage: half an hour, clears the decay, and adds 40 to your stress at once. Sweets and time can start it again.
- Known and not prevented: Infested fleas (stress +1.0) and a Rotten Tooth (+0.75) together add more stress than the game takes away near the top of its range, so stress keeps climbing toward Depression until one is treated. Either one alone can do the same when something else is already adding stress: in a test game where other things already added about 1.1, the game's own pull near the top was only 0.15, so fleas alone still added 0.85 every quarter hour and a bad tooth alone 0.6.
- Catching fleas from a bed was confirmed in a test game in a real nap and a real sleep, each rolling once with the chance made certain. An earlier test nap that caught nothing was a fault in the test, which had already spent that sleep's roll, not in the mod. The other flea sources and every cure were confirmed in test games too.
- The recipes for the Herbal Wash, Chewing Stick and Tooth Puller are in Survival > Medical, researchable from the start, and each has its own card art.
- New config switches `[Threats] FleasAndLice` and `ToothDecay` (both default on). Setting one to false stops it and clears any you have at the start of the run, after a full game restart. The recipes and cards stay in the game and have nothing to treat.

## 0.6.0 (2026-09-30)
- New world events: six rare ones, each with its own switch under `[Threats]` (all default on) and each announced by a Moderate alert with an icon in the status strip. Every chance, hour, range and length is a first guess that has not been balanced against play.
- **Drought**: in summer, after at least four days without rain (a character with the Everrain perk never has one), a drought may set in. For about a week no rain falls, so rain catchers, cisterns and barrels stop refilling and rain stops watering garden plots; wells, ponds and rivers do not depend on rain. It does not make anything dry faster. It ends by itself and rain returns as the clouds build up again.
- **Insect plague**: in summer, biting swarms may descend for about three days. Outdoors you are bitten far more than usual and the bites add up; the swarm does not follow you into a cabin, mud hut, cave or mine. Rain, a fire at your camp, snakegrass fed to a hearth, a worn Large Cloth or Hoodie (each takes one step off) and staying indoors thin it out.
- **Crop blight**: outside winter, while a garden plot stands where you are, a blight may spread fungus for about two days through the vanilla planted crops in the garden plots of that place (growing and mature stages; not dormant crops, not the Fields, not Herbs and Fungi plants) and take health from crops that are already badly infected. Fungicide or garlic water on the plot, and not overwatering it, fight it. A check at load switches the blight's damage off, with a warning in the log, if the game loads its crop list differently from what the mod expects.
- **Blood moon**: at dusk on about one full moon in three the moon turns red and two more lynxes than usual prowl the lynx's four areas until dawn. They are ordinary lynxes (the same stalk, fight and carcass) that exist only while the blood moon runs and the `Lynx` switch is on; with `Lynx` off it still rolls and shows its alert but brings no extra lynx.
- **Eclipse**: at noon on a new-moon day in the first ten days of summer, with about an even chance, the light falls sharply for about an hour (measured on a clear noon: 100 down to 20, which no vanilla light check refuses, so it is an alert and a lower light reading rather than a task block). It changes the Light stat; the screen did not dim in the one reading taken.
- **Aurora**: on dark winter nights (a new moon or a waxing crescent) an aurora may appear for up to ten hours. While you stand outside under the open night sky your mood rises a little every quarter hour, pausing while you are indoors and never carried past about 100. It does nothing else.
- New config switches `[Threats] Drought`, `InsectPlague`, `CropBlight`, `BloodMoon`, `Eclipse` and `Aurora` (all default on). A drought and an eclipse already under way run their course when switched off; for the others the effect stops at once and only the alert may linger.

## 0.5.0 (2026-09-29)
- New threat: the **bandit**, a ragged man with a spear who roams the river corridor (Southern Rapids, Rocky Bank, Northern Rapids and River Pass) between 6 in the morning and 8 in the evening. None exists during the first ten days of a run (a save this mod is added to counts those ten days from its first load with this version), and the first one turns up about a day after that. He only ambushes a player who is on his own place, between 7 in the morning and 7 in the evening and at most once a day. You can also walk up and use Approach to start the fight yourself, and "Back away" at the start of any fight costs nothing.
- Winning: a beaten bandit leaves a Fallen Bandit. "Search the body" pays one of three small hauls (Dried Lean Fish Meat and a Springberry Fat Cake; a Flint Knife and Dried Lean Fish Meat; a Flint and a Rope) and the body is gone afterwards. A killed bandit is replaced after about a week.
- Escaping mid-fight, backing away, or beating him until he runs costs nothing. When he runs, when you escape and when he robs you, he then moves to one of his four river places.
- Losing: if you cannot fight on, the bandit goes through your pack. He takes up to three pieces of travel food from your hand row and from what is inside any bag or basket you carry, and a "Robbed by a Bandit" popup lists what he took. Only nine foods can be taken: Dried Blood Sausage, Dried Rich Blood Sausage, Billberry Fat Cake, Springberry Fat Cake, Hard Cheese Wedge, Aged Cheese Wedge, Meat Cake, Roasted Pine Nuts and Roasted Acorns. He never takes a tool, anything you wear, anything a recipe or task needs, or anything in a store or chest you have set down. If you carry none of those nine he takes nothing, and nothing is said.
- New config switch `[Threats] Bandits` (default on). Setting it to false removes the bandit and the theft after a full game restart.
- Now requires CSFFModFramework 2.28.0 or later (was 2.27.0). Its attack duty waits for the end of your current action, so an ambush no longer cuts a trip short.

## 0.4.0 (2026-09-29)
- New raid: the **eagle**. Now and then, while you are outdoors, an "Eagle Overhead" card appears, and its "See what it takes" button shows the one piece of small game the eagle carried off from the ground of the place you are in. It only takes game lying loose on the ground (dead hares, partridges, ducks, squirrels and mice, frogs, bird meat, trout, perch, pike, char and crayfish), never anything in a container, a trap or your hands, and it does not come at all when there is nothing for it. It stays away for roughly the first two weeks and comes at most once every two days.
- New raid: the **black bear**. In autumn a "Black Bear at the Stores" card now and then appears, and its "See what it takes" button shows the one piece of meat, fish or sausage the bear carried off from a drying rack, barrel, shelf or other store standing in the place you are in. It is a raid announced by a card, not an animal you can meet: it cannot be fought, killed or butchered, and there is no Approach button. The first five days of each autumn are quiet, it comes at most once every three days, only while you are outdoors, and a tame dog on the board lowers the odds. Food lying on the ground or in a basket or sack set down on the ground is out of its reach.
- New config switches `[Threats] Eagle` and `[Threats] BlackBear` (both default on). Setting one to false stops that raid after a full game restart.

## 0.3.0 (2026-09-28)
- New creature: the **wisent**, a huge wild ox of the oak glades around Green Glade. It never attacks first. Approach it and you may leave it alone or fight; its charges and horns hit harder than any boar's. Its carcass is bled, skinned for a Very Large Fresh Skin, and butchered in four cuts for a great deal of meat, organs, bones and two horns. A killed wisent is replaced after about two weeks.
- New creature: the **musk ox**, a winter-only herd ox of the northern clearings around Pine Meadows. It never attacks first, and in a fight it is hard to surprise, hard to hit from a distance and slow to give up. Its carcass is bled, skinned for a Large Fresh Fur, and butchered like the wisent's.
- New config switches `[Threats] Wisent` and `[Threats] MuskOx` (both default on). Setting one to false removes that animal from the world after a full game restart.
- Changed: the lynx now counts like any vanilla animal. Fighting or butchering one satisfies the Wolf Urge. Butchering its carcass takes your butchering and skinning skills and perks into account, and butchering it indoors without a butchering mat dirties the room. Its carcass now carries vanilla's own carcass tags, and plays vanilla's sound when it appears.

## 0.2.1 (2026-09-27)
- Fixed: the lynx never stalked you. Its stalking range was set in the wrong units, so the lynx only ever cared about a player already standing on its square. It now comes for a player one or two squares away at night, and leaves one three or more squares away alone. Found by an automated test run.

## 0.2.0 (2026-09-26)
- New creature: the **lynx**. It roams the rocky pine forests from dusk until dawn and leaves hard-to-find tracks. It stalks a player who is near it at night and attacks at most once a night. You can also approach it and fight. Its carcass butchers with a knife for fur, meat, fat and bones. A killed lynx is replaced after about a week.
- New config switch `[Threats] Lynx` (default on). Setting it to false removes the lynx from the world after a full game restart.
- Now requires CSFFModFramework 2.27.0 or later, which lets a roaming animal come and go with a switch like this one.

## 0.1.0 (2026-09-26)
- Mod skeleton: plugin and build project. Loads and logs one line; adds no cards, stats, events or creatures yet. Build plan:
  `Documentation/Plans/HarshWilds/Harsh_Wilds_Plan.md` (monorepo only).
