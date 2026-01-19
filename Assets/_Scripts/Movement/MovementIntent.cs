using System;
using UnityEngine;

/// <summary>
/// Types of movement that can be performed.
/// </summary>
public enum MovementType
{
    /// <summary>
    /// Standard directional movement (walk, run, etc.)
    /// </summary>
    Normal,
    
    /// <summary>
    /// Jump movement - typically moves farther or over obstacles
    /// </summary>
    Jump,
    
    /// <summary>
    /// Sprint movement - faster movement, may consume stamina
    /// </summary>
    Sprint,
    
    /// <summary>
    /// Teleport movement - instant movement to a location
    /// </summary>
    Teleport
}

/// <summary>
/// Represents a movement intent from a MovementSource.
/// Encapsulates both the direction (GridPosition) and the type of movement.
/// </summary>
[Serializable]
public readonly struct MovementIntent : IEquatable<MovementIntent>
{
    /// <summary>
    /// The direction and magnitude of the movement.
    /// </summary>
    public readonly GridPosition Direction;
    
    /// <summary>
    /// The type of movement to perform.
    /// </summary>
    public readonly MovementType Type;
    
    /// <summary>
    /// Creates a new MovementIntent.
    /// </summary>
    /// <param name="direction">The direction of movement (GridPosition delta)</param>
    /// <param name="type">The type of movement (defaults to Normal)</param>
    public MovementIntent(GridPosition direction, MovementType type = MovementType.Normal)
    {
        Direction = direction;
        Type = type;
    }
    
    /// <summary>
    /// Creates a MovementIntent from a GridPosition with Normal movement type.
    /// Allows implicit conversion for backward compatibility.
    /// </summary>
    public static MovementIntent FromGridPosition(GridPosition direction)
    {
        return new MovementIntent(direction, MovementType.Normal);
    }
    
    /// <summary>
    /// Represents no movement intent.
    /// </summary>
    public static readonly MovementIntent None = new MovementIntent(GridPosition.Zero, MovementType.Normal);
    
    /// <summary>
    /// Returns true if this represents a movement intent (direction is not zero).
    /// </summary>
    public bool HasMovement => Direction != GridPosition.Zero;
    
    public bool Equals(MovementIntent other)
        => Direction.Equals(other.Direction) && Type == other.Type;
    
    public override bool Equals(object obj)
        => obj is MovementIntent other && Equals(other);
    
    public override int GetHashCode()
        => unchecked((Direction.GetHashCode() * 397) ^ (int)Type);
    
    public static bool operator ==(MovementIntent a, MovementIntent b)
        => a.Equals(b);
    
    public static bool operator !=(MovementIntent a, MovementIntent b)
        => !a.Equals(b);
    
    public override string ToString()
        => Type == MovementType.Normal 
            ? Direction.ToString() 
            : $"{Type}({Direction})";
}
