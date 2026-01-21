public struct MapGeneratedEvent
{
    public MapData MapData { get; }

    public MapGeneratedEvent(MapData mapData)
    {
        MapData = mapData;
    }
}
