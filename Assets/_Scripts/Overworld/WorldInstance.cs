using UnityEngine;
using Rogue.WorldGen;

public class WorldInstance : MonoBehaviour
{
    public WorldData worldData;
    public WorldMapRenderer worldMapRenderer;
    public FeatureMapRenderer featureMapRenderer;
    public GameObject worldGenerationPrefab;
    public WorldDataGameEvent onWorldDataGenerated;
    
    public void Awake(){

    }

    void Start()
    {
        GenerateWorld();
               EventBus<ShowOverlayUIEvent>.Publish(new ShowOverlayUIEvent(UIOverlayId.TopBar));
               EventBus<ShowOverlayUIEvent>.Publish(new ShowOverlayUIEvent(UIOverlayId.StatsPanel));

    }

    public void OnEnable(){

        GenerateWorld();
    }

    void Update()
    {
        
    }

    public void GenerateWorld()
    {
        MapGeneration worldMapGenerator = Instantiate(worldGenerationPrefab, transform).GetComponent<MapGeneration>();
        WorldData worldData = worldMapGenerator.GenerateMap();
        SetWorldData(worldData);
        DestroyImmediate(worldMapGenerator.gameObject);
    }
    
    public void SetWorldData(WorldData data)
    {
        worldData = data;
        onWorldDataGenerated.Raise(worldData);
        worldMapRenderer.Render(worldData.WorldMap);
        featureMapRenderer.Render(worldData.FeatureMap);
    }
}
