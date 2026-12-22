# Asset Usage

Repo `caay2000/CSII-asset-usage`. Uso en `README.md`, diseño en `docs/feature/`.

## Qué se ha hecho y por qué

- Inventaría los assets cargados, registra cuáles usan las ciudades e informa de los packs sin usar
  (`tools/usage_report.py`), para recortar el tiempo de arranque. No borra ni desactiva packs.
- El inventario no bloquea la carga: se reutiliza o se construye a ratos (antes, 15–58 s parados).
- Desde 0.1.6: diagnóstico de problemas de carga (prefabs que faltan, nodos rotos) y arreglos con
  confirmación, incluido limpiar registros huérfanos de Better Bulldozer (0.1.12).
- Mod aparte para no mezclarlo con Collections Builder.

## Estado

- Interno: no publicar mientras no se pida.
- La copia local está en `fix/object-removal-surface-picker` (PRs mergeados); volver a `master` antes de seguir.
