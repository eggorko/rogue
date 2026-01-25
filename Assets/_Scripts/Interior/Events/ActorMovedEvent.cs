using UnityEngine;
namespace Interior
{
public struct ActorMovedEvent{
    public Actor Actor { get; }
    public GridPosition OldPosition { get; }
    public GridPosition NewPosition { get; }

    public ActorMovedEvent(Actor actor, GridPosition oldPosition, GridPosition newPosition)
    {   
        //Debug.Log($"Actor Move Event {actor.ActorName} moved from {oldPosition} to {newPosition}");
        Actor = actor;
        OldPosition = oldPosition;
        NewPosition = newPosition;
    }
}
}