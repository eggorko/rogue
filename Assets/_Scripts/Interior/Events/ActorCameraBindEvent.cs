namespace Interior
{
public struct ActorCameraBindEvent
{
    public Actor Actor { get; }

    public ActorCameraBindEvent(Actor actor)
    {
        Actor = actor;
    }
}
}
