using UnityEngine;

namespace Interior
{
public static class MapUtils {
    
    public static GridPosition IndexToGridPosition(int mapWidth, int mapHeight, int arrayX, int arrayY) {
        int centerX = mapWidth / 2;
        int centerY = mapHeight / 2;
        int gridX = arrayX - centerX;
        int gridY = arrayY - centerY;
        return new GridPosition(gridX, gridY);
    }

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
}
