using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections.Generic;
using System.Linq;

[CreateAssetMenu(fileName = "TileVisualsDatabase", menuName = "Rogue/Tile Visuals Database")]
public class TileVisualsDatabase : ScriptableObject {
    public List<TileTypeVisualPair> tileVisuals = new List<TileTypeVisualPair>();

    public TileBase GetTileVisual(TileType type) {
        return tileVisuals.FirstOrDefault(tile => tile.type == type)?.tileVisual;
    }
}