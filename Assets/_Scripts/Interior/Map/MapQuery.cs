using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

namespace Interior
{
public static class MapQuery
{
    private static MapData _mapData;

    public static void SetMapData(MapData mapData)
    {
        _mapData = mapData;
    }

    public static bool IsValidPosition(GridPosition position)
    {
        if (_mapData == null)
            return false;

        Vector2Int index = MapUtils.GridPositionToIndex(_mapData.Width, _mapData.Height, position);
        return index.x >= 0 && index.x < _mapData.Width && 
               index.y >= 0 && index.y < _mapData.Height;
    }

    public static TileData GetTile(GridPosition position)
    {
        if (_mapData == null || !IsValidPosition(position))
            return null;

        Vector2Int index = MapUtils.GridPositionToIndex(_mapData.Width, _mapData.Height, position);
        return _mapData.terrain[index.x, index.y];
    }

    public static TileData GetEnvironmentTile(GridPosition position)
    {
        if (_mapData == null || !IsValidPosition(position))
            return null;

        Vector2Int index = MapUtils.GridPositionToIndex(_mapData.Width, _mapData.Height, position);
        return _mapData.environment[index.x, index.y];
    }

    public static bool AllowsMovement(GridPosition position, Actor actor)
    {
        TileData terrainTile = GetTile(position);
        TileData environmentTile = GetEnvironmentTile(position);

        // Check terrain walkability
        bool terrainWalkable = false;
        if (terrainTile != null && terrainTile.tileDefinition != null)
        {
            if (terrainTile.tileDefinition.Type == TileType.Ground)
            {
                terrainWalkable = true;
            }
            else if (actor.AllowedTileDefinitions != null && actor.AllowedTileDefinitions.Contains(terrainTile.tileDefinition))
            {
                terrainWalkable = true;
            }
        }

        // Check environment walkability
        bool environmentWalkable = false;
        if (environmentTile == null || environmentTile.tileDefinition == null)
        {
            // If no environment tile, it doesn't block movement
            environmentWalkable = true;
        }
        else
        {
            if (environmentTile.tileDefinition.Type == TileType.Ground)
            {
                environmentWalkable = true;
            }
            else if (actor.AllowedTileDefinitions != null && actor.AllowedTileDefinitions.Contains(environmentTile.tileDefinition))
            {
                environmentWalkable = true;
            }
        }

        // Both terrain and environment must allow movement
        return terrainWalkable && environmentWalkable;
    }

    public static GridPosition? FindClosestGroundTile(GridPosition startPosition)
    {
        Stopwatch stopwatch = Stopwatch.StartNew();

        if (_mapData == null)
            return null;

        // Check if starting position is walkable (both terrain and environment)
        TileData startTerrainTile = GetTile(startPosition);
        TileData startEnvironmentTile = GetEnvironmentTile(startPosition);
        if (startTerrainTile != null && startTerrainTile.tileDefinition != null && 
            startTerrainTile.tileDefinition.Type == TileType.Ground &&
            (startEnvironmentTile == null || startEnvironmentTile.tileDefinition == null || 
             startEnvironmentTile.tileDefinition.Type == TileType.Ground))
        {
            return startPosition;
        }

        int maxRadius = Mathf.Max(_mapData.Width, _mapData.Height);
        
        for (int radius = 1; radius <= maxRadius; radius++)
        {
            for (int dx = -radius; dx <= radius; dx++)
            {
                for (int dy = -radius; dy <= radius; dy++)
                {
                    if (Mathf.Abs(dx) == radius || Mathf.Abs(dy) == radius)
                    {
                        GridPosition checkPosition = new GridPosition(startPosition.x + dx, startPosition.y + dy);
                        TileData terrainTile = GetTile(checkPosition);
                        TileData environmentTile = GetEnvironmentTile(checkPosition);
                        
                        // Check both terrain and environment are ground (or environment is null)
                        if (terrainTile != null && terrainTile.tileDefinition != null && 
                            terrainTile.tileDefinition.Type == TileType.Ground &&
                            (environmentTile == null || environmentTile.tileDefinition == null || 
                             environmentTile.tileDefinition.Type == TileType.Ground))
                        {
                            stopwatch.Stop();
        
        float milliseconds = stopwatch.ElapsedMilliseconds;
        float microseconds = stopwatch.ElapsedTicks / (Stopwatch.Frequency / 1_000_000f);
        
        UnityEngine.Debug.Log($"[Execution time: {milliseconds} ms ({microseconds:F2} μs)");
                            return checkPosition;
                        }
                    }
                }
            }
        }

        return null;
    }


}
}
