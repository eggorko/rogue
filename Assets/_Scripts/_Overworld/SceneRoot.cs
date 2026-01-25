using UnityEngine;
using Rogue.WorldGen;

public class SceneRoot : MonoBehaviour
{
        public WorldGenConfig config;
        
        public WorldMapTilemapRenderer tilemapRenderer;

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

            tilemapRenderer.Render(map);

            Debug.Log($"Generated world: {map.width}x{map.height}, tiles={map.tiles.Length}");
        }

        public void OnSceneLoaded()
        {
            Generate();
        }

        public void Start()
        {
            Generate();
        }
}
