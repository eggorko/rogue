using UnityEngine;

[CreateAssetMenu(fileName = "MovementSource", menuName = "Rogue/Movement Source")]
public abstract class MovementSource : ScriptableObject
{
    /// <summary>
    /// Gets the movement intent for the current frame.
    /// Returns a GridPosition delta representing the desired movement direction.
    /// Returns GridPosition.Zero if no movement is intended.
    /// </summary>
    public abstract GridPosition GetMovementIntent(Actor actor);
}
