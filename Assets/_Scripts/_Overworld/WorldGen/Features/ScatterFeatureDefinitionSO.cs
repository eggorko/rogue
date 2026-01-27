using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Rogue.WorldGen
{
    [CreateAssetMenu(menuName = "Rogue/WorldGen/Scatter Feature Definition")]
    public sealed class ScatterFeatureDefinitionSO : ScriptableObject
    {
        [Header("Identity")]
        public string featureId = "tree";

        [Header("Visual")]
        public TileBase[] tiles; // variants

        [Header("Eligibility")]
        [Tooltip("Only place on these terrainIds. Empty => allowed on all (except blocked by config).")]
        public List<int> allowedTerrainIds = new List<int>();

        [Tooltip("Exclude these terrainIds even if allowed list is empty.")]
        public List<int> disallowedTerrainIds = new List<int>();

        [Header("Climate Constraints (0..1)")]
        public bool useTempRange = false;
        [Range(0, 1)] public float minTemp = 0f;
        [Range(0, 1)] public float maxTemp = 1f;

        public bool useMoistRange = false;
        [Range(0, 1)] public float minMoist = 0f;
        [Range(0, 1)] public float maxMoist = 1f;

        [Header("Density (probability per cell)")]
        [Tooltip("Base chance to place per eligible cell before curves (0..1).")]
        [Range(0, 1)] public float baseChance = 0.10f;

        [Tooltip("Multiplies baseChance by curve(temp). Keep constant 1 to ignore.")]
        public AnimationCurve tempDensity = AnimationCurve.Linear(0, 1, 1, 1);

        [Tooltip("Multiplies baseChance by curve(moist). Keep constant 1 to ignore.")]
        public AnimationCurve moistDensity = AnimationCurve.Linear(0, 1, 1, 1);

        [Tooltip("Multiplies baseChance by curve(height). Keep constant 1 to ignore.")]
        public AnimationCurve heightDensity = AnimationCurve.Linear(0, 1, 1, 1);

        [Header("Spacing")]
        [Tooltip("Minimum Manhattan distance to another placement of this feature. 0 disables.")]
        [Range(0, 8)] public int minSpacing = 1;

        [Header("Near Water Preference (optional)")]
        public bool useNearWater = false;
        [Tooltip("If enabled, placement chance is multiplied by this curve(distanceToWaterNormalized).")]
        public AnimationCurve nearWaterMultiplier = AnimationCurve.Linear(0, 1, 1, 1);
        [Tooltip("Distance (tiles) used to normalize distanceToWater for curve evaluation.")]
        [Range(1, 128)] public int nearWaterNormalizeDistance = 32;

        public TileBase PickTile(int seed, int cellIndex)
        {
            if (tiles == null || tiles.Length == 0) return null;
            int idx = Mathf.Abs(HashUtil.Hash(seed, cellIndex)) % tiles.Length;
            return tiles[idx];
        }

        public bool AllowsTerrain(int terrainId)
        {
            if (disallowedTerrainIds != null && disallowedTerrainIds.Contains(terrainId))
                return false;

            if (allowedTerrainIds == null || allowedTerrainIds.Count == 0)
                return true;

            return allowedTerrainIds.Contains(terrainId);
        }
    }
}