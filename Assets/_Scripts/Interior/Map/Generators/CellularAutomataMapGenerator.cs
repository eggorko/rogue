using UnityEngine;
using System;
using System.Collections.Generic;

namespace Interior
{
[CreateAssetMenu(fileName = "CellularAutomataMapGenerator", menuName = "Rogue/Interior/Map Generators/Cellular Automata Map Generator")]
public class CellularAutomataMapGenerator : MapGenerator
{
    [Header("Tile Definitions")]
    [SerializeField] private TileDefinition wallTile;
    [SerializeField] private TileDefinition floorTile;
    [SerializeField] private TileDefinition waterTile;
    [SerializeField] private TileDefinition lavaTile;

    [Header("Cellular Automata Settings")]
    [Tooltip("Initial percentage of cells that start as walls (0-1)")]
    [Range(0f, 1f)]
    [SerializeField] private float fillPercentage = 0.45f;

    [Tooltip("Number of smoothing iterations to apply")]
    [Range(0, 20)]
    [SerializeField] private int smoothingIterations = 5;

    [Tooltip("Number of wall neighbors needed for a cell to become a wall")]
    [Range(0, 8)]
    [SerializeField] private int birthThreshold = 4;

    [Tooltip("Number of wall neighbors needed for a wall cell to remain a wall")]
    [Range(0, 8)]
    [SerializeField] private int deathThreshold = 4;

    [Tooltip("Include diagonal neighbors in neighbor count")]
    [SerializeField] private bool useDiagonalNeighbors = true;

    [Tooltip("Minimum region size - regions smaller than this will be removed")]
    [Range(0, 1000)]
    [SerializeField] private int minimumRegionSize = 50;

    [Tooltip("Whether to ensure all floor regions are connected")]
    [SerializeField] private bool ensureConnectivity = true;

    [Header("Liquid Placement Settings")]
    [Tooltip("Enable liquid placement")]
    [SerializeField] private bool enableLiquidPlacement = true;

    [Tooltip("Number of rivers to generate")]
    [Range(0, 20)]
    [SerializeField] private int riverCount = 3;

    [Tooltip("Minimum length of a river")]
    [Range(5, 100)]
    [SerializeField] private int minRiverLength = 20;

    [Tooltip("Maximum length of a river")]
    [Range(10, 200)]
    [SerializeField] private int maxRiverLength = 60;

    [Tooltip("River width (number of tiles wide)")]
    [Range(1, 5)]
    [SerializeField] private int riverWidth = 1;

    [Tooltip("Chance for a river to be lava instead of water (0-1)")]
    [Range(0f, 1f)]
    [SerializeField] private float lavaRiverChance = 0.3f;

    [Tooltip("Number of pools to generate")]
    [Range(0, 50)]
    [SerializeField] private int poolCount = 10;

    [Tooltip("Minimum size of a pool (in tiles)")]
    [Range(1, 20)]
    [SerializeField] private int minPoolSize = 1;

    [Tooltip("Maximum size of a pool (in tiles)")]
    [Range(1, 50)]
    [SerializeField] private int maxPoolSize = 8;

    [Tooltip("Chance for a pool to be lava instead of water (0-1)")]
    [Range(0f, 1f)]
    [SerializeField] private float lavaPoolChance = 0.2f;

    public override MapData GenerateMap(int width, int height, bool useRandomSeed, int? seed = null)
    {
        if (wallTile == null || floorTile == null)
        {
            Debug.LogError("Wall tile or Floor tile is not assigned!");
            return null;
        }

        // Validate settings
        if (fillPercentage < 0f || fillPercentage > 1f)
        {
            Debug.LogWarning($"Invalid fillPercentage ({fillPercentage}). Clamping to valid range [0, 1].");
            fillPercentage = Mathf.Clamp01(fillPercentage);
        }

        // Use random seed if useRandomSeed is true, otherwise use the seed parameter (or default to 0 if null)
        int finalSeed = useRandomSeed 
            ? UnityEngine.Random.Range(0, int.MaxValue) 
            : (seed ?? 0);

        // Initialize Random with the determined seed
        System.Random random = new System.Random(finalSeed);

        // Create initial random map
        bool[,] map = GenerateInitialMap(width, height, random);

        // Apply cellular automata smoothing
        for (int i = 0; i < smoothingIterations; i++)
        {
            map = SmoothMap(map, width, height);
        }

        // Validate that we have both walls and floors
        int wallCount = CountWalls(map, width, height);
        int totalCells = width * height;
        float wallRatio = (float)wallCount / totalCells;

        // If map is all walls (more than 95% walls) or all floors (less than 5% walls), regenerate
        if (wallRatio > 0.95f || wallRatio < 0.05f)
        {
            Debug.LogWarning($"Map generation resulted in extreme wall ratio ({wallRatio:P}). Regenerating with adjusted parameters.");
            // Try to fix by adjusting fill percentage and re-generating initial map
            float adjustedFill = Mathf.Clamp(fillPercentage + (wallRatio > 0.95f ? -0.15f : 0.15f), 0.3f, 0.7f);
            map = GenerateInitialMap(width, height, random);
            
            // Reapply smoothing with fewer iterations
            int adjustedIterations = Mathf.Max(1, smoothingIterations - 2);
            for (int i = 0; i < adjustedIterations; i++)
            {
                map = SmoothMap(map, width, height);
            }
        }

        // Remove small regions if enabled
        if (minimumRegionSize > 0)
        {
            map = RemoveSmallRegions(map, width, height, minimumRegionSize);
        }

        // Ensure connectivity if enabled
        if (ensureConnectivity)
        {
            map = EnsureConnectivity(map, width, height);
        }

        // Final validation - ensure we have floor regions
        int finalFloorCount = CountFloors(map, width, height);
        if (finalFloorCount < 10)
        {
            Debug.LogError("Map generation failed: Too few floor tiles generated. Check your settings (fillPercentage, thresholds).");
        }

        // Convert boolean map to MapData
        MapData mapData = new MapData(width, height, new TileData[width, height], finalSeed);
        
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                mapData.terrain[x, y] = new TileData
                {
                    tileDefinition = map[x, y] ? wallTile : floorTile
                };
            }
        }

        // Place liquids if enabled
        if (enableLiquidPlacement)
        {
            PlaceLiquids(mapData, width, height, random);
        }

