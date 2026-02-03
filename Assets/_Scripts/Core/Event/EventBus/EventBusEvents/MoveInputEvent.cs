using UnityEngine;

public struct MoveInputEvent
{
    public Vector2 Direction { get; }

    public MoveInputEvent(Vector2 direction)
    {
        Direction = direction;
    }
}
