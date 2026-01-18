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

        return (tile.Movement & movementType) != 0;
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

 public static GridPosition? FindClosestGroundTileBFS(GridPosition startPosition)
{
    Stopwatch stopwatch = Stopwatch.StartNew();

    if (_mapData == null)
        return null;

    // Check the starting position first
    TileData startTile = GetTile(startPosition);
    if (startTile != null && startTile.tileDefinition != null && startTile.tileDefinition.Type == TileType.Ground)
    {
        stopwatch.Stop();
        UnityEngine.Debug.Log($"[BFS] Execution time: {stopwatch.ElapsedMilliseconds} ms");
        return startPosition;
    }

    // Convert to array indices once
    Vector2Int startIndex = MapUtils.GridPositionToIndex(_mapData.Width, _mapData.Height, startPosition);
    
    // Use 2D bool array instead of HashSet - much faster!
    bool[,] visited = new bool[_mapData.Width, _mapData.Height];
    Queue<Vector2Int> queue = new Queue<Vector2Int>(); // Use indices directly
    
    // Neighbor offsets in array index space (x, y)
    Vector2Int[] neighbors = new Vector2Int[]
    {
        new Vector2Int(0, 1),   // Up
        new Vector2Int(0, -1),  // Down
        new Vector2Int(-1, 0),  // Left
        new Vector2Int(1, 0)    // Right
    };

    queue.Enqueue(startIndex);
    visited[startIndex.x, startIndex.y] = true;

    while (queue.Count > 0)
    {
        Vector2Int current = queue.Dequeue();

        // Check all neighbors
        foreach (Vector2Int offset in neighbors)
        {
            Vector2Int neighbor = current + offset;

            // Check bounds directly (no coordinate conversion!)
            if (neighbor.x < 0 || neighbor.x >= _mapData.Width || 
                neighbor.y < 0 || neighbor.y >= _mapData.Height)
                continue;

            // Check visited array directly (no hash calculation!)
            if (visited[neighbor.x, neighbor.y])
                continue;

            visited[neighbor.x, neighbor.y] = true;

            // Direct array access - no conversion needed!
            TileData tile = _mapData.tiles[neighbor.x, neighbor.y];
            if (tile != null && tile.tileDefinition != null && tile.tileDefinition.Type == TileType.Ground)
            {
                // Convert back to GridPosition only once at the end
                GridPosition result = MapUtils.IndexToGridPosition(_mapData.Width, _mapData.Height, neighbor.x, neighbor.y);
                
                stopwatch.Stop();
                   float milliseconds = stopwatch.ElapsedMilliseconds;
                 float microseconds = stopwatch.ElapsedTicks / (Stopwatch.Frequency / 1_000_000f);
         UnityEngine.Debug.Log($"[BFS] Execution time: {milliseconds} ms ({microseconds:F2} μs)");
                return result;
            }

            queue.Enqueue(neighbor);
        }
    }

    stopwatch.Stop();
    UnityEngine.Debug.Log($"[BFS] Execution time: {stopwatch.ElapsedMilliseconds} ms");
    return null;
}


}
