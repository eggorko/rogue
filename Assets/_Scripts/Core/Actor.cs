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

    public virtual void Move(GridPosition newPos)
    {
        GridPosition = newPos;
    }
}