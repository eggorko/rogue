using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "HasStateCondition", menuName = "Rogue/Interaction Conditions/Has State")]
public class HasStateCondition : InteractionCondition
{
    [Tooltip("All of these states must be present")]
    public GridThingState RequiredStates;

    [Tooltip("None of these states must be present")]
    public GridThingState ForbiddenStates;

    public override bool IsMet(GridThingInstance instance, InteractionContext ctx)
    {
        if (instance == null) return false;

        // Check if all required states are present
        if (RequiredStates != GridThingState.None)
        {
            if ((instance.State & RequiredStates) != RequiredStates)
                return false;
        }

        // Check if any forbidden state is present
        if (ForbiddenStates != GridThingState.None)
        {
            if ((instance.State & ForbiddenStates) != GridThingState.None)
                return false;
        }

        return true;
    }
}
