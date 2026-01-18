using NUnit.Framework;

public enum TileType {
    Void = 0,
    Ground = 1 << 0,
    Liquid = 1 << 1,
    Unwalkable = 1 << 2,
}

[System.Flags]
public enum TileFlags
{
    None        = 0,
    BlocksLOS   = 1 << 0,
    BlocksJump  = 1 << 1
}

public sealed class TileData
{
    public TileDefinition tileDefinition;
    public TileFlags AddedFlags;
    public TileFlags RemovedFlags;
    public TileFlags Flags =>
        (tileDefinition.Flags | AddedFlags) & ~RemovedFlags;
}