using UnityEngine;
using Rogue.WorldGen;

public class WorldInstance : MonoBehaviour
{

    public WorldData worldData;

    public WorldMapRenderer worldMapRenderer;
    public FeatureMapRenderer featureMapRenderer;

    public void Awake(){
        EventBus<WorldDataEvent>.Subscribe(OnWorldData);
        
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnWorldData(WorldDataEvent evt){ 
        worldData = evt.Data;
        Debug.Log("WorldInstance: " + worldData.ToString());
        worldMapRenderer.Render(worldData.WorldMap);
        featureMapRenderer.Render(worldData.FeatureMap);
    }
}
