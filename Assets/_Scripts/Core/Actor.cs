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

    private TileMovementFlags AddedMovement;
    private TileMovementFlags RemovedMovement;

    public TileMovementFlags Movement => 
    (ActorDefinition.AllowedMovement | AddedMovement) & ~RemovedMovement;


    public void ProcessMovement()
    {
        if (ActorDefinition?.MovementSource != null)
        {
            MovementIntent? movementIntent = ActorDefinition.MovementSource.GetMovementIntent(this);
           
            if (movementIntent.HasValue && movementIntent.Value.HasMovement)
            {
                var intent = movementIntent.Value;
                GridPosition destination = CalculateMovementDestination(intent);
                
                // Validate the entire movement path before moving
                if (ValidateMovementPath(intent, destination))
                {
                    Move(destination);
                }
            }
        }
    }
    
    /// <summary>
    /// Calculates the final destination based on movement intent and actor properties.
    /// Handles movement type-specific logic (jump strength, sprint distance, etc.)
    /// </summary>
    protected virtual GridPosition CalculateMovementDestination(MovementIntent intent)
    {
        GridPosition direction = intent.Direction;
        
        switch (intent.Type)
        {
            case MovementType.Jump:
                // Get jump strength from ActorDefinition or default to 2 tiles
                int jumpStrength = ActorDefinition?.JumpStrength ?? 2;
                return GridPosition + (direction * jumpStrength);
                
            case MovementType.Sprint:
                // Sprint might move multiple tiles instead of 1
                int sprintDistance = ActorDefinition?.SprintDistance ?? 1;
                return GridPosition + (direction * sprintDistance);
                
            case MovementType.Normal:
            default:
                return GridPosition + direction;
        }
    }
    /// <summary>
    /// Validates the entire movement path based on movement type.
    /// For jumps, checks that intermediate tiles don't block jumping and destination is walkable.
    /// For normal movement, checks that destination is walkable.
    /// </summary>
    protected virtual bool ValidateMovementPath(MovementIntent intent, GridPosition destination)
    {
        // Get all positions along the path (excluding start position)
        List<GridPosition> path = GetMovementPath(GridPosition, destination);
        
        if (path.Count == 0)
        {
            return false;
        }
        
        // Validate based on movement type
        switch (intent.Type)
        {
            case MovementType.Jump:
                return ValidateJumpPath(path);
                
            case MovementType.Sprint:
            case MovementType.Normal:
            default:
                // For normal/sprint movement, only check the destination
                return MapQuery.AllowsMovement(destination, Movement);
        }
    }
    
    /// <summary>
    /// Validates a jump path. Checks that:
    /// - Intermediate tiles don't block jumping (must not be solid walls)
    /// - Destination is walkable
    /// </summary>
    protected virtual bool ValidateJumpPath(List<GridPosition> path)
    {
        if (path.Count == 0)
        {
            return false;
        }
        
        // Check all intermediate tiles (everything except the destination)
        for (int i = 0; i < path.Count - 1; i++)
        {
            GridPosition intermediatePos = path[i];
            TileData tile = MapQuery.GetTile(intermediatePos);
            
            if (tile == null)
            {
                // Out of bounds
                return false;
            }
            
            // Check if tile blocks jumping (e.g., solid walls block jumping)
            if (BlocksJumping(tile))
            {
                Debug.Log($"Actor {ActorName} cannot jump over {intermediatePos} - tile blocks jumping");
                return false;
            }
            
            // Check if GridThing at this position blocks jumping
            if (MapQuery.GridThingBlocksJump(intermediatePos))
            {
                Debug.Log($"Actor {ActorName} cannot jump over {intermediatePos} - GridThing blocks jumping");
                return false;
            }
        }
        
        // Check destination is walkable
        GridPosition destination = path[path.Count - 1];
        if (!MapQuery.AllowsMovement(destination, Movement))
        {
            Debug.Log($"Actor {ActorName} cannot jump to {destination} - destination not walkable");
            return false;
        }
        
        return true;
    }
    
    /// <summary>
    /// Checks if a tile blocks jumping by checking the BlocksJump flag.
    /// Can be overridden for custom jump blocking logic.
    /// </summary>
    protected virtual bool BlocksJumping(TileData tile)
    {
        // Check if tile has BlocksJump flag set
        return (tile.Flags & TileFlags.BlocksJump) != 0;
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