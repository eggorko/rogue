using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;

public class Debugger: MonoBehaviour
{
    public static Debugger Instance { get; private set; }
    
    public MapGenerator mapGenerator;
    public Tilemap tilemap;
    
    public bool showTileData = false;
    private Vector2Int? lastTilePosition;
    
    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        EventBus<StateChangeEvent>.Subscribe(OnStateChange);
    }

    private void OnStateChange(StateChangeEvent stateChangeEvent)
    {
        //MapData mapData = mapGenerator.GenerateMap(16, 16);
        Debug.Log($"Caught event: StateChangeEvent -> {stateChangeEvent.NewState}");
    }

    private void Update()
    {
        if (showTileData) {
        OnMouseOver();
        }
    }

    private void OnMouseOver()
    {
        if (GameRuntime.Instance == null || GameRuntime.Instance.CurrentMapData == null || tilemap == null)
        {
            return;
        }

        MapData mapData = GameRuntime.Instance.CurrentMapData;
        Camera camera = Camera.main;
        if (camera == null || Mouse.current == null)
        {
            return;
        }

        Vector2 mouseScreenPos = Mouse.current.position.ReadValue();
        Vector3 mouseWorldPos = camera.ScreenToWorldPoint(new Vector3(mouseScreenPos.x, mouseScreenPos.y, camera.nearClipPlane));
        mouseWorldPos.z = 0;
        Vector3Int tilemapCell = tilemap.WorldToCell(mouseWorldPos);

        // Tilemap cell coordinates now match GridPosition coordinates
        GridPosition gridPosition = new GridPosition(tilemapCell.x, tilemapCell.y);
        Vector2Int arrayIndex = MapUtils.GridPositionToIndex(mapData.Width, mapData.Height, gridPosition);

        Vector2Int currentTilePosition = arrayIndex;
        
        // Only log if we entered a different tile
        if (lastTilePosition == null || lastTilePosition.Value != currentTilePosition)
        {
            // Use MapUtils to get tile data
            if(arrayIndex.x >= 0 && arrayIndex.x < mapData.Width && arrayIndex.y >= 0 && arrayIndex.y < mapData.Height) {
                TileData tileData = mapData.tiles[arrayIndex.x, arrayIndex.y];
                GridPosition gridPositionConverted = MapUtils.IndexToGridPosition(mapData.Width, mapData.Height, arrayIndex.x, arrayIndex.y);
                Vector2Int tilemapCellFromGridPosition = MapUtils.GridPositionToIndex(mapData.Width, mapData.Height, gridPosition);
                
                if (tileData != null)
                {
                    lastTilePosition = currentTilePosition;
                    Debug.Log($"Tile Data at tilemap cell: ({tilemapCell.x}x{tilemapCell.y}) index: ({arrayIndex.x}x{arrayIndex.y}) Grid Position: ({gridPositionConverted.x}x{gridPositionConverted.y}) index from grid position: ({tilemapCellFromGridPosition.x}x{tilemapCellFromGridPosition.y}) From Type = {tileData.tileDefinition.Type.ToString()}");
                }
            }
        }
    }
}