public struct GameStateTransition
{
    public GameStateId FromState { get; }
    public GameStateId ToState { get; }
    public string Reason { get; }

    public GameStateTransition(GameStateId fromState, GameStateId toState, string reason)
    {
        FromState = fromState;
        ToState = toState;
        Reason = reason;
    }
}
