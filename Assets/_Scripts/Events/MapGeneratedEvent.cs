using UnityEngine;
public struct MapGeneratedEvent : IEvent {
    public MapData mapData;

    public MapGeneratedEvent(MapData mapData) {

        this.mapData = mapData;
    }
}