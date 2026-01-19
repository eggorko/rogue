using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[Serializable]
public abstract class Actor : IMovable
{   
    public string ActorName;
    public ActorDefinition ActorDefinition;
    private GridPosition _gridPosition;
    public GridPosition GridPosition { get => _gridPosition; set => _gridPosition = value; }
    
    public TileType BaseMovementType;
    public List<TileDefinition> AllowedTileDefinitions = new List<TileDefinition>();
    
    /// <summary>
    /// Interaction radius in tiles. Default is 1 (all 8 directions).
    /// </summary>
    public int InteractionRadius = 1;
    public void ProcessMovement()
    {
        if (ActorDefinition?.MovementSource != null)
        {
            MovementIntent? movementIntent = ActorDefinition.MovementSource.GetMovementIntent(this);
           
            if (movementIntent.HasValue && movementIntent.Value.HasMovement)
            {
                var intent = movementIntent.Value;
                GridPosition destination = CalculateMovementDestination(intent);
                
                if (ValidateMovementPath(intent, destination))
                {
                    if (ActionManager.Instance != null)
                        ActionManager.Instance.Schedule(new MoveAction(this, destination));
                    else
                        Move(destination);
                }
            }
        }
    }
    
    /// <summary>
    /// Processes interaction intent from the MovementSource.
    /// </summary>
    public void ProcessInteraction()
    {
        if (ActorDefinition?.MovementSource != null)
        {
            InteractionIntent? interactionIntent = ActorDefinition.MovementSource.GetInteractionIntent(this);
            
            if (interactionIntent.HasValue)
            {
                var intent = interactionIntent.Value;
                if (ActionManager.Instance != null)
                    ActionManager.Instance.Schedule(new InteractAction(this, intent.Position, intent.InteractionType));
                else
                    InteractionSystem.TryInteract(intent.Position, this, intent.InteractionType);
            }
        }
    }

    protected virtual GridPosition CalculateMovementDestination(MovementIntent intent)
    {
        GridPosition direction = intent.Direction;
        
        switch (intent.Type)
        {
            case MovementType.Jump:
                int jumpStrength = ActorDefinition?.JumpStrength ?? 2;
                return GridPosition + (direction * jumpStrength);
                
            case MovementType.Sprint:
                int sprintDistance = ActorDefinition?.SprintDistance ?? 1;
                return GridPosition + (direction * sprintDistance);
                
            case MovementType.Normal:
            default:
                return GridPosition + direction;
        }
    }

    protected virtual bool ValidateMovementPath(MovementIntent intent, GridPosition destination)
    {
        List<GridPosition> path = GetMovementPath(GridPosition, destination);
        
        if (path.Count == 0)
        {
            return false;
        }
        
        switch (intent.Type)
        {
            case MovementType.Jump:
                return ValidateJumpPath(path);
                
            case MovementType.Sprint:
            case MovementType.Normal:
            default:
                // For normal/sprint movement, only check the destination
                return MapQuery.AllowsMovement(destination, this);
        }
    }

    protected virtual bool ValidateJumpPath(List<GridPosition> path)
    {
        if (path.Count == 0)
        {
            return false;
        }
        
        for (int i = 0; i < path.Count - 1; i++)
        {
            GridPosition intermediatePos = path[i];
            TileData tile = MapQuery.GetTile(intermediatePos);
            
            if (tile == null)
            {
                return false;
            }

            if (BlocksJumping(tile, intermediatePos))
            {
                Debug.Log($"Actor {ActorName} cannot jump over {intermediatePos} - tile or GridThing blocks jumping");
                return false;
            }
        }
        
        GridPosition destination = path[path.Count - 1];
        if (!MapQuery.AllowsMovement(destination, this))
        {
            Debug.Log($"Actor {ActorName} cannot jump to {destination} - destination not walkable");
            return false;
        }
        
        return true;
    }
    
    /// <summary>
    /// Checks if a tile or GridThing blocks jumping by checking the BlocksJump flag.
    /// Can be overridden for custom jump blocking logic.
    /// </summary>
    protected virtual bool BlocksJumping(TileData tile, GridPosition position)
    {
        // Check if tile has BlocksJump flag set
        if ((tile.Flags & TileFlags.BlocksJump) != 0)
        {
            return true;
        }
        
        // Check if GridThing at this position blocks jumping
        if (MapQuery.GridThingBlocksJump(position))
        {
            return true;
        }
        
        return false;
    }
    
    /// <summary>
    /// Gets all positions along a movement path from start to destination (excluding start, including destination).
    /// For diagonal movements, returns a Manhattan path (L-shaped path).
    /// </summary>
    protected virtual List<GridPosition> GetMovementPath(GridPosition start, GridPosition destination)
    {
        List<GridPosition> path = new List<GridPosition>();
        
        if (start == destination)
        {
            return path;
        }
        
        // Calculate direction vector
        int dx = destination.x - start.x;
        int dy = destination.y - start.y;
        
        // Determine step direction (normalize to -1, 0, or 1)
        int stepX = dx != 0 ? (dx > 0 ? 1 : -1) : 0;
        int stepY = dy != 0 ? (dy > 0 ? 1 : -1) : 0;
        
        // Calculate remaining distances
        int remainingX = Mathf.Abs(dx);
        int remainingY = Mathf.Abs(dy);
        
        // Build path step by step using Manhattan path (move horizontally first, then vertically)
        GridPosition current = start;
        
        while (remainingX > 0 || remainingY > 0)
        {
            // Move horizontally first if there's horizontal distance
            if (remainingX > 0)
            {
                current = new GridPosition(current.x + stepX, current.y);
                remainingX--;
            }
            // Then move vertically if there's vertical distance
            else if (remainingY > 0)
            {
                current = new GridPosition(current.x, current.y + stepY);
                remainingY--;
            }
            
            path.Add(current);
            
            // Stop if we've reached the destination
            if (current == destination)
            {
                break;
            }
        }
        
        return path;
    }
    
    public virtual void Move(GridPosition newPos)
    {
        // Note: Path validation should be done before calling Move()
        // This method assumes the path has already been validated
        if (!MapQuery.AllowsMovement(newPos, this))
        {
            Debug.Log($"Actor {ActorName} cannot move to {newPos} because it does not allow movement");
            return;
        }

        GridPosition oldPos = GridPosition;
        GridPosition = newPos;
        EventBus<ActorMovedEvent>.Publish(new ActorMovedEvent(this, oldPos, newPos));
    }
}