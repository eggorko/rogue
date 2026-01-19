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
[Serializable]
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
    
    [SerializeField]
    [UnityEngine.Serialization.FormerlySerializedAs("InteractionOptions")]
    [Tooltip("Legacy list of interaction options. New definitions should use Interactions list.")]
    private List<InteractionOptionDefinition> _legacyInteractionOptions = new List<InteractionOptionDefinition>();
    
    /// <summary>
    /// Gets all available interaction options (merged from legacy and new bindings).
    /// </summary>
    public List<InteractionOptionDefinition> InteractionOptions
    {
        get
        {
            var options = new List<InteractionOptionDefinition>();
            if (_legacyInteractionOptions != null) options.AddRange(_legacyInteractionOptions);
            if (Interactions != null)
            {
                foreach (var binding in Interactions)
                {
                    if (binding.Option != null && !options.Contains(binding.Option))
                    {
                        options.Add(binding.Option);
                    }
                }
            }
            return options;
        }
    }
    
    /// <summary>
    /// Gets all interaction options that are currently valid/met.
    /// </summary>
    public virtual List<InteractionOptionDefinition> GetValidInteractions(GridThingInstance instance, InteractionContext ctx)
    {
        var validOptions = new List<InteractionOptionDefinition>();
        
        // Check new bindings
        if (Interactions != null)
        {
            foreach (var binding in Interactions)
            {
                if (CheckConditions(binding, instance, ctx))
                {
                    if (binding.Option != null && !validOptions.Contains(binding.Option))
                    {
                        validOptions.Add(binding.Option);
                    }
                }
            }
        }
        
        // Check legacy options
        if (_legacyInteractionOptions != null)
        {
            foreach (var opt in _legacyInteractionOptions)
            {
                if (validOptions.Contains(opt)) continue;
                
                // Construct context for this option
                var testCtx = new InteractionContext(ctx.Interactor, ctx.InteractionPosition, opt);
                if (CanInteract(instance, testCtx))
                {
                    validOptions.Add(opt);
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
        
        // 1. Check legacy/override logic if Interactions is empty?
        // But this is the base method.
        
        // If a specific interaction type is requested
        if (ctx.InteractionType != null)
        {
            // Check bindings
            foreach (var binding in Interactions)
            {
                if (binding.Option == ctx.InteractionType)
                {
                    return CheckConditions(binding, instance, ctx);
                }
            }
            
            // Fallback: If it's in legacy options, assume true (old behavior relied on subclasses to filter, 
            // but base CanInteract returned false. So if we are here, and no subclass override, it's false).
            // But wait, if _legacyInteractionOptions has it, but no binding... we don't know what to do.
            // So default false is correct.
            return false;
        }
        else
        {
            // Check if ANY interaction is possible
            foreach (var binding in Interactions)
            {
                if (CheckConditions(binding, instance, ctx)) return true;
            }
            
            // Legacy check: if list has items, assume we can interact?
            if (_legacyInteractionOptions != null && _legacyInteractionOptions.Count > 0) return true;
            
            return false;
        }
    }
    
    protected bool CheckConditions(InteractionBinding binding, GridThingInstance instance, InteractionContext ctx)
    {
        // Check Conditions
        if (binding.Conditions != null)
        {
            foreach (var condition in binding.Conditions)
            {
                if (condition != null && !condition.IsMet(instance, ctx)) return false;
            }
        }
        
        // Check Effects (some might have internal requirements)
        if (binding.Effects != null)
        {
            foreach (var effect in binding.Effects)
            {
                if (effect != null && !effect.CanExecute(instance, ctx)) return false;
            }
        }
        
        return true;
    }
    
    /// <summary>
    /// Performs interaction with this GridThing.
    /// </summary>
    public virtual void Interact(GridThingInstance instance, InteractionContext ctx)
    {
        if (instance == null) return;
        
        if (ctx.InteractionType != null)
        {
            foreach (var binding in Interactions)
            {
                if (binding.Option == ctx.InteractionType)
                {
                    if (CheckConditions(binding, instance, ctx))
                    {
                        ExecuteBinding(binding, instance, ctx);
                    }
                    return;
                }
            }
        }
        else
        {
            // Default interaction (first valid)
            foreach (var binding in Interactions)
            {
                if (CheckConditions(binding, instance, ctx))
                {
                    ExecuteBinding(binding, instance, ctx);
                    return;
                }
            }
        }
    }
    
    protected void ExecuteBinding(InteractionBinding binding, GridThingInstance instance, InteractionContext ctx)
    {
        if (binding.Effects != null)
        {
            foreach (var effect in binding.Effects)
            {
                if (effect != null) effect.Execute(instance, ctx);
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
        
        int requiredLevel = instance.LockLevel ?? 0; // Or some default
        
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
