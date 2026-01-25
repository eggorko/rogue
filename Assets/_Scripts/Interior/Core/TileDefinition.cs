using System;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Interior
{
[Serializable]
[CreateAssetMenu(fileName = "TileDefinition", menuName = "Rogue/Tile Definition")]
public sealed class TileDefinition: ScriptableObject
{   public TileType Type;
    public TileFlags Flags;
    public TileBase Visual;
}
}
