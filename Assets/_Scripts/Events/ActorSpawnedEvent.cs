public struct ActorSpawnedEvent
{
    public Actor Actor { get; }
    public GridPosition Position { get; }
    public MapData MapData { get; }

    public ActorSpawnedEvent(Actor actor, GridPosition position, MapData mapData)
    {
        Actor = actor;
        Position = position;
        MapData = mapData;
    }
}
