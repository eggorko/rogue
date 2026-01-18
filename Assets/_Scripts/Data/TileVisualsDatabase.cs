using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections.Generic;
using System.Linq;

[CreateAssetMenu(fileName = "TileVisualsDatabase", menuName = "Rogue/Tile Visuals Database")]
public class TileVisualsDatabase : ScriptableObject {
    public List<TileDefinitionVisualPair> tileVisuals = new List<TileDefinitionVisualPair>();

    public TileBase GetTileVisual(TileDefinition tileDefinition) {
        if (tileDefinition == null) return null;
        // First try to get visual from the TileDefinition directly
        if (tileDefinition.Visual != null) {
            return tileDefinition.Visual;
        }
        // Fallback to lookup in the database
        return tileVisuals.FirstOrDefault(tile => tile.tileDefinition == tileDefinition)?.tileVisual;
    }
}