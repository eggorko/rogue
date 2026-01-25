using UnityEngine;
using UnityEngine.Tilemaps;

namespace Rogue.WorldGen
{
    [CreateAssetMenu(menuName = "Rogue/WorldGen/Terrain Definition")]
    public sealed class TerrainDefinition : ScriptableObject
    {
        public int terrainId;

        [Header("Visual")]
        public TileBase tile;

        [Header("Gameplay (optional)")]
        public TileFlags flags = TileFlags.None;
        public byte movementCost = 1;
    }
}
