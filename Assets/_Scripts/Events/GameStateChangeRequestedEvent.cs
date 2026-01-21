public struct GameStateChangeRequestedEvent
{
    public GameState RequestedState { get; }
    public string Reason { get; }

    public GameStateChangeRequestedEvent(GameState requestedState, string reason = null)
    {
        RequestedState = requestedState;
        Reason = reason;
    }
}
