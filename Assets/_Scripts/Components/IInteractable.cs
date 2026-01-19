/// <summary>
/// Interface for objects that can be interacted with by actors.
/// </summary>
public interface IInteractable
{
    /// <summary>
    /// Checks if interaction is possible in the given context.
    /// </summary>
    bool CanInteract(InteractionContext ctx);
    
    /// <summary>
    /// Performs the interaction.
    /// </summary>
    void Interact(InteractionContext ctx);
}
