using UnityEngine;

/// <summary>
/// Base class for interaction conditions.
/// Determines if an interaction is valid.
/// </summary>
public abstract class InteractionCondition : ScriptableObject
{
    public abstract bool IsMet(GridThingInstance instance, InteractionContext ctx);
}
