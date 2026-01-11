using UnityEngine;
using System;
using System.Text;

[CreateAssetMenu(fileName = "RandomMapGenerator", menuName = "Rogue/Map Generators/Random Map Generator")]
public class RandomMapGenerator : MapGenerator
{
    [SerializeField] private TileDefinitionDatabase tileDatabase;
    [Range(0f, 1f)]
    [SerializeField] private float fillPercentage = 0.5f;

    public override MapData GenerateMap(int width, int height, int? seed = null)
    {
        if (tileDatabase == null)
        {
            Debug.LogError("TileDefinitionDatabase is not assigned!");
            return null;
        }

        // Initialize random with seed if provided
        System.Random random = seed.HasValue ? new System.Random(seed.Value) : new System.Random();

        // Create map data
        MapData mapData = new MapData(width, height, new TileData[width, height], random.Next());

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

                mapData.tiles[x, y] = new TileData
                {
                    type = tileType
                };
            }
        }

        EventBus.Publish(new MapGeneratedEvent(mapData));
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
        sb.AppendLine($"Map Visualization ({mapData.width}x{mapData.height}):");
        sb.AppendLine();

        // Print map from top to bottom (y goes from height-1 to 0)
        for (int y = mapData.height - 1; y >= 0; y--)
        {
            for (int x = 0; x < mapData.width; x++)
            {
                if (mapData.tiles[x, y] != null)
                {
                    char tileChar = mapData.tiles[x, y].type == TileType.Ground ? '1' : '0';
                    sb.Append(tileChar);
                    if (x < mapData.width - 1)
                    {
                        sb.Append(" ");
                    }
                }
                else
                {
                    sb.Append("?");
                    if (x < mapData.width - 1)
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
