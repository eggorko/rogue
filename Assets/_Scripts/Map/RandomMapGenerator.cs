using UnityEngine;
using System;
using System.Text;
using System.Linq;

[CreateAssetMenu(fileName = "RandomMapGenerator", menuName = "Rogue/Map Generators/Random Map Generator")]
public class RandomMapGenerator : MapGenerator
{
    [SerializeField] private TileDefinitionDatabase tileDatabase;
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

        //EventBus.Publish(new MapGeneratedEvent(mapData));
        return mapData;
    }

}
