using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Base class for all game actions.
/// Actions are discrete units of logic that change the game state.
/// They are processed sequentially by the ActionManager.
/// </summary>
public abstract class GameAction
{
    public bool IsFinished { get; protected set; }

    /// <summary>
    /// Execute the action. Returns an IEnumerator if it takes time (animation), or null/empty if instant.
    /// </summary>
    public virtual IEnumerator Execute()
    {
        OnExecute();
        IsFinished = true;
        yield break;
    }

    protected abstract void OnExecute();
}
