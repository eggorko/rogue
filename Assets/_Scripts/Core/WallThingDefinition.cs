using UnityEngine;

/// <summary>
/// Definition for wall GridThings.
/// Each ScriptableObject instance can have different settings (HP, destructibility, etc.).
/// </summary>
[CreateAssetMenu(fileName = "WallThingDefinition", menuName = "Rogue/GridThing Definitions/Wall")]
public class WallThingDefinition : GridThingDefinition
{
    [Header("Wall Settings")]
    [Tooltip("Whether this wall can be destroyed")]
    public bool CanBeDestroyed = false;
    
    [Header("Health")]
    [Tooltip("Maximum HP for this wall. 0 = indestructible")]
    public int MaxHp = 0;
    
    public override bool CanInteract(GridThingInstance instance, InteractionContext ctx)
    {
        // Walls are not interactable
        return false;
    }
    
    public override void Interact(GridThingInstance instance, InteractionContext ctx)
    {
        // Walls cannot be interacted with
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
        
        Debug.Log($"Wall at {instance.Pos} took {damageDealt} damage. HP: {newHp}/{MaxHp}");
        
        // If HP reaches 0, mark as destroyed
        if (newHp <= 0)
        {
            instance.AddState(GridThingState.Destroyed);
            Debug.Log($"Wall at {instance.Pos} destroyed!");
            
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
        
        // Blocks movement unless destroyed
        return !instance.HasState(GridThingState.Destroyed);
    }
    
    public override bool BlocksLOS(GridThingInstance instance)
    {
        if (instance == null)
            return false;
        
        // Blocks LOS unless destroyed
        return !instance.HasState(GridThingState.Destroyed);
    }
    
    public override bool BlocksJump(GridThingInstance instance)
    {
        if (instance == null)
            return false;
        
        // Blocks jumping unless destroyed
        return !instance.HasState(GridThingState.Destroyed);
    }
    
    /// <summary>
    /// Called when a wall instance is created. Sets up initial state.
    /// </summary>
    public override void InitializeInstance(GridThingInstance instance)
    {
        if (instance == null)
            return;
        
        // Set HP if destroyable
        if (CanBeDestroyed && MaxHp > 0)
        {
            instance.HpMax = MaxHp;
            instance.HpCurrent = MaxHp;
        }
    }
}
