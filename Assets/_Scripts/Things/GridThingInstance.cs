using System;
using System.Collections.Generic;

/// <summary>
/// Runtime instance data for a GridThing placed on the map.
/// Pure data class - no Unity references, no logic beyond simple helpers.
/// </summary>
[Serializable]
public class GridThingInstance
{
    public int InstanceId;
    public GridThingDefinition Def;
    public GridPosition Pos { get; set; }
    public GridThingState State;
    public int? HpCurrent;
    public int? HpMax;
    public int? LockLevel;
    public int? UsesRemaining;
    
    // Runtime flag modifications (spells, effects, etc.)
    public GridThingFlags AddedFlags;
    public GridThingFlags RemovedFlags;
    
    // Lightweight extensibility without subclass explosion
    public Dictionary<string, int> Counters = new Dictionary<string, int>();
    
    /// <summary>
    /// Gets the computed flags for this instance, combining definition flags with runtime modifications.
    /// </summary>
    public GridThingFlags Flags =>
        ((Def?.Flags ?? GridThingFlags.None) | AddedFlags) & ~RemovedFlags;
    
    public GridThingInstance()
    {
        Counters = new Dictionary<string, int>();
    }
    
    public GridThingInstance(int instanceId, GridThingDefinition def, GridPosition pos)
    {
        InstanceId = instanceId;
        Def = def;
        Pos = pos;
        State = def != null ? def.DefaultState : GridThingState.None;
        Counters = new Dictionary<string, int>();
    }
    
    /// <summary>
    /// Checks if the instance has a specific state flag.
    /// </summary>
    public bool HasState(GridThingState state)
    {
        return (State & state) != GridThingState.None;
    }
    
    /// <summary>
    /// Adds a state flag.
    /// </summary>
    public void AddState(GridThingState state)
    {
        State |= state;
    }
    
    /// <summary>
    /// Removes a state flag.
    /// </summary>
    public void RemoveState(GridThingState state)
    {
        State &= ~state;
    }
    
    /// <summary>
    /// Sets a state flag to a specific value.
    /// </summary>
    public void SetState(GridThingState state, bool value)
    {
        if (value)
            AddState(state);
        else
            RemoveState(state);
    }

    internal void InspectResponse()
    {
        UnityEngine.Debug.Log($"Inspecting a {Def.DisplayName} it is {State}");
    }
}
