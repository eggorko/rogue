using UnityEngine;

[CreateAssetMenu(fileName = "OpenDoorBinding", menuName = "Rogue/Bindings/Open Door")]
public class OpenDoorInteractionBinding : InteractionBinding
{
    protected override void SetupBinding()
    {
        // Condition: Must be Closed. Must NOT be Locked or Destroyed.
        Conditions.Add(new HasStateCondition(
            required: GridThingState.Closed,
            forbidden: GridThingState.Destroyed | GridThingState.Locked | GridThingState.Open
        ));

        // Effect: Transition from Closed to Open
        Effects.Add(new ModifyStateEffect(
            toAdd: GridThingState.Open,
            toRemove: GridThingState.Closed
        ));
        
        Effects.Add(new DebugLogEffect("Door opened at {pos}"));
    }
}
