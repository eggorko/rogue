using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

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
        return _mapData.tiles[index.x, index.y];
    }

    public static bool AllowsMovement(GridPosition position, Actor actor)
    {
        TileData tile = GetTile(position);
        if (tile == null || tile.tileDefinition == null)
            return false;

        if (GridThingBlocksMovement(position))
            return false;

        if (tile.tileDefinition.Type == TileType.Ground)
        {
            return true;
        }

        if (actor.AllowedTileDefinitions != null && actor.AllowedTileDefinitions.Contains(tile.tileDefinition))
        {
            return true;
        }

        return false;
    }

    public static GridPosition? FindClosestGroundTile(GridPosition startPosition)
    {
        Stopwatch stopwatch = Stopwatch.StartNew();

        if (_mapData == null)
            return null;

        TileData startTile = GetTile(startPosition);
        if (startTile != null && startTile.tileDefinition != null && startTile.tileDefinition.Type == TileType.Ground)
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
                        TileData tile = GetTile(checkPosition);
                        
                        if (tile != null && tile.tileDefinition != null && tile.tileDefinition.Type == TileType.Ground)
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

    public static GridThingInstance GetGridThing(GridPosition position)
    {
        if (_mapData == null)
            return null;
        
        return _mapData.GetGridThing(position);
    }

    public static GridThingInstance GetGridThingById(int instanceId)
    {
        if (_mapData == null)
            return null;
        
        return _mapData.GetGridThingById(instanceId);
    }

    public static bool HasGridThing(GridPosition position)
    {
        return GetGridThing(position) != null;
    }

    public static T GetGridThingDefinition<T>(GridPosition position) where T : GridThingDefinition
    {
        GridThingInstance instance = GetGridThing(position);
        if (instance == null || instance.Def == null)
            return null;
        
        return instance.Def as T;
    }
    
    public static bool GridThingBlocksMovement(GridPosition position)
    {
        GridThingInstance instance = GetGridThing(position);
        if (instance == null || instance.Def == null)
            return false;
        return instance.Def.BlocksMovement(instance);
    }
    
    public static bool GridThingBlocksLOS(GridPosition position)
    {
        GridThingInstance instance = GetGridThing(position);
        if (instance == null || instance.Def == null)
            return false;        
        return instance.Def.BlocksLOS(instance);
    }

    public static bool GridThingBlocksJump(GridPosition position)
    {
        GridThingInstance instance = GetGridThing(position);
        if (instance == null || instance.Def == null)
            return false;  
        return instance.Def.BlocksJump(instance);
    }

}
