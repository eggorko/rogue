using UnityEngine;
using UnityEngine.Tilemaps;

namespace Interior
{
[System.Serializable]
public class TileDefinitionVisualPair {
    public TileDefinition tileDefinition;
    public TileBase tileVisual;
    [Tooltip("Whether to apply the tint color to the tile.")]
    public bool applyTint = false;
    [Tooltip("Optional tint color to apply to the tile. Only used if applyTint is true.")]
    public Color tintColor = Color.white;
}
}