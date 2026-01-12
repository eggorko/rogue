using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;

public class Debugger: MonoBehaviour
{
    public static Debugger Instance { get; private set; }

    public MapGenerator mapGenerator;
    public Tilemap tilemap;
    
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
        //OnMouseOver();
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

        // Convert tilemap cell position to array index (reverse of MapVizualizer's offset)
        int xOffset = -(mapData.Width - 1) / 2;
        int yOffset = -(mapData.Height - 1) / 2;
        int arrayX = tilemapCell.x - xOffset;
        int arrayY = tilemapCell.y - yOffset;

        Vector2Int currentTilePosition = new Vector2Int(arrayX, arrayY);
        
        // Only log if we entered a different tile
        if (lastTilePosition == null || lastTilePosition.Value != currentTilePosition)
        {
            // Use MapUtils to get tile data
            TileData tileData = MapUtils.GetTileDataByIndex(mapData, arrayX, arrayY);
            GridPosition gridPosition = MapUtils.IndexToGridPosition(mapData, arrayX, arrayY);
            if (tileData != null)
            {
                lastTilePosition = currentTilePosition;
                Debug.Log($"Grid Position: {gridPosition}");
                Debug.Log($"Tile Data at ({arrayX}, {arrayY}) Type = {tileData.tileDefinition.Type.ToString()}");
           }
        }
    }
}