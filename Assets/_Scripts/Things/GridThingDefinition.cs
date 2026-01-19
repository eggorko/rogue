using System;
using System.Collections.Generic;
using System.Linq;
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
/// Now supports a Modular Trait System for composition over inheritance.
/// </summary>
[Serializable]
[CreateAssetMenu(fileName = "NewGridThingDefinition", menuName = "Rogue/GridThing Definition (Generic)")]
public class GridThingDefinition : ScriptableObject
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

    [Header("Traits")]
    [Tooltip("Modular behaviors attached to this definition. Executed in order.")]
    public List<GridThingTrait> Traits = new List<GridThingTrait>();
    
    // Behavior methods - override in subclasses OR use Traits
    
    /// <summary>
    /// Checks if this GridThing can be interacted with.
    /// </summary>
    public virtual bool CanInteract(GridThingInstance instance, InteractionContext ctx)
    {
        foreach (var trait in Traits)
        {
            if (trait.CanInteract(instance, ctx)) return true;
        }
        return false;
    }
    
    /// <summary>
    /// Performs interaction with this GridThing.
    /// </summary>
    public virtual void Interact(GridThingInstance instance, InteractionContext ctx)
    {
        foreach (var trait in Traits)
        {
            trait.OnInteract(instance, ctx);
        }
    }
    
    /// <summary>
    /// Checks if this GridThing is locked.
    /// </summary>
    public virtual bool IsLocked(GridThingInstance instance)
    {
        foreach (var trait in Traits)
        {
            if (trait.IsLocked(instance)) return true;
        }
        return false;
    }
    
    /// <summary>
    /// Attempts to unlock this GridThing.
    /// </summary>
    public virtual bool TryUnlock(GridThingInstance instance, KeyContext ctx)
    {
        bool unlockedAny = false;
        foreach (var trait in Traits)
        {
            if (trait.TryUnlock(instance, ctx)) unlockedAny = true;
        }
        return unlockedAny;
    }
    
    /// <summary>
    /// Checks if this GridThing can take damage.
    /// </summary>
    public virtual bool CanTakeDamage(GridThingInstance instance, DamageContext ctx)
    {
        foreach (var trait in Traits)
        {
            if (trait.CanTakeDamage(instance, ctx)) return true;
        }
        return false;
    }
    
    /// <summary>
    /// Applies damage to this GridThing. Returns the actual damage dealt.
    /// </summary>
    public virtual int ApplyDamage(GridThingInstance instance, DamageContext ctx)
    {
        int totalDamage = 0;
        foreach (var trait in Traits)
        {
            totalDamage += trait.OnApplyDamage(instance, ctx);
        }
        return totalDamage;
    }
    
    /// <summary>
    /// Checks if this GridThing blocks movement.
    /// </summary>
    public virtual bool BlocksMovement(GridThingInstance instance)
    {
        bool blocked = (instance.Flags & GridThingFlags.BlocksMovement) != 0;
        foreach (var trait in Traits)
        {
            bool? res = trait.BlocksMovement(instance);
            if (res.HasValue) 
            {
                if (res.Value) return true; // Block if any trait says block
                // If trait says false (allow), we don't necessarily unblock if something else blocked it?
                // Let's assume Traits are authoritative overrides if true? 
                // Or maybe just additive blocking:
            }
        }
        return blocked;
    }
    
    /// <summary>
    /// Checks if this GridThing blocks line of sight.
    /// </summary>
    public virtual bool BlocksLOS(GridThingInstance instance)
    {
        bool blocked = (instance.Flags & GridThingFlags.BlocksLOS) != 0;
        foreach (var trait in Traits)
        {
            bool? res = trait.BlocksLOS(instance);
            if (res.HasValue && res.Value) return true;
        }
        return blocked;
    }
    
    /// <summary>
    /// Checks if this GridThing blocks jumping.
    /// </summary>
    public virtual bool BlocksJump(GridThingInstance instance)
    {
        bool blocked = (instance.Flags & GridThingFlags.BlocksJump) != 0;
        foreach (var trait in Traits)
        {
            bool? res = trait.BlocksJump(instance);
            if (res.HasValue && res.Value) return true;
        }
        return blocked;
    }
    
    /// <summary>
    /// Gets the contents of this GridThing if it's a container.
    /// </summary>
    public virtual List<object> GetContents(GridThingInstance instance)
    {
        var contents = new List<object>();
        foreach (var trait in Traits)
        {
            var c = trait.GetContents(instance);
            if (c != null) contents.AddRange(c);
        }
        return contents.Count > 0 ? contents : null;
    }
    
    /// <summary>
    /// Checks if this GridThing has contents.
    /// </summary>
    public virtual bool HasContents(GridThingInstance instance)
    {
        foreach (var trait in Traits)
        {
            if (trait.HasContents(instance)) return true;
        }
        return false;
    }
    
    /// <summary>
    /// Called when a GridThing instance is created. Override in subclasses to set up initial state.
    /// </summary>
    public virtual void InitializeInstance(GridThingInstance instance)
    {
        foreach (var trait in Traits)
        {
            trait.OnInitialize(instance);
        }
    }
}
