using UnityEngine;

/// <summary>
/// Context information for interaction attempts.
/// </summary>
public struct InteractionContext
{
    public Actor Interactor;
    public GridPosition InteractionPosition;
    
    public InteractionContext(Actor interactor, GridPosition interactionPosition)
    {
        Interactor = interactor;
        InteractionPosition = interactionPosition;
    }
}
