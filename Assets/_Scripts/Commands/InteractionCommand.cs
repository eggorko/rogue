public class InteractionCommand : IActorCommand
{
    private readonly GridPosition _position;
    private readonly string _interactionType;

    public InteractionCommand(GridPosition position, string interactionType = null)
    {
        _position = position;
        _interactionType = interactionType;
    }

    public void Execute(Actor actor)
    {
        if (actor == null)
        {
            return;
        }

        InteractionSystem.TryInteract(_position, actor, _interactionType);
    }
}
