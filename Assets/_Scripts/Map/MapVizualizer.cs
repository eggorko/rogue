using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
public class MapVizualizer : MonoBehaviour {
   
    public Tilemap Base;
    public Tilemap Actor;
    public Tilemap Things;
    public TileVisualsDatabase tileVisualsDatabase;

    private void Awake() {
        //EventBus.Subscribe<MapGeneratedEvent>(OnMapGenerated);
    }

    private void OnMapGenerated(MapGeneratedEvent mapGeneratedEvent) {
        VisualizeMap(mapGeneratedEvent.mapData);
    }

    public void VisualizeMap(MapData mapData) {

        Base.ClearAllTiles();
        Debug.Log("Visualizing map of width " + mapData.Width + " and height " + mapData.Height);
        int xOffset = -(mapData.Width) / 2;
        int yOffset = -(mapData.Height) / 2;
        
        for (int x = 0; x < mapData.Width; x++) {
            for (int y = 0; y < mapData.Height; y++) {
                Base.SetTile(new Vector3Int(x + xOffset, y + yOffset, 0), tileVisualsDatabase.GetTileVisual(mapData.tiles[x, y].tileDefinition.Type));
            }
        }

        // Visualize actors
        // if (mapData.Actors != null) {
        //     foreach (var kvp in mapData.Actors) {
        //         GridPosition gridPos = kvp.Key;
        //         List<Actor> actorsAtPosition = kvp.Value;
                
        //         if (actorsAtPosition != null && actorsAtPosition.Count > 0) {
        //             // Use the first actor at this position for visualization
        //             // If multiple actors exist, you might want to handle stacking differently
        //             Actor actor = actorsAtPosition[0];
        //             if (actor != null && actor.ActorDefinition != null && actor.ActorDefinition.Visual != null) {
        //                 Vector3Int worldPos = new Vector3Int(MapUtils.GridPositionToIndex(mapData, gridPos), MapUtils.GridPositionToIndex(mapData, gridPos).y + yOffset, 0);
        //                 Debug.Log("Visualizing actor at " + worldPos);
        //                 Actor.SetTile(worldPos, actor.ActorDefinition.Visual);
        //             }
        //         }
        //     }
        // }
    }
}