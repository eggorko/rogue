using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Definition for chest GridThings.
/// Each ScriptableObject instance can have different settings (HP, lock level, loot, etc.).
/// </summary>
[CreateAssetMenu(fileName = "ChestThingDefinition", menuName = "Rogue/GridThing Definitions/Chest")]
public class ChestThingDefinition : GridThingDefinition
{
    [Header("Chest Settings")]
    [Tooltip("Default lock level for this chest. 0 = unlocked by default")]
    public int DefaultLockLevel = 0;
    
    [Tooltip("Whether this chest starts locked")]
    public bool StartsLocked = false;
    
    [Header("Health")]
    [Tooltip("Maximum HP for this chest. 0 = indestructible")]
    public int MaxHp = 10;
    
    [Tooltip("Whether this chest can be destroyed")]
    public bool CanBeDestroyed = true;
    
    [Header("Loot")]
    [Tooltip("Loot items contained in this chest (placeholder - replace with your loot system)")]
    public List<string> LootItems = new List<string>();
    
    public override bool CanInteract(GridThingInstance instance, InteractionContext ctx)
    {
        if (instance == null)
            return false;
        
        // Cannot interact if destroyed
        if (instance.HasState(GridThingState.Destroyed))
            return false;
        
        // Can interact if closed (to open) or open (to close)
        return true;
    }
    
    public override void Interact(GridThingInstance instance, InteractionContext ctx)
    {
        if (!CanInteract(instance, ctx))
            return;
        
        // If locked, cannot open
        if (IsLocked(instance))
        {
            Debug.Log($"Chest at {instance.Pos} is locked and cannot be opened");
            return;
        }
        
        // If closed, open it
        if (instance.HasState(GridThingState.Closed))
        {
            instance.RemoveState(GridThingState.Closed);
            instance.AddState(GridThingState.Open);
            
            // Spawn loot if this is the first time opening
            if (LootItems != null && LootItems.Count > 0)
            {
                Debug.Log($"Chest at {instance.Pos} opened! Contains {LootItems.Count} items.");
                // In a real system, you'd spawn the actual loot items here
            }
            else
            {
                Debug.Log($"Chest at {instance.Pos} opened but is empty.");
            }
        }
        else
        {
            // Close the chest
            instance.RemoveState(GridThingState.Open);
            instance.AddState(GridThingState.Closed);
            Debug.Log($"Chest at {instance.Pos} closed");
        }
        
        // Publish state change event
        if (GameRuntime.Instance != null && GameRuntime.Instance.CurrentMapData != null)
        {
            GameRuntime.Instance.CurrentMapData.SetGridThingState(instance.InstanceId, instance.State);
        }
    }
    
    public override bool IsLocked(GridThingInstance instance)
    {
        return instance != null && instance.HasState(GridThingState.Locked);
    }
    
    public override bool TryUnlock(GridThingInstance instance, KeyContext ctx)
    {
        if (!IsLocked(instance))
            return true; // Already unlocked
        
        if (instance == null)
            return false;
        
        // Check if key level is sufficient
        int requiredLevel = instance.LockLevel ?? DefaultLockLevel;
        if (ctx.KeyLevel >= requiredLevel)
        {
            instance.RemoveState(GridThingState.Locked);
            Debug.Log($"Chest at {instance.Pos} unlocked with key level {ctx.KeyLevel}");
            
            // Publish state change
            if (GameRuntime.Instance != null && GameRuntime.Instance.CurrentMapData != null)
            {
                GameRuntime.Instance.CurrentMapData.SetGridThingState(instance.InstanceId, instance.State);
            }
            
            return true;
        }
        
        Debug.Log($"Key level {ctx.KeyLevel} insufficient to unlock chest (requires {requiredLevel})");
        return false;
    }
    
    public override bool CanTakeDamage(GridThingInstance instance, DamageContext ctx)
    {
        if (instance == null)
            return false;
        
        // Cannot take damage if already destroyed
        if (instance.HasState(GridThingState.Destroyed))
            return false;
        
        // Must be destroyable and have HP
        return CanBeDestroyed && MaxHp > 0;
    }
    
    public override int ApplyDamage(GridThingInstance instance, DamageContext ctx)
    {
        if (!CanTakeDamage(instance, ctx))
            return 0;
        
        int currentHp = instance.HpCurrent ?? MaxHp;
        int damageDealt = Mathf.Min(ctx.DamageAmount, currentHp);
        int newHp = currentHp - damageDealt;
        
        instance.HpCurrent = newHp;
        
        Debug.Log($"Chest at {instance.Pos} took {damageDealt} damage. HP: {newHp}/{MaxHp}");
        
        // If HP reaches 0, mark as destroyed
        if (newHp <= 0)
        {
            instance.AddState(GridThingState.Destroyed);
            Debug.Log($"Chest at {instance.Pos} destroyed!");
            
            // Spill loot if chest was destroyed
            if (LootItems != null && LootItems.Count > 0)
            {
                Debug.Log($"Chest at {instance.Pos} spills its contents when destroyed!");
                // In a real system, spawn loot at the position
            }
            
            // Publish state change
            if (GameRuntime.Instance != null && GameRuntime.Instance.CurrentMapData != null)
            {
                GameRuntime.Instance.CurrentMapData.SetGridThingState(instance.InstanceId, instance.State);
            }
        }
        
        return damageDealt;
    }
    
    public override List<object> GetContents(GridThingInstance instance)
    {
        // Return loot items (placeholder - replace with your loot system)
        return LootItems != null ? new List<object>(LootItems) : new List<object>();
    }
    
    public override bool HasContents(GridThingInstance instance)
    {
        return LootItems != null && LootItems.Count > 0;
    }
    
    /// <summary>
    /// Called when a chest instance is created. Sets up initial state.
    /// </summary>
    public override void InitializeInstance(GridThingInstance instance)
    {
        if (instance == null)
            return;
        
        // Set lock level if specified
        if (DefaultLockLevel > 0)
        {
            instance.LockLevel = DefaultLockLevel;
        }
        
        // Set locked state if specified
        if (StartsLocked)
        {
            instance.AddState(GridThingState.Locked);
        }
        
        // Set HP if destroyable
        if (CanBeDestroyed && MaxHp > 0)
        {
            instance.HpMax = MaxHp;
            instance.HpCurrent = MaxHp;
        }
    }
}
