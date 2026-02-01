using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections.Generic;
using System.Linq;

namespace Interior
{
[CreateAssetMenu(fileName = "TileVisualsDatabase", menuName = "Rogue/Interior/Tile Visuals Database")]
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

    public TileBase GetTileVisualWithTint(TileDefinition tileDefinition) {
        TileBase originalTile = GetTileVisual(tileDefinition);
        if (originalTile == null) return null;
        
        // Check if tint should be applied
        if (!ShouldApplyTint(tileDefinition)) {
            return originalTile;
        }
        
        Color tintColor = GetTileColor(tileDefinition);
        
        // For RuleTile and RuleOverrideTile, we can't modify the color directly
        // They need to use Tilemap.SetColor() instead, so return the original
        if (originalTile is RuleTile || originalTile is RuleOverrideTile) {
            return originalTile;
        }
        
        // Create a runtime copy of the tile with the tint color
        if (originalTile is Tile tile) {
            Tile tintedTile = ScriptableObject.CreateInstance<Tile>();
            tintedTile.sprite = tile.sprite;
            tintedTile.color = tintColor; // Set the tile's color property directly
            tintedTile.transform = tile.transform;
            tintedTile.gameObject = tile.gameObject;
            tintedTile.flags = tile.flags;
            tintedTile.colliderType = tile.colliderType;
            return tintedTile;
        }
        
        // If not a Tile type, just return original (can't modify other TileBase types)
        return originalTile;
    }
    
    /// <summary>
    /// Checks if the tile type requires Tilemap.SetColor() to apply tint (e.g., RuleTile)
    /// </summary>
    public bool RequiresTilemapColorForTint(TileBase tile) {
        return tile is RuleTile || tile is RuleOverrideTile;
    }

    public bool ShouldApplyTint(TileDefinition tileDefinition) {
        if (tileDefinition == null) return false;
        
        // Try to find by reference equality first
        var pair = tileVisuals.FirstOrDefault(pair => pair.tileDefinition == tileDefinition);
        if (pair != null) {
            return pair.applyTint;
        }
        
        // Fallback: try to find by name if reference equality fails
        if (!string.IsNullOrEmpty(tileDefinition.name)) {
            pair = tileVisuals.FirstOrDefault(pair => pair.tileDefinition != null && pair.tileDefinition.name == tileDefinition.name);
            if (pair != null) {
                return pair.applyTint;
            }
        }
        
        // Default to false if not found in database
        return false;
    }

    public Color GetTileColor(TileDefinition tileDefinition) {
        if (tileDefinition == null) return Color.white;
        
        // Try to find by reference equality first
        var pair = tileVisuals.FirstOrDefault(pair => pair.tileDefinition == tileDefinition);
        if (pair != null) {
            return pair.tintColor;
        }
        
        // Fallback: try to find by name if reference equality fails (e.g., different instances of same asset)
        if (!string.IsNullOrEmpty(tileDefinition.name)) {
            pair = tileVisuals.FirstOrDefault(pair => pair.tileDefinition != null && pair.tileDefinition.name == tileDefinition.name);
            if (pair != null) {
                return pair.tintColor;
            }
        }
        
        // Default to white (no tint) if not found in database
        return Color.white;
    }
}
}