using System.Collections.Generic;
using UnityEngine;

// Plain C# class implementation
public class HasStateCondition : InteractionCondition
{
    public GridThingState RequiredStates;
    public GridThingState ForbiddenStates;

    public HasStateCondition(GridThingState required = GridThingState.None, GridThingState forbidden = GridThingState.None)
    {
        RequiredStates = required;
        ForbiddenStates = forbidden;
    }

    public override bool IsMet(GridThingInstance instance, InteractionContext ctx)
    {
        if (instance == null) return false;

        if (RequiredStates != GridThingState.None)
        {
            if ((instance.State & RequiredStates) != RequiredStates)
                return false;
        }

        if (ForbiddenStates != GridThingState.None)
        {
            if ((instance.State & ForbiddenStates) != GridThingState.None)
                return false;
        }

        return true;
    }
}
