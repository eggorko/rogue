using UnityEngine;

public static class MapUtils {
    
    public static Vector2Int? GridPositionToIndex(MapData mapData, GridPosition gridPos) {
        GridPosition offset = gridPos - mapData.origin;
        int arrayX = mapData.width / 2 + offset.x;
        int arrayY = mapData.height / 2 + offset.y;

        if (arrayX < 0 || arrayX >= mapData.width || arrayY < 0 || arrayY >= mapData.height) {
            return null;
        }

        return new Vector2Int(arrayX, arrayY);
    }

    public static GridPosition IndexToGridPosition(MapData mapData, int arrayX, int arrayY) {
        int offsetX = arrayX - mapData.width / 2;
        int offsetY = arrayY - mapData.height / 2;
        return new GridPosition(offsetX, offsetY);
    }

    public static TileData GetTileDataByIndex(MapData mapData, int x, int y) {
        if (x < 0 || x >= mapData.width || y < 0 || y >= mapData.height) {
            return null;
        }
        return mapData.tiles[x, y];
    }

    public static TileData GetTileDataByIndex(MapData mapData, Vector2Int index) {
        return GetTileDataByIndex(mapData, index.x, index.y);
    }

    public static TileData GetTileDataByGridPosition(MapData mapData, GridPosition gridPos) {
        Vector2Int? index = GridPositionToIndex(mapData, gridPos);
        if (index == null) {
            return null;
        }
        return GetTileDataByIndex(mapData, index.Value);
    }
}
