using UnityEngine;

public class MoveAction : GameAction
{
    private Actor _actor;
    private GridPosition _destination;

    public MoveAction(Actor actor, GridPosition destination)
    {
        _actor = actor;
        _destination = destination;
    }

    protected override void OnExecute()
    {
        // This logic is moved from Actor.Move()
        if (!MapQuery.AllowsMovement(_destination, _actor))
        {
            Debug.Log($"Actor {_actor.ActorName} cannot move to {_destination}");
            return;
        }

        GridPosition oldPos = _actor.GridPosition;
        _actor.GridPosition = _destination;
        EventBus<ActorMovedEvent>.Publish(new ActorMovedEvent(_actor, oldPos, _destination));
    }
}
