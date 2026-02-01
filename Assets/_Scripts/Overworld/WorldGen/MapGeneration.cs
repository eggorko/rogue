using System.Threading.Tasks;
using UnityEngine;
using Rogue.WorldGen;
using UnityEditor.SceneManagement;

public class MapGeneration : MonoBehaviour
{
        public WorldGenConfig config;
        public FeatureGenConfig featureGenConfig;
        public async void Start()
        {
            if (config == null)
            {
                Debug.LogError("WorldGenRunner: config is null.");
                return;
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

            bool result = await RequestBus<SceneSwitchEvent, bool>.RequestAsync(new SceneSwitchEvent("GameWorld"));

            if (result)
            {
                EventBus<WorldDataEvent>.Publish(new WorldDataEvent(worldData));
                EventBus<UnloadSceneEvent>.Publish(new UnloadSceneEvent("MapGenerator"));
            }
            
            Debug.Log($"Generated world: {map.width}x{map.height}, tiles={map.tiles.Length}");
        }

}
