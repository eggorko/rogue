using UnityEngine;
using Rogue.WorldGen;
using UnityEditor.SceneManagement;

public class SceneRoot : MonoBehaviour
{
        public WorldGenConfig config;
        public Stage3ConfigSO stage3Config;
        
        public WorldMapTilemapRenderer tilemapRenderer;

        public Stage3TilemapRenderer stage3TilemapRenderer;

        [Header("Runtime Data")]
        [SerializeField] private WorldMap _currentWorldMap;
        
        public WorldMap CurrentWorldMap => _currentWorldMap;

        [SerializeField] private Stage3Result _currentWorldMapFeatures;

        public Stage3Result CurrentWorldMapFeatures => _currentWorldMapFeatures;


        [ContextMenu("Generate")]
        public void Generate()
        {
            if (config == null)
            {
                Debug.LogError("WorldGenRunner: config is null.");
                return;
            }

            WorldGenerator gen = new WorldGenerator();
            WorldMap map = gen.Generate(config);

            _currentWorldMap = map;
            tilemapRenderer.Render(map);

        
            Debug.Log($"Generated world: {map.width}x{map.height}, tiles={map.tiles.Length}");
        }

        public void OnSceneLoaded()
        {
            Generate();
        }

        public void LoadStage3()
        {
            Stage3Generator stage3Generator = new Stage3Generator();

            _currentWorldMapFeatures = stage3Generator.Generate(_currentWorldMap, stage3Config);

            stage3TilemapRenderer.Render(_currentWorldMapFeatures);

            stage3TilemapRenderer.InstantiatePois(_currentWorldMapFeatures);
        }

        public void Start()
        {
            Generate();
        }
}
