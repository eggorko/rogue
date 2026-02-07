public readonly struct OverworldLightChangedEvent
{
    public Rogue.Overworld.Lighting.OverworldLightSource Source { get; }

    public OverworldLightChangedEvent(Rogue.Overworld.Lighting.OverworldLightSource source)
    {
        Source = source;
    }
}
