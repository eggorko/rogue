using UnityEngine;
using UnityEngine.Tilemaps;
using Rogue.WorldGen.DebugView;

namespace Rogue.WorldGen
{
    public sealed class WorldMapTilemapRenderer : MonoBehaviour
    {
        [Header("References")]
        [Tooltip("Terrain layer: ruled terrains (desert, forest, etc.). Draws above landmass when landmassTilemap is set.")]
        public Tilemap tilemap;
        [Tooltip("Base ground layer: water + ground only. If set, two-layer mode: landmass below, terrain above.")]
        public Tilemap landmassTilemap;
        public TerrainPalette palette;

        [Header("Placement")]
        public Vector3Int origin = Vector3Int.zero; // where (0,0) should be drawn in tilemap

        [Header("Optional performance")]
        public bool clearBeforeRender = true;

        private WorldFieldDebugOverlays _debugOverlays;

        private void Awake()
        {
            _debugOverlays = GetComponent<WorldFieldDebugOverlays>();
        }

        public void Render(WorldMap map)
        {
            if (map == null) { Debug.LogError("Render: map is null"); return; }
            if (tilemap == null) { Debug.LogError("Render: tilemap is null"); return; }
            if (palette == null) { Debug.LogError("Render: palette is null"); return; }

            palette.BuildLookup();

            bool twoLayer = landmassTilemap != null && map.landmassTiles != null;

            if (clearBeforeRender)
            {
                tilemap.ClearAllTiles();
                if (twoLayer)
                    landmassTilemap.ClearAllTiles();
            }

            int w = map.width;
            int h = map.height;
            int waterId = map.waterTerrainId;
            int groundId = map.groundTerrainId;

            if (twoLayer)
            {
                // Layer 1: landmass (water + ground only)
                for (int y = 0; y < h; y++)
                {
                    int row = y * w;
                    for (int x = 0; x < w; x++)
                    {
                        int i = row + x;
                        var wt = map.landmassTiles[i];
                        var def = palette.Get(wt.terrainId);
                        if (def == null || def.tile == null) continue;
                        var cell = new Vector3Int(wt.coordinates.x, wt.coordinates.y, wt.coordinates.z);
                        landmassTilemap.SetTile(cell, def.tile);
                    }
                }

                // Layer 2: ruled terrain only (skip water and plain ground so landmass shows through)
                for (int y = 0; y < h; y++)
                {
                    int row = y * w;
                    for (int x = 0; x < w; x++)
                    {
                        int i = row + x;
                        var wt = map.tiles[i];
                        if (wt.terrainId == waterId || wt.terrainId == groundId)
                            continue;
                        var def = palette.Get(wt.terrainId);
                        if (def == null || def.tile == null) continue;
                        var cell = new Vector3Int(wt.coordinates.x, wt.coordinates.y, wt.coordinates.z);
                        tilemap.SetTile(cell, def.tile);
                    }
                }

                landmassTilemap.RefreshAllTiles();
            }
            else
            {
                // Single-layer fallback: draw full tiles to terrain tilemap
                for (int y = 0; y < h; y++)
                {
                    int row = y * w;
                    for (int x = 0; x < w; x++)
                    {
                        int i = row + x;
                        var wt = map.tiles[i];
                        var def = palette.Get(wt.terrainId);
                        if (def == null || def.tile == null) continue;
                        var cell = new Vector3Int(wt.coordinates.x, wt.coordinates.y, wt.coordinates.z);
                        tilemap.SetTile(cell, def.tile);
                    }
                }
            }

            _debugOverlays.RenderAll(map);

            tilemap.RefreshAllTiles();
        }
    }
}
