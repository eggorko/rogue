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
    
    public static bool AllowsMovement(GridPosition position, TileMovementFlags movementType)
    {
        TileData tile = GetTile(position);
        if (tile == null)
            return false;

        // Check if the tile allows movement
        if ((tile.Movement & movementType) == 0)
            return false;

        // Check if a GridThing blocks movement at this position
        if (GridThingBlocksMovement(position))
            return false;

        return true;
    }

    public static GridPosition? FindClosestGroundTile(GridPosition startPosition)
    {
        Stopwatch stopwatch = Stopwatch.StartNew();

        if (_mapData == null)
            return null;

        // Check the starting position first
        TileData startTile = GetTile(startPosition);
        if (startTile != null && startTile.tileDefinition != null && startTile.tileDefinition.Type == TileType.Ground)
        {
            return startPosition;
        }

        // Expand outward in a spiral pattern to find the closest ground tile
        int maxRadius = Mathf.Max(_mapData.Width, _mapData.Height);
        
        for (int radius = 1; radius <= maxRadius; radius++)
        {
            // Check all positions at this radius
            for (int dx = -radius; dx <= radius; dx++)
            {
                for (int dy = -radius; dy <= radius; dy++)
                {
                    // Only check positions on the perimeter of the square at this radius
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

        return null; // No ground tile found
    }



    // GridThing query methods
    
    /// <summary>
    /// Gets a GridThing at the specified position.
    /// </summary>
    public static GridThingInstance GetGridThing(GridPosition position)
    {
        if (_mapData == null)
            return null;
        
        return _mapData.GetGridThing(position);
    }
    
    /// <summary>
    /// Gets a GridThing by instance ID.
    /// </summary>
    public static GridThingInstance GetGridThingById(int instanceId)
    {
        if (_mapData == null)
            return null;
        
        return _mapData.GetGridThingById(instanceId);
    }
    
    /// <summary>
    /// Checks if a position has a GridThing.
    /// </summary>
    public static bool HasGridThing(GridPosition position)
    {
        return GetGridThing(position) != null;
    }
    
    /// <summary>
    /// Gets the GridThing definition at a position, cast to a specific type.
    /// </summary>
    public static T GetGridThingDefinition<T>(GridPosition position) where T : GridThingDefinition
    {
        GridThingInstance instance = GetGridThing(position);
        if (instance == null || instance.Def == null)
            return null;
        
        return instance.Def as T;
    }
    
    /// <summary>
    /// Checks if movement is blocked at a position by GridThings.
    /// </summary>
    public static bool GridThingBlocksMovement(GridPosition position)
    {
        GridThingInstance instance = GetGridThing(position);
        if (instance == null || instance.Def == null)
            return false;
        
        // Call the definition's BlocksMovement method
        return instance.Def.BlocksMovement(instance);
    }
    
    /// <summary>
    /// Checks if line of sight is blocked at a position by GridThings.
    /// </summary>
    public static bool GridThingBlocksLOS(GridPosition position)
    {
        GridThingInstance instance = GetGridThing(position);
        if (instance == null || instance.Def == null)
            return false;
        
        // Call the definition's BlocksLOS method
        return instance.Def.BlocksLOS(instance);
    }
    
    /// <summary>
    /// Checks if jumping is blocked at a position by GridThings.
    /// </summary>
    public static bool GridThingBlocksJump(GridPosition position)
    {
        GridThingInstance instance = GetGridThing(position);
        if (instance == null || instance.Def == null)
            return false;
        
        // Call the definition's BlocksJump method
        return instance.Def.BlocksJump(instance);
    }

}
