using System.Threading.Tasks;
using UnityEngine;
using Rogue.WorldGen;
using UnityEditor.SceneManagement;

public class MapGeneration : MonoBehaviour
{
        public WorldGenConfig config;
        public FeatureGenConfig featureGenConfig;

        public StringGameEvent onMapGenerated;

        public WorldDataGameEvent onMapGeneratedWithWorldData;

        public void Start()
        {
            WorldData worldData = GenerateMap();
        }

        public WorldData GenerateMap()
        {
            if (config == null)
            {
                Debug.LogError("WorldGenRunner: config is null.");
                return null;
            }

            WorldMapGenerator gen = new WorldMapGenerator();
            WorldMap map = gen.Generate(config);

            FeaturesMap featuresMap = null;
            if (featureGenConfig != null)
            {
                FeatureMapGenerator featureGen = new FeatureMapGenerator();
                featuresMap = featureGen.Generate(map, featureGenConfig);
            }

            WorldData worldData = ScriptableObject.CreateInstance<WorldData>();
            worldData.WorldMap = map;
            worldData.FeatureMap = featuresMap;

            Debug.Log($"Generated world: {map.width}x{map.height}, tiles={map.tiles.Length}");
            return worldData;

        }

}
