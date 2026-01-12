using UnityEngine;
public struct StateChangeEvent
{
    public GameState NewState { get; }

    public StateChangeEvent(GameState newState)
    {
        Debug.Log($"State changed event: {newState}");
        NewState = newState;
    }
}