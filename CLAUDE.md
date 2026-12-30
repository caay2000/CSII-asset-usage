# Asset Usage

Repo `caay2000/CSII-asset-usage`. Usage in `README.md`, design in `docs/feature/`.

## What was done and why

- Inventories the loaded assets, records which ones the cities use and reports unused packs
  (`tools/usage_report.py`), to cut startup time. It never deletes or disables packs.
- The inventory does not block loading: it is reused or built in slices (before, it froze the game for 15-58 s).
- Since 0.1.6: load-problem diagnostics (missing prefabs, broken nodes) and fixes with confirmation, including
  cleaning orphaned Better Bulldozer records (0.1.12).
- Since 0.1.13: triangles per LOD from `RenderPrefab.indexCount` (no geometry loading), to spot badly optimised assets.
- Separate mod to keep it apart from Collections Builder.

## Status

- Internal mod: do not publish it on Paradox Mods unless asked. The GitHub repo is public (MIT, `LICENSE`).

## Pending

- 0.1.14 (incremental inventory) is merged on master but not deployed: deploy with `dotnet build AssetUsage/AssetUsage.csproj -c Release -p:Deploy=true` only with the game closed.
  The first start does one full read (the saved inventory is 0.1.13); check that the next ones log `N reused and M read`
  with a small M and that `UsageSystem` leaves the top of `FpsProbe.log`.
- Branch `feature/triangle-pack-links` (report: pack links and mod ids in the triangles table) is pushed, no PR yet.
