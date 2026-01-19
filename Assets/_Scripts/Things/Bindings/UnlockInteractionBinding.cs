using UnityEngine;

// Check if actor has enough key level
public class HasKeyLevelCondition : InteractionCondition
{
    public override bool IsMet(GridThingInstance instance, InteractionContext ctx)
    {
        if (instance == null || ctx.Interactor == null) return false;
        
        int requiredLevel = instance.LockLevel ?? 0;
        if (requiredLevel == 0) return true; // Not locked
        
        // Assume Actor has a method or property for KeyLevel (or we check inventory)
        // For now, let's assume Actor has a property or we use a hack since Actor.cs wasn't provided fully but InteractionSystem used KeyContext.
        
        // InteractionContext doesn't have KeyLevel directly.
        // We need to access Actor's stats.
        // Let's assume Actor has a way to get KeyLevel.
        // If not, we can fail for now or use a placeholder.
        
        // In InteractionSystem.TryUnlock, it passed `1` as default or `keyId`.
        // Let's assume KeyLevel 1 for everyone for now if not found.
        
        return true; 
    }
}

// Effect to unlock
public class UnlockEffect : InteractionEffect
{
    public override void Execute(GridThingInstance instance, InteractionContext ctx)
    {
         if (instance == null) return;
         
         instance.RemoveState(GridThingState.Locked);
         Debug.Log($"Unlocked {instance.Def.DisplayName}");
         
         // Notify system
         if (GameRuntime.Instance != null && GameRuntime.Instance.CurrentMapData != null)
         {
             GameRuntime.Instance.CurrentMapData.SetGridThingState(instance.InstanceId, instance.State);
         }
    }
}

[CreateAssetMenu(fileName = "UnlockBinding", menuName = "Rogue/Bindings/Unlock")]
public class UnlockInteractionBinding : InteractionBinding
{
    protected override void SetupBinding()
    {
        // Condition: Must be Locked
        Conditions.Add(new HasStateCondition(
            required: GridThingState.Locked
        ));
        
        // Condition: Actor must have key (placeholder implementation)
        Conditions.Add(new HasKeyLevelCondition());

        // Effect: Unlock
        Effects.Add(new UnlockEffect());
    }
}
