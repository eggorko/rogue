using UnityEngine;

[DisallowMultipleComponent]
public class MapGenerationSystem : MonoBehaviour
{
    [SerializeField] private MapGenerator mapGenerator;

    private void OnEnable()
    {
        EventBus<MapGenerationRequestedEvent>.Subscribe(OnMapGenerationRequested);
    }

    private void OnDisable()
    {
        EventBus<MapGenerationRequestedEvent>.Unsubscribe(OnMapGenerationRequested);
    }

    public void Configure(MapGenerator generator)
    {
        mapGenerator = generator;
    }

    private void OnMapGenerationRequested(MapGenerationRequestedEvent evnt)
    {
        if (mapGenerator == null)
        {
            Debug.LogError("MapGenerator is not assigned!");
            return;
        }

        MapData mapData = mapGenerator.GenerateMap(evnt.Width, evnt.Height, evnt.UseRandomSeed, evnt.Seed);
        if (mapData == null)
        {
            Debug.LogError("MapGenerator returned null map data!");
            return;
        }

        EventBus<MapGeneratedEvent>.Publish(new MapGeneratedEvent(mapData));
    }
}
