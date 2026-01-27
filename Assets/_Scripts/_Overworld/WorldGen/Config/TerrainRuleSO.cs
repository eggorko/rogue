using UnityEngine;

namespace Rogue.WorldGen
{
    public enum RangeMode { Any, MinMax }

    [CreateAssetMenu(menuName = "Rogue/WorldGen/Terrain Rule")]
    public sealed class TerrainRuleSO : ScriptableObject
    {
        [Header("Identity")]
        public int terrainId;

        [Header("Hard Eligibility (gate)")]
        public RangeMode heightGate = RangeMode.Any;
        [Range(0f, 1f)] public float minHeight = 0f;
        [Range(0f, 1f)] public float maxHeight = 1f;

        public RangeMode moistureGate = RangeMode.Any;
        [Range(0f, 1f)] public float minMoisture = 0f;
        [Range(0f, 1f)] public float maxMoisture = 1f;

        public RangeMode temperatureGate = RangeMode.Any;
        [Range(0f, 1f)] public float minTemperature = 0f;
        [Range(0f, 1f)] public float maxTemperature = 1f;

        [Header("Soft Preference (score within gate)")]
        [Min(0f)] public float baseWeight = 1f;

        public AnimationCurve heightWeight = AnimationCurve.Linear(0, 1, 1, 1);
        public AnimationCurve moistureWeight = AnimationCurve.Linear(0, 1, 1, 1);
        public AnimationCurve temperatureWeight = AnimationCurve.Linear(0, 1, 1, 1);

        [Header("Output")]
        public TileFlags flags = TileFlags.None;
    }
}
