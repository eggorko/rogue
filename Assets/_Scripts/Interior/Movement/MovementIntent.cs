using System;
using UnityEngine;

namespace Interior
{
public enum MovementType
{
    Normal,
    Jump,
    Sprint,
    Teleport
}

[Serializable]
public readonly struct MovementIntent : IEquatable<MovementIntent>
{
    public readonly GridPosition Direction;
    public readonly MovementType Type;
    
    public MovementIntent(GridPosition direction, MovementType type = MovementType.Normal)
    {
        Direction = direction;
        Type = type;
    }

    public static MovementIntent FromGridPosition(GridPosition direction)
    {
        return new MovementIntent(direction, MovementType.Normal);
    }

    public static readonly MovementIntent None = new MovementIntent(GridPosition.Zero, MovementType.Normal);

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
}
