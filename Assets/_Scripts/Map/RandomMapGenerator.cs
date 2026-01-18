using UnityEngine;
using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;

[CreateAssetMenu(fileName = "RandomMapGenerator", menuName = "Rogue/Map Generators/Random Map Generator")]
public class RandomMapGenerator : MapGenerator
{
    [SerializeField] private TileDefinitionDatabase tileDatabase;
    [SerializeField] private GridThingDatabase gridThingDatabase;
    [SerializeField] private List<TileChance> tileChances = new List<TileChance>();
    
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
                // Select a tile definition based on chances
                TileDefinition selectedTileDef = SelectTileDefinition(random);
                
                if (selectedTileDef == null)
                {
                    Debug.LogWarning("No valid TileDefinition selected. Using default.");
                    // Create a default definition as fallback
                    selectedTileDef = ScriptableObject.CreateInstance<TileDefinition>();
                    selectedTileDef.Type = TileType.Void;
                    selectedTileDef.Flags = TileFlags.None;
                }

                mapData.tiles[x, y] = new TileData
                {
                    tileDefinition = selectedTileDef
                };
            }
        }
        
        //EventBus.Publish(new MapGeneratedEvent(mapData));
        return mapData;
    }

    private TileDefinition SelectTileDefinition(System.Random random)
    {
        if (tileChances == null || tileChances.Count == 0)
        {
            Debug.LogWarning("TileChances list is empty or null. Cannot select tile definition.");
            return null;
        }

        // Filter out null tile definitions
        var validChances = tileChances.Where(tc => tc != null && tc.tileDefinition != null).ToList();
        if (validChances.Count == 0)
        {
            Debug.LogWarning("No valid TileChance entries found. Cannot select tile definition.");
            return null;
        }

        // Calculate total chance
        double totalChance = validChances.Sum(tc => tc.chance);
        
        // If total is 0 or negative, return first valid tile definition
        if (totalChance <= 0)
        {
            return validChances[0].tileDefinition;
        }

        // Normalize and select based on weighted probability
        double roll = random.NextDouble() * totalChance;
        double cumulativeChance = 0;

        foreach (var tileChance in validChances)
        {
            cumulativeChance += tileChance.chance;
            if (roll < cumulativeChance)
            {
                return tileChance.tileDefinition;
            }
        }

        // Fallback to last valid tile definition
        return validChances[validChances.Count - 1].tileDefinition;
    }

}
