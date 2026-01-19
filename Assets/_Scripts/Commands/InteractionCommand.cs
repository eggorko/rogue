public class InteractionCommand : IActorCommand
{
    private readonly InteractionIntent _intent;

    public InteractionCommand(GridPosition position, InteractionOptionDefinition interactionType = null)
        : this(new InteractionIntent(position, interactionType))
    {
    }

    public InteractionCommand(InteractionIntent intent)
    {
        _intent = intent;
    }

    public void Execute(Actor actor)
    {
        if (actor == null)
        {
            return;
        }

        InteractionSystem.TryInteract(_intent.Position, actor, _intent.InteractionType);
    }
}
