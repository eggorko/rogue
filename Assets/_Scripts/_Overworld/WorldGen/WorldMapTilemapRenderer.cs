using UnityEngine;
using UnityEngine.Tilemaps;
using Rogue.WorldGen.DebugView;

namespace Rogue.WorldGen
{
    public sealed class WorldMapTilemapRenderer : MonoBehaviour
    {
        [Header("References")]
        public Tilemap tilemap;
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

            if (clearBeforeRender)
                tilemap.ClearAllTiles();

            int w = map.width;
            int h = map.height;

            // You can speed this up later with SetTilesBlock, but SetTile is fine for MVP sizes.
            for (int y = 0; y < h; y++)
            {
                int row = y * w;
                for (int x = 0; x < w; x++)
                {
                    int i = row + x;
                    var tile = map.tiles[i];



                    int terrainId = map.tiles[i].terrainId;

                    var def = palette.Get(terrainId);
                    if (def == null || def.tile == null)
                        continue; // or place a debug "missing" tile

                    var cell = new Vector3Int(tile.coordinates.x, tile.coordinates.y, tile.coordinates.z);
                    
                    //var cell = new Vector3Int(origin.x + x, origin.y + y, origin.z);
                    tilemap.SetTile(cell, def.tile);
                }
            }

            _debugOverlays.RenderAll(map);

            tilemap.RefreshAllTiles();
        }
    }
}
