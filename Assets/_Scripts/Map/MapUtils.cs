using UnityEngine;

public static class MapUtils {
    
    /// <summary>
    /// Converts array indices (x, y) to GridPosition.
    /// GridPosition (0,0) matches Unity Tilemap cell (0,0) at the center of the map.
    /// For a 10x10 map, array index [5,5] corresponds to GridPosition (0,0).
    /// </summary>
    public static GridPosition IndexToGridPosition(int mapWidth, int mapHeight, int arrayX, int arrayY) {
        int centerX = mapWidth / 2;
        int centerY = mapHeight / 2;
        int gridX = arrayX - centerX;
        int gridY = arrayY - centerY;
        return new GridPosition(gridX, gridY);
    }

    /// <summary>
    /// Converts GridPosition to array indices (x, y).
    /// GridPosition (0,0) matches Unity Tilemap cell (0,0) at the center of the map.
    /// For a 10x10 map, GridPosition (0,0) corresponds to array index [5,5].
    /// </summary>
    public static Vector2Int GridPositionToIndex(int mapWidth, int mapHeight, GridPosition gridPos) {
        int centerX = mapWidth / 2;
        int centerY = mapHeight / 2;
        int arrayX = centerX + gridPos.x;
        int arrayY = centerY + gridPos.y;
        return new Vector2Int(arrayX, arrayY);
    }

    public static Vector3Int GridPositionToWorldPosition(int mapWidth, int mapHeight, GridPosition gridPos) {
        return new Vector3Int(GridPositionToIndex(mapWidth, mapHeight, gridPos).x, GridPositionToIndex(mapWidth, mapHeight, gridPos).y, 0);
    }
}
