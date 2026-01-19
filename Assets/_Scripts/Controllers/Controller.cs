using UnityEngine;

[CreateAssetMenu(fileName = "Controller", menuName = "Rogue/Controller")]
public abstract class Controller : ScriptableObject
{
    /// <summary>
    /// Gets the movement command for the current frame.
    /// Returns null if no movement should be performed.
    /// </summary>
    public abstract IActorCommand GetMovementCommand(Actor actor);
    
    /// <summary>
    /// Gets the interaction command for the current frame.
    /// Returns null if no interaction should be performed.
    /// </summary>
    public virtual IActorCommand GetInteractionCommand(Actor actor)
    {
        return null;
    }
}
