public struct StateChangeEvent : IEvent
{
    public GameState NewState { get; }

    public StateChangeEvent(GameState newState)
    {
        NewState = newState;
    }
}