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

        // Optional: keep for debugging and later systems (weather, exposure, etc.)
        public WorldFields fields;

        public WorldMap(int w, int h, bool keepFields)
        {
            width = w;
            height = h;
            tiles = new WorldTile[w * h];
            if (keepFields) fields = new WorldFields(w, h);
        }

        public int Index(int x, int y) => x + y * width;
    }

    [Serializable]
    public struct WorldTile
    {
        public int terrainId;
        public byte flags;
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
