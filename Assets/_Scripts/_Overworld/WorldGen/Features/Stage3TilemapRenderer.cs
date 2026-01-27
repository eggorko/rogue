using UnityEngine;
using UnityEngine.Tilemaps;

namespace Rogue.WorldGen
{
    public sealed class Stage3TilemapRenderer : MonoBehaviour
    {
        [Header("Tilemaps")]
        public Tilemap vegetationTilemap;
        public Tilemap rocksTilemap;

        [Header("Placement")]
        public Vector3Int origin = Vector3Int.zero;
        public bool clearBeforeRender = true;

        public void Render(Stage3Result result)
        {
            if (result == null)
            {
                Debug.LogError("Stage3TilemapRenderer: result is null.");
                return;
            }

            if (clearBeforeRender)
            {
                if (vegetationTilemap != null) vegetationTilemap.ClearAllTiles();
                if (rocksTilemap != null) rocksTilemap.ClearAllTiles();
            }

            if (vegetationTilemap != null && result.vegetation != null)
            {
                foreach (var p in result.vegetation)
                {
                    var cell = new Vector3Int(origin.x + p.x, origin.y + p.y, origin.z);
                    vegetationTilemap.SetTile(cell, p.tile);
                }
            }

            if (rocksTilemap != null && result.rocks != null)
            {
                foreach (var p in result.rocks)
                {
                    var cell = new Vector3Int(origin.x + p.x, origin.y + p.y, origin.z);
                    rocksTilemap.SetTile(cell, p.tile);
                }
            }

            if (vegetationTilemap != null) vegetationTilemap.RefreshAllTiles();
            if (rocksTilemap != null) rocksTilemap.RefreshAllTiles();
        }
    }
}