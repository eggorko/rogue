using UnityEngine;

/// <summary>
/// Payload for EventBus when mouse moves while the middle mouse button is held.
/// </summary>
public struct MiddleClickDragEvent
{
    /// <summary>Mouse movement delta this frame (pixels).</summary>
    public Vector2 Delta { get; }

    public MiddleClickDragEvent(Vector2 delta)
    {
        //Debug.Log("MiddleClickDragEvent: " + delta);
        Delta = delta;
    }
}
