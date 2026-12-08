# Roadmap: Harsh Wilds
Version at time of writing: 0.11.13
Date: 2026-12-05
Audit score: 6/10 - FAIL: 1 CRITICAL. Re-consolidated 2026-12-05 at HEAD `03a704999e` after the EA 0.70b engine move and the 0.11.12/0.11.13 releases. A fresh modwide re-audit found one open CRITICAL: `README.md:5`/`README.md:339`/`ModInfo.json` advertise CSFFModFramework 2.29.1 as the floor, but the 0.11.13 CHANGELOG says the threat switches need 2.29.4 on EA 0.70, and both the mod and the framework are already on Nexus. The prior open Warning (W5, creature white-background art) is CLOSED (owner kept the style, 2026-12-02); the Fairy Stone picture was approved the same day.

## Current State

**Theme**: Optional threats for a harder forest (creatures, raids, hazards, world events, afflictions, fair folk) plus the forest's old powers - spirits, rites, brews, ritual objects and three timed realms - each danger behind its own config switch. For players who want a rougher, more mythic survival run.

**Content**: 46 items / 36 blueprints / 8 liquids / 3 placed Locations (CT2) + 11 Realm env/location/exit cards (CT4/CT8) / 0 perks / 74 custom images. Plus 57 SelfTriggeredActions, 39 Event cards, 13 Animal manifests, 8 Encounters, 2 GameSourceModify art/door patches.

**Stability**: 6/10 - FAIL. One open CRITICAL (framework floor, a three-string player-facing doc fix plus a README version-history bump) blocks a clean verdict. Everything mechanical, content, environment, blueprint and code-reliability is otherwise sound: all 15 modules' code-quality is 10/10, every module critical-analysis except modwide (BROKEN on the floor claim) is SOLID or SHIPS WITH CAVEATS, the EA 0.70b engine move was handled correctly (the new `InitStatsHook.cs` patches the now-coroutine `InitializeStatsAndActions` MoveNext; the Restless Dead sprite and the knife tool-group rename landed), localization + Chinese parity + acquisition are clean, and 0 released UIDs were removed/renamed. The open non-CRITICAL work is player-facing text accuracy (five doc fixes), three code-quality maintainability warnings, five stale authoring comments, and the unfinished mud-volcano reskin.

**Open work**: No open or pending retrospective in `Documentation/Retrospectives/INDEX.md` names HarshWilds, its abbreviation, or its plugin GUID. Pending in-game verification: the three rites tracker rows that PASSED before the EA 0.70b run-start-hook fix need a fresh run on an EA 0.70b build (`.claude/playthrough-test-status.json`), plus the standing threat-tuning and realm/art rows.

**Framework compliance**: Tier 2 - the mod routes everything through framework services (ActionRouter via `ActionUser`/`SmithingBurnHook`/`ForageBiteHook`, the new `InitStatsHook` run-start dispatcher for Switchboard + the four guards, EncounterGuards, SpawnService, declarative Animals/Encounter/SelfTriggeredAction loading, `ContentModPlugin` base). No deprecated patterns. Needs CSFFModFramework **2.29.4** on EA 0.70b (the floor the shipped switches actually require; the player-facing docs still wrongly say 2.29.1, Phase 0 below).

---

## Phase 0: Stabilize  *(ACTIVE - audit score 6/10, one open CRITICAL)*

> Fix before the next Nexus upload. All of Phase 0 is player-facing docs, not mechanics.

| Item | Type | Priority | Complexity |
|------|------|----------|------------|
| **C3 - raise the framework floor to 2.29.4** in `README.md:5`, `README.md:339` and the `ModInfo.json` Description (all say 2.29.1), then re-upload to Nexus and repaste the description | CRITICAL fix (feature honesty) | P0 | Quick |
| **W6 - add 0.11.12 and 0.11.13 bullets to README's "Version history"** (it stops at 0.11.11), naming the new floor; do it in the same edit as C3 | Docs currency | P0 | Quick |
| **W7 - correct the Foraging-bites odds claim** (`README.md:138`): "a tenth" is unreachable with obtainable gear (needs the uncraftable Bee Suit); reword to a fifth-to-a-quarter, or name the Bee Suit and mark it not craftable | Docs accuracy (mechanical overclaim) | P0 | Quick |
| **W8 - fix the Fairy Ring "oak and birch" wording** (`README.md:246` and `hw_fairy_ring.json`'s `//FairyRing` comment): the pool is oak and pine, no birch | Docs accuracy | P0 | Quick |
| **W9 - drop "an amulet or" from the Spirit Jar description** (`hw_spirit_jar.json` DefaultText + `SimpEn.csv`/`SimpCn.csv` rows): no amulet accepts a spirit essence | Docs accuracy (mechanical overclaim) | P0 | Quick |
| **W10 - reword the Beast Totem Take Down caveat** (`README.md:220`): it says "not yet checked at all" but T2.1814 PASSED 2026-10-29 | Docs under-claim | P0 | Quick |

---

## Phase 1: Foundation

> Baseline hygiene plus the lower-severity cleanups. Mostly already in place.

| Item | Type | State |
|------|------|-------|
| Versions synchronized across ModInfo.json / Plugin.cs / README.md at 0.11.13 | Version hygiene | DONE - keep synced via `/update-mod-version` |
| Chinese localization parity (`SimpCn.csv`, 1162/1162, no stale/no-CJK/extra) | Localization | DONE - keep rows paired per commit |
| Framework Tier 2 adoption + the EA 0.70b `InitStatsHook` run-start fix (gated by `Framework-IteratorBuilderPostfix.Tests.ps1`) | Framework | DONE |
| **W11 - reconcile five stale `.art` object sidecars** (`hw_charm_dragon/goat/lynx`, `hw_totem_beast`, `hw_cloak_lynx`) that still say "awaiting /review-art" though the art shipped | Process hygiene | P1 |
| **m10-m14 - sweep five stale authoring `//` comments** (events bug-trap x2 + eclipse, events blight x2, rites mistletoe) against the fields they describe | Comment fix | P1 |
| **W12, W13, W14 - three code-quality maintainability warnings** (raids `HeronRaidGuard` prose-prefix classification + silent `continue`; modwide `InitStatsHook`/`Switchboard` silent `gm==null`); all LOW/defensible, source edits for a dev-code session | Code quality | P1 |
| Re-run the three rites tracker rows (`hw_casting_bones_reading_matches_raid_state`, the two `hw_athame_incense_rows_*`) on an EA 0.70b build; they PASSED before the run-start-hook fix | Verification | P1 |
| Re-run `/critical-analysis HarshWilds` to refresh the stale top-level file (2026-10-21, pre-EA-0.70b) | Audit hygiene | P1 |

---

## Phase 2: Core Expansion

> The mod's three archived plans are drained; its remaining substance is tuning, not new systems.

### Threat-balance tuning pass
**What**: tune the threats' chances, numbers and lengths (raids, world events, afflictions, hazards, rare-beast arrival rolls) from recorded harness and person runs. ModInfo and README disclose these as "first guesses not yet balanced against play".
**Why**: every threat is wired and honest, but un-tuned; this is the single largest lever on how the mod actually feels.
**Requires**: the pending tracker rows reporting; feed from the Benches/measurement discipline, not ad-hoc probes.
**Complexity**: Complex (spans sessions).

### (optional) A craftable full bug-protection garment (ideas.md i7)
**What**: revive the cut `NOT_USED_Bp_BeeSuit` (a `GameSourceModify`/blueprint grant) or ship a mod "netted hood" at BugProtection 5, so the "about a tenth" forage-bite reduction W7 names is actually reachable.
**Why**: today the best obtainable gear reaches a fifth-to-a-quarter; the headline protection number is unachievable. Either make it reachable (this) or stop advertising it (W7).
**Requires**: W7 decision (reword vs build).
**Complexity**: Medium. Owner design call.

---

## Phase 3: Integration & Depth

> Cross-mod ties are already shipped and guarded. No open plan proposes new ones; revisit only if a sibling mod opens a natural hook.

Shipped integrations (keep working on game/framework updates): H&F/CMC lit incense for athame rites (IncenseRiteGuard), WDI heron raids on fishponds (HeronRaidGuard), ForestLore mud volcano + Ancient Cairn Underworld door, FarTerritory selkie on the Driftwood Shore, ACT salt-cured meat as black-bear bait, Sirus23 owl/wolf/fox interplay. All optional and no-op when the partner mod is absent.

---

## Phase 4: Polish

| Item | What | Complexity |
|------|------|------------|
| **W15 - finish the mud volcano picture** | `hw_event_mudvolcano.json` still ships the vanilla `Dirt_Pile` stand-in; its own art was generated (2026-10-09) but never keyed. `/process-card-art HarshWilds hw_event_mudvolcano --from <recorded resource_url>`, then point `CardImageWarpData` at `hw_event_mudvolcano`. Tracked by `hw_mudvolcano_real_play_and_art_person`. | Quick-Medium |
| Owner `/review-art` sign-off bookkeeping | Most new pictures (Fairy Stone, the creature set, the realm images) now hold `approved` verdicts; close out any sidecar that still reads "awaiting" (overlaps W11). | Quick |
| Description / caveat pass | As each pending verification row closes, drop the matching "not yet confirmed" / "newly drawn" caveat from the README in the same commit. | Quick |

---

## Long-term Vision

Harsh Wilds is feature-complete against all three of its archived plans. Its natural endpoint at v1.0 is a **balanced, fully-documented** version of the current scope: every threat's numbers tuned against real play, every player-facing claim accurate (the framework floor and the five doc fixes of Phase 0 close the current accuracy gaps), and every "not yet confirmed" caveat retired as its tracker row passes on the EA 0.70b build. The role it fills is the studio's "harder, more mythic forest" layer, composed of optional switches so a player tunes their own difficulty.

**Potential major additions** (not yet justified - revisit after the tuning pass):
- A craftable full bug-protection garment (see Phase 2 / ideas.md i7) - the smallest concrete addition, and it closes a real reachability gap.
- A difficulty "preset" meta-switch that sets several threat switches at once - fits the config-switch architecture if players find per-threat tuning fiddly.
- Deeper realm progression (a reason to return beyond the one-bargain-a-run limit) - fits the realms theme but needs a designed loop before it earns a slot.

Anything worth building belongs in `Documentation/Plans/HarshWilds/MASTER_PLAN.md` (the `## Audit remediation` section, re-created by `/audit-to-plan` for the Phase 0 fixes) or its Considered table; never create a stub under `Documentation/Ideas/`.

---

## Maintenance Calendar

| Trigger | Action |
|---------|--------|
| When a release raises a shipped feature's runtime floor | Bump the player-facing "Requires" line and README version-history in the SAME commit (the C3 class); a `/nexus-publish` RefCheck catches member-existence drift, not a runtime-behaviour floor |
| After any new content phase | Run `/audit-mod HarshWilds` and update this roadmap |
| When a `CardImageWarpData` or stat value changes | Update the card's `//` comment and `.art/<name>.json` sidecar in the same commit (the m10-m14 / W11 class) |
| When reviving any vanilla `NOT_USED_`/art-less card | Ship its `GameSourceModify` `CardImageWarpData` patch + PNG in the same change and pin the UID (the C2 class) |
| Before any Nexus upload | Confirm the release zip carries no removed-content orphans (the C1 class); `dotnet clean -c Release` if in doubt |
| Game version update | Run `/update-mod-version`, check CLAUDE.md for EA version notes, re-run `/diagnose-log`; refresh `lib/Assembly-CSharp.dll` and the Unity modules |
| After fixing a critical issue | Run `/critical-analysis HarshWilds` to verify the fix |
| After Phase 2 tuning | Run `/export-to-repo HarshWilds` and bump version |

---

## Skill Cheatsheet for This Mod

```
/audit-mod HarshWilds           - full health check, updates .audit/
/critical-analysis HarshWilds   - adversarial review (top-level file is stale, pre-EA-0.70b)
/repair-items HarshWilds        - auto-fix item JSON issues
/repair-blueprints HarshWilds   - auto-fix blueprint JSON issues
/review-art HarshWilds          - owner gallery pass
/build-mod HarshWilds           - build Release DLL
/deploy-mods HarshWilds         - build + deploy to game
/nexus-publish upload HarshWilds - upload the new release + changelog (after C3)
/package-mod-suite              - rebuild MUM suite (HW is a suite mod)
/update-mod-version HarshWilds <ver> - bump version in all 3 files
/export-to-repo HarshWilds      - push to public repo
```

## Plan Reconciliation Log

### 2026-10-04 - MASTER_PLAN
- **Verdict:** counts: 51 pack prompts and 33 plan features checked. Pack: 5 VERIFIED-DONE (research Prompts 1 to 4, whose four `Documentation/Research/HarshWilds/wave0-*.md` static files exist, and Prompt 13, verified by its own gate), 10 built and awaiting verification (Prompts 8 to 12 and 14 to 18), 36 open (5, 6, the second run of 7, and 19 to 51). Plan: 1 feature VERIFIED-DONE (6), 10 built and awaiting verification (1 to 5 and 7 to 11), 22 open (12 to 33). One STALE-CLAIM pair corrected (the Forest Lore and Far Territory folders now exist).
- **Disposition:** KEEP IN PLACE (36 open prompts remain).
- **Pruned:** pack Prompts 1 to 4, 8 to 18 deleted (their criteria moved to a new Awaiting verification list at the top of the pack); Prompt 7 narrowed to its second run. Plan sections 1 to 5 and 7 to 11 collapsed to one-line BUILT pointers; section 6 collapsed to a pointer and not deleted, because `Development_Tools/Tests/HarshWilds-PublicUids.Tests.ps1` cites it by number. Nothing deleted from the Considered table or the Wave 0 findings.
- **Evidence:** `git log -- HarshWilds` named the build commits (`1d901063a`, `4b7677636`, `d93d3bb37`, `2b17872fd`, `7d65acc0f`, `57f4299c8`, `28ff3ffd4`, `56eb10605`, `30a4ed362`, `a7e7f26f0`, `f9f16ac29`). A probe script read the live files: `Lynx.json` and `Tgr_HW_BloodMoon.json` carry the `Counter` GUID; `hw_tgr_blackbear.json` holds 16 `ExcludeInventory` true rows with `MaxWeightPerCard` -5 against 20 false rows (16 bait plus 4 counterplay); all five larder UIDs sit in both the bait rows and `hw_event_blackbear.json`; the eagle names `DogFriend`, `fc_wolf_companion`, `fc_fox_companion` and the `BloodSpilled` and `RainValue` GUIDs; `MuskOx2.json` and `MuskOx3.json` carry `hw_muskox2` and `hw_muskox3`; the heron, adder and cold snap files, their gates and `Plugin.cs` guard registration exist; `Tgr_HW_Adder.json` holds 24 `RequiredCardsOnBoard` actions; `hw_stat_eclipse.json` carries -110. Zeros for the unbuilt features (no `hw_tgr_wolverine.json`, `Tgr_HW_AlgaeBloom.json`, `SmithingBurnHook.cs`, `hw_lynx_trapped`, `hw_tune_raids`, no `Traps` in `Lynx.json`, no `wave0-live-a.md` or `wave0-live-b.md`) ran beside controls that hit (`hw_switch_heron` found by `git grep`, `Heron` found in `Switchboard.cs`). `ForestLore/` and `FarTerritory/` exist at 0.1.0 (a control that the folder probe could hit; the first run of that probe wrongly asserted both absent and failed, which is how the stale claim was caught). Deployed `Harsh_Wilds.dll` MD5 `014eb29f...` differs from `bin/Release` `9f11029d...`, both ModInfo at 0.7.0. Every `T\d+\.\d+` id left in the plan and the pack resolved in `.claude/playthrough-test-status.json` (22 and 29 ids, none missing).
- **Verification debt:** T2.1100 to T2.1117 (all 18 pending), and T2.482 and T2.484 (0.7.0 content, pending). No built feature lacks a tracker row except feature 6, which its gate verifies.

### 2026-10-07 - MASTER_PLAN (cleanup-plans fleet sweep)
- **Verdict:** 33 plan features and 51 pack prompt numbers checked against `HarshWilds/` at `189f8b99e`. 1 feature VERIFIED-DONE and pruned (7); 0 OBSOLETE; 17 built features awaiting verification (1 to 5, 8 to 11 and 13 were already pointers; 15, 17 to 21 and 23 collapsed in this pass); feature 6 stays a pointer (gate-verified; its README contract waits on W0-11's live probe); 0 FAILED (eight harness FAILs were CONTROL or fixture faults, none a mod defect); 4 STALE-CLAIMs corrected (section 0's version bullets, the Release tail's "not MUM-bundled" and "cites no tracker ids", the "uncommitted / not deployed" notes on 13 to 23); 16 features OPEN (12, 14, 16, 22, 24 to 33) plus the live Wave 0 probes. Pack: 27 open prompts before and after (5, 6, 7, 19, 21, 23, 29, 31 to 39, 41 to 51), 17 awaiting before and after, none fully verified yet.
- **Disposition:** KEEP IN PLACE - 27 open prompts of code and research work remain.
- **Pruned:** plan section 7 (three musk oxen, T2.1104 PASS) deleted; sections 13, 15, 17, 18, 19, 20, 21 and 23 collapsed to BUILT lines (with the facts open prompts read kept as one bullet each, and the bear rows of 17 and 18 folded into section 16); the plan's dated status history of 2026-10-01 to 2026-10-06 condensed to one paragraph (owner quotes kept). Pack: the Awaiting verification list rewritten as one compact bullet per prompt under a gated `## Awaiting verification` heading; Prompts 6, 7, 23, 29, 47, 48 and 51 corrected (built features are live checks, not closes; the bear rows Prompts 24 and 25 shipped; sibling deps met; section 7 citation; 0.8.0 and the pre-release suite membership).
- **Evidence:** `git log -- HarshWilds/` (`67a9ed09f` committed Prompts 22 and 24 to 30, which the pack header still called uncommitted; `git status -- HarshWilds/` clean outside `bin/`); MD5 of the game's `Harsh_Wilds.dll` equals `bin/Release` (`ea8bc11c`), both `ModInfo.json` 0.8.0; `CHANGELOG.md` 0.8.0 (2026-10-05) carries features 1 to 11 and 13. Spot reads: `Bandit.json` `ApproachLabelLocalizationKey` and its CSV rows; `hw_tune_raids` 2 hits in each of the eagle, bear and heron STAs; the `SleepInterrupt` GUID 1 hit in the bear and the eagle STA and 0 in the heron's (as built: the heron wakes nobody); `hw_bp_bugtrap_resin` and `_tar` in `BlueprintTabs.json`; `SmithingBurnHook.RegisterOnce` and `ForageBiteHook` registering through `ActionRouter`; `Switchboard.cs` calling `StatAccess.Set` (line 220; `CSFFModFramework/Api/StatAccess.cs` declares `Set(string, float)`). Open zeros (no `Traps` in `Lynx.json`, no wolverine, mud volcano, trapped lynx, spirit, fairy, realm, shaman or lindwurm file, no `BlackBear` animal, no `wave0-live-*.md`) ran beside a control that hit (`heron` found in three HarshWilds JSON files). Tracker: 32 HarshWilds rows T2.1100 to T2.1131, T2.1100, 1104, 1106, 1110, 1111, 1114, 1116 and 1125 in `confirmedItems`. Harness reports under `TestHarness/client/reports/`: PASS for T2.1101, 1102, 1105, 1109 and 1121 (unrecorded); FAIL for T2.1103, 1107, 1108, 1113, 1118, 1123, 1127 and 1129, each on a CONTROL or fixture step (T2.1127's burn and skilled-smith legs passed). No tracker row filed: feature 23's check is the open T2.477.
- **Verification debt:** T2.1101 to T2.1103, T2.1105, T2.1107 to T2.1109, T2.1112, T2.1113, T2.1115, T2.1117 to T2.1124, T2.1126 to T2.1131, and T2.477.

### 2026-10-09 - MASTER_PLAN
- **Verdict:** 33 plan features and the pack's 51 numbered prompts checked against `HarshWilds/` and the tracker at `51641ef64`. 0 VERIFIED-DONE (every built feature still has at least one pending row), 0 OBSOLETE, 17 built features awaiting verification (1 to 5, 8 to 11, 13, 15, 17 to 21, 23; feature 6 stays a gate-verified pointer), 0 FAILED in the tracker but 12 rows with an untriaged harness FAIL in the 2026-10-09 six-rig batch, 4 STALE-CLAIM corrections (section 13's INFERRED fishing read, section 22's unchecked deploy, the W0-5 and W0-8 findings lines), 15 features OPEN (12, 14, 16, 22, 24 to 33). Pack: 28 open (27 carried plus new Prompt 52), 17 awaiting verification.
- **Disposition:** KEEP IN PLACE - 28 open prompts of code and research work remain.
- **Pruned:** nothing deleted from the plan or the pack. Pack Prompt 6 item W0-8 removed (answered by T2.1118, CONFIRMED 2026-10-09 in `51641ef64`); Prompt 6's W0-12, W0-13 and W0-14 items made skippable once T2.1123, T2.1127 and T2.1129 are recorded. Added Prompt 52 (triage of the 12 six-rig FAILs) and a "Failed - needs a fix pass" list. Every BUILT pointer in plan sections 4, 8 to 11, 13, 15 and 17 to 21 now names the r46 person rows (`9191af9f9`) and the 2026-10-09 confirmations (T2.1107, T2.1115, T2.1118).
- **Evidence:** `git log 189f8b99e..HEAD -- HarshWilds` (only `a11a1fd6f`, comment-only, and a `bin/Release` CSV refresh in `e57d44cfc`); MD5 of the game's `Harsh_Wilds.dll` equals `bin/Release` (`ea8bc11c`), both `ModInfo.json` 0.8.0; a name search under `HarshWilds/` for each open feature's planned files and UIDs (`hw_lynx_trapped`, wolverine, `Animals/BlackBear`, mudvolcano, `hw_spirit`, athame, mistletoe, banshee, shaman, lindwurm and 15 more) found 0 hits, control `hw_tgr_heron` 4 hits; a tracker script read all 118 Harsh Wilds rows (T2.1107, T2.1115, T2.1118 newly in confirmedItems; T2.1326 to T2.1356 filed as person rows); the newest report per row under `TestHarness/client/reports/` gave six-rig PASS for T2.1102, T2.1105, T2.1109, T2.1113, T2.1121, T2.1123, T2.1124, T2.1126, T2.1127 and T2.1129 (unrecorded, not in the skeptic-rejected list of `.claude/handoffs/playthrough-six-rig-run-2026-10-09.md`) and FAIL for T2.1101, T2.1103, T2.1108, T2.1112, T2.1117, T2.1119, T2.1120, T2.1122, T2.1128, T2.1130, T2.1131 and T2.477; T2.1118's report asserts eight rod casts with no Perch during the bloom. The deployed Forest Lore `MudVolcano.json` and Far Territory `FT_Shore.json` are byte-equal to source (MD5 `d502b8ad`, `c75bbf97`). No `.claude/game-lock.txt` exists, so the lane is free.
- **Verification debt:** T2.1101 to T2.1103, T2.1105, T2.1108, T2.1109, T2.1112, T2.1113, T2.1117, T2.1119 to T2.1124, T2.1126 to T2.1131, T2.477, and the person rows T2.1326 to T2.1339.

### 2026-10-09 (later) - MASTER_PLAN, second /cleanup-plans pass
- **Verdict:** NOT drained. 28 open prompts, 17 awaiting verification. 0 pruned, 0 obsolete, 9 stale claims corrected (version bullets and seven BUILT pointers that said Unreleased but shipped in 0.9.0). Prompt 52 narrowed: 618ef7c78 reworked 11 of its 12 FAIL scenarios; it now triages T2.477, T2.1119 (new MissingStatInfo on every Spearfish cast) and T2.1122 (eight-day eagle count 1 of 8).
- **Disposition:** KEEP IN PLACE - code work remains.
- **Pruned:** nothing; the pack's Failed section rewritten to the post-rework state; header notes that the next build prompt must open a new Unreleased CHANGELOG head and Prompt 51 now closes 0.10.0.
- **Evidence:** audited against 1d9cbf121. 375d80a78 set 0.9.0 for the MUM 2.1.63 pack with no behaviour change; deployed Harsh_Wilds.dll equals bin/Release by MD5; none of the open features' files exist; batch walkthrough-20261009-154702 results read for T2.1108, T2.1119, T2.1122. PlaythroughRow-Citations 13/13.
- **Verification debt:** T2.1102, T2.1105, T2.1109, T2.1113, T2.1121, T2.1123, T2.1124, T2.1126, T2.1127, T2.1129 (PASS, unrecorded); T2.477, T2.1119, T2.1122 (triage); stale tracker notes on T2.1102, T2.1129, T2.342. T2.1108 was recorded CONFIRMED by the 2026-10-09 second review.

### 2026-10-12 - MASTER_PLAN, drained and archived
- **Verdict:** DRAINED. The pack (header "0 open") holds no open prompt: Prompts 43 (Moon Realm and Underworld, `d90f8502d`..`9e3ee9f30`), 46 (fairy king and queen, `6bd980acb`) and 51 (0.11.0 closeout) landed this day. Plan features 1 to 33: every one is built except feature 16 (the manifest black bear) and the animal beacon row of 26, both parked by the owner 2026-10-12 and recorded in the Considered table; each built feature still has pending person rows. 0 OPEN rows, 0 FAILED, 0 STALE after this pass (the README intro and Status line and the 0.11.0 version were the last stale claims, fixed in the closeout).
- **Disposition:** ARCHIVE - the whole plan moved to `Documentation/Design/Harsh_Wilds_Content_Update_As_Built.md` (section numbers unchanged, so every "plan section N" citation still resolves); the pack was deleted and its Awaiting-verification list was carried into the archive as an appendix, since that list is the only place the per-feature acceptance wording lives.
- **Pruned:** nothing from the plan body (it was already collapsed to BUILT pointers and as-built notes on earlier passes); the pack, 0 open prompts, deleted whole. 188 inbound `Plans/HarshWilds/MASTER_PLAN.md` citations in gates, scenarios, shipped-JSON comments, research and design docs and the tracker were repointed; dated records (CHANGELOG, this log, the 2026-09 plan-review report) were left as written.
- **Evidence:** this session ran the full Harsh Wilds gate list at HEAD (HarshWilds-* 23 gates, Animals-ManifestHygiene, Framework-AnimalSpawnConditions, CardData-Integrity, Csproj-ContentIncludes, MapNodes-Schema, Deploy-Mods, Sprite-NameResolves, CardArt-ShippedForm, Harness-ScenarioDryRun, Version-Synchronization, Encounter-ResultReachability, CardArt-PickRecord, the localization gates; Realms 101, FairyFolk 39, PublicUids 13, RitualObjects 29, Spirits 57 all green when run alone), Release build 0 warnings, `derive_content.py --check` exit 0; scenarios T2.1545, T2.1193 and T2.1194 PASS on dev lane HW-P46 (rig 2) and T2.1196 to T2.1199 PASS on lane HW-P43 (rig 3). Tracker probe: all 111 ids the pack's Awaiting list cites resolve (87 are `pending` rows in `items`, the other 24 are in `confirmedItems`); `Plans-AwaitingRowIds` green. Control: the first run of this probe read `items` as a list and reported all 111 ids missing, so the probe can return a miss; after reading `items` as the dict it is, 0 are missing.
- **Verification debt:** 87 `pending` rows (T2.477, T2.1101 to T2.1102, T2.1105, T2.1109, T2.1113, T2.1117, T2.1121 to T2.1122, T2.1126, T2.1129, T2.1131 to T2.1133, T2.1136 to T2.1141, T2.1143, T2.1146 to T2.1153, T2.1155 to T2.1163, T2.1166 to T2.1167, T2.1170 to T2.1186, T2.1189 to T2.1196, T2.1199, T2.1326 to T2.1339, T2.1540 to T2.1546); the other 24 ids the appendix cites are in `confirmedItems`. The court is T2.1545 (harness PASS) and T2.1546 (person). The founding-plan blight defect (T2.473, T2.477) is unrouted to `/failure-digest` (`Documentation/Research/HarshWilds/harness-triage-2026-10-10.md`).

### 2026-10-16 - MASTER_PLAN (vanilla balance and niche content), drained and archived
- **Verdict:** DRAINED. Section 1 (vanilla balance, HW-B1 to HW-B6 and the coat armour fix) shipped in 0.11.6; section 2 niche rows N1, N2, N4 and N5 were built in 0.11.8 by pack Prompts 4, 1, 3 and 2 (`ea7050bc8`, `7d192a92f`, `476710e87`, `141c651fd`, integrated on branch `hw-pack-merge-2026-10-16` and landed on master 2026-10-17 as 0.11.8, since 0.11.7 had already gone to Nexus without them); N3 (smoke-cure for fleas) was already built before the pass (`Tgr_HW_FleasBogMyrtle`, `Tgr_HW_FleasJuniper`, T2.488), so the pack never carried it. Every new number is a tunable placeholder.
- **Disposition:** ARCHIVE - the plan moved to `Documentation/Design/Harsh_Wilds_Vanilla_Balance_As_Built.md` (section numbers unchanged); the pack, 0 open prompts, was deleted and its Awaiting-verification list carried into the archive as Appendix A.
- **Pruned:** the section 2 idea table became as-built lines. Four live citations repointed (the N1 trigger's `//Decision`, the Coats and BalanceGates test headers, a `Deploy-Mods.ps1` comment); dated records left as written.
- **Evidence:** on the integrated tree, `dotnet build -c Release` 0 warnings 0 errors and `Development_Tools/Run-Gates.py` over every `HarshWilds-*` gate plus the localization, card-art, sprite, drop, blueprint, version, plans, encounter-guard and UID gates: 40 gates, 0 red. Two mutation cases that threw under `Set-StrictMode -Version 3.0` were fixed first (`5add5f379`; BalanceGates B4 was red on master under Run-Gates since 0.11.6).
- **Verification debt:** T2.1749 to T2.1754 (0.11.6) and T2.1800, T2.1802, T2.1804 to T2.1810 (0.11.8) pending. Card art for the Lynx Cloak, Lindwurm Fang, Dragon Charm and Wolverine at the Kill is a stand-in (no OpenArt access in the build session).


### 2026-11-06 - Fleet_APE_Port
Scope: Fleet
- **Verdict:** Fully landed. Section 10 (W0.10) rows 11 and 14 - the plan's last two open code
  rows - built, build-verified across every affected mod, and gate-verified in Prompts 45 and
  46 (`Api.Npc.RegisterMoveGuard`/`MoveGuardPatch` for row 11; `GameQuery.IsInPlayerEnv` made
  public plus 3 call-site migrations for row 14). Every other section (1, 2, 3, 4.1, 5.1, 5.7,
  6.4, 6.5, 8, 9) was already reduced to as-built lines in earlier prompts. 0 open code rows
  remain in the plan or its pack.
- **Disposition:** ARCHIVE - plan doc moved to `Documentation/Design/Fleet_APE_Port_As_Built.md`
  (full history preserved, nothing summarized away). Pack
  (`MASTER_PLAN_Implementation_Prompts.md`) DELETED per policy (packs are always deleted, never
  archived); its citations elsewhere were repointed to the landing commit of the row each one
  names, since no archive exists for it.
- **Pruned:** `Documentation/Plans/Fleet/MASTER_PLAN.md` and
  `Documentation/Plans/Fleet/MASTER_PLAN_Implementation_Prompts.md`, both now removed from
  `Documentation/Plans/Fleet/`.
- **Evidence:** Row 11 commit `9a5305424` (Prompt 45, `Api.Npc.RegisterMoveGuard` +
  `MoveGuardPatch`, collapsed into the pack by `a3c7ab227`); row 14 commit `5c28c03e4` (Prompt
  46, `GameQuery.IsInPlayerEnv` public plus the 3 call-site migrations in one commit, collapsed
  into the pack by `e01e911ef`); unrelated pre-existing gate fix found during verification,
  commit `6f0a0bc91` (`CMC-SilentExits.Tests.ps1`, 3 stale rows from the earlier StatAccess
  migration); citation sweep commits `6567bc510` (`.claude/playthrough-test-status.json`
  private-index fix) and `e01776032` (gate comment + `AUTHORING.md`). `python3 -c` count against
  `.claude/playthrough-test-status.json`'s `items` bucket for rows citing
  `Fleet_APE_Port_As_Built.md`: 4 pending, 0 dropped; `confirmedItems` bucket: 25 already
  confirmed. `git status --porcelain -- Documentation/Plans/Fleet/` empty after the move.
- **Verification debt:** 4 rows still `pending` in `.claude/playthrough-test-status.json`
  `items` as of this sweep: `cmc_homestead_kit_metal_nuggets`,
  `fw_mod_action_sounds_resolve_smithing_heard`, `fw_heated_metal_art_look_person`,
  `act_metal_gloves_art_look_person`. Per CLAUDE.md "code work never waits on a human
  playthrough," these do not block this archival; they remain open tracker rows for a future
  human playthrough pass to confirm.

### 2026-11-11 - MASTER_PLAN (audit remediation AF1), drained and archived
- **Verdict:** DRAINED. The plan held one row (AF1, the golden-hind build-output orphans), 0 feature rows and no pack. Checked part by part against disk on 2026-11-10 and 2026-11-11: build output clean, installed copy and release zip rebuilt clean at 0.11.11, both embedded suite zips and both Mod Update Manager DLLs clean, the live Nexus 0.11.10 file clean, the preflight orphan scan built (`dec663077`). 1 STALE-CLAIM corrected: the row's "unresolved `hw_encounter_goldenhind` reference" (no such card ever existed; the hind had no encounter by design).
- **Disposition:** ARCHIVE to `Documentation/Design/Harsh_Wilds_Audit_Remediation_2026-11_As_Built.md`. `Documentation/Plans/HarshWilds/` no longer exists.
- **Pruned:** this roadmap's three Phase 0 rows for C1 collapsed to one done line. `Documentation/Ideas/IDEAS_OVERVIEW.md` repointed; `.audit/summary.md`, `.audit/ideas.md` and the modwide critical-analysis given dated resolution lines; four `Documentation/Fleet_Review_Queue.md` checkboxes ticked. Dated records left as written.
- **Evidence:** `Documentation/Benches/HW_GoldenHind_Shipping_2026-11-10/` (two read-only scan scripts, raw results, a generated `SUMMARY.md`): installed folder 415 files, 0 golden-hind files; `Harsh_Wilds_0-11-11.zip` 416 entries, 0; the Nexus MAIN 0.11.10 manifest 416 paths, 0, its archive md5 equal to the recorded upload, with the control that the archived 0.11.2 to 0.11.4 manifests each list all five; HarshWilds `bin/Release` 409 files under subfolders, 0 with no source. Deploy: `Deploy-Mods.ps1 -CSFFMFW -HarshWilds`, 2026-11-10 10:48, the framework with it because 0.11.11 calls `Api.Localized` and the installed framework build lacked it. A four-agent read-only sweep on 2026-11-11 (local artifacts and rigs, git and the public repo, the Mothership and Harman over ssh, runtime residue) found nothing that ships still carrying the files; what it found and left is in the bench README. Rig 2's game log of 2026-11-11 01:52 loads 0.11.11 with no hind line. Preflight on HarshWilds with G20d: 0 CRITICAL, 0 WARNING.
- **Verification debt:** none added. The row named no in-game acceptance check; its runtime check was the Nexus file read. The `.audit/items-report.md` and `.audit/images-report.md` bodies still describe the removed files; re-running them is on the next `/fleet-review` pass item in `Documentation/Fleet_Review_Queue.md`.

### 2026-11-14 - MASTER_PLAN (audit remediation AF1, the Fairy Stone picture), drained and archived
- **Verdict:** DRAINED. The plan held one row (AF1, audit CRITICAL C2: the revived vanilla `NOT_USED_FairyStone` has no sprite and drew a blank card), 0 feature rows and no pack. Built 2026-11-14 in `0a1c8754c`: `GameSourceModify/563078cfd4356834f960cdd2e3085b3f.json`, `Resource/Picture/hw_fairy_stone.png`, and the UID pinned in `Development_Tools/Tests/Art-ArtlessVanillaGrant.Tests.ps1`.
- **Disposition:** ARCHIVE to `Documentation/Design/Harsh_Wilds_Audit_Remediation_2026-11-14_As_Built.md`. `Documentation/Plans/HarshWilds/` no longer exists.
- **Pruned:** nothing from the plan body (`/audit-to-plan` had already marked AF1 resolved in `3b391630a`). This roadmap's pointer to the plan, `Documentation/Ideas/IDEAS_OVERVIEW.md` and `.audit/ideas.md` repointed; `.audit/summary.md` and the realms module report given dated lines. Dated records left as written.
- **Evidence:** the gate test failed 1 of 6 with only its pin applied and passes 6 of 6 with the patch (commit message of `0a1c8754c`); both `realms` module reports of 2026-11-14 read the card as carrying art (`b80695bb9`); the 2026-11-14 summary reads 9/10 PASS with C2 closed (`3b391630a`). Not seen in a running game: the installed copy predates the commit.
- **Verification debt:** tracker row T2.2224 (`hw_fairy_stone_card_image`, person). The picture is one generated sample that waits on the owner's `/review-art` look.
