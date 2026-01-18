using System;
using UnityEngine;

[Serializable]
public abstract class Actor : IMovable
{   
    public string ActorName;
    public ActorDefinition ActorDefinition;
    private GridPosition _gridPosition;
    public GridPosition GridPosition { get => _gridPosition; set => _gridPosition = value; }

    private TileMovementFlags AddedMovement;
    private TileMovementFlags RemovedMovement;

    public TileMovementFlags Movement => 
    (ActorDefinition.AllowedMovement | AddedMovement) & ~RemovedMovement;


    public void ProcessMovement()
    {
        if (ActorDefinition?.MovementSource != null)
        {
            GridPosition movementIntent = ActorDefinition.MovementSource.GetMovementIntent(this);
            if (movementIntent != GridPosition.Zero)
            {
                Move(GridPosition + movementIntent);
            }
        }
    }
    public virtual void Move(GridPosition newPos)
    {
        if (!MapQuery.AllowsMovement(newPos, Movement))
        {
            Debug.Log($"Actor {ActorName} cannot move to {newPos} because it does not allow movement");
            return;
        }

        GridPosition oldPos = GridPosition;
        GridPosition = newPos;
        EventBus<ActorMovedEvent>.Publish(new ActorMovedEvent(this, oldPos, newPos));
    }
}