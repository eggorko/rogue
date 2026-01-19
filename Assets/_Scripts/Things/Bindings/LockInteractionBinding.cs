using UnityEngine;

// Effect to lock
public class LockEffect : InteractionEffect
{
    public override void Execute(GridThingInstance instance, InteractionContext ctx)
    {
         if (instance == null) return;
         
         instance.AddState(GridThingState.Locked);
         Debug.Log($"Locked {instance.Def.DisplayName}");
         
         // Notify system
         if (GameRuntime.Instance != null && GameRuntime.Instance.CurrentMapData != null)
         {
             GameRuntime.Instance.CurrentMapData.SetGridThingState(instance.InstanceId, instance.State);
         }
    }
}

[CreateAssetMenu(fileName = "LockBinding", menuName = "Rogue/Bindings/Lock")]
public class LockInteractionBinding : InteractionBinding
{
    protected override void SetupBinding()
    {
        // Condition: Must NOT be Locked. Must be Closed (usually).
        Conditions.Add(new HasStateCondition(
            required: GridThingState.Closed,
            forbidden: GridThingState.Locked | GridThingState.Open
        ));
        
        // Condition: Actor must have key
        Conditions.Add(new HasKeyLevelCondition());

        // Effect: Lock
        Effects.Add(new LockEffect());
    }
}
