public struct MapGenerationRequestedEvent
{
    public int Width { get; }
    public int Height { get; }
    public bool UseRandomSeed { get; }
    public int? Seed { get; }

    public MapGenerationRequestedEvent(int width, int height, bool useRandomSeed, int? seed)
    {
        Width = width;
        Height = height;
        UseRandomSeed = useRandomSeed;
        Seed = seed;
    }
}
