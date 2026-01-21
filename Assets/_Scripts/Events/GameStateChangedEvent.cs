public struct GameStateChangedEvent
{
    public GameState PreviousState { get; }
    public GameState CurrentState { get; }
    public string Reason { get; }

    public GameStateChangedEvent(GameState previousState, GameState currentState, string reason = null)
    {
        PreviousState = previousState;
        CurrentState = currentState;
        Reason = reason;
    }
}
