# How Runic releases are checked

**Gameplay first.** A craft should work on the first input. An authorized second player should see the same chest contents. A relog should preserve the right result. A correct item count can still hide a problem if the game stalls or requires another click.

[Full Runic Practical Release Validation Protocol](../RunicCrafting3/RELEASE_VALIDATION_PROTOCOL.md) · [Compatibility guide](COMPATIBILITY.md) · [Community integrations](CREDITS.md)

## What earns a pass

Reproduce the reported behavior on a copy, identify what changed and list the neighboring actions that could break. Pick a risk level before testing. Recheck the original failure, then change one condition that might expose the same defect. Compare timing and input responsiveness against a known baseline. Escalate when observations warrant it.

| Risk | Typical scope | What to test |
| --- | --- | --- |
| 1 · Local | 2–5 checks | Build, original defect, closest neighboring action, unexpected log errors. |
| 2 · Connected behavior | 5–12 checks | Add normal and denied cases, likely regressions, reload for saved state and host/client checks for multiplayer. |
| 3 · Shared or persistent state | 10–25 checks | Add a genuine joined client, independent observer where applicable, concurrent use, reconnect, relevant integrations and upgrade checks for changed persistence. |

These ranges guide effort. For inventory work, count everything across players, containers, pending outputs and ground. Starting items plus legitimate production minus legitimate consumption must equal the final count. Check permissions and item metadata too. A simulated client cannot establish what another player actually saw.

Use **PASS** for a supported result with the affected risks covered, **FAIL** for a demonstrated defect and **INCOMPLETE** when important evidence is missing. State the untested risk even when every automated check passed.

## Results reviewed on December 15, 2026

These records describe the named versions and tests only. Read the linked notes for their scope.

| Evidence | Observed result | Limit |
| --- | --- | --- |
| [Storage 1.2.4 Quick Stack](https://github.com/ChazmanMods/ValheimMods/blob/29b072f64b136328204fbf259f8279d15eff8cd2/RunicStorage/TESTING.md) | 54 of 54 automated checks passed. The player confirmed the fix in game on September 14. | Historical acceptance of that regression. Storage 2.3.5 needs its own checks. |
| [Inventory 1.1.6 exclusions](https://github.com/ChazmanMods/ValheimMods/blob/29b072f64b136328204fbf259f8279d15eff8cd2/RunicInventory/TESTING.md) | 168 of 168 automated checks passed. | The record explicitly leaves live Storage 1.2.5 acceptance pending. |
| [Production 2.3.5](https://thunderstore.io/c/valheim/p/Chazman/RunicProduction/changelog/) | Release notes describe a cooking API correction for [#11](https://github.com/ChazmanMods/ValheimMods/issues/11). | The [October source](https://github.com/ChazmanMods/ValheimMods/blob/29b072f64b136328204fbf259f8279d15eff8cd2/RunicProduction/CHANGELOG.md) lists 2.3.4. Package confirmation remains open. |
| [Discord routing tests](../tools/discord/test_alerts.py) | 11 offline test groups passed, including all 27 package destinations, the 11 existing issue routes, fallback, direct comment links and simulated delivery errors. | These tests did not contact Discord or exercise a hosted Actions runner. |

## Current stability checks

**INCOMPLETE** · No new Valheim playtest result is claimed for the cases below. Test on disposable copies. Keep the original world, character and server data intact.

| Check | What must hold |
| --- | --- |
| [BuildCamera progression report](https://valheim.hexium.gg/mods/Azumatt/Build_Camera_Custom_Hammers_Edition/threads/414) | Compare the same early character with the camera off, surveying with pickup disabled and with a legitimate pickup. Check actual learned pieces after relog. The reporter's Runic version is unknown. |
| [WaterGardens #8](https://github.com/ChazmanMods/ValheimMods/issues/8) | Remove the pond, reload the area and restart the dedicated server. Both clients must be able to cultivate the affected ground. Confirm older damaged areas separately. Preserve adjacent edits. |
| [Storage #9](https://github.com/ChazmanMods/ValheimMods/issues/9) and Inventory | Isolate MultiUserChest, Storage, then both. Test two players reaching for the last stack. Confirm locked cells, permissions, item totals, responsiveness and agreement on reconnect. |
| [Production #11](https://github.com/ChazmanMods/ValheimMods/issues/11) and [#2](https://github.com/ChazmanMods/ValheimMods/issues/2) | Test startup and cooking on matched 2.3.5 installs. Independently reopen a linked smelter with its former owner offline and trace the output. |

## Record a result

Copy this block into the release notes. Link only redacted evidence. Protect world data and private player information.

```text
Package, version, hash, source revision and test date
Valheim, BepInEx, OS, dependencies, host and peer roles
Fix and root cause
Risk level, affected actions, likely regressions and rationale
Checks planned / run and results for each
Original reproduction, variation and negative case
Responsiveness, authority, conservation, peer agreement and persistence
Issues found and evidence links
Untested risk
Verdict (PASS / FAIL / INCOMPLETE)
```
