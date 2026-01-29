using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Rogue.WorldGen
{
    [Serializable]
    public sealed class Stage3Result
    {
        public ScatterTilePlacement[] vegetation;
        public ScatterTilePlacement[] rocks;
        public List<PoiInstance> pois;

        // Reserved/blocked cells (POI footprints + clearance)
        public bool[] reservedMask;

        /// <summary>
        /// For each cell index (0-based, row-major): -1 = no POI; otherwise index into <see cref="pois"/>.
        /// Any tile inside a POI footprint maps to the same PoiInstance.
        /// </summary>
        public int[] poiIndexByCell;

        public Stage3Result(int cellCount)
        {
            vegetation = Array.Empty<ScatterTilePlacement>();
            rocks = Array.Empty<ScatterTilePlacement>();
            pois = new List<PoiInstance>(32);
            reservedMask = new bool[cellCount];
            poiIndexByCell = new int[cellCount];
            for (int i = 0; i < cellCount; i++)
                poiIndexByCell[i] = -1;
        }

        /// <summary>Returns the POI index at the given cell index, or -1 if the cell is not occupied by a POI.</summary>
        public int GetPoiIndexAtCell(int cellIndex)
        {
            if (cellIndex < 0 || cellIndex >= poiIndexByCell.Length)
                return -1;
            return poiIndexByCell[cellIndex];
        }

        /// <summary>True if the cell (0-based x, y) is inside a POI footprint; returns that <see cref="PoiInstance"/>.</summary>
        public bool TryGetPoiAt(int x, int y, int mapWidth, out PoiInstance poi)
        {
            poi = default;
            if (x < 0 || x >= mapWidth || y < 0 || y >= (poiIndexByCell.Length / Mathf.Max(1, mapWidth)))
                return false;
            int idx = poiIndexByCell[x + y * mapWidth];
            if (idx < 0)
                return false;
            poi = pois[idx];
            return true;
        }

        /// <summary>True if the cell index is inside a POI footprint; returns that <see cref="PoiInstance"/>.</summary>
        public bool TryGetPoiAtCell(int cellIndex, out PoiInstance poi)
        {
            poi = default;
            int idx = GetPoiIndexAtCell(cellIndex);
            if (idx < 0)
                return false;
            poi = pois[idx];
            return true;
        }
    }

    [Serializable]
    public struct ScatterTilePlacement
    {
        public int x;
        public int y;
        public FeatureLayer layer;
        public TileBase tile;
    }

    [Serializable]
    public struct PoiInstance
    {
        public string poiId;
        public Vector2Int position;     // top-left or center; choose a convention (here: top-left)
        public Vector2Int size;         // footprint
        public int localSeed;
        public TileBase tile;
    }
}