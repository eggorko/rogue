using System.Collections.Generic;
using UnityEngine;

namespace Rogue.WorldGen
{
    [CreateAssetMenu(menuName = "Rogue/WorldGen/Stage3 Config")]
    public sealed class Stage3ConfigSO : ScriptableObject
    {
        [Header("Seed")]
        [Tooltip("When true, ignores seedSalt and uses a random value each run (non-deterministic).")]
        public bool useRandomSeedSalt = false;
        public string seedSalt = "stage3";

        [Header("Scatter Sets")]
        public ScatterFeatureSetSO vegetationSet;
        public ScatterFeatureSetSO rocksSet;

        [Header("POIs")]
        public PoiSetSO poiSet;

        [Header("Placement Policy")]
        [Tooltip("If true, POIs reserve space first, then rocks, then vegetation.")]
        public bool placePoisFirst = true;

        [Tooltip("Clear vegetation/rocks inside POI footprint and clearance radius.")]
        public bool clearScatterInsidePoiClearance = true;

        [Header("Global Filters")]
        [Tooltip("Never place scatter on these terrainIds.")]
        public List<int> blockedTerrainIds = new List<int>();

        [Tooltip("Do not place vegetation/rocks within this distance to water (in tiles). 0 disables.")]
        [Range(0, 32)] public int globalNoScatterNearWater = 0;

        [Header("Debug")]
        public bool deterministicVariants = true;
    }
}