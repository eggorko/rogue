using UnityEngine;

/// <summary>
/// Event published when a GridThing's state changes.
/// </summary>
public struct GridThingStateChangedEvent
{
    public int InstanceId { get; }
    public GridPosition Pos { get; }
    public GridThingState OldState { get; }
    public GridThingState NewState { get; }
    public GridThingInstance Instance { get; }
    
    public GridThingStateChangedEvent(int instanceId, GridPosition pos, GridThingState oldState, GridThingState newState, GridThingInstance instance)
    {
        InstanceId = instanceId;
        Pos = pos;
        OldState = oldState;
        NewState = newState;
        Instance = instance;
    }
}
