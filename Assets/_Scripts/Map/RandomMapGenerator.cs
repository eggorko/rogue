using UnityEngine;
using System;
using System.Text;
using System.Linq;

[CreateAssetMenu(fileName = "RandomMapGenerator", menuName = "Rogue/Map Generators/Random Map Generator")]
public class RandomMapGenerator : MapGenerator
{
    [SerializeField] private TileDefinitionDatabase tileDatabase;
    [SerializeField] private GridThingDatabase gridThingDatabase;
    [Range(0f, 1f)]
    [SerializeField] private float fillPercentage = 0.5f;
    [Range(0f, 1f)]
    [SerializeField] private float wallChance = 0.1f;
    [Range(0f, 1f)]
    [SerializeField] private float solidWallChance = 0.05f;

    public override MapData GenerateMap(int width, int height, bool useRandomSeed, int? seed = null)
    {
        if (tileDatabase == null)
        {
            Debug.LogError("TileDefinitionDatabase is not assigned!");
            return null;
        }

        // Use random seed if useRandomSeed is true, otherwise use the seed parameter (or default to 0 if null)
        int finalSeed = useRandomSeed 
            ? UnityEngine.Random.Range(0, int.MaxValue) 
            : (seed ?? 0);

        // Initialize Random with the determined seed
        System.Random random = new System.Random(finalSeed);

        // Create map data
        MapData mapData = new MapData(width, height, new TileData[width, height], finalSeed);

        // Fill the map randomly
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                // Determine tile type based on fill percentage
                TileType tileType;
                if (random.NextDouble() < fillPercentage)
                {
                    // If not void, determine which non-void tile type to use
                    double roll = random.NextDouble();
                    double totalChance = wallChance + solidWallChance;
                    //boop
                    // Normalize chances if they exceed 1.0
                    if (totalChance > 1.0f)
                    {
                        double normalizedWallChance = wallChance / totalChance;
                        if (roll < normalizedWallChance)
                        {
                            tileType = TileType.Wall;
                        }
                        else
                        {
                            tileType = TileType.SolidWall;
                        }
                    }
                    else
                    {
                        // Use normalized probabilities
                        if (roll < wallChance)
                        {
                            tileType = TileType.ShallowWater;
                        }
                        else if (roll < wallChance + solidWallChance)
                        {
                            tileType = TileType.SolidWall;
                        }
                        else
                        {
                            tileType = TileType.Ground;
                        }
                    }
                }
                else
                {
                    tileType = TileType.Void;
                }

                // Get the tile definition from the database
                TileDefinition tileDef = tileDatabase.GetDefinition(tileType);
                if (tileDef == null)
                {
                    Debug.LogWarning($"No TileDefinition found for TileType {tileType} in database. Using default.");
                    // Create a default definition as fallback
                    tileDef = new TileDefinition
                    {
                        Type = tileType,
                        AllowedMovement = TileMovementFlags.None,
                        Flags = TileFlags.None
                    };
                }

                mapData.tiles[x, y] = new TileData
                {
                    tileDefinition = tileDef
                };
            }
        }

        // Place a simple room on the map
        PlaceSimpleRoom(mapData, random);

        //EventBus.Publish(new MapGeneratedEvent(mapData));
        return mapData;
    }

    private void PlaceSimpleRoom(MapData mapData, System.Random random)
    {
        if (gridThingDatabase == null)
        {
            Debug.LogWarning("GridThingDatabase is not assigned! Cannot place room.");
            return;
        }

        // Find wall and door definitions from the database
        WallThingDefinition wallDef = gridThingDatabase.gridThings[1] as WallThingDefinition;
        DoorThingDefinition doorDef = gridThingDatabase.gridThings[0] as DoorThingDefinition;

        if (wallDef == null || doorDef == null)
        {
            Debug.LogWarning("Wall or Door definition not found in GridThingDatabase! Cannot place room.");
            return;
        }

        // Room parameters - square room
        int roomSize = 5; // 5x5 interior, 7x7 including walls
        int roomX = mapData.Width / 2 - roomSize / 2;
        int roomY = mapData.Height / 2 - roomSize / 2;

        // Ensure room fits within map bounds
        if (roomX < 1 || roomY < 1 || roomX + roomSize + 1 >= mapData.Width || roomY + roomSize + 1 >= mapData.Height)
        {
            Debug.LogWarning("Room does not fit within map bounds!");
            return;
        }

        // Get WoodenFloor tile definition
        TileDefinition woodenFloorDef = tileDatabase.GetDefinition(TileType.WoodenFloor);
        if (woodenFloorDef == null)
        {
            Debug.LogWarning("WoodenFloor tile definition not found! Room interior will not be set.");
        }

        // Place walls around the room perimeter
        // Top and bottom walls
        for (int x = roomX; x <= roomX + roomSize + 1; x++)
        {
            if (x >= 0 && x < mapData.Width && roomY >= 0 && roomY < mapData.Height)
            {
                mapData.PlaceGridThing(wallDef, new GridPosition(x, roomY));
            }
            if (x >= 0 && x < mapData.Width && (roomY + roomSize + 1) >= 0 && (roomY + roomSize + 1) < mapData.Height)
            {
                mapData.PlaceGridThing(wallDef, new GridPosition(x, roomY + roomSize + 1));
            }
        }

        // Left and right walls
        for (int y = roomY + 1; y <= roomY + roomSize; y++)
        {
            if (roomX >= 0 && roomX < mapData.Width && y >= 0 && y < mapData.Height)
            {
                mapData.PlaceGridThing(wallDef, new GridPosition(roomX, y));
            }
            if ((roomX + roomSize + 1) >= 0 && (roomX + roomSize + 1) < mapData.Width && y >= 0 && y < mapData.Height)
            {
                mapData.PlaceGridThing(wallDef, new GridPosition(roomX + roomSize + 1, y));
            }
        }

        // Place door on one side (randomly choose top, bottom, left, or right)
        int doorSide = random.Next(4); // 0=top, 1=right, 2=bottom, 3=left
        GridPosition doorPos;
        
        switch (doorSide)
        {
            case 0: // Top wall
                doorPos = new GridPosition(roomX + (roomSize + 1) / 2, roomY);
                break;
            case 1: // Right wall
                doorPos = new GridPosition(roomX + roomSize + 1, roomY + (roomSize + 1) / 2);
                break;
            case 2: // Bottom wall
                doorPos = new GridPosition(roomX + (roomSize + 1) / 2, roomY + roomSize + 1);
                break;
            default: // Left wall (case 3)
                doorPos = new GridPosition(roomX, roomY + (roomSize + 1) / 2);
                break;
        }

        // Remove wall at door position and place door
        mapData.RemoveGridThing(doorPos);
        mapData.PlaceGridThing(doorDef, doorPos);

        // Change interior tiles to WoodenFloor
        if (woodenFloorDef != null)
        {
            for (int x = roomX + 1; x <= roomX + roomSize; x++)
            {
                for (int y = roomY + 1; y <= roomY + roomSize; y++)
                {
                    if (x >= 0 && x < mapData.Width && y >= 0 && y < mapData.Height)
                    {
                        mapData.tiles[x, y] = new TileData
                        {
                            tileDefinition = woodenFloorDef
                        };
                    }
                }
            }
        }
    }

}
