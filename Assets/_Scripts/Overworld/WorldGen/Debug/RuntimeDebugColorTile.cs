using UnityEngine;
using UnityEngine.Tilemaps;

namespace Rogue.WorldGen.DebugView
{
    public sealed class RuntimeDebugColorTile : Tile
    {
        public static RuntimeDebugColorTile Create(Sprite sprite, Color color)
        {
            var t = ScriptableObject.CreateInstance<RuntimeDebugColorTile>();
            t.sprite = sprite;
            t.color = color;
            t.colliderType = Tile.ColliderType.None;
            return t;
        }
    }
}
