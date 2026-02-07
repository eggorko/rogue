using System;
using UnityEngine;

namespace Rogue.WorldGen
{
    [Serializable]
    public sealed class WorldMap
    {
        public int width;
        public int height;

        public WorldTile[] tiles;

        /// <summary>Snapshot of tiles after landmass (water + ground only), before ruled terrain assignment. Used for base-ground layer rendering.</summary>
        public WorldTile[] landmassTiles;

        /// <summary>Structural terrain IDs from config; used by renderer to separate landmass vs ruled terrain layers.</summary>
        public int waterTerrainId;

        public int groundTerrainId;

        // Optional: keep for debugging and later systems (weather, exposure, etc.)
        public WorldFields fields;

        [NonSerialized] private System.Collections.Generic.Dictionary<Vector3Int, int> _coordinateLookup;

        public WorldMap(int w, int h, bool keepFields)
        {
            width = w;
            height = h;
            int n = w * h;
            tiles = new WorldTile[n];
            landmassTiles = new WorldTile[n];
            if (keepFields) fields = new WorldFields(w, h);
        }

        public int Index(int x, int y) => x + y * width;

        public void BuildCoordinateLookup()
        {
            if (_coordinateLookup != null)
                return;

            _coordinateLookup = new System.Collections.Generic.Dictionary<Vector3Int, int>(tiles.Length);
            for (int i = 0; i < tiles.Length; i++)
            {
                _coordinateLookup[tiles[i].coordinates] = i;
            }
        }

        public bool TryGetTileIndex(Vector3Int coordinates, out int index)
        {
            BuildCoordinateLookup();
            return _coordinateLookup.TryGetValue(coordinates, out index);
        }
    }

    [Serializable]
    public struct WorldTile
    {
        public int terrainId;
        public TileFlags flags;
        public byte variant;
        public Vector3Int coordinates;
    }

    [Flags]
    public enum TileFlags : byte
    {
        None = 0,
        Walkable = 1 << 0,
        Water = 1 << 1,
        Dangerous = 1 << 2,
    }
}
