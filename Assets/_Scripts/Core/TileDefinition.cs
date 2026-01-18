using System;
using UnityEngine;

[Serializable]
[CreateAssetMenu(fileName = "TileDefinition", menuName = "Rogue/Tile Definition")]
public sealed class TileDefinition: ScriptableObject
{
    public TileType Type;
    public TileMovementFlags AllowedMovement;
    public TileFlags Flags;
}
