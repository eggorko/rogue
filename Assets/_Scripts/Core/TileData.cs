using NUnit.Framework;

public enum TileType {
    Void,
    Ground,
    Water,
    Lava,
    Wall,
    SolidWall,
    ShallowWater,
    WoodenFloor,
}

[System.Flags]
public enum TileMovementFlags
{
    None      = 0,
    Ground    = 1 << 0,
    Water     = 1 << 1,
    Lava      = 1 << 2,
    Wall      = 1 << 3,
    SolidWall = 1 << 4,
    ShallowWater = 1 <<5
}

[System.Flags]
public enum TileFlags
{
    None        = 0,
    BlocksLOS   = 1 << 0,
    Hazard      = 1 << 1,
    BlocksJump  = 1 << 2
}

public sealed class TileData
{
    public TileDefinition tileDefinition;

    // Runtime movement modifications (bridges, ice, spells)
    public TileMovementFlags AddedMovement;
    public TileMovementFlags RemovedMovement;

    // Runtime non-movement modifications
    public TileFlags AddedFlags;
    public TileFlags RemovedFlags;

    public TileMovementFlags Movement =>
        (tileDefinition.AllowedMovement | AddedMovement) & ~RemovedMovement;

    public TileFlags Flags =>
        (tileDefinition.Flags | AddedFlags) & ~RemovedFlags;
}