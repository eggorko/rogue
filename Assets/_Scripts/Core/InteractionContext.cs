using UnityEngine;

public struct InteractionContext
{
    public Actor Interactor;
    public GridPosition InteractionPosition;
    public InteractionOptionDefinition InteractionType;
    
    public InteractionContext(Actor interactor, GridPosition interactionPosition, InteractionOptionDefinition interactionType = null)
    {
        Interactor = interactor;
        InteractionPosition = interactionPosition;
        InteractionType = interactionType;
    }
}
