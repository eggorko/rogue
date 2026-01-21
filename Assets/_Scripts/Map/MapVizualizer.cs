using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Tilemaps;
public class MapVizualizer : MonoBehaviour {
   
    public Tilemap Terrain;
    public Tilemap Environment;
    public Tilemap Things;
    public Tilemap Actors;
    public TileVisualsDatabase tileVisualsDatabase;

    private MapData _currentMapData;
    private int _xOffset;
    private int _yOffset;

    private void OnEnable() {
        EventBus<MapGeneratedEvent>.Subscribe(OnMapGenerated);
        EventBus<ActorMovedEvent>.Subscribe(OnActorMoved);
        EventBus<ActorSpawnedEvent>.Subscribe(OnActorSpawned);
        EventBus<TileVisualUpdateEvent>.Subscribe(OnTileVisualUpdate);
    }
    
    private void OnDisable() {
        EventBus<MapGeneratedEvent>.Unsubscribe(OnMapGenerated);
        EventBus<ActorMovedEvent>.Unsubscribe(OnActorMoved);
        EventBus<ActorSpawnedEvent>.Unsubscribe(OnActorSpawned);
        EventBus<TileVisualUpdateEvent>.Unsubscribe(OnTileVisualUpdate);
    }

    private void OnMapGenerated(MapGeneratedEvent evnt) {
        if (evnt.MapData == null) {
            Debug.LogWarning("Map generated event received with null map data.");
            return;
        }

        VisualizeMap(evnt.MapData);
    }

    private void OnActorMoved(ActorMovedEvent evnt) {
        UpdateActorPosition(evnt.Actor, evnt.OldPosition, evnt.NewPosition, _currentMapData);
    }

    private void OnActorSpawned(ActorSpawnedEvent evnt) {
        PlaceActorVisual(evnt.Actor, evnt.Position, evnt.MapData);
    }

    private void OnTileVisualUpdate(TileVisualUpdateEvent evnt) {
        MapData mapData = evnt.MapData ?? _currentMapData;
        if (mapData == null) {
            Debug.LogWarning("Cannot update tile visual: no map data available.");
            return;
        }

        Tilemap tilemap = GetTilemapForLayer(evnt.Layer);
        if (tilemap == null) {
            Debug.LogWarning("Cannot update tile visual: tilemap not assigned.");
            return;
        }

        Vector3Int position = GridPositionToTilemapCell(mapData, evnt.Position);
        ApplyTileVisual(tilemap, evnt.TileDefinition, position);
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
                Vector3Int position = new Vector3Int(x + _xOffset, y + _yOffset, 0);
                TileData tileData = mapData.terrain[x, y];
                ApplyTileVisual(Terrain, tileData?.tileDefinition, position);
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
                
                if (envTile == null) {
                    continue;
                }

                Vector3Int position = new Vector3Int(x + _xOffset, y + _yOffset, 0);
                ApplyTileVisual(Environment, envTile.tileDefinition, position);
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
                    PlaceActorVisual(actor, gridPos, mapData);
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
        PlaceActorVisual(actor, newPosition, mapData);
    }

    public void ClearTilemapCell(Tilemap tilemap, GridPosition gridPosition, MapData mapData = null) {
        if (mapData == null) mapData = _currentMapData;
        if (mapData == null) {
            Debug.LogWarning("Cannot clear tilemap cell: no map data available");
            return;
        }

        Vector3Int tilemapCell = GridPositionToTilemapCell(mapData, gridPosition);
        tilemap.SetTile(tilemapCell, null);
        tilemap.SetColor(tilemapCell, Color.white);
    }

    private Vector3Int GridPositionToTilemapCell(MapData mapData, GridPosition gridPos) {
        Vector2Int arrayIndex = MapUtils.GridPositionToIndex(mapData.Width, mapData.Height, gridPos);
        return new Vector3Int(arrayIndex.x + _xOffset, arrayIndex.y + _yOffset, 0);
    }

    private void PlaceActorVisual(Actor actor, GridPosition gridPos, MapData mapData) {
        if (actor == null) {
            return;
        }

        if (mapData == null) {
            mapData = _currentMapData;
        }

        if (mapData == null) {
            Debug.LogWarning("Cannot place actor visual: no map data available");
            return;
        }

        Vector3Int tilemapCell = GridPositionToTilemapCell(mapData, gridPos);
        TileBase actorVisual = actor.ActorDefinition?.Visual;
        if (actorVisual == null) {
            Actors.SetTile(tilemapCell, null);
            return;
        }

        Actors.SetTile(tilemapCell, actorVisual);
    }

    private Tilemap GetTilemapForLayer(MapTileLayer layer) {
        switch (layer) {
            case MapTileLayer.Terrain:
                return Terrain;
            case MapTileLayer.Environment:
                return Environment;
            case MapTileLayer.Things:
                return Things;
            default:
                return null;
        }
    }

    private void ApplyTileVisual(Tilemap tilemap, TileDefinition tileDef, Vector3Int position) {
        if (tilemap == null) {
            return;
        }

        if (tileDef == null) {
            tilemap.SetTile(position, null);
            tilemap.SetColor(position, Color.white);
            return;
        }

        TileBase visual = null;
        if (tileVisualsDatabase != null) {
            visual = tileVisualsDatabase.GetTileVisualWithTint(tileDef);
        }

        if (visual == null) {
            visual = tileDef.Visual;
        }

        tilemap.SetTile(position, visual);

        if (visual != null && tileVisualsDatabase != null &&
            tileVisualsDatabase.ShouldApplyTint(tileDef) &&
            tileVisualsDatabase.RequiresTilemapColorForTint(visual)) {
            Color tintColor = tileVisualsDatabase.GetTileColor(tileDef);
            tilemap.SetColor(position, tintColor);
        } else {
            tilemap.SetColor(position, Color.white);
        }
    }
}