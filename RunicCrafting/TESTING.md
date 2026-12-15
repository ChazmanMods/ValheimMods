# Runic Crafting verification

## 1.1.1 AreaRepair sound - 2026-09-14

- Release build: zero warnings/errors. Main suite: 62/62 passed with VALHEIM_INSTALL set to
  the installed Valheim directory. AreaRepair managed runtime harness: 27 checks passed.
- The harness executes production code and checks successful audio feedback at the player's
  position, silent rejected requests, exclusion of placement VFX, one sound shared by a pulse,
  paced progress across pulses, and sound exceptions leaving successful repairs intact.
- Inspected installed Player.Repair: native feedback follows WearNTear.Repair returning true
  and uses the repaired piece's placement effects. The exported woodwall prefab references
  sfx_build_hammer_wood; the runtime resolves audio from the registered woodwall piece.
- Live acceptance remains: damage nearby wooden pieces, press semicolon, and confirm the normal
  wood repair sound. Repeat with distant pieces, healthy pieces, denied access, and a large batch.
  No live install or listening test was performed for this candidate.

Run from the repository root:

```powershell
dotnet build .\RunicCrafting\RunicCrafting.csproj -c Release
dotnet run --project .\RunicCrafting\Tests\RunicCrafting.Tests.csproj -c Release
```

The focused suite covers deterministic carried-first allocation, concurrent last-resource
contention, exact rollback, independent Workshop Access policies, DLC gates, requirement displays,
placement finalization, smelter and stationless-piece costs, spatial-index stability, and the
standalone dependency/ownership contract.

Static checks confirm that the package has no Foundation, registry, durable-saga, journal, or global
mutation-gate dependency. The runtime adapter must require both local-player ownership and native
container ownership before exposing an inventory to the exact material engine.

The final suite-wide dedicated acceptance is intentionally run once after all gameplay mods have
completed their standalone conversions. Crafting's live checks cover carried-only vanilla fallback,
an owned nearby container craft, an owned nearby build, a denied/in-use container, and immediate
release after a cancelled action.
