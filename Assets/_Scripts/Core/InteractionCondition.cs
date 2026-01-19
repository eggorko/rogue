using UnityEngine;

/// <summary>
/// Base class for interaction conditions.
/// Determines if an interaction is valid.
/// Pure C# class, not a ScriptableObject.
/// </summary>
public abstract class InteractionCondition
{
    public abstract bool IsMet(GridThingInstance instance, InteractionContext ctx);
}