        return mapData;
    }

    private bool[,] GenerateInitialMap(int width, int height, System.Random random)
    {
        bool[,] map = new bool[width, height];

        // Fill borders with walls
        for (int x = 0; x < width; x++)
        {
            map[x, 0] = true;
            map[x, height - 1] = true;
        }
        for (int y = 0; y < height; y++)
        {
            map[0, y] = true;
            map[width - 1, y] = true;
        }

        // Fill interior randomly
        for (int x = 1; x < width - 1; x++)
        {
            for (int y = 1; y < height - 1; y++)
            {
                map[x, y] = random.NextDouble() < fillPercentage;
            }
        }

        return map;
    }

    private bool[,] SmoothMap(bool[,] map, int width, int height)
    {
        bool[,] newMap = new bool[width, height];

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                // Preserve borders as walls always
                if (x == 0 || x == width - 1 || y == 0 || y == height - 1)
                {
                    newMap[x, y] = true;
                    continue;
                }

                int neighborWallCount = CountNeighborWalls(map, x, y, width, height);

                // Apply cellular automata rules
                if (map[x, y])
                {
                    // If it's a wall, it stays a wall if it has enough wall neighbors
                    newMap[x, y] = neighborWallCount >= deathThreshold;
                }
                else
                {
                    // If it's a floor, it becomes a wall if it has enough wall neighbors
                    newMap[x, y] = neighborWallCount >= birthThreshold;
                }
            }
        }

        return newMap;
    }

    private int CountWalls(bool[,] map, int width, int height)
    {
        int count = 0;
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                if (map[x, y]) count++;
            }
        }
        return count;
    }

    private int CountFloors(bool[,] map, int width, int height)
    {
        int count = 0;
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                if (!map[x, y]) count++;
            }
        }
        return count;
    }

    private int CountNeighborWalls(bool[,] map, int x, int y, int width, int height)
    {
        int wallCount = 0;

        if (useDiagonalNeighbors)
        {
            // Moore neighborhood (8 neighbors including diagonals)
            for (int neighborX = x - 1; neighborX <= x + 1; neighborX++)
            {
                for (int neighborY = y - 1; neighborY <= y + 1; neighborY++)
                {
                    if (neighborX == x && neighborY == y)
                        continue; // Skip center cell

                    if (neighborX < 0 || neighborX >= width || neighborY < 0 || neighborY >= height)
                    {
                        wallCount++; // Count borders as walls
                    }
                    else if (map[neighborX, neighborY])
                    {
                        wallCount++;
                    }
                }
            }
        }
        else
        {
            // Von Neumann neighborhood (4 neighbors, cardinal directions only)
            int[] dx = { -1, 1, 0, 0 };
            int[] dy = { 0, 0, -1, 1 };

            for (int i = 0; i < 4; i++)
            {
                int neighborX = x + dx[i];
                int neighborY = y + dy[i];

                if (neighborX < 0 || neighborX >= width || neighborY < 0 || neighborY >= height)
                {
                    wallCount++; // Count borders as walls
                }
                else if (map[neighborX, neighborY])
                {
                    wallCount++;
                }
            }
        }

        return wallCount;
    }

    private bool[,] RemoveSmallRegions(bool[,] map, int width, int height, int thresholdSize)
    {
        // Find all regions (both wall and floor)
        bool[,] visited = new bool[width, height];
        bool[,] newMap = new bool[width, height];
        
        // Copy original map
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                newMap[x, y] = map[x, y];
            }
        }

        // Count initial regions
        int initialWallCount = CountWalls(map, width, height);
        int initialFloorCount = CountFloors(map, width, height);

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                if (!visited[x, y])
                {
                    bool regionType = map[x, y];
                    int regionSize = FloodFillRegion(map, visited, x, y, width, height, regionType);

                    // If region is too small, remove it (convert to opposite type)
                    // But protect borders - never remove border walls
                    if (regionSize < thresholdSize && !(x == 0 || x == width - 1 || y == 0 || y == height - 1))
                    {
                        RemoveRegion(newMap, x, y, width, height, regionType);
                    }
                }
            }
        }

        // Safety check: ensure we didn't remove too much
        int finalWallCount = CountWalls(newMap, width, height);
        int finalFloorCount = CountFloors(newMap, width, height);
        
        // If we removed too many floors or walls, restore original map
        if (finalWallCount < 10 || finalFloorCount < 10)
        {
            Debug.LogWarning("RemoveSmallRegions would remove too many tiles. Skipping region removal to preserve map integrity.");
            return map;
        }

        return newMap;
    }

    private int FloodFillRegion(bool[,] map, bool[,] visited, int startX, int startY, int width, int height, bool targetType)
    {
        if (startX < 0 || startX >= width || startY < 0 || startY >= height)
            return 0;

        if (visited[startX, startY] || map[startX, startY] != targetType)
            return 0;

        visited[startX, startY] = true;
        int size = 1;

        // Check 4 cardinal directions
        size += FloodFillRegion(map, visited, startX + 1, startY, width, height, targetType);
        size += FloodFillRegion(map, visited, startX - 1, startY, width, height, targetType);
        size += FloodFillRegion(map, visited, startX, startY + 1, width, height, targetType);
        size += FloodFillRegion(map, visited, startX, startY - 1, width, height, targetType);

        return size;
    }

    private void RemoveRegion(bool[,] map, int startX, int startY, int width, int height, bool regionType)
    {
        if (startX < 0 || startX >= width || startY < 0 || startY >= height)
            return;

        if (map[startX, startY] != regionType)
            return;

        map[startX, startY] = !regionType;

        // Check 4 cardinal directions
        RemoveRegion(map, startX + 1, startY, width, height, regionType);
        RemoveRegion(map, startX - 1, startY, width, height, regionType);
        RemoveRegion(map, startX, startY + 1, width, height, regionType);
        RemoveRegion(map, startX, startY - 1, width, height, regionType);
    }

    private bool[,] EnsureConnectivity(bool[,] map, int width, int height)
    {
        // Find all floor regions
        bool[,] visited = new bool[width, height];
        System.Collections.Generic.List<System.Collections.Generic.List<Vector2Int>> floorRegions = 
            new System.Collections.Generic.List<System.Collections.Generic.List<Vector2Int>>();

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                if (!map[x, y] && !visited[x, y])
                {
                    System.Collections.Generic.List<Vector2Int> region = new System.Collections.Generic.List<Vector2Int>();
                    FloodFillFloorRegion(map, visited, x, y, width, height, region);
                    if (region.Count > 0)
                    {
                        floorRegions.Add(region);
                    }
                }
            }
        }

        // If there's only one or zero regions, we're done
        if (floorRegions.Count <= 1)
            return map;

        // Find the largest region (this will be our main region)
        int largestRegionIndex = 0;
        int largestRegionSize = floorRegions[0].Count;
        for (int i = 1; i < floorRegions.Count; i++)
        {
            if (floorRegions[i].Count > largestRegionSize)
            {
                largestRegionSize = floorRegions[i].Count;
                largestRegionIndex = i;
            }
        }

        // Connect all other regions to the largest region
        for (int i = 0; i < floorRegions.Count; i++)
        {
            if (i == largestRegionIndex)
                continue;

            // Find closest points between this region and the main region
            Vector2Int pointA = FindClosestPoint(floorRegions[i], floorRegions[largestRegionIndex]);
            Vector2Int pointB = FindClosestPoint(floorRegions[largestRegionIndex], floorRegions[i]);

            // Create a path between the two points
            CreatePath(map, pointA, pointB, width, height);
        }

        return map;
    }

    private void FloodFillFloorRegion(bool[,] map, bool[,] visited, int startX, int startY, int width, int height, 
        System.Collections.Generic.List<Vector2Int> region)
    {
        if (startX < 0 || startX >= width || startY < 0 || startY >= height)
            return;

        if (visited[startX, startY] || map[startX, startY])
            return;

        visited[startX, startY] = true;
        region.Add(new Vector2Int(startX, startY));

        // Check 4 cardinal directions
        FloodFillFloorRegion(map, visited, startX + 1, startY, width, height, region);
        FloodFillFloorRegion(map, visited, startX - 1, startY, width, height, region);
        FloodFillFloorRegion(map, visited, startX, startY + 1, width, height, region);
        FloodFillFloorRegion(map, visited, startX, startY - 1, width, height, region);
    }

    private Vector2Int FindClosestPoint(System.Collections.Generic.List<Vector2Int> regionA, 
        System.Collections.Generic.List<Vector2Int> regionB)
    {
        Vector2Int closestPoint = regionA[0];
        float closestDistance = float.MaxValue;

        foreach (Vector2Int pointA in regionA)
        {
            foreach (Vector2Int pointB in regionB)
            {
                float distance = Vector2Int.Distance(pointA, pointB);
                if (distance < closestDistance)
                {
                    closestDistance = distance;
                    closestPoint = pointA;
                }
            }
        }

        return closestPoint;
    }

    private void CreatePath(bool[,] map, Vector2Int pointA, Vector2Int pointB, int width, int height)
    {
        // Use Manhattan path (L-shaped) to avoid diagonal wall connections
        // Move horizontally first, then vertically (or vice versa based on which is longer)
        int dx = Mathf.Abs(pointB.x - pointA.x);
        int dy = Mathf.Abs(pointB.y - pointA.y);
        
        // Decide which direction to move first based on distance (move in longer direction first)
        bool moveHorizontalFirst = dx >= dy;
        
        int currentX = pointA.x;
        int currentY = pointA.y;
        int targetX = pointB.x;
        int targetY = pointB.y;

        if (moveHorizontalFirst)
        {
            // Move horizontally first, then vertically
            while (currentX != targetX || currentY != targetY)
            {
                // Make current cell a floor
                if (currentX >= 0 && currentX < width && currentY >= 0 && currentY < height)
                {
                    map[currentX, currentY] = false;
                }

                // Move horizontally first
                if (currentX < targetX)
                    currentX++;
                else if (currentX > targetX)
                    currentX--;
                // Only move vertically when horizontal movement is complete
                else if (currentY < targetY)
                    currentY++;
                else if (currentY > targetY)
                    currentY--;
            }
        }
        else
        {
            // Move vertically first, then horizontally
            while (currentX != targetX || currentY != targetY)
            {
                // Make current cell a floor
                if (currentX >= 0 && currentX < width && currentY >= 0 && currentY < height)
                {
                    map[currentX, currentY] = false;
                }

                // Move vertically first
                if (currentY < targetY)
                    currentY++;
                else if (currentY > targetY)
                    currentY--;
                // Only move horizontally when vertical movement is complete
                else if (currentX < targetX)
                    currentX++;
                else if (currentX > targetX)
                    currentX--;
            }
        }

        // Make final cell a floor too
        if (targetX >= 0 && targetX < width && targetY >= 0 && targetY < height)
        {
            map[targetX, targetY] = false;
        }
    }

    private void PlaceLiquids(MapData mapData, int width, int height, System.Random random)
    {
        // Generate rivers
        for (int i = 0; i < riverCount; i++)
        {
            bool isLava = random.NextDouble() < lavaRiverChance;
            TileDefinition liquidTile = isLava ? lavaTile : waterTile;
            
            if (liquidTile == null)
            {
                Debug.LogWarning($"{(isLava ? "Lava" : "Water")} tile is not assigned. Skipping river generation.");
                continue;
            }

            GenerateRiver(mapData, width, height, random, liquidTile);
        }

        // Generate pools
        for (int i = 0; i < poolCount; i++)
        {
            bool isLava = random.NextDouble() < lavaPoolChance;
            TileDefinition liquidTile = isLava ? lavaTile : waterTile;
            
            if (liquidTile == null)
            {
                Debug.LogWarning($"{(isLava ? "Lava" : "Water")} tile is not assigned. Skipping pool generation.");
                continue;
            }

            GeneratePool(mapData, width, height, random, liquidTile);
        }
    }

    private void GenerateRiver(MapData mapData, int width, int height, System.Random random, TileDefinition liquidTile)
    {
        // Find a valid starting point on a floor tile
        Vector2Int startPos = FindRandomFloorTile(mapData, width, height, random, 5);
        if (startPos.x == -1) 
        {
            Debug.LogWarning("Could not find valid starting position for river. Skipping river generation.");
            return;
        }

        int riverLength = random.Next(minRiverLength, maxRiverLength + 1);
        Vector2Int currentPos = startPos;
        Vector2Int direction = GetRandomDirection(random);
        int stepsPlaced = 0;
        int maxAttempts = riverLength * 3; // Prevent infinite loops
        int attempts = 0;

        for (int step = 0; step < riverLength && attempts < maxAttempts; step++)
        {
            attempts++;
            
            // Only place liquid if current position is valid floor
            if (IsValidFloorPosition(mapData, width, height, currentPos) &&
                mapData.environment[currentPos.x, currentPos.y] == null)
            {
                PlaceLiquidWithWidth(mapData, width, height, currentPos, direction, riverWidth, liquidTile);
                stepsPlaced++;
            }

            // Decide next direction (can continue straight, turn left, or turn right)
            float turnChance = (float)random.NextDouble();
            if (turnChance < 0.3f) // 30% chance to turn
            {
                direction = TurnDirection(direction, random.Next(0, 2) == 0);
            }

            // Move in direction
            Vector2Int nextPos = currentPos + direction;

            // Check if next position is valid (floor tile and within bounds)
            if (IsValidFloorPosition(mapData, width, height, nextPos))
            {
                currentPos = nextPos;
            }
            else
            {
                // Try to find a valid adjacent floor tile
                Vector2Int[] directions = new Vector2Int[]
                {
                    new Vector2Int(1, 0),
                    new Vector2Int(-1, 0),
                    new Vector2Int(0, 1),
                    new Vector2Int(0, -1)
                };
                
                bool foundNewDirection = false;
                foreach (Vector2Int dir in directions)
                {
                    Vector2Int testPos = currentPos + dir;
                    if (IsValidFloorPosition(mapData, width, height, testPos))
                    {
                        currentPos = testPos;
                        direction = dir;
                        foundNewDirection = true;
                        break;
                    }
                }

                if (!foundNewDirection)
                {
                    // Can't continue, river ends
                    break;
                }
            }
        }

        if (stepsPlaced < minRiverLength / 2)
        {
            Debug.LogWarning($"River generation placed only {stepsPlaced} steps (target was {riverLength}). Map may have insufficient floor space.");
        }
    }

    private void GeneratePool(MapData mapData, int width, int height, System.Random random, TileDefinition liquidTile)
    {
        // Find a valid starting point on a floor tile
        Vector2Int centerPos = FindRandomFloorTile(mapData, width, height, random, 2);
        if (centerPos.x == -1) 
        {
            Debug.LogWarning("Could not find valid starting position for pool. Skipping pool generation.");
            return;
        }

        // Validate that center position is a floor and doesn't already have liquid
        if (!IsValidFloorPosition(mapData, width, height, centerPos))
        {
            return;
        }
        
        if (mapData.environment[centerPos.x, centerPos.y] != null)
        {
            return;
        }

        int poolSize = random.Next(minPoolSize, maxPoolSize + 1);
        HashSet<Vector2Int> poolTiles = new HashSet<Vector2Int>();
        Queue<Vector2Int> toProcess = new Queue<Vector2Int>();
        toProcess.Enqueue(centerPos);
        poolTiles.Add(centerPos);
        
        int maxIterations = poolSize * 10; // Prevent infinite loops
        int iterations = 0;

        // Grow pool using flood fill with random chance
        while (poolTiles.Count < poolSize && toProcess.Count > 0 && iterations < maxIterations)
        {
            iterations++;
            Vector2Int current = toProcess.Dequeue();

            // Check neighbors
            Vector2Int[] neighbors = new Vector2Int[]
            {
                current + new Vector2Int(1, 0),
                current + new Vector2Int(-1, 0),
                current + new Vector2Int(0, 1),
                current + new Vector2Int(0, -1)
            };

            foreach (Vector2Int neighbor in neighbors)
            {
                if (poolTiles.Count >= poolSize)
                    break;

                if (neighbor.x >= 0 && neighbor.x < width && neighbor.y >= 0 && neighbor.y < height &&
                    IsValidFloorPosition(mapData, width, height, neighbor) &&
                    !poolTiles.Contains(neighbor) &&
                    mapData.environment[neighbor.x, neighbor.y] == null)
                {
                    // Random chance to add this neighbor (creates more organic shapes)
                    if (random.NextDouble() < 0.7f)
                    {
                        poolTiles.Add(neighbor);
                        toProcess.Enqueue(neighbor);
                    }
                }
            }
        }

        // Only place pool if we got a reasonable size (at least 1 tile)
        if (poolTiles.Count > 0)
        {
            // Place liquid tiles
            foreach (Vector2Int tile in poolTiles)
            {
                if (tile.x >= 0 && tile.x < width && tile.y >= 0 && tile.y < height &&
                    IsValidFloorPosition(mapData, width, height, tile))
                {
                    mapData.environment[tile.x, tile.y] = new TileData
                    {
                        tileDefinition = liquidTile
                    };
                }
            }
        }
    }

    private void PlaceLiquidWithWidth(MapData mapData, int width, int height, Vector2Int center, Vector2Int direction, int widthSize, TileDefinition liquidTile)
    {
        // Place liquid at center and perpendicular to direction for width
        Vector2Int perpendicular = new Vector2Int(-direction.y, direction.x);

        for (int w = 0; w < widthSize; w++)
        {
            int offset = w - widthSize / 2;
            Vector2Int pos = center + perpendicular * offset;

            // Validate position is within bounds and is a floor tile
            if (pos.x >= 0 && pos.x < width && pos.y >= 0 && pos.y < height &&
                IsValidFloorPosition(mapData, width, height, pos) &&
                mapData.environment[pos.x, pos.y] == null)
            {
                mapData.environment[pos.x, pos.y] = new TileData
                {
                    tileDefinition = liquidTile
                };
            }
        }
    }

    private Vector2Int FindRandomFloorTile(MapData mapData, int width, int height, System.Random random, int borderMargin)
    {
        int attempts = 100;
        for (int i = 0; i < attempts; i++)
        {
            int x = random.Next(borderMargin, width - borderMargin);
            int y = random.Next(borderMargin, height - borderMargin);

            if (IsValidFloorPosition(mapData, width, height, new Vector2Int(x, y)) &&
                mapData.environment[x, y] == null)
            {
                return new Vector2Int(x, y);
            }
        }
        return new Vector2Int(-1, -1); // Failed to find valid position
    }

    private bool IsValidFloorPosition(MapData mapData, int width, int height, Vector2Int pos)
    {
        if (pos.x < 0 || pos.x >= width || pos.y < 0 || pos.y >= height)
            return false;

        // Check if terrain is floor (not wall)
        TileData terrainTile = mapData.terrain[pos.x, pos.y];
        return terrainTile != null && terrainTile.tileDefinition == floorTile;
    }

    private Vector2Int GetRandomDirection(System.Random random)
    {
        Vector2Int[] directions = new Vector2Int[]
        {
            new Vector2Int(1, 0),   // Right
            new Vector2Int(-1, 0),  // Left
            new Vector2Int(0, 1),   // Up
            new Vector2Int(0, -1)   // Down
        };
        return directions[random.Next(directions.Length)];
    }

    private Vector2Int TurnDirection(Vector2Int direction, bool turnLeft)
    {
        // Rotate direction 90 degrees
        if (turnLeft)
        {
            return new Vector2Int(direction.y, -direction.x);
        }
        else
        {
            return new Vector2Int(-direction.y, direction.x);
        }
    }
}
}
