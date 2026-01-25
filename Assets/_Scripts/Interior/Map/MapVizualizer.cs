using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Tilemaps;
namespace Interior
{
public class MapVizualizer : MonoBehaviour {
   
    public Tilemap Terrain;
    public Tilemap Environment;
    public Tilemap Things;
    public Tilemap Actors;
    public TileVisualsDatabase tileVisualsDatabase;

    private MapData _currentMapData;
    private int _xOffset;
    private int _yOffset;

    private void Awake() {
    }
    
    private void OnDestroy() {
    }

    public void VisualizeMap(MapData mapData) {
        _currentMapData = mapData;
        _xOffset = -mapData.Width / 2;
        _yOffset = -mapData.Height / 2;

        VisualizeBaseMap(mapData);
        VisualizeEnvironment(mapData);
        VisualizeActors(mapData);
    }

    public void VisualizeBaseMap(MapData mapData) {
        Terrain.ClearAllTiles();
        Debug.Log("Visualizing base map of width " + mapData.Width + " and height " + mapData.Height);
        
        for (int x = 0; x < mapData.Width; x++) {
            for (int y = 0; y < mapData.Height; y++) {
                TileDefinition tileDef = mapData.terrain[x, y].tileDefinition;
                TileBase visual = null;
                
                // Get tile with tint color applied (if database is available)
                if (tileVisualsDatabase != null && tileDef != null) {
                    visual = tileVisualsDatabase.GetTileVisualWithTint(tileDef);
                }
                
                // Fallback to direct visual if no database or database method returned null
                if (visual == null) {
                    visual = tileDef?.Visual;
                }
                
                Vector3Int position = new Vector3Int(x + _xOffset, y + _yOffset, 0);
                if (visual != null) {
                    Terrain.SetTile(position, visual);
                    
                    // Apply tint color via Tilemap.SetColor() for RuleTiles
                    if (tileVisualsDatabase != null && tileDef != null && 
                        tileVisualsDatabase.ShouldApplyTint(tileDef) &&
                        tileVisualsDatabase.RequiresTilemapColorForTint(visual)) {
                        Color tintColor = tileVisualsDatabase.GetTileColor(tileDef);
                        Terrain.SetColor(position, tintColor);
                    }
                }
            }
        }
    }

    public void VisualizeEnvironment(MapData mapData) {
        Environment.ClearAllTiles();
        
        if (mapData.environment == null) {
            return;
        }
        
        for (int x = 0; x < mapData.Width; x++) {
            for (int y = 0; y < mapData.Height; y++) {
                TileData envTile = mapData.environment[x, y];
                
                if (envTile != null && envTile.tileDefinition != null) {
                    TileDefinition tileDef = envTile.tileDefinition;
                    TileBase visual = null;
                    
                    // Get tile with tint color applied (if database is available)
                    if (tileVisualsDatabase != null && tileDef != null) {
                        visual = tileVisualsDatabase.GetTileVisualWithTint(tileDef);
                    }
                    
                    // Fallback to direct visual if no database or database method returned null
                    if (visual == null) {
                        visual = tileDef?.Visual;
                    }
                    
                    Vector3Int position = new Vector3Int(x + _xOffset, y + _yOffset, 0);
                    if (visual != null) {
                        Environment.SetTile(position, visual);
                        
                        // Apply tint color via Tilemap.SetColor() for RuleTiles
                        if (tileVisualsDatabase != null && tileDef != null && 
                            tileVisualsDatabase.ShouldApplyTint(tileDef) &&
                            tileVisualsDatabase.RequiresTilemapColorForTint(visual)) {
                            Color tintColor = tileVisualsDatabase.GetTileColor(tileDef);
                            Environment.SetColor(position, tintColor);
                        }
                    }
                }
            }
        }
    }

    public void VisualizeActors(MapData mapData) {
        Actors.ClearAllTiles();
        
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
                        Actors.SetTile(tilemapCell, actor.ActorDefinition.Visual);
                    }
                }
            }
        }
    }


    public void UpdateActorPosition(Actor actor, GridPosition oldPosition, GridPosition newPosition, MapData mapData) {
        if (mapData == null) mapData = _currentMapData;
        if (mapData == null) {
            Debug.LogWarning("Cannot update actor position: no map data available");
            return;
        }

        // Clear previous position
        Vector3Int oldTilemapCell = GridPositionToTilemapCell(mapData, oldPosition);
        Actors.SetTile(oldTilemapCell, null);

        // Set new position
        if (actor != null && actor.ActorDefinition != null && actor.ActorDefinition.Visual != null) {
            Vector3Int newTilemapCell = GridPositionToTilemapCell(mapData, newPosition);
            Actors.SetTile(newTilemapCell, actor.ActorDefinition.Visual);
   //         Debug.Log($"Actor {actor.ActorName} moved from {oldPosition} to {newPosition}");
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
}