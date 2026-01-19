using UnityEngine;

[CreateAssetMenu(fileName = "MovementSource", menuName = "Rogue/Movement Source")]
public abstract class MovementSource : ScriptableObject
{
    /// <summary>
    /// Gets the movement intent for the current frame.
    /// Returns a MovementIntent containing both the direction and type of movement.
    /// Returns null if no movement is intended.
    /// </summary>
    public abstract MovementIntent? GetMovementIntent(Actor actor);
    
    /// <summary>
    /// Gets the interaction intent for the current frame.
    /// Returns an InteractionIntent containing the position and type of interaction.
    /// Returns null if no interaction is intended.
    /// </summary>
    public virtual InteractionIntent? GetInteractionIntent(Actor actor)
    {
        return null; // Default implementation returns null (no interaction)
    }
}
