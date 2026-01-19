using UnityEngine;

[CreateAssetMenu(fileName = "DestructibleTrait", menuName = "Rogue/Traits/Destructible")]
public class DestructibleTrait : GridThingTrait
{
    public int MaxHp = 10;
    
    public override void OnInitialize(GridThingInstance instance)
    {
        instance.HpMax = MaxHp;
        instance.HpCurrent = MaxHp;
    }

    public override bool CanTakeDamage(GridThingInstance instance, DamageContext ctx)
    {
        return !instance.HasState(GridThingState.Destroyed);
    }

    public override int OnApplyDamage(GridThingInstance instance, DamageContext ctx)
    {
        if (!CanTakeDamage(instance, ctx)) return 0;

        int current = instance.HpCurrent ?? MaxHp;
        int damage = Mathf.Min(ctx.DamageAmount, current);
        
        current -= damage;
        instance.HpCurrent = current;

        Debug.Log($"Took {damage} damage. HP: {current}");

        if (current <= 0)
        {
            instance.AddState(GridThingState.Destroyed);
            instance.RemoveState(GridThingState.Closed); // Usually destruction opens the way
            instance.RemoveState(GridThingState.Locked);
            
            Debug.Log("Destroyed!");
            
             if (GameRuntime.Instance != null && GameRuntime.Instance.CurrentMapData != null)
            {
                GameRuntime.Instance.CurrentMapData.SetGridThingState(instance.InstanceId, instance.State);
            }
        }

        return damage;
    }

    public override bool? BlocksMovement(GridThingInstance instance)
    {
        if (instance.HasState(GridThingState.Destroyed)) return false; // Don't block if destroyed
        return null; // Otherwise, no opinion (let other traits decide)
    }

    public override bool? BlocksLOS(GridThingInstance instance)
    {
         if (instance.HasState(GridThingState.Destroyed)) return false;
         return null;
    }
}
