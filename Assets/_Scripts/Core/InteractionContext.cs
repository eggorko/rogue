using UnityEngine;

public struct InteractionContext
{
    public Actor Interactor;
    public GridPosition InteractionPosition;
    public string InteractionType;
    
    public InteractionContext(Actor interactor, GridPosition interactionPosition, string interactionType = null)
    {
        Interactor = interactor;
        InteractionPosition = interactionPosition;
        InteractionType = interactionType;
    }
}
