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
                    tileType = TileType.Ground;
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
                    Def = tileDef
                };
            }
        }

        //EventBus.Publish(new MapGeneratedEvent(mapData));
        return mapData;
    }

    /// <summary>
    /// Debug method to visualize the generated map in the console log.
    /// 0 = Void, 1 = Ground
    /// </summary>
    public static void DebugVisualizeMap(MapData mapData)
    {
        if (mapData == null || mapData.tiles == null)
        {
            Debug.LogWarning("MapData is null or tiles array is null!");
            return;
        }

        StringBuilder sb = new StringBuilder();
        sb.AppendLine($"Map Visualization ({mapData.Width}x{mapData.Height}):");
        sb.AppendLine();

        // Print map from top to bottom (y goes from Height-1 to 0)
        for (int y = mapData.Height - 1; y >= 0; y--)
        {
            for (int x = 0; x < mapData.Width; x++)
            {
                if (mapData.tiles[x, y] != null && mapData.tiles[x, y].Def != null)
                {
                    char tileChar = mapData.tiles[x, y].Def.Type == TileType.Ground ? '1' : '0';
                    sb.Append(tileChar);
                    if (x < mapData.Width - 1)
                    {
                        sb.Append(" ");
                    }
                }
                else
                {
                    sb.Append("?");
                    if (x < mapData.Width - 1)
                    {
                        sb.Append(" ");
                    }
                }
            }
            sb.AppendLine();
        }

        Debug.Log(sb.ToString());
    }
}
