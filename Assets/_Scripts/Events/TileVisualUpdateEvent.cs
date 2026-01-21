public enum MapTileLayer
{
    Terrain,
    Environment,
    Things
}

public struct TileVisualUpdateEvent
{
    public MapTileLayer Layer { get; }
    public GridPosition Position { get; }
    public TileDefinition TileDefinition { get; }
    public MapData MapData { get; }

    public TileVisualUpdateEvent(MapTileLayer layer, GridPosition position, TileDefinition tileDefinition, MapData mapData = null)
    {
        Layer = layer;
        Position = position;
        TileDefinition = tileDefinition;
        MapData = mapData;
    }
}
