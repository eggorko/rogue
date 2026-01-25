using UnityEngine;

namespace Interior
{
[CreateAssetMenu(fileName = "Controller", menuName = "Rogue/Controller")]
public abstract class Controller : ScriptableObject
{
    /// <summary>
    /// Gets the movement command for the current frame.
    /// Returns null if no movement should be performed.
    /// </summary>
    public abstract IActorCommand GetMovementCommand(Actor actor);
}
}
