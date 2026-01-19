using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class MapData {
    
    private int width;
    public int Width { get => width;  private set => width = value; }
    private int height;
    public int Height { get => height; private set => height = value; }
    private int seed;
    public int Seed { get => seed; private set => seed = value; }
    public GridPosition origin;
    public TileData[,] tiles;
    private Dictionary<GridPosition, List<Actor>> _actors = new Dictionary<GridPosition, List<Actor>>();
    private Dictionary<GridPosition, GridThingInstance> _gridThings = new Dictionary<GridPosition, GridThingInstance>();
    private Dictionary<int, GridThingInstance> _gridThingsById = new Dictionary<int, GridThingInstance>();
    private int _nextGridThingId = 1;

    public Dictionary<GridPosition, List<Actor>> Actors { get => _actors; private set => _actors = value; }
    public Dictionary<GridPosition, GridThingInstance> GridThings { get => _gridThings; private set => _gridThings = value; }

    public MapData(int width, int height,TileData[,] tiles, int seed) {
        this.width = width;
        this.height = height;
        this.seed = seed;
        this.origin = new GridPosition(width / 2, height / 2);
        this.tiles = new TileData[width, height];
    }

    public void AddActor(GridPosition gridPosition, Actor actor) {

        GridPosition? closestGroundTile = MapQuery.FindClosestGroundTile(gridPosition);
        if (closestGroundTile == null) {
            Debug.LogError("No closest ground tile found for actor " + actor.ActorName + " at " + gridPosition);
            return;
        }

        if (!_actors.ContainsKey(closestGroundTile.Value)) {
            _actors[closestGroundTile.Value] = new List<Actor>();
        }
        actor.GridPosition = closestGroundTile.Value;
        Debug.Log("Adding actor to "+ actor.ActorName + " at " + closestGroundTile.Value);
        _actors[closestGroundTile.Value].Add(actor);
    }

    public void RemoveActor(GridPosition gridPosition, Actor actor) {
        _actors[gridPosition].Remove(actor);
    }

    /// <summary>
    /// Places a GridThing at the specified position.
    /// Returns the created instance, or null if placement failed.
    /// </summary>
    public GridThingInstance PlaceGridThing(GridThingDefinition def, GridPosition pos)
    {
        if (def == null)
        {
            Debug.LogError("Cannot place GridThing: definition is null");
            return null;
        }
        
        // Check if position already has a GridThing
        if (_gridThings.ContainsKey(pos))
        {
            Debug.LogWarning($"Cannot place GridThing at {pos}: position already occupied");
            return null;
        }
        
        int instanceId = _nextGridThingId++;
        GridThingInstance instance = new GridThingInstance(instanceId, def, pos);
        
        _gridThings[pos] = instance;
        _gridThingsById[instanceId] = instance;
        
        // Initialize instance using definition's InitializeInstance method
        def.InitializeInstance(instance);
        
        return instance;
    }
    
    /// <summary>
    /// Removes a GridThing from the specified position.
    /// </summary>
    public bool RemoveGridThing(GridPosition pos)
    {
        if (!_gridThings.TryGetValue(pos, out GridThingInstance instance))
            return false;
        
        _gridThings.Remove(pos);
        _gridThingsById.Remove(instance.InstanceId);
        return true;
    }
    
    /// <summary>
    /// Removes a GridThing by instance ID.
    /// </summary>
    public bool RemoveGridThing(int instanceId)
    {
        if (!_gridThingsById.TryGetValue(instanceId, out GridThingInstance instance))
            return false;
        
        _gridThings.Remove(instance.Pos);
        _gridThingsById.Remove(instanceId);
        return true;
    }
    
    /// <summary>
    /// Gets a GridThing at the specified position.
    /// </summary>
    public GridThingInstance GetGridThing(GridPosition pos)
    {
        _gridThings.TryGetValue(pos, out GridThingInstance instance);
        return instance;
    }
    
    /// <summary>
    /// Gets a GridThing by instance ID.
    /// </summary>
    public GridThingInstance GetGridThingById(int instanceId)
    {
        _gridThingsById.TryGetValue(instanceId, out GridThingInstance instance);
        return instance;
    }
    
    /// <summary>
    /// Sets the state of a GridThing and publishes a state change event.
    /// </summary>
    public void SetGridThingState(int instanceId, GridThingState newState)
    {
        if (!_gridThingsById.TryGetValue(instanceId, out GridThingInstance instance))
        {
            Debug.LogWarning($"Cannot set state: GridThing with ID {instanceId} not found");
            return;
        }
        
        GridThingState oldState = instance.State;
        instance.State = newState;
        
        EventBus<GridThingStateChangedEvent>.Publish(
            new GridThingStateChangedEvent(instanceId, instance.Pos, oldState, newState, instance)
        );
    }
    
    /// <summary>
    /// Sets the state of a GridThing at a position and publishes a state change event.
    /// </summary>
    public void SetGridThingState(GridPosition pos, GridThingState newState)
    {
        GridThingInstance instance = GetGridThing(pos);
        if (instance == null)
        {
            Debug.LogWarning($"Cannot set state: No GridThing at {pos}");
            return;
        }
        
        SetGridThingState(instance.InstanceId, newState);
    }

}