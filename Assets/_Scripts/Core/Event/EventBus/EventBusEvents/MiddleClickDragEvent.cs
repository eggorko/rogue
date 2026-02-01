using UnityEngine;


public struct MiddleClickDragEvent
{
    public Vector2 Delta { get; }

    public MiddleClickDragEvent(Vector2 delta)
    {
        Delta = delta;
    }
}
