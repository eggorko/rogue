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
/// Defines behavior via configurable Interactions and flags.
/// </summary>
[CreateAssetMenu(fileName = "NewGridThingDefinition", menuName = "Rogue/GridThing Definition")]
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
    
    [Header("Stats")]
    [Tooltip("Default Maximum HP (0 = indestructible)")]
    public int DefaultMaxHp = 0;
    
    [Tooltip("Default Lock Level (0 = unlocked)")]
    public int DefaultLockLevel = 0;
    
    [Tooltip("Whether this object starts in the Locked state")]
    public bool StartsLocked = false;

    [Header("Visuals")]
    [Tooltip("Mappings from state combinations to visual tiles. Evaluated in priority order.")]
    public List<StateVisualMapping> VisualsByState = new List<StateVisualMapping>();
    
    [Tooltip("Fallback tile if no state mapping matches")]
    public TileBase FallbackTile;
    
    [Header("Blocking Properties")]
    [Tooltip("Base flags defining blocking behavior (can be overridden by state)")]
    public GridThingFlags Flags = GridThingFlags.None;
    
    [Tooltip("If the object has ANY of these states, it blocks movement.")]
    public GridThingState BlockMovementStates = GridThingState.None;
    
    [Tooltip("If the object has ANY of these states, it blocks LOS.")]
    public GridThingState BlockLOSStates = GridThingState.None;
    
    [Header("Optional")]
    [Tooltip("Optional interaction prompt text")]
    public string InteractionPromptText;
    
    [Header("Interactions")]
    [Tooltip("List of interactions available for this GridThing")]
    public List<InteractionBinding> Interactions = new List<InteractionBinding>();
    
    /// <summary>
    /// Gets all available interaction option IDs.
    /// </summary>
    public List<string> InteractionOptions
    {
        get
        {
            var options = new List<string>();
            if (Interactions != null)
            {
                foreach (var binding in Interactions)
                {
                    if (binding != null && !string.IsNullOrEmpty(binding.OptionId) && !options.Contains(binding.OptionId))
                    {
                        options.Add(binding.OptionId);
                    }
                }
            }
            return options;
        }
    }
    
    /// <summary>
    /// Gets all interaction options that are currently valid/met.
    /// </summary>
    public virtual List<string> GetValidInteractions(GridThingInstance instance, InteractionContext ctx)
    {
        var validOptions = new List<string>();
        
        // Check bindings
        if (Interactions != null)
        {
            foreach (var binding in Interactions)
            {
                if (binding != null && binding.CanInteract(instance, ctx))
                {
                    if (!string.IsNullOrEmpty(binding.OptionId) && !validOptions.Contains(binding.OptionId))
                    {
                        validOptions.Add(binding.OptionId);
                    }
                }
            }
        }
        
        return validOptions;
    }
    
    // Behavior methods
    
    /// <summary>
    /// Checks if this GridThing can be interacted with.
    /// </summary>
    public virtual bool CanInteract(GridThingInstance instance, InteractionContext ctx)
    {
        if (instance == null) return false;
        
        // If a specific interaction type is requested
        if (!string.IsNullOrEmpty(ctx.InteractionType))
        {
            // Check bindings
            foreach (var binding in Interactions)
            {
                if (binding != null && binding.OptionId == ctx.InteractionType)
                {
                    return binding.CanInteract(instance, ctx);
                }
            }
            return false;
        }
        else
        {
            // Check if ANY interaction is possible
            foreach (var binding in Interactions)
            {
                if (binding != null && binding.CanInteract(instance, ctx)) return true;
            }
            return false;
        }
    }
    
    /// <summary>
    /// Performs interaction with this GridThing.
    /// </summary>
    public virtual void Interact(GridThingInstance instance, InteractionContext ctx)
    {
        if (instance == null) return;
        
        if (!string.IsNullOrEmpty(ctx.InteractionType))
        {
            foreach (var binding in Interactions)
            {
                if (binding != null && binding.OptionId == ctx.InteractionType)
                {
                    binding.Interact(instance, ctx);
                    return;
                }
            }
        }
        else
        {
            // Default interaction (first valid)
            foreach (var binding in Interactions)
            {
                if (binding != null && binding.CanInteract(instance, ctx))
                {
                    binding.Interact(instance, ctx);
                    return;
                }
            }
        }
    }
    
    /// <summary>
    /// Checks if this GridThing is locked.
    /// </summary>
    public virtual bool IsLocked(GridThingInstance instance)
    {
        return instance != null && instance.HasState(GridThingState.Locked);
    }
    
    /// <summary>
    /// Attempts to unlock this GridThing.
    /// </summary>
    public virtual bool TryUnlock(GridThingInstance instance, KeyContext ctx)
    {
        // Default implementation for generic lockables
        if (!IsLocked(instance)) return true;
        
        int requiredLevel = instance.LockLevel ?? 0;
        
        if (ctx.KeyLevel >= requiredLevel)
        {
            instance.RemoveState(GridThingState.Locked);
            // Notify?
            return true;
        }
        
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
        if (instance == null) return false;
        
        // Base flags
        if ((instance.Flags & GridThingFlags.BlocksMovement) != 0) return true;
        
        // Configurable blocking states
        if (BlockMovementStates != GridThingState.None)
        {
            if ((instance.State & BlockMovementStates) != GridThingState.None) return true;
        }
        
        return false;
    }
    
    /// <summary>
    /// Checks if this GridThing blocks line of sight.
    /// </summary>
    public virtual bool BlocksLOS(GridThingInstance instance)
    {
        if (instance == null) return false;
        
        // Base flags
        if ((instance.Flags & GridThingFlags.BlocksLOS) != 0) return true;
        
        // Configurable blocking states
        if (BlockLOSStates != GridThingState.None)
        {
            if ((instance.State & BlockLOSStates) != GridThingState.None) return true;
        }
        
        return false;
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
        if (instance == null) return;
        
        // Initialize Stats
        if (DefaultMaxHp > 0)
        {
            instance.HpMax = DefaultMaxHp;
            instance.HpCurrent = DefaultMaxHp;
        }
        
        if (DefaultLockLevel > 0)
        {
            instance.LockLevel = DefaultLockLevel;
        }
        
        if (StartsLocked)
        {
            instance.AddState(GridThingState.Locked);
        }
    }
}
