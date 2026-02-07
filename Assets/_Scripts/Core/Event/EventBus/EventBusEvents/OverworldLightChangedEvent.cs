using UnityEngine;

public readonly struct OverworldLightChangedEvent
{
    public Rogue.Overworld.Lighting.OverworldLightSource Source { get; }
    public Vector3 PreviousPosition { get; }
    public float PreviousRadius { get; }
    public Vector3 CurrentPosition { get; }
    public float CurrentRadius { get; }

    public OverworldLightChangedEvent(
        Rogue.Overworld.Lighting.OverworldLightSource source,
        Vector3 previousPosition,
        float previousRadius,
        Vector3 currentPosition,
        float currentRadius)
    {
        Source = source;
        PreviousPosition = previousPosition;
        PreviousRadius = previousRadius;
        CurrentPosition = currentPosition;
        CurrentRadius = currentRadius;
    }
}
