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

        public Stage3Result(int cellCount)
        {
            vegetation = Array.Empty<ScatterTilePlacement>();
            rocks = Array.Empty<ScatterTilePlacement>();
            pois = new List<PoiInstance>(32);
            reservedMask = new bool[cellCount];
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
    }
}