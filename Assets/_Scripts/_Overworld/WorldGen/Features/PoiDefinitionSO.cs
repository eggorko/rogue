using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Rogue.WorldGen
{
    [CreateAssetMenu(menuName = "Rogue/WorldGen/POI Definition")]
    public sealed class PoiDefinitionSO : ScriptableObject
    {
        [Header("Identity")]
        public string poiId = "ruins";

        [Header("Visual")]
        [Tooltip("Tile used to render this POI on the tilemap.")]
        public TileBase tileVisual;

        [Header("Placement Count")]
        [Min(0)] public int targetCount = 3;

        [Header("Footprint (tiles)")]
        [Min(1)] public int width = 3;
        [Min(1)] public int height = 3;

        [Header("Clearance")]
        [Range(0, 16)] public int clearanceRadius = 2;

        [Header("Terrain Eligibility")]
        [Tooltip("Only place POI on these terrainIds. Empty => allowed anywhere (except water usually blocked by your rule set).")]
        public List<int> allowedTerrainIds = new List<int>();

        [Header("Min Distance Between Same POI Type")]
        [Range(0, 256)] public int minDistance = 20;

        [Header("Climate Preference (weight)")]
        [Min(0f)] public float baseWeight = 1f;
        public AnimationCurve tempWeight = AnimationCurve.Linear(0, 1, 1, 1);
        public AnimationCurve moistWeight = AnimationCurve.Linear(0, 1, 1, 1);

        public bool AllowsTerrain(int terrainId)
        {
            if (allowedTerrainIds == null || allowedTerrainIds.Count == 0)
                return true;
            return allowedTerrainIds.Contains(terrainId);
        }
    }
}