# Roadmap: QuickTransfer
Version at time of writing: 1.9.7
Date: 2026-12-06
Audit score: 9/10 - SHIPS WITH CAVEATS (consolidated 2026-12-06)

## Current State

**Theme**: A pure input-handling utility. Hold a modifier and right-click (or middle-click) a card stack to move several cards at once in or out of the open container, with presets, tag/spoilage filters, undo, a hover hotkey, per-container settings, and a localized overlay. For players who move items in bulk; it changes no game data.

**Content**: 0 items / 0 blueprints / 0 structures / 0 perks / 0 custom images (C# only - the mod ships no `CardData/` and no `Resource/Picture/`).

**Stability**: 9/10 - SHIPS WITH CAVEATS. 0 CRITICAL, 0 design gap, 1 open warning, all non-gameplay and all below the 5-warning deduction floor. The three warnings open at the 2026-11-15 consolidation are all **closed**: the old **W1** (`ParentLayoutGroup` silent read) and **W2** (`Destroyed` silent read on the public API) were made loud at `3bf53e6798` (2026-12-01) via `Reflect.TryGetMember` + `WarnFeatureOnce`, gated by `QuickTransfer-SilentReflectionGuard.Tests.ps1`; the old config-save **W3** closed when row **T2.2248** was filed (2026-12-01). The 36-site reflection-signature debt is **retired** - every reflected name is pinned in `ReflectedNames.json` and `reflect_names.py check` holds `uncovered: 0` against the EA 0.70b decompile. Fixed 2026-12-06: **W1** (the em-dash character in three `Plugin.cs` comment headers, now plain hyphens, baseline pin dropped) and **W2** (the `README.md` `For:` line now reads `EA 0.70b`). Open now: **W3** (NEW, transfer): the dead-`GraphicsManager` short-circuit added by `6398675abc` runs in `RequestUndo` BEFORE the `Readable` check (`QuickTransferPatch.cs:608` vs `:615`), so a never-readable (member-rename) context is mislabeled "the batch's run has ended" instead of "the destination cannot be read". `WatchUndoContext` checks `Readable` first and is correct. W3 was settled from source at the 2026-12-06 consolidation (real and reachable; the player overlay and end state are unchanged, only a misleading `LogDebug` cause line differs), so it is a WARNING, not a CRITICAL. The mod survives the EA 0.70b engine move: 1.9.7 adds `gameObject.hideFlags = HideFlags.HideAndDontSave` as the first statement of `Plugin.Awake`, without which Unity 2022 destroys the BepInEx manager object and disables every mod's `Update`/coroutines.

**Open work**: No 🔴 Open retrospective names this mod. One 🟡 Pending Verification retro, `wikimod-old-save-load-crash`, names Quick Transfer only as a symptom witness (a player's batch "found nothing" on a board WikiMod's stale `AddSlot` had emptied) - a third-party cause, not a QT defect. In-game verification rows still `pending` in `.claude/playthrough-test-status.json`: T2.2315 (the undo record clearing across a save-reload, filed 2026-12-05 by the `6398675abc` fix), T2.214 (clause (d) only - a frozen liquid / CT8 sibling guard that no harness step sets up; the row carries a 2026-11-13 harness PASS on every other clause), T2.2227 (the M1 Tag Filter fix), T2.2248 (a nudged amount surviving a quit and relaunch), and T2.652 (real-keyboard count-key sharing). Three rows the earlier roadmap listed as open are now **confirmed**: T2.333 (WDI Workshop scan cost, 2026-10-04), T2.1267 (hotkey text-box guard, 2026-10-12) and T2.668 (locked-clicked-card, 2026-10-29). The pending rows are human-at-a-build checks of already-shipped code, not code work.

**Framework compliance**: Soft-dependency on CSFFModFramework (`Plugin.cs:34`, `SoftDependency`), used only for the overlay's localization loader; without the framework the mod still loads and the overlay falls back to built-in English. The mod patches the UI event handlers `CardGraphics.OnPointerClick` (prefix + postfix) and `SoundManager.PerformCardAppearanceSound` (prefix) directly. The Tier-2 services (`ActionRouter`, `SpawnService`, `TickEvents`) are **not applicable** here: they exist to keep mods off game *coroutines* and spawn paths, and this mod patches neither - it intercepts a UI click event and spawns/destroys no cards (it replays the vanilla click). No deprecated patterns present (no `DropCollectionGuardPatch`, no unfiltered hot-path prefix, no `ModLoaderVerison`/`ModEditorVersion`, no manual perk/blueprint injection - there is no content to inject). Every reflected game member was re-confirmed against the EA 0.70b decompile (regenerated 2026-12-02) by the 2026-12-04 and 2026-12-06 transfer module re-runs (`reflect_guard.uncovered: 0`, `reflect_names.py check` 0 failures), and the signature-coverage debt earlier roadmaps tracked is retired. The one open transfer caveat W3 is a diagnostic-ordering issue at undo time, not a silent miss: the correct member-rename Warning still fires loudly at click time.

---

## Phase 0: Stabilize  *(skipped - 0 CRITICAL, no open retrospectives)*

Nothing blocks shipping. The three open warnings are a comment-character lint, a doc-label drift, and a misleading-diagnostic reorder; all are sequenced into Phase 1, not stabilization.

---

## Phase 1: Foundation

> Table-stakes maintenance. None of the three changes the player-visible behaviour; each clears one caveat holding the verdict below a clean PASS.

| Item | Type | Priority | Complexity |
|------|------|----------|------------|
| W3 - in `RequestUndo` (`QuickTransferPatch.cs:602-620`), move the `if (context == null || !context.Readable ...)` short-circuit ahead of the `!GraphicsAlive` branch (mirror `WatchUndoContext`), or tighten the branch to `context != null && context.Readable && !context.GraphicsAlive`; then extend `QuickTransfer-UndoRecordAcrossReload.Tests.ps1` to assert, for `RequestUndo`, that a `Readable` check precedes the `GraphicsAlive` branch, watched red on the current bytes. Restores the accurate "destination cannot be read" diagnostic for a member-rename context | Reliability / observability | P1 | Quick |
| W1 - em-dash characters at `Plugin.cs:46,53,58`: **done 2026-12-06**, plain hyphens, `QuickTransfer/Plugin.cs` pin dropped from `EmDash-Baseline.json` | Fleet-rule lint | P1 | Done |
| W2 - `README.md:5` `For:` line: **done 2026-12-06**, reads `EA 0.70b` | Docs-honesty | P1 | Done |

Version strings are synced at 1.9.7 across ModInfo/Plugin.cs/README/CHANGELOG, Chinese parity is CLEAN (18/18), and BinSync is clean - these foundation items are already satisfied and need only to stay that way. Release hygiene: **1.9.7 is live on Nexus** (`lastPublishedCommit 2d8d793ff`, 2026-12-04, the EA 0.70b repair release). All three open warnings are post-release polish that can ride the next version bump or suite repack; W3 is the only one that touches code, and it ships with its gate extension.

---

## Phase 2: Core Expansion

> No core expansion is indicated. Flagged honestly rather than invented.

The mod is feature-complete for its scope. Its surface already covers adjustable presets, Half/AllButOne, Full Stack, Legacy Custom and middle-click triggers, Drain Matching Stacks, Widen For Non-Piling Cards, Tag Filter, Spoiled Only, Prioritize Most Spoiled, Undo, the Transfer Hotkey, per-container Exclude/Remember keys, batch-sound consolidation, and an English/Chinese overlay. Every advertised feature has a live consumer (audit feature-honesty PASS), and no audit warning or design gap implies a missing capability. A pure input utility has none of the content-pattern gaps (food to preserve, stations to deepen, kits to disassemble) that would justify a new content phase. The mod has a plan folder, `Documentation/Plans/QuickTransfer/MASTER_PLAN.md`, but it is a hardening/verification remediation plan (reflection-coverage gating, a config-string gate, cross-mod contract pins, save-reload investigation), not unbuilt feature content; its section 1 ("Harden now") has largely landed, and the save-reload undo investigation (3.1) shipped at `6398675abc` with the W3 reorder as its follow-up.

---

## Phase 3: Integration & Depth

> Cross-mod hooks. Both current bridges are already shipped; listed for the record.

### Repeat Action key sharing *(shipped)*
**What**: When Repeat Action is installed, Shift+Plus/Minus changes only its repeat count; QT reads RA's six `Keybindings` entries and steps aside.
**Why**: Avoids a key-binding collision between two of the author's own mods.
**Status**: Live via `RepeatActionBridge` (GUID `crispywhips.repeat_action`), lazy-resolved from the first `Update`.

### Utility Belt lock + click-move API *(shipped)*
**What**: A batch never moves a card locked in Utility Belt (`Utility_Belt.LockApi.IsLocked`); Utility Belt in turn calls QT's public `TryClickMoveOne`/`LastRefusal` for Auto-Pull and Store Products.
**Why**: Two-way integration so locked items stay put and UB can reuse QT's one-card move.
**Status**: Live via `UtilityBeltLockBridge` (GUID `crispywhips.utility_belt`). Pinning this published cross-mod C# API against a signature-drift gate is MASTER_PLAN section 4.1.

**Future bridges** are reactive, not planned: add one only when a specific sibling mod surfaces a concrete need (as Repeat Action and Utility Belt did). Do not pre-build speculative integration surface for a utility this mature.

---

## Phase 4: Polish

> Nothing outstanding.

| Item | What | Complexity |
|------|------|------------|
| (none) | No card art to draw (0 cards; the overlay is text, localized EN/CN). Description accuracy is a feature-honesty PASS - README config keys and defaults match `Plugin.cs`. The one doc item (the stale `For:` version label) is sequenced in Phase 1 as W2. | - |

---

## Long-term Vision

QuickTransfer is a mature, feature-complete convenience utility, and its natural endpoint is a maintenance posture rather than growth. It has already weathered the EA 0.70b engine move; at its next version the realistic goal is simply "still works, still clean": surviving game updates (refresh `lib/Assembly-CSharp.dll`, re-check the reflected members the warn-once breadcrumbs guard, all of which are now loud on a rename), keeping the config-save and undo-across-reload in-game bars tracked, and keeping the two cross-mod bridges honest as their partner mods evolve. The biggest justified "addition" is reactive - a third cross-mod bridge if and only if a sibling mod needs one - not speculative new transfer mechanics, which would only bloat an already-broad feature surface.

**Potential major additions** (not yet justified - revisit only on a concrete player request):
- A new cross-mod bridge for a specific sibling mod - fits the established `RepeatActionBridge`/`UtilityBeltLockBridge` pattern, but only when that mod surfaces a real need.
- A richer per-container ruleset (per-tag defaults, not just an on/off and a remembered amount) - fits the per-container theme, but the current two keys cover the demand seen so far.

Any of these worth building belongs in `Documentation/Plans/QuickTransfer/MASTER_PLAN.md` (or its Considered table, with the reason, if not); never create a stub under `Documentation/Ideas/`, which keeps no backlog since 2026-10-01.

---

## Maintenance Calendar

| Trigger | Action |
|---------|--------|
| After any code change | Run `/audit-mod QuickTransfer` (module-scoped) and re-consolidate; update this roadmap |
| Game version update | Run `/update-mod-version`, check CLAUDE.md for EA version notes, refresh `lib/Assembly-CSharp.dll`, re-check the reflected members (`CardVisuals`, `SlotType`, `ParentLayoutGroup`, `CannotBeTransferred`, `Destroyed`, `HoveredCard`, `CardPileCount`, `CopyCardPile`, `GraphicsM`) against the fresh decompile, re-run `/diagnose-log` |
| After fixing a warning | Re-run the affected module's `/code-quality QuickTransfer` to verify the fix |
| Before a public release | `/nexus-publish status`, then upload if behind; confirm the deployed DLL matches the committed build |

---

## Skill Cheatsheet for This Mod

```
/audit-mod QuickTransfer         - full module-scoped health check, updates .audit/
/code-quality QuickTransfer      - C# reliability/maintainability scan (where W1/W3 live)
/critical-analysis QuickTransfer - adversarial review
/build-mod QuickTransfer         - build Release DLL
/deploy-mods QuickTransfer       - build + deploy to game
/update-mod-version QuickTransfer <ver> - bump version in all 3 files
/nexus-publish status            - live-vs-local version check (no key needed)
/export-to-repo QuickTransfer    - push to public repo
```


## Plan Reconciliation Log

> Written by `/cleanup-plans` Step 4b. Append-only: never reword, reorder or delete an entry.
> `/roadmap` Step 7 preserves this section verbatim when it overwrites the rest of this file.

### 2026-09-08 - Audit_Remediation_Plan (closeout)
- **Verdict:** 7 of 7 feature rows built, all in v1.8.0: N1/N3/N4/N7 on 2026-09-07 (commit 73ed3b6a8) and N2/N5/N6 on 2026-09-08 (commit cae637da4). The Fixes section was empty by design (0 CRITICAL / 0 Design Gap at the 2026-09-05 promotion; W1 and W2 stay in the audit trail as non-sequenceable warnings). The pack header still read `4 open` from its 2026-09-07 refresh while all four prompts had shipped, so the cheap signal lagged the tree by one commit.
- **Disposition:** ARCHIVE to `Documentation/Design/QuickTransfer_Audit_Remediation_As_Built.md` (the plan doc with an archive banner, its three remaining rows marked SHIPPED, and the drained pack appended as an appendix). The plan carries five load-bearing premise corrections that exist nowhere else in discoverable form: N1 owes the full count on a non-right trigger and Left is excluded; N7 fired one sound per card and shipped inverted; N6 must measure progress on the sibling slot; N2 resolves its sentinel in the click prefix; N5's CSV path is viable for a content-less mod. Pack `Audit_Remediation_Plan_Implementation_Prompts.md` deleted (drained, all 4 prompts built).
- **Pruned:** nothing from the live plan before archiving; the plan left the tree whole. `Documentation/Ideas/QuickTransfer/IDEAS.md`: the seven Near-Term rows (all shipped) moved to its Shipped section carrying the corrected premises, so `/audit-to-plan` cannot re-promote them; `.audit/ideas.md` (gitignored, local) rows 2/5/6 struck the same way, and its Pattern Gaps rows marked closed.
- **Evidence:** `grep -nE 'HalfSentinel|ParentLayoutGroup|DrainMatchingStacks|OverlayText.Get' QuickTransfer/Plugin.cs QuickTransfer/Patcher/*.cs` hits: N2 `HalfSentinel` at Plugin.cs:76 with the prefix resolution at QuickTransferPatch.cs:331; N6 `DrainMatchingStacks` at Plugin.cs:65/171 with the `ParentLayoutGroup` reads at QuickTransferPatch.cs:419-420; N5 `QuickTransfer/OverlayText.cs` plus `Localization/SimpEn.csv` and `SimpCn.csv` at 7 keys each. `git status --short -- QuickTransfer/` clean. Built `bin/Release/Quick_Transfer.dll` MD5 A0B0E0CC41E7B04B811D60699B4AB470 equals the deployed `BepInEx/plugins/Quick_Transfer/Quick_Transfer.dll`, and the deployed folder holds both CSVs. `Development_Tools/Check-LocalizationParity.ps1`: QuickTransfer 7/7 CLEAN. `ModInfo.json`, `Plugin.cs` `PluginVersion` and `README.md` all read 1.8.0. Every awaiting-verification item's tracker row is in HEAD (`git show HEAD:.claude/playthrough-test-status.json` contains T2.179-T2.182 and T2.213-T2.215), so lifecycle gate 2 holds.
- **Verification debt:** T2.179, T2.180, T2.181, T2.182 (N1/N3/N4/N7), T2.213 (N2 Half preset), T2.214 (N6 Drain Matching Stacks), T2.215 (N5 localized overlay), all `pending` in `.claude/playthrough-test-status.json`; the seven rows' `source` citations were repointed at the archive in the same commit. v1.8.0 is built and deployed but NOT published: the last `/export-to-repo` was 2026-08-24, so the Maintenance Calendar's "After Phase 2 complete" publish trigger is now live.

### 2026-09-26 - Content_Update_Plan (QuickTransfer 1.9.0 closeout)
- **Verdict:** 5 of 5 rows built: enabler 0.1 as TestHarness 1.3.0 (`ui/click`/`ui/drag` take `button`, `hold`, and `card` on click); feature 1 (pull) needed no code; features 2 (Tag Filter) and 3 (Prioritize Most Spoiled) are new code in QuickTransfer 1.9.0; feature 4 (WDI guard) needed no guard because the Workshop has no requirement slot. The build corrected four plan premises (the Item/Inventory mapping in `SwapCard` was backwards; `tag_Fuel` is not a fuel filter at runtime, so the default became `tag_HumanFood,tag_FoodRaw`; the spoilage direction must come from the authored rate, not the live one; the Workshop keeps one card per slot, so pulling from it needs Drain Matching Stacks) and fixed one 1.8.0 defect the scenarios exposed (the overlay hint clobbered every notice while the modifier was held).
- **Disposition:** ARCHIVE to `Documentation/Design/QuickTransfer_Content_Update_As_Built.md`: the plan kept whole under an "As built: what changed from the plan" section that wins where they disagree. No `_Implementation_Prompts.md` pack was ever written, so there was nothing to drain.
- **Pruned:** `Documentation/Ideas/QuickTransfer/IDEAS.md`: the pull, tag-filter and WDI rows moved to Shipped with their corrected premises; the threshold-filter row keeps only its unbuilt pass/fail half. This file's Phase 2 pull and tag rows are marked SHIPPED and the Phase 3 WDI row CLOSED.
- **Evidence:** Harness runs against the live game (EA 0.68b), fixed build DLL MD5 98a7c2e384d541bafd5874eb287a2200 in both QuickTransfer/bin/Release and the deployed plugin folder: T2.330 PASS 190005, T2.331 PASS 192711 (41/41), T2.332 PASS 194716, T2.213 PASS 195049, T2.333 PASS 195620, T2.215 PASS 195904 (regression on the overlay change); red demonstration RED-T2.330 (pull click forced to Left) FAILED as required at 194240. The first runs of T2.332 (193349), T2.213 (193712) and T2.333 (194034) failed and each failure is a correction above. Runtime tag membership from a harness sweep of 4,328 loaded CardData. Pester: Mod-Regression + Csproj-ContentIncludes 91/91, Deploy-Mods + Stable-Layout 62/62, PlaythroughRow-Citations 13/13 (re-run in the release gate below). QuickTransfer builds with 0 warnings, 0 errors.
- **Verification debt:** T2.331 (human half: a real keyboard's Caps Lock must count while HELD, not while toggled on), T2.334 (human half: the reset confirmation and post-click count stay up while the combo is held), T2.214 (split piles need a hand-made split; new clause (f) for Prioritize Most Spoiled), T2.179 (middle-click, automatable now, no scenario yet). All `pending` in `.claude/playthrough-test-status.json`. QuickTransfer 1.9.0 is deployed but the MUM suite embed still holds 1.8.1 until the next suite repack.

### 2026-10-04 - MASTER_PLAN
- **Verdict:** counts: 19 features and 8 Wave 0 items checked; 2 verified done (Features 6 and 7), 7 built and awaiting verification (Features 1 to 5, 8, 9), 10 open (Features 10 to 19), Wave 0 open W0.4 and W0.8 (W0.1 to W0.3, W0.5 to W0.7 answered); pack 15 prompts, 14 open (Prompts 2 to 15), Prompt 1 drained.
- **Disposition:** KEEP IN PLACE (open work remains: the pack's next build is Prompt 2, Feature 10).
- **Pruned:** plan sections 6 and 7 and their Selected rows 6 and 7, the Risk register row for default-on widening and the Feature 6 reference in the prefix-risk row; pack Awaiting verification bullets for Features 6 and 7 (the Feature 8 and 9 bullets now say their scenario rows are confirmed). Numbering kept.
- **Evidence:** tracker read by script: T2.656 (`confirmedItems/qt_all_but_one_preset`), T2.333 (`confirmedItems/qt_wdi_workshop_storage`), T2.657 (`confirmedItems/qt_spoiled_only`) and T2.1266 (`confirmedItems/qt_hover_transfer_hotkey`) all carry `confirmedOn` 2026-10-04T22:57:38.000Z; T2.331, T2.650 to T2.655, T2.658 and T2.1267 are `pending`. Code probes (grep over `QuickTransfer/**/*.cs`, control: each symbol hit its own file): `AllButOne` in 3 files, `AllButOneSentinel` 2, `WidenForNonPilingCards` 2, `CannotPile` 1, `SkipClick` 1, `SpoiledOnlyKey` 1, `IsSpoiledEnough` 1, `TransferHotkey` 1, `TextInputFocused` 1, `RequestHoverTransfer` 2, `RepeatActionBridge` 2. Version 1.9.0 in `ModInfo.json`, `Plugin.cs` `PluginVersion` and `README.md`; `CHANGELOG.md` top heading `## [1.9.0]`; `.claude/nexus-publish-status.json` QuickTransfer `version` 1.8.1 (unpublished). `git log -- QuickTransfer/` shows the feature commits `b604ab8d4` (4), `61dee668c` (5), `470d10e03` (6), `903fe7b46` (7), `a0d95b6f5` (8), `f8bfafe2c` (9). Every `T<n>.<n>` id left in the plan and pack exists in the tracker (script, 0 missing). Not re-run: the scenarios themselves (no game in this pass), Pester gates.
- **Verification debt:** T2.650, T2.651, T2.652, T2.653, T2.654, T2.655, T2.331, T2.658, T2.1267, all `pending`.

### 2026-10-07 - MASTER_PLAN (cleanup-plans fleet sweep)
- **Verdict:** counts: 13 feature sections (1, 2, 8, 9, 11 to 19) and 8 Wave 0 items checked against `a11a1fd6f`. Verified done: Feature 2 (T2.653 confirmed; its section stays as a pointer because the Utility Belt pack's Prompt 14 reads it) plus the W0.1 and W0.6 findings of done Features 3 and 2. Built and awaiting verification: 6 (Features 1, 8, 9 and 19 with rows; Features 11 and 12 with no tracker row or scenario yet). Open: 6 features (13 to 18) and W0.4, W0.8. Failed 0, obsolete 0. Stale claims corrected 4: the Release tail's Chinese line listed the shipped Feature 11 and 12 overlay rows as still expected; sections 13, 16 and 18 cited Feature 3's deleted grounding; section 19 credited its code to `976e8321c`, whose QuickTransfer diff is README and CHANGELOG only (the `RepeatActionBridge.cs` change landed in `ac0e07fff`); pack Prompts 7 and 10 cited a section 11 Grounding that no longer exists. Pack: 11 open before and after (Prompts 3, 4, 6 to 13, 15; first entry Prompt 3, deps none, confirmed next), awaiting-verification bullets 6 to 4.
- **Disposition:** KEEP IN PLACE - 6 open feature rows of code and scenario work remain (Features 13 to 18), plus Prompt 4's scenarios for Features 11 and 12 and three ship prompts.
- **Pruned:** plan: Selected row 2, section 19's design prose (collapsed to its BUILT pointer), the Wave 0 findings subsections W0.1 and W0.6 (each bullet keeps its decision; full text at `189f8b99e`), the resolved Open question on the Exclude and Remember default keys, the Risk register rows for Feature 3 and for Chinese rows, and the sequencing paragraph's list of built files. Pack: the four DRAINED stubs (Prompts 1, 2, 5 and 14; numbering kept, Prompt 15 now depends on 13), and the Awaiting verification paragraph rewritten as four bulleted items each naming its row. Prompts 4, 7 to 10 and 13 now take a new row id from the QuickTransfer block of `.claude/tracker-id-blocks.txt` instead of the live maximum.
- **Evidence:** `git log --oneline 976e8321c..HEAD -- QuickTransfer/ TestHarness/client/scenarios/QT/` returned 0 commits (control: the same range over `Documentation/Plans/QuickTransfer/` returned 4, `a4f572ce5`, `b1c4eb423`, `df3cb326a`, `189f8b99e`). Symbol probe over `QuickTransfer/**/*.cs` excluding `obj/` (control: every symbol hit its own file): `IsExcluded`, `ToggleExcluded`, `ComboNow`, `RememberedAmount` in `Patcher/ContainerSettings.cs`; `ExcludeContainerKey`, `RememberAmountKey` in `Plugin.cs`; `RequestToggleExcluded`, `RequestToggleRemembered` in `Plugin.cs` and `Patcher/QuickTransferPatch.cs`; `Count Up Key` and `Count Down Key (Alt)` in `RepeatActionBridge.cs`; `IsPinnedCard`, `IsSpoiledEnough`, `RequestHoverTransfer` present. `QuickTransfer_Overlay_*` rows: 18 in `SimpEn.csv` and 18 in `SimpCn.csv`. Version 1.9.0 in `ModInfo.json`, `Plugin.cs` and `README.md`. Deployed `Quick_Transfer.dll` md5 `1e0c7574fe79f7d13574278ab51ef777`, equal to `git show ac0e07fff:QuickTransfer/bin/Release/Quick_Transfer.dll` and to `976e8321c`'s copy; its UTF-16 strings include `Count Up Key`, `Excluded Containers` and `Remember Amount Key`. Tracker read by script: T2.653, T2.179 and T2.180 in `confirmedItems`; T2.652, T2.658, T2.1267, T2.214, T2.334, T2.660 and T2.721 `pending`; T2.661 and T2.662 absent (control: T2.660 present); a grep of the tracker for `QuickTransfer/MASTER_PLAN.md Feature 11`/`12`, `ContainerSettings`, `Exclude Container` and `Remember Amount` returned 0 (control: `... Feature 10` returned 1). Unrecorded harness PASSes on disk: `t2-1267-...-20261007-055111` and `t2-214-...-20261007-031921`. Not run: scenarios, builds and gates beyond the four plan-hygiene Pester files.
- **Verification debt:** T2.652, T2.658, T2.1267, T2.721 (plan items), plus T2.214, T2.334 and T2.660 (release readiness), all `pending`. Features 11 and 12 have no row yet: the sweep asked the dispatcher to file one each from the QuickTransfer block.

### 2026-10-09 - MASTER_PLAN
- **Verdict:** counts: 13 feature sections (1, 2, 8, 9, 11 to 19) and 8 Wave 0 items checked against `1405a21d4`. Verified done 1 (Feature 19: T2.721 confirmed 2026-10-09). Built and awaiting verification 3 (Features 1, 8, 9). Failed 2 (Features 11 and 12: their scenarios ran red, a scenario cfg defect, not a code one). Open 6 (Features 13 to 18) plus W0.4 and W0.8 (W0.1 to W0.3 and W0.5 to W0.7 answered). Obsolete 0. Stale claims corrected 2 (sections 11 and 12 said no scenario or row existed). Pack: 11 open before, 10 after (Prompt 6 folded into Prompt 3; Prompt 4 re-opened as a scenario fix and moved first); awaiting-verification bullets 4 to 3; a new Failed list of 1 bullet (Features 11 and 12).
- **Disposition:** KEEP IN PLACE - Features 13 to 18 remain to build and verify, Prompt 4 owes the two scenario fixes and re-runs, and three ship prompts remain.
- **Pruned:** plan: section 19 (Feature 19, VERIFIED-DONE, code `ac0e07fff`, gate and docs `976e8321c`, confirmed by tracker row T2.721 on 2026-10-09 from the six-rig run recorded in `51641ef64`), its Selected row and its Risk register row; three prose references to Feature 19 reworded. Pack: Feature 19's Awaiting verification bullet; Prompt 6 (Ship Phase C), folded into Prompt 3 because any repack takes HEAD's DLL, which already carries Features 11, 12 and 19. Prompt numbers kept (tracker rows T2.661 and T2.662 cite "plan Prompt 4"); dispatch order is now Prompt 4, Prompt 3, then 7 onward.
- **Evidence:** `git log --oneline a11a1fd6f..HEAD -- QuickTransfer/ TestHarness/client/scenarios/QT/ Documentation/Plans/QuickTransfer/` returned 4 commits, none touching QuickTransfer source (control: the same range over the plan folder returned `850b3dc9d`): `850b3dc9d` (plan), `48b0a0c1c` (T2.1267 scenario), `e57d44cfc` (T2.661 and T2.662 scenarios), `a47b5b8e3` (T2.214 scenario). Tracker read by script over `items` and `confirmedItems` by `id`: T2.721, T2.179, T2.180, T2.182, T2.213, T2.215, T2.330 to T2.333, T2.650, T2.651, T2.653 to T2.657, T2.659 and T2.1266 confirmed; T2.652, T2.658, T2.1267, T2.334, T2.660, T2.214, T2.661 and T2.662 pending; none of the eight is on the 2026-10-09 skeptic-rejected list. Harness reports under `TestHarness/client/reports/`: T2.661 FAIL 8 steps at `20261009-012638` and `-062432`, T2.662 FAIL 10 steps at `20261009-012821` and `-065453`, each failing first at the cfg baseline step (`ExcludeContainerKey.Value` / `RememberAmountKey.Value` read `None`); both scenarios' relaunch cfg put the key under `Keybindings` while `QuickTransfer/Plugin.cs` binds both under `Containers` (grep: 4 `Containers` binds). T2.1267 FAIL 4 steps at `20261009-075939` (rig 4, case (c), warning `could not read InGameCardBase.CardVisuals`); T2.214 FAIL 7 steps at `20261009-070901` (rig 5). Quick_Transfer.dll md5 by rig: main install and rigs 2, 3, 6, 7 `1e0c7574fe79f7d13574278ab51ef777` (equal to `ac0e07fff`'s committed build); rigs 4 and 5 a 61,440-byte `37b78245...` matching none of the last 12 committed builds and carrying no `ExcludeContainerKey` string (control: HEAD's build carries it 3 times), mtimes 2026-10-09 07:51 and 07:34. `.claude/nexus-publish-status.json`: QuickTransfer 1.8.1, UtilityBelt 0.1.0 with `UtilityBelt/bin/Release/` holding only `Repeat_Action.dll` and `Utility_Belt.dll`, so 1.9.0 is still unpublished. `git worktree list`: the main checkout only. Not run: scenarios, builds, deploys.
- **Verification debt:** T2.652, T2.658, T2.1267 (plan Features 1, 8, 9), T2.661, T2.662 (Features 11 and 12, scenario fix owed), and T2.214, T2.334, T2.660 (release readiness), all `pending`.
