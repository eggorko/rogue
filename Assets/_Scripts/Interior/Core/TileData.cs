using NUnit.Framework;

namespace Interior
{
public enum TileType {
    Void,
    Ground,
    Liquid,
    Unwalkable,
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
}