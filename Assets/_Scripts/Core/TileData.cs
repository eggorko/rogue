using NUnit.Framework;

public enum TileType {
    Void,
    Ground,
    Water,
    Lava
}

[System.Flags]
public enum TileMovementFlags
{
    None    = 0,
    Ground  = 1 << 0,
    Water   = 1 << 1,
    Lava    = 1 << 2
}

[System.Flags]
public enum TileFlags
{
    None        = 0,
    BlocksLOS   = 1 << 0,
    Hazard      = 1 << 1
}

public sealed class TileData
{
    public TileDefinition Def;

    // Runtime movement modifications (bridges, ice, spells)
    public TileMovementFlags AddedMovement;
    public TileMovementFlags RemovedMovement;

    // Runtime non-movement modifications
    public TileFlags AddedFlags;
    public TileFlags RemovedFlags;

    public TileMovementFlags Movement =>
        (Def.AllowedMovement | AddedMovement) & ~RemovedMovement;

    public TileFlags Flags =>
        (Def.Flags | AddedFlags) & ~RemovedFlags;
}