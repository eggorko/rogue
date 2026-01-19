using System;
using UnityEngine;

/// <summary>
/// Represents an interaction intent from a MovementSource.
/// Encapsulates the position to interact with and the type of interaction.
/// </summary>
[Serializable]
public readonly struct InteractionIntent : IEquatable<InteractionIntent>
{
    /// <summary>
    /// The position to interact with.
    /// </summary>
    public readonly GridPosition Position;
    
    /// <summary>
    /// The type of interaction to perform (optional - if null, uses default interaction).
    /// </summary>
    public readonly InteractionOptionDefinition InteractionType;
    
    /// <summary>
    /// Creates a new InteractionIntent.
    /// </summary>
    /// <param name="position">The position to interact with</param>
    /// <param name="interactionType">The type of interaction (optional)</param>
    public InteractionIntent(GridPosition position, InteractionOptionDefinition interactionType = null)
    {
        Position = position;
        InteractionType = interactionType;
    }
    
    /// <summary>
    /// Returns true if this represents a valid interaction intent.
    /// </summary>
    public bool HasInteraction => true; // Always valid if created
    
    public bool Equals(InteractionIntent other)
        => Position.Equals(other.Position) && InteractionType == other.InteractionType;
    
    public override bool Equals(object obj)
        => obj is InteractionIntent other && Equals(other);
    
    public override int GetHashCode()
        => unchecked((Position.GetHashCode() * 397) ^ (InteractionType?.GetHashCode() ?? 0));
    
    public static bool operator ==(InteractionIntent a, InteractionIntent b)
        => a.Equals(b);
    
    public static bool operator !=(InteractionIntent a, InteractionIntent b)
        => !a.Equals(b);
    
    public override string ToString()
        => InteractionType != null 
            ? $"{InteractionType.DisplayName}({Position})" 
            : $"Interact({Position})";
}
