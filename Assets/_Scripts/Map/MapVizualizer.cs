using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
public class MapVizualizer : MonoBehaviour {
   
    public Tilemap Base;
    public Tilemap Actor;
    public Tilemap Things;
    public TileVisualsDatabase tileVisualsDatabase;

    private MapData _currentMapData;
    private int _xOffset;
    private int _yOffset;

    private void Awake() {
        //EventBus.Subscribe<MapGeneratedEvent>(OnMapGenerated);
    }

    private void OnMapGenerated(MapGeneratedEvent mapGeneratedEvent) {
        VisualizeMap(mapGeneratedEvent.mapData);
    }

    public void VisualizeMap(MapData mapData) {
        _currentMapData = mapData;
        _xOffset = -mapData.Width / 2;
        _yOffset = -mapData.Height / 2;

        VisualizeBaseMap(mapData);
        VisualizeActors(mapData);
        VisualizeThings(mapData);
    }

    public void VisualizeBaseMap(MapData mapData) {
        Base.ClearAllTiles();
        Debug.Log("Visualizing base map of width " + mapData.Width + " and height " + mapData.Height);
        
        for (int x = 0; x < mapData.Width; x++) {
            for (int y = 0; y < mapData.Height; y++) {
                Base.SetTile(new Vector3Int(x + _xOffset, y + _yOffset, 0), 
                    tileVisualsDatabase.GetTileVisual(mapData.tiles[x, y].tileDefinition.Type));
            }
        }
    }

    public void VisualizeActors(MapData mapData) {
        Actor.ClearAllTiles();
        
        if (mapData.Actors != null) {
            foreach (var kvp in mapData.Actors) {
                GridPosition gridPos = kvp.Key;
                List<Actor> actorsAtPosition = kvp.Value;
                
                if (actorsAtPosition != null && actorsAtPosition.Count > 0) {
                    // Use the first actor at this position for visualization
                    // If multiple actors exist, you might want to handle stacking differently
                    Actor actor = actorsAtPosition[0];
                    Vector3Int tilemapCell = GridPositionToTilemapCell(mapData, gridPos);
                    if (actor != null && actor.ActorDefinition != null && actor.ActorDefinition.Visual != null) {
                        Debug.Log("Visualizing actor at " + tilemapCell);
                        Actor.SetTile(tilemapCell, actor.ActorDefinition.Visual);
                    }
                }
            }
        }
    }

    public void VisualizeThings(MapData mapData) {
        Things.ClearAllTiles();
        // TODO: Implement things visualization when needed
    }

    public void UpdateActorPosition(Actor actor, GridPosition oldPosition, GridPosition newPosition, MapData mapData) {
        if (mapData == null) mapData = _currentMapData;
        if (mapData == null) {
            Debug.LogWarning("Cannot update actor position: no map data available");
            return;
        }

        // Clear previous position
        Vector3Int oldTilemapCell = GridPositionToTilemapCell(mapData, oldPosition);
        Actor.SetTile(oldTilemapCell, null);

        // Set new position
        if (actor != null && actor.ActorDefinition != null && actor.ActorDefinition.Visual != null) {
            Vector3Int newTilemapCell = GridPositionToTilemapCell(mapData, newPosition);
            Actor.SetTile(newTilemapCell, actor.ActorDefinition.Visual);
            Debug.Log($"Actor {actor.ActorName} moved from {oldPosition} to {newPosition}");
        }
    }

    public void ClearTilemapCell(Tilemap tilemap, GridPosition gridPosition, MapData mapData = null) {
        if (mapData == null) mapData = _currentMapData;
        if (mapData == null) {
            Debug.LogWarning("Cannot clear tilemap cell: no map data available");
            return;
        }

        Vector3Int tilemapCell = GridPositionToTilemapCell(mapData, gridPosition);
        tilemap.SetTile(tilemapCell, null);
    }

    private Vector3Int GridPositionToTilemapCell(MapData mapData, GridPosition gridPos) {
        Vector2Int arrayIndex = MapUtils.GridPositionToIndex(mapData.Width, mapData.Height, gridPos);
        return new Vector3Int(arrayIndex.x + _xOffset, arrayIndex.y + _yOffset, 0);
    }
}