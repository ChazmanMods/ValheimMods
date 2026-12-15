# Testing Runic Precision Build Tool 2.0.7

Use the installed Valheim 1.0.12 client assemblies and the audited dedicated-server assembly and configured BepInEx profile. From the repository root,
run the plugin build once and then its focused suite once:

```powershell
dotnet build .\RunicPrecisionBuildTool\RunicPrecisionBuildTool.csproj -c Release --no-restore
dotnet run --project .\RunicPrecisionBuildTool.Tests\RunicPrecisionBuildTool.Tests.csproj -c Release
```

The focused suite covers quaternion placement math, world/local translation, independent resets,
matching, snap-side proof, repeat history, input arbitration, zero-allocation core paths, catalog and
localization bounds, target caching, installed Valheim signatures/IL, Harmony cleanup and ordering,
native-owner mutation denial order, dependency metadata, documentation, and the published icon.

The root release's single dedicated-server acceptance matrix verifies transformed placement through
Valheim's normal commit, local native-owner F11/F12 behavior, denial for pieces not currently owned
by that peer, ward/range/no-build checks, per-success durability, one-shot undo, collider saturation,
and coexistence with Build Camera, Crafting, and Agriculture. No separate durable mutation harness
is used.

Useful manual checks before that final matrix are:

- Leave precision mode off and confirm ordinary rotate/place/remove/repair behavior stays vanilla.
- Press P outside build mode and with non-Hammer tools; it must do nothing. Toggle P across Hammer
  piece changes and Hammer exit; no state may leak into another session.
- In WORLD mode, tilt a beam and use normal/fine yaw; elevation and pivot must stay fixed, and the yaw guide stays vertical.
- Press F4 once and hold it: only one mode switch occurs. Release and press again to switch back.
  Confirm mode persists across piece changes, resets, and restart; no toggle changes the piece pose.
- Match a horizontal wood beam using Keypad0, select LOCAL, and bend with Shift+V+Wheel.
  Confirm the beam stays in the same plane, guides follow the piece, and the ends can be snapped.
- F4 must do nothing outside precision building, or while chat, inventory, console, or menus have input.
- Exercise every normal/fine rotation and movement chord plus all independent/full resets.
- Match Keypad0-Keypad9, repeat a two-piece pattern, and confirm native invalid placements still fail.
- Exercise search, favorites, and recents against changing unlock state. With an empty search query,
  F6 must cycle all currently unlocked pieces without an error message.
- Press F11 twice after one eligible placement; only the first action may remove it.
- Damage many locally owned pieces and use F12; nearest bounded successes each consume one durability
  charge, while a saturated 256-collider query changes nothing.
- On a dedicated client, repeat F11/F12 against a locally owned piece and one owned elsewhere; only
  the native local-owner path may mutate.

Final focused-test totals and multiplayer evidence are recorded by the root release workflow.

## 2.0.6 release verification — 2026-09-16

The stale dedicated-server hash fixture was updated to the already audited installed server
SHA256 `F4EC6D8FC07054058F5E98040B3C1C65BDF0B061FD2ED27087EF48F29586B737`
(also recorded by the Inventory 1.1.5 release). The independent metadata assertions still require
PieceTable.m_gridWidth to be public/static/literal Int32 with constant value 15; no contract was removed.
The rotation regressions cover all three axes in both frames, no pose change on frame selection,
frame retention across reset/selection, and a matched X-aligned beam bending around local Z.
No additional live Unity playtest was performed during release preparation.
