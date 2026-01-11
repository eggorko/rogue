using UnityEngine;
using UnityEngine.Tilemaps;
public class MapVizualizer : MonoBehaviour {
   
    public Tilemap tilemap;
    public TileVisualsDatabase tileVisualsDatabase;

    private void Awake() {
        EventBus.Subscribe<MapGeneratedEvent>(OnMapGenerated);
    }

    private void OnMapGenerated(MapGeneratedEvent mapGeneratedEvent) {
        VisualizeMap(mapGeneratedEvent.mapData);
    }

    public void VisualizeMap(MapData mapData) {
        // Calculate offset to center the map so middle tile is at (0, 0)
        int xOffset = -(mapData.width - 1) / 2;
        int yOffset = -(mapData.height - 1) / 2;
        
        for (int x = 0; x < mapData.width; x++) {
            for (int y = 0; y < mapData.height; y++) {
                tilemap.SetTile(new Vector3Int(x + xOffset, y + yOffset, 0), tileVisualsDatabase.GetTileVisual(mapData.tiles[x, y].type));
            }
        }
    }
}