# Chazman Mods compatibility guide

**December 15, 2026** · [Packages](https://thunderstore.io/c/valheim/p/Chazman/) · [Report a problem](https://github.com/ChazmanMods/ValheimMods/issues/new) · [Community developers](CREDITS.md)

Choose a profile, then check for mods that control the same action. **Documented** means a package author describes the behavior. **Reported** means a player observed it. **Overlap** means two features share a control or responsibility. None of these labels represents a fresh in-game test. Versions identify the releases reviewed.

## Start here

| How you play | Choose this profile |
| --- | --- |
| You host and play on one computer | [RunicModSuite 1.2.52](https://thunderstore.io/c/valheim/p/Chazman/RunicModSuite/) |
| You run a dedicated server | [RunicModServerSuite 1.0.33](https://thunderstore.io/c/valheim/p/Chazman/RunicModServerSuite/) on the server |
| You join a server | [RunicModClientSuite 1.0.42](https://thunderstore.io/c/valheim/p/Chazman/RunicModClientSuite/) on your PC, subject to the server's mod policy |
| You administer a server remotely | Client Suite plus [full RunicSentinel 1.6.2](https://thunderstore.io/c/valheim/p/Chazman/RunicSentinel/v/1.6.2/) for the F3 dashboard |

You can also install individual packages. Match **each shared module** across the server and participating clients. For example, the suites list Storage 2.3.5, Crafting 2.3.2 and Production 2.3.5. The modules have different release numbers. Keep configurations and `RunicOperations` data when updating. Back up the world, characters and server data together before switching profiles.

## Documented exclusions and replacements

| If you use | Avoid combining it with | What to do |
| --- | --- | --- |
| [RunicBuildCamera 1.0.9](https://thunderstore.io/c/valheim/p/Chazman/RunicBuildCamera/) | Build Camera Custom Hammers Edition | Enable one detached camera. RunicPrecisionBuildTool is a documented companion. |
| [RunicCharacterVault 1.0.5](https://thunderstore.io/c/valheim/p/Chazman/RunicCharacterVault/) | ServerCharacters or Landoria CharacterVault | Choose one character manager. Install Vault on the dedicated server and all clients. Keep the entire `BepInEx/config/RunicCharacterVault/` folder in place and back it up outside the update path. Test a restored copy before switching. |
| [RunicSigns 1.2.9](https://thunderstore.io/c/valheim/p/Chazman/RunicSigns/) | BetterSigns | Choose one sign editor. Match RunicSigns on server and clients for the full design features. |
| [RunicSentinel 1.6.2](https://thunderstore.io/c/valheim/p/Chazman/RunicSentinel/v/1.6.2/) or [RunicSentinelServer 1.3.1](https://thunderstore.io/c/valheim/p/Chazman/RunicSentinelServer/v/1.3.1/) | Each other on the host, or separate Server Devcommands | Install one host package and its RunicSafety dependency. Use full Sentinel for listen hosts or building and terrain controls. Ordinary players use [SentinelClient 1.0.5](https://thunderstore.io/c/valheim/p/Chazman/RunicSentinelClient/v/1.0.5/). |
| [ArcaneNaturalWaters 0.9.18](https://thunderstore.io/c/valheim/p/Chazman/ArcaneNaturalWaters/) | Retired `ArcaneWaterWorks.dll` | Replace the older plugin. Install NaturalWaters, BepInExPack and Jötunn on server and clients. WaterGardens is optional. |

## Reported problems and workarounds

| Pair or symptom | Evidence and next step |
| --- | --- |
| RunicStorage 2.3.0 + MultiUserChest 0.6.2 | [One Linux client/server report](https://github.com/ChazmanMods/ValheimMods/issues/9) also appears [upstream](https://github.com/MSchmoecker/No-Chest-Block/issues/19). Chests stayed owner-locked after a patch failed. The reporter restored shared access by disabling MultiUserChest. Its behavior alone was untested. Repeat with each mod separately before attributing the failure or extending it to 2.3.5. |
| RunicInventory + [Stackmaster 1.4.4](https://thunderstore.io/c/valheim/p/JStack424/Stackmaster/) | [Shared Left Alt gesture](https://thunderstore.io/c/valheim/p/s6652289/RunicInventoryFix/). Change Stackmaster's `Storage-action keybind` modifier to keep both mouse actions. RunicInventory also offers Alt+L on a focused cell. The independent workaround targets 1.1.9. |
| RunicProduction 2.3.4 on Valheim 1.0.21 | [Startup failure #11](https://github.com/ChazmanMods/ValheimMods/issues/11). [2.3.5 documents a fix](https://thunderstore.io/c/valheim/p/Chazman/RunicProduction/changelog/). Match versions on server and clients, restart, then verify a cooking cycle and chest output. |
| RunicBuildCamera and unexpected recipes | A [player reported](https://valheim.hexium.gg/mods/Azumatt/Build_Camera_Custom_Hammers_Edition/threads/414) late-game recipes appearing after surveying a base. The Runic version and cause are unknown. Use a disposable early-game character for testing. Check discoveries before and after camera use, then again after relogging. |
| WaterGardens and uneditable ground | [Issue #8](https://github.com/ChazmanMods/ValheimMods/issues/8) describes residual terrain after pond removal. Pause further edits there and preserve a backup. Test removal, cultivation and a server restart on a copy. Downgrading has also been associated with the symptom. |

## Documented integrations

| Combination | Setup and expected result |
| --- | --- |
| [RunicInventory 1.1.11](https://thunderstore.io/c/valheim/p/Chazman/RunicInventory/) + [RunicStorage 2.3.5](https://thunderstore.io/c/valheim/p/Chazman/RunicStorage/) | Inventory is local. Mark a cell with Alt+right-click. Alt+Q skips that cell. Alt+I invokes Inventory’s own sort. Store All has separate rules. In [Storage 2.3.5](https://thunderstore.io/c/valheim/p/Chazman/RunicStorage/changelog/), Alt+S sorts the open chest and Shift+Ctrl+P sorts personal inventory while respecting slot locks. |
| [RunicInventory 1.1.11](https://thunderstore.io/c/valheim/p/Chazman/RunicInventory/) + Better Archery 1.9.99 | Quiver and equipment row have separate space. Rebind Quick 1–3 if the quiver uses Alt+1/2/3. Restart after changing quiver settings. |
| [RunicSafety 1.0.10](https://thunderstore.io/c/valheim/p/Chazman/RunicSafety/) + RunicInventory | Safety recognizes protected equipment slots when Inventory is present. A yellow Quick Stack exclusion alone does not guarantee protection from every other action. |
| [RunicCrafting 2.3.2](https://thunderstore.io/c/valheim/p/Chazman/RunicCrafting/) + [RunicPortals 1.2.11](https://thunderstore.io/c/valheim/p/Chazman/RunicPortals/) | Use Portals groups for workshop group access. Check both station and material permissions as a member and a nonmember. Preserve `BepInEx/config/RunicPermissions/groups`. |
| [RunicPrecisionBuildTool 2.0.10](https://thunderstore.io/c/valheim/p/Chazman/RunicPrecisionBuildTool/) + RunicBuildCamera 1.0.9 | Both are local. Check material charges, station requirements and permissions with the camera active. |
| [WaterGardens 1.4.0](https://thunderstore.io/c/valheim/p/Chazman/ArcaneDecor_WaterGardens/) + [KoiFish 1.0.0](https://thunderstore.io/c/valheim/p/Chazman/ArcaneDecor_WaterGardens_KoiFish/) | WaterGardens needs BepInExPack and Jötunn. KoiFish requires WaterGardens 1.3.4 or newer. Match installed packages on host and clients. WaterGardens also documents InfinityHammer's invulnerability option. |
| [RunicWorldEngine 1.2.4](https://thunderstore.io/c/valheim/p/Chazman/RunicWorldEngine/) + Sentinel | Host-side WorldEngine provides monitoring and player-cap controls. Connecting players can opt in to local diagnostics. Restart the host after changing capacity. |

## Features that overlap

These combinations warrant a check on your profile before inviting other players.

| Feature | Competing controls or mods | First check |
| --- | --- | --- |
| Extra rows | RunicInventory, [ExtraSlots](https://thunderstore.io/c/valheim/p/shudnal/ExtraSlots/), [AzuExtendedPlayerInventory](https://thunderstore.io/c/valheim/p/Azumatt/AzuExtendedPlayerInventory/) | Start with one layout provider. ExtraSlots warns against similar inventory managers. Empty extra slots using each mod's removal procedure before disabling it. |
| Chest spending | RunicCrafting, [AzuCraftyBoxes](https://thunderstore.io/c/valheim/p/Azumatt/AzuCraftyBoxes/), Stackmaster, [Rerit's RunicStorageNetwork](https://thunderstore.io/c/valheim/p/Rerit/RunicStorageNetwork/) | Enable one source of nearby ingredients. Compare chest and carried counts after one craft. Rerit's package is a separate project. |
| Sorting and transfers | RunicStorage, [Quick Stack Store Sort Trash Restock](https://thunderstore.io/c/valheim/p/Goldenrevolver/Quick_Stack_Store_Sort_Trash_Restock/), [RunicInteraction 1.0.11](https://thunderstore.io/c/valheim/p/Chazman/RunicInteraction/) | Assign one action per gesture. Disable Interaction's Transfer Gestures temporarily to isolate Alt+click behavior. |
| Shared shortcuts | [RunicClock 1.0.3](https://thunderstore.io/c/valheim/p/Chazman/RunicClock/) and Storage both list Alt+C. AzuCraftyBoxes and Storage both list Alt+O. | Check clock visibility versus consolidation, and pulling toggle versus SmartSort. Remap if both fire in the same context. |

**Other profile checks.** [Agriculture 1.0.6](https://thunderstore.io/c/valheim/p/Chazman/RunicAgriculture/), [Awareness 1.0.5](https://thunderstore.io/c/valheim/p/Chazman/RunicAwareness/) and [Exploration 1.0.4](https://thunderstore.io/c/valheim/p/Chazman/RunicExploration/) can be installed locally. Match [DisplayStands 1.3.10](https://thunderstore.io/c/valheim/p/Chazman/RunicDisplayStands/) across players using the stands. [Velocity 1.0.4](https://thunderstore.io/c/valheim/p/Chazman/RunicVelocity/v/1.0.4/) can help identify changes between profile launches.

**Using an independent extension?** Check the [author's exact version requirements](CREDITS.md) before upgrading. Several helpers target Storage or Crafting 2.3.0. Their published checks do not cover the newer suite versions above.

## Report a reproducible conflict

1. Copy the world and character, then record the Valheim build, BepInEx version, operating system, host type, and exact client and server package versions.
2. Use clean test profiles with the necessary dependencies. Run the same action with neither mod, each alone, then both together. Keep controls, permissions and starting items identical. For a dependent extension, compare the required base packages with and without that extension.
3. For shared chests, use two players. Transfer one known stack, reverse the login order, reconnect and compare total counts, item quality and player access.
4. [Open an issue](https://github.com/ChazmanMods/ValheimMods/issues/new) or add your result to the existing report. Include expected and actual behavior, the smallest failing setup and relevant redacted lines from `BepInEx/LogOutput.log`. Keep credentials, player IDs, private keys, server addresses and world saves out of public reports.
