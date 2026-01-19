using UnityEngine;

[CreateAssetMenu(fileName = "CloseDoorBinding", menuName = "Rogue/Bindings/Close Door")]
public class CloseDoorInteractionBinding : InteractionBinding
{
    protected override void SetupBinding()
    {
        // Condition: Must be Open. Must NOT be Destroyed or Blocked by something else?
        Conditions.Add(new HasStateCondition(
            required: GridThingState.Open,
            forbidden: GridThingState.Destroyed | GridThingState.Closed
        ));

        // Effect: Transition from Open to Closed
        Effects.Add(new ModifyStateEffect(
            toAdd: GridThingState.Closed,
            toRemove: GridThingState.Open
        ));
        
        Effects.Add(new DebugLogEffect("Door closed at {pos}"));
    }
}
