using UnityEngine;
public struct StateChangeEvent : IEvent
{
    public GameState NewState { get; }

    public StateChangeEvent(GameState newState)
    {
        Debug.Log($"State changed to: {newState}");
        NewState = newState;
    }
}