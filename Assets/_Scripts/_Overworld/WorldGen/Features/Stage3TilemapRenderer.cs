using UnityEngine;
using UnityEngine.Animations;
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

        [Header("POIs")]
        [Tooltip("Prefab to instantiate for each POI in the result.")]
        public PoiMB poiPrefab;
        [Tooltip("Optional parent for instantiated POIs.")]
        public Transform poiParent;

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

        /// <summary>
        /// Instantiates PoiMB for each POI in the result, applying origin offset to positions.
        /// </summary>
        public void InstantiatePois(Stage3Result result)
        {
            if (result == null || result.pois == null)
                return;
            if (poiPrefab == null)
            {
                Debug.LogError("Stage3TilemapRenderer: poiPrefab is not assigned.");
                return;
            }

            // Destroy all child GameObjects of the parent before instantiating new ones
            Transform parent = poiParent != null ? poiParent : transform;
            for (int i = parent.childCount - 1; i >= 0; i--)
            {
                GameObject.DestroyImmediate(parent.GetChild(i).gameObject);
            }

            //Transform parent = poiParent != null ? poiParent : transform;
            foreach (PoiInstance p in result.pois)
            {
                var adjusted = new PoiInstance
                {
                    poiId = p.poiId,
                    position = new Vector2Int(origin.x + p.position.x, origin.y + p.position.y),
                    size = p.size,
                    localSeed = p.localSeed,
                    tile = p.tile
                };
                PoiMB poi = Instantiate(poiPrefab, parent);
                poi.ApplyFromPoiInstance(adjusted);
            }
        }
    }
}