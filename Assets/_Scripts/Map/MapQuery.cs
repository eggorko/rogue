using UnityEngine;

public static class MapQuery
{
    private static MapData _mapData;

    /// <summary>
    /// Sets the MapData to query against.
    /// </summary>
    public static void SetMapData(MapData mapData)
    {
        _mapData = mapData;
    }

    /// <summary>
    /// Checks if a position is within map bounds.
    /// </summary>
    public static bool IsValidPosition(GridPosition position)
    {
        if (_mapData == null)
            return false;

        Vector2Int index = MapUtils.GridPositionToIndex(_mapData.Width, _mapData.Height, position);
        return index.x >= 0 && index.x < _mapData.Width && 
               index.y >= 0 && index.y < _mapData.Height;
    }

    /// <summary>
    /// Gets the TileData at the specified position, or null if out of bounds.
    /// </summary>
    public static TileData GetTile(GridPosition position)
    {
        if (_mapData == null || !IsValidPosition(position))
            return null;

        Vector2Int index = MapUtils.GridPositionToIndex(_mapData.Width, _mapData.Height, position);
        return _mapData.tiles[index.x, index.y];
    }
    
    /// <summary>
    /// Checks if a position allows the specified movement type.
    /// </summary>
    public static bool AllowsMovement(GridPosition position, TileMovementFlags movementType)
    {
        TileData tile = GetTile(position);
        if (tile == null)
            return false;

        return (tile.Movement & movementType) != 0;
    }
}
