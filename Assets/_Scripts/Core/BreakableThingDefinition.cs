using UnityEngine;

/// <summary>
/// Definition for breakable GridThings (crates, barrels, etc.).
/// Each ScriptableObject instance can have different settings (HP, etc.).
/// </summary>
[CreateAssetMenu(fileName = "BreakableThingDefinition", menuName = "Rogue/GridThing Definitions/Breakable")]
public class BreakableThingDefinition : GridThingDefinition
{
    [Header("Breakable Settings")]
    [Tooltip("Maximum HP for this breakable. 0 = indestructible")]
    public int MaxHp = 5;
    
    [Tooltip("Whether this breakable blocks movement until destroyed")]
    public bool BlocksMovementUntilDestroyed = true;
    
    public override bool CanTakeDamage(GridThingInstance instance, DamageContext ctx)
    {
        if (instance == null)
            return false;
        
        // Cannot take damage if already destroyed
        if (instance.HasState(GridThingState.Destroyed))
            return false;
        
        // Must have HP
        return MaxHp > 0;
    }
    
    public override int ApplyDamage(GridThingInstance instance, DamageContext ctx)
    {
        if (!CanTakeDamage(instance, ctx))
            return 0;
        
        int currentHp = instance.HpCurrent ?? MaxHp;
        int damageDealt = Mathf.Min(ctx.DamageAmount, currentHp);
        int newHp = currentHp - damageDealt;
        
        instance.HpCurrent = newHp;
        
        Debug.Log($"Breakable at {instance.Pos} took {damageDealt} damage. HP: {newHp}/{MaxHp}");
        
        // If HP reaches 0, mark as destroyed
        if (newHp <= 0)
        {
            instance.AddState(GridThingState.Destroyed);
            Debug.Log($"Breakable at {instance.Pos} destroyed!");
            
            // Publish state change
            if (GameRuntime.Instance != null && GameRuntime.Instance.CurrentMapData != null)
            {
                GameRuntime.Instance.CurrentMapData.SetGridThingState(instance.InstanceId, instance.State);
            }
        }
        
        return damageDealt;
    }
    
    public override bool BlocksMovement(GridThingInstance instance)
    {
        if (instance == null)
            return false;
        
        // Blocks movement until destroyed (if enabled)
        if (BlocksMovementUntilDestroyed)
        {
            return !instance.HasState(GridThingState.Destroyed);
        }
        
        // Fall back to checking flags
        return base.BlocksMovement(instance);
    }
    
    /// <summary>
    /// Called when a breakable instance is created. Sets up initial state.
    /// </summary>
    public override void InitializeInstance(GridThingInstance instance)
    {
        if (instance == null)
            return;
        
        // Set HP
        if (MaxHp > 0)
        {
            instance.HpMax = MaxHp;
            instance.HpCurrent = MaxHp;
        }
    }
}
