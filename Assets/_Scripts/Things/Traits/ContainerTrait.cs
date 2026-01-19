using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ContainerTrait", menuName = "Rogue/Traits/Container")]
public class ContainerTrait : GridThingTrait
{
    public List<string> LootTable = new List<string>();
    public bool DropOnDestroy = true;

    public override void OnInitialize(GridThingInstance instance)
    {
        // Store loot indices or IDs in the counters if we wanted per-instance randomization
        // For now we just read from the trait definition
    }

    public override void OnInteract(GridThingInstance instance, InteractionContext ctx)
    {
        // Check if we just opened it
        if (instance.HasState(GridThingState.Open) && !instance.Counters.ContainsKey("Looted"))
        {
            DispenseLoot(instance);
        }
    }

    // Hook into damage to drop loot if destroyed?
    // GridThingDefinition calls ApplyDamage then checks state. 
    // We can check state in OnApplyDamage but we can't easily see if it *just* died.
    // So we'll check in OnApplyDamage if it resulted in destruction.
    
    public override int OnApplyDamage(GridThingInstance instance, DamageContext ctx)
    {
        // We let DestructibleTrait handle the damage math, but we want to react to destruction.
        // This is a limitation of independent traits - order matters or we need events.
        // For now, let's assume DestructibleTrait runs first or we check state after.
        
        // Actually, since all traits run, we can just check if it IS destroyed now
        // But we need to know if we already dropped loot.
        
        if (DropOnDestroy && instance.HasState(GridThingState.Destroyed) && !instance.Counters.ContainsKey("Looted"))
        {
             DispenseLoot(instance);
        }
        return 0; // We don't deal damage ourselves
    }

    private void DispenseLoot(GridThingInstance instance)
    {
        instance.Counters["Looted"] = 1;
        if (LootTable.Count > 0)
        {
            Debug.Log($"Container at {instance.Pos} yielded: {string.Join(", ", LootTable)}");
            // Logic to actually spawn items would go here
        }
        else
        {
            Debug.Log("Container is empty.");
        }
    }

    public override bool HasContents(GridThingInstance instance)
    {
        return !instance.Counters.ContainsKey("Looted") && LootTable.Count > 0;
    }

    public override List<object> GetContents(GridThingInstance instance)
    {
        if (instance.Counters.ContainsKey("Looted")) return null;
        return new List<object>(LootTable);
    }
}
