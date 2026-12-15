# Frequently asked questions

## Can I install all Runic mods on the server?

The [suite profiles](COMPATIBILITY.md#start-here) bundle dependencies for different roles. A server cannot supply a player's local camera or inventory interface. Pick a profile for each machine or install individual packages and match the shared modules. You can use a client-side module on its own when the server permits it.

## Why can I see portals from another network?

Network Name identifies a network. Portal Name identifies the destination. The destination list can span networks. Use Private or Group access to restrict travel. A different network name by itself does not restrict travel. See the [documented picker behavior](../RunicPortals/README.md#portal-modes).

## What does Selected mean?

On a configured endpoint, alternate use can cycle a candidate shown in the hover text. That action alone does not initiate travel. Walk into the portal, choose an accessible destination in the picker and confirm. Escape cancels. Ordinary Standard Pair portals still use normal tags. See [RunicPortals 1.2.11](https://thunderstore.io/c/valheim/p/Chazman/RunicPortals/).

## Why do WaterGardens stones bob at the shore?

The [rock behavior](../RunicLilyPads/GardenFloat.cs) follows water height, including at a natural shore. If an anchored shore version would help, describe the exact piece and placement in [#10](https://github.com/ChazmanMods/ValheimMods/issues/10). For ground that stays uneditable after removing a pond, use [#8](https://github.com/ChazmanMods/ValheimMods/issues/8).

## What should I save before a CharacterVault update?

Stop the server and back up the complete `BepInEx/config/RunicCharacterVault/` directory outside the update path. Keep characters, backups and enrollment backups together. Retain the config and verify restoration on a copy. [Version 1.0.5](https://thunderstore.io/c/valheim/p/Chazman/RunicCharacterVault/) documents that directory. An alternate live storage path is a [requested feature](https://github.com/ChazmanMods/ValheimMods/issues/12).
