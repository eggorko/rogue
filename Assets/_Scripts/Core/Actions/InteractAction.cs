using UnityEngine;

public class InteractAction : GameAction
{
    private Actor _actor;
    private GridPosition _targetPos;
    private InteractionOptionDefinition _interactionType;

    public InteractAction(Actor actor, GridPosition targetPos, InteractionOptionDefinition interactionType)
    {
        _actor = actor;
        _targetPos = targetPos;
        _interactionType = interactionType;
    }

    protected override void OnExecute()
    {
        InteractionSystem.TryInteract(_targetPos, _actor, _interactionType);
    }
}
