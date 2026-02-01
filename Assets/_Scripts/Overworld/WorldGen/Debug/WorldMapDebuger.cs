using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;
using Rogue.WorldGen;

namespace Rogue.WorldGen
{
    /// <summary>
    /// Debug MonoBehaviour that prints WorldTile data when clicking on the tilemap.
    /// Uses the new Unity Input System to detect mouse clicks.
    /// </summary>
    public class WorldMapDebuger : MonoBehaviour
    {
        [Header("References")]
        [Tooltip("The tilemap to query for tile positions")]
        public Tilemap tilemap;
        
        [Tooltip("The world map containing tile data. If null, will try to find SceneRoot.")]
        public WorldMap worldMap;
        
        [Tooltip("Camera to use for screen-to-world conversion. If null, uses Camera.main.")]
        public Camera debugCamera;

        public MapGeneration _sceneRoot;

        private void Awake()
        {
            if (debugCamera == null)
                debugCamera = Camera.main;

          
        }

        public void SetWorldMap(WorldMap map)
        {
            worldMap = map;
        }

        public void Start(){
        }

        public void OnMapGeneration()
        {
            //SetWorldMap(_sceneRoot.CurrentWorldMap);
        }

        private void Update()
        {
            // Check for mouse click using new Input System
            if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
            {
                OnMouseClick();
            }
        }

        private void OnMouseClick()
        {
            if (tilemap == null)
            {
                Debug.LogWarning("WorldTileDebug: Tilemap reference is null!");
                return;
            }

            // Get current WorldMap if not set
            WorldMap map = worldMap;
            if (map.tiles.Length == 0 && _sceneRoot != null)
            {
                //map = _sceneRoot.CurrentWorldMap;
            }

            if (map == null)
            {
                Debug.LogWarning("WorldTileDebug: WorldMap is null!");
                return;
            }

            if (debugCamera == null)
            {
                Debug.LogWarning("WorldTileDebug: Camera is null!");
                return;
            }

            // Get mouse position in screen coordinates
            Vector2 mouseScreenPos = Mouse.current.position.ReadValue();

            // Convert screen position to world position
            // For 2D orthographic cameras, z distance doesn't affect x/y, so use camera's z position
            Vector3 worldPos = debugCamera.ScreenToWorldPoint(new Vector3(mouseScreenPos.x, mouseScreenPos.y, debugCamera.transform.position.z));
            worldPos.z = 0; // For 2D, ensure z is 0

            // Convert world position to tilemap cell coordinates
            Vector3Int cellPos = tilemap.WorldToCell(worldPos);

            // Find the WorldTile at this cell position
            WorldTile? tile = FindTileAtCellPosition(map, cellPos);

            if (tile.HasValue)
            {
                var t = tile.Value;
                string logMessage = $"WorldTile at cell {cellPos}: " +
                                   $"TerrainId={t.terrainId}, " +
                                   $"Flags={t.flags}, " +
                                   $"Variant={t.variant}, " +
                                   $"Coordinates={t.coordinates}";

                // Add WorldFields data if available
                // Convert from offset coordinates (centered around 0) to 0-based field coordinates
                // WorldTile uses offset: x + (-w/2), y + (-h/2)
                // WorldFields uses 0-based: 0 to width-1, 0 to height-1
                Vector2 offset = OffsetUtil.GetCenterOffset(new Vector2(map.width, map.height));
                int fieldX = t.coordinates.x - (int)offset.x;
                int fieldY = t.coordinates.y - (int)offset.y;
                
                if (map.fields != null && map.fields.InBounds(fieldX, fieldY))
                {
                    float height = map.fields.Get(map.fields.heightField, fieldX, fieldY);
                    float temperature = map.fields.Get(map.fields.temperatureField, fieldX, fieldY);
                    float moisture = map.fields.Get(map.fields.moistureField, fieldX, fieldY);
                    
                    logMessage += $", Height={height:F3}, Temp={temperature:F3}, Moisture={moisture:F3}";
                }else
                {
                    Debug.LogWarning($"WorldTileDebug: WorldFields data not available for tile at cell {cellPos} (field coords: {fieldX}, {fieldY}, bounds: 0-{map.width-1}, 0-{map.height-1})");
                }

                // POI occupancy: any tile in a POI footprint returns the same PoiInstance
                // if (_sceneRoot != null && _sceneRoot.CurrentWorldMapFeatures != null &&
                //     _sceneRoot.CurrentWorldMapFeatures.TryGetPoiAt(fieldX, fieldY, map.width, out POIData poiAtTile))
                // {
                //     logMessage += $", POI={poiAtTile.poiId} ({poiAtTile.size.x}x{poiAtTile.size.y} @ {poiAtTile.position})";
                // }

                Debug.Log(logMessage);
            }
            else
            {
                Debug.Log($"No WorldTile found at cell position {cellPos} (world pos: {worldPos})");
            }
        }

        private WorldTile? FindTileAtCellPosition(WorldMap map, Vector3Int cellPos)
        {
            // Search through all tiles to find one matching the cell position
            for (int i = 0; i < map.tiles.Length; i++)
            {
                var tile = map.tiles[i];
                if (tile.coordinates.x == cellPos.x && 
                    tile.coordinates.y == cellPos.y && 
                    tile.coordinates.z == cellPos.z)
                {
                    return tile;
                }
            }

            return null;
        }
    }
}
