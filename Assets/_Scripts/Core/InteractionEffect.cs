using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Base class for interaction effects.
/// Defines what happens when an interaction occurs.
/// </summary>
public abstract class InteractionEffect : ScriptableObject
{
    /// <summary>
    /// Checks if this effect can be executed in the current context.
    /// </summary>
    public virtual bool CanExecute(GridThingInstance instance, InteractionContext ctx)
    {
        return true;
    }

    /// <summary>
    /// Executes the effect logic.
    /// </summary>
    public abstract void Execute(GridThingInstance instance, InteractionContext ctx);
}
