using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Rogue.WorldGen
{
    [Serializable]
    public sealed class FeaturesMap
    {
        public FeatureData[] vegetation;
        public FeatureData[] rocks;
        public List<POIData> pois;

        // Reserved/blocked cells (POI footprints + clearance)
        public bool[] reservedMask;

        /// <summary>
        /// For each cell index (0-based, row-major): -1 = no POI; otherwise index into <see cref="pois"/>.
        /// Any tile inside a POI footprint maps to the same PoiInstance.
        /// </summary>
        public int[] poiIndexByCell;

        public FeaturesMap(int cellCount)
        {
            vegetation = Array.Empty<FeatureData>();
            rocks = Array.Empty<FeatureData>();
            pois = new List<POIData>(32);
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

        /// <summary>True if the cell (0-based x, y) is inside a POI footprint; returns that <see cref="POIData"/>.</summary>
        public bool TryGetPoiAt(int x, int y, int mapWidth, out POIData poi)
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

        /// <summary>True if the cell index is inside a POI footprint; returns that <see cref="POIData"/>.</summary>
        public bool TryGetPoiAtCell(int cellIndex, out POIData poi)
        {
            poi = default;
            int idx = GetPoiIndexAtCell(cellIndex);
            if (idx < 0)
                return false;
            poi = pois[idx];
            return true;
        }

        /// <summary>True if the cell (0-based x, y) has a feature; returns that <see cref="FeatureData"/>.</summary>
        public bool TryGetFeatureAt(int x, int y, int mapWidth, out FeatureData feature)
        {
            feature = default;
            int height = poiIndexByCell.Length / Mathf.Max(1, mapWidth);
            if (x < 0 || x >= mapWidth || y < 0 || y >= height)
                return false;
            Vector2 offset = OffsetUtil.GetCenterOffset(new Vector2(mapWidth, height));
            int searchX = x + (int)offset.x;
            int searchY = y + (int)offset.y;

            if (vegetation != null)
            {
                foreach (var f in vegetation)
                {
                    if (f.x == searchX && f.y == searchY)
                    {
                        feature = f;
                        return true;
                    }
                }
            }
            if (rocks != null)
            {
                foreach (var f in rocks)
                {
                    if (f.x == searchX && f.y == searchY)
                    {
                        feature = f;
                        return true;
                    }
                }
            }
            return false;
        }

        /// <summary>True if the cell index has a feature; returns that <see cref="FeatureData"/>.</summary>
        public bool TryGetFeatureAtCell(int cellIndex, int mapWidth, out FeatureData feature)
        {
            feature = default;
            if (cellIndex < 0 || cellIndex >= poiIndexByCell.Length)
                return false;
            int x = cellIndex % mapWidth;
            int y = cellIndex / mapWidth;
            return TryGetFeatureAt(x, y, mapWidth, out feature);
        }
    }

    [Serializable]
    public struct FeatureData
    {
        public int x;
        public int y;
        public FeatureLayer layer;
        public string featureId;
        public TileBase tile;
    }

    [Serializable]
    public struct POIData
    {
        public string poiId;
        public Vector2Int position;     // top-left or center; choose a convention (here: top-left)
        public Vector2Int size;         // footprint
        public int localSeed;
        public TileBase tile;
    }
}