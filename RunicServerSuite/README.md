# Runic Server Suite

Install this bundle on the dedicated server only. Console players use normal Valheim interactions and do not install BepInEx or client DLLs.

Included features:

- RunicProduction server-authoritative ingredient, fuel, output, and replenishment routing.
- RunicCharacterVault server-side character enrollment, durable saves, backups, and disconnect protection.

This package deliberately excludes RunicStorage's client UI, hotkeys, search panels, hover labels, and other client patches. Those remain available in the standalone PC modules. When a destination is unavailable, production follows its narrow fallback path and leaves unrelated state alone.

## Installation

Copy the package contents to the dedicated server's BepInEx directory. Do not install the included DLLs on console clients.
