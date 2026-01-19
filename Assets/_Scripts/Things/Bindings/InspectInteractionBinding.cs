using UnityEngine;

[CreateAssetMenu(fileName = "InspectBinding", menuName = "Rogue/Bindings/Inspect")]
public class InspectInteractionBinding : InteractionBinding
{
    [TextArea]
    public string InspectMessage = "You see a {name}. It is {state}.";

    protected override void SetupBinding()
    {
        // Condition: Always allow inspect (unless destroyed?)
        // Let's say we can inspect destroyed things too.
        
        // Effect: Log message
        Effects.Add(new DebugLogEffect(InspectMessage));
    }
}
