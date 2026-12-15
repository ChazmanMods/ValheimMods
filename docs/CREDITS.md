# Community integrations

When you unload a pack, you want to keep your next meal. At the enchanting table, you want to use what you already have in nearby chests. Four independent Thunderstore publishers tackled details like these in seven packages that build on Runic mods. Thank you for the work and for documenting where each integration applies.

[Compatibility guide](COMPATIBILITY.md) · [Storage extensions](https://thunderstore.io/c/valheim/p/Chazman/RunicStorage/dependants/) · [Crafting extensions](https://thunderstore.io/c/valheim/p/Chazman/RunicCrafting/dependants/) · [Inventory extensions](https://thunderstore.io/c/valheim/p/Chazman/RunicInventory/dependants/)

**Before you install** · These are independent projects. The following requirements come from their publishers' pages reviewed on December 15, 2026. A version listed here identifies what the developer targeted. Chazman Mods has not verified these combinations in this review. Use the linked package page to check for newer builds and support instructions.

## Vercadi

Vercadi connected chest access with backpack supplies, protected food slots, enchanting and server automation. The version checks matter. Three helpers below check for Runic 2.3.0 components. Those checks exclude the versions in [RunicModSuite 1.2.52](https://thunderstore.io/c/valheim/p/Chazman/RunicModSuite/), which lists Storage 2.3.5 and Crafting 2.3.2.

| Project | What it adds | Author's target |
| --- | --- | --- |
| [RunicFoodGuard 0.1.7](https://thunderstore.io/c/valheim/p/Vercadi/RunicFoodGuard/) | Keeps dedicated food stacks in place while Quick Stack transfers spare food. Store All follows its own rules. | Client. RunicStorage 2.3.0 and ExtraSlots 1.2.13 through 1.2.16. |
| [AdventureBackpackCompatibility 0.1.12](https://thunderstore.io/c/valheim/p/Vercadi/AdventureBackpackCompatibility/) | Extends Quick Stack to a closed, equipped backpack. Adds optional crafting, building and portal checks. | Server and clients. RunicStorage 2.3.0, AdventureBackpacks 2.2.9 and ConditionalConfigSync 1.0.10. Crafting support uses RunicCrafting 2.3.0. Portal checks target ServersideQoL PortalProgression 2.0.11 on the server. |
| [RunicEnchantingCompatibility 0.1.12](https://thunderstore.io/c/valheim/p/Vercadi/RunicEnchantingCompatibility/) | Lets Epic Loot use eligible stored items and ingredients at the enchanting table. | Client. Epic Loot 0.14.13, RunicCrafting 2.3.0 and RunicStorage 2.3.0. Optional AdventureBackpacks 2.2.9 and ExtraSlots 1.2.16. |
| [RunicQoLCompatibility 0.1.2](https://thunderstore.io/c/valheim/p/Vercadi/RunicQoLCompatibility/) | Handles cases where ServersideQoL automation temporarily controls a chest that Runic needs. | Server and clients. Targets the original RunicCrafting 1.1.9 and RunicStorage 1.3.9 binaries. |

## EmpressAlae

[EpicLoot RunicCrafting Bridge 1.0.3](https://thunderstore.io/c/valheim/p/EmpressAlae/EpicLoot_RunicCrafting_Bridge/) lets an enchanting action spend ingredients in nearby authorized containers. The player carries the equipment being changed. The bridge targets EpicLoot 0.14.5 and RunicCrafting 1.1.0 and disables itself on a different Crafting assembly version.

## s6652289

[RunicInventoryFix 1.0.1](https://thunderstore.io/c/valheim/p/s6652289/RunicInventoryFix/) documents why two Left Alt mouse gestures can collide. This client patch gives Stackmaster the mouse gesture while leaving RunicInventory's keyboard toggle available. Its author checked Inventory 1.1.9 and also documented a patch-free option. Change Stackmaster's storage modifier to preserve both mouse actions.

## diegopho13

[RunicStorage HideQuickStackRules 1.2.1](https://thunderstore.io/c/valheim/p/diegopho13/RunicStorage_HideQuickStackRules/) hides the Quick Stack Rules button. Its author describes a visual change and a fix for periodic interface scanning. The [dependency list](https://thunderstore.io/c/valheim/p/diegopho13/RunicStorage_HideQuickStackRules/required) names RunicStorage 1.3.8.

## Help keep the list accurate

If an integration stops working, keep your production save on a known working profile. Compare the base packages with and without the helper on a copy. Send helper-specific results to its publisher using their preferred support channel. For a failure that also occurs with Runic alone, [open a Runic issue](https://github.com/ChazmanMods/ValheimMods/issues/new) with the exact versions, steps and redacted log excerpt. Developers can use the same link to suggest a new listing or correct a version.
