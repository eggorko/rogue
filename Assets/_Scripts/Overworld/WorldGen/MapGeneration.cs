using UnityEngine;
using Rogue.WorldGen;
using UnityEditor.SceneManagement;

public class MapGeneration : MonoBehaviour
{
        public WorldGenConfig config;
        public FeatureGenConfig featureGenConfig;
        [SerializeField] private WorldMap _currentWorldMap;
        public WorldMap CurrentWorldMap => _currentWorldMap;
        [SerializeField] private FeaturesMap _currentWorldMapFeatures;
        public FeaturesMap CurrentWorldMapFeatures => _currentWorldMapFeatures;
        
        public void GenerateWorldMap()
        {
            if (config == null)
            {
                Debug.LogError("WorldGenRunner: config is null.");
                return;
            }

            WorldMapGenerator gen = new WorldMapGenerator();
            WorldMap map = gen.Generate(config);

            Debug.Log($"Generated world: {map.width}x{map.height}, tiles={map.tiles.Length}");
        }

        public void LoadStage3()
        {
            FeatureMapGenerator FeatureGenerator = new FeatureMapGenerator();

            _currentWorldMapFeatures = FeatureGenerator.Generate(_currentWorldMap, featureGenConfig);

        }
}
