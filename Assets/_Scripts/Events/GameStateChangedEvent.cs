public struct GameStateChangedEvent
{
    public GameStateId PreviousState { get; }
    public GameStateId CurrentState { get; }
    public string Reason { get; }

    public GameStateChangedEvent(GameStateId previousState, GameStateId currentState, string reason)
    {
        PreviousState = previousState;
        CurrentState = currentState;
        Reason = reason;
    }
}
