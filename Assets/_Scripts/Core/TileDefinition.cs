using System;

[Serializable]
public sealed class TileDefinition
{
    public TileType Type;
    public TileMovementFlags AllowedMovement;
    public TileFlags Flags;
}
