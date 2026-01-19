using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

[System.Flags]
public enum GridThingFlags
{
    None        = 0,
    BlocksLOS   = 1 << 0,
    BlocksJump  = 1 << 1,
    BlocksMovement = 1 << 2
}

/// <summary>
/// Base class for GridThing definitions.
/// Subclasses implement specific behavior logic (doors, chests, etc.).
/// Each ScriptableObject instance can have different settings.
/// </summary>
[Serializable]
public abstract class GridThingDefinition : ScriptableObject
{
    [Header("Identity")]
    [Tooltip("Unique identifier for this GridThing type")]
    public string Id;
    
    [Tooltip("Display name shown to players")]
    public string DisplayName;
    
    [Tooltip("Category for tooling and behavior selection")]
    public GridThingCategory Category = GridThingCategory.Other;
    
    [Header("State")]
    [Tooltip("Default state when this GridThing is placed")]
    public GridThingState DefaultState = GridThingState.None;
    
    [Header("Visuals")]
    [Tooltip("Mappings from state combinations to visual tiles. Evaluated in priority order.")]
    public List<StateVisualMapping> VisualsByState = new List<StateVisualMapping>();
    
    [Tooltip("Fallback tile if no state mapping matches")]
    public TileBase FallbackTile;
    
    [Header("Blocking Properties")]
    [Tooltip("Flags defining blocking behavior (can be overridden by behavior)")]
    public GridThingFlags Flags = GridThingFlags.None;
    
    [Header("Optional")]
    [Tooltip("Optional interaction prompt text")]
    public string InteractionPromptText;
    
    [Header("Interactions")]
    [Tooltip("List of interaction options available for this GridThing (e.g., Open, Close, Lock, Unlock, PickLock)")]
    public List<InteractionOptionDefinition> InteractionOptions = new List<InteractionOptionDefinition>();
    
    // Behavior methods - override in subclasses
    
    /// <summary>
    /// Checks if this GridThing can be interacted with.
    /// </summary>
    public virtual bool CanInteract(GridThingInstance instance, InteractionContext ctx)
    {
        return false;
    }
    
    /// <summary>
    /// Performs interaction with this GridThing.
    /// </summary>
    public virtual void Interact(GridThingInstance instance, InteractionContext ctx)
    {
    }
    
    /// <summary>
    /// Checks if this GridThing is locked.
    /// </summary>
    public virtual bool IsLocked(GridThingInstance instance)
    {
        return false;
    }
    
    /// <summary>
    /// Attempts to unlock this GridThing.
    /// </summary>
    public virtual bool TryUnlock(GridThingInstance instance, KeyContext ctx)
    {
        return false;
    }
    
    /// <summary>
    /// Checks if this GridThing can take damage.
    /// </summary>
    public virtual bool CanTakeDamage(GridThingInstance instance, DamageContext ctx)
    {
        return false;
    }
    
    /// <summary>
    /// Applies damage to this GridThing. Returns the actual damage dealt.
    /// </summary>
    public virtual int ApplyDamage(GridThingInstance instance, DamageContext ctx)
    {
        return 0;
    }
    
    /// <summary>
    /// Checks if this GridThing blocks movement.
    /// </summary>
    public virtual bool BlocksMovement(GridThingInstance instance)
    {
        return (instance.Flags & GridThingFlags.BlocksMovement) != 0;
    }
    
    /// <summary>
    /// Checks if this GridThing blocks line of sight.
    /// </summary>
    public virtual bool BlocksLOS(GridThingInstance instance)
    {
        return (instance.Flags & GridThingFlags.BlocksLOS) != 0;
    }
    
    /// <summary>
    /// Checks if this GridThing blocks jumping.
    /// </summary>
    public virtual bool BlocksJump(GridThingInstance instance)
    {
        return (instance.Flags & GridThingFlags.BlocksJump) != 0;
    }
    
    /// <summary>
    /// Gets the contents of this GridThing if it's a container.
    /// </summary>
    public virtual List<object> GetContents(GridThingInstance instance)
    {
        return null;
    }
    
    /// <summary>
    /// Checks if this GridThing has contents.
    /// </summary>
    public virtual bool HasContents(GridThingInstance instance)
    {
        return false;
    }
    
    /// <summary>
    /// Called when a GridThing instance is created. Override in subclasses to set up initial state.
    /// </summary>
    public virtual void InitializeInstance(GridThingInstance instance)
    {
        // Base implementation does nothing - override in subclasses
    }
}
