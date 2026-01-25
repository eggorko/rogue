namespace Interior
{
public class MoveCommand : IActorCommand
{
    private readonly MovementIntent _intent;

    public MoveCommand(GridPosition direction, MovementType type = MovementType.Normal)
        : this(new MovementIntent(direction, type))
    {
    }

    public MoveCommand(MovementIntent intent)
    {
        _intent = intent;
    }

    public void Execute(Actor actor)
    {
        if (actor == null)
        {
            return;
        }

        actor.ApplyMovementIntent(_intent);
    }
}
}
