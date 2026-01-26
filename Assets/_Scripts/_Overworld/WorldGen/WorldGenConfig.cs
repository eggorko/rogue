using System;
using UnityEngine;

namespace Rogue.WorldGen
{
    [CreateAssetMenu(menuName = "Rogue/WorldGen/World Gen Config")]
    public sealed class WorldGenConfig : ScriptableObject
    {
        [Header("Map Size")]
        [Min(8)] public int width = 256;
        [Min(8)] public int height = 256;

        [Header("Seed")]
        public bool useRandomSeed = false;
        public int seed = 12345;

        [Header("Stage 1: Landmass (Height Only)")]
        [Range(0f, 1f)] public float seaLevel = 0.45f;

        public NoiseSettings heightNoise = NoiseSettings.Default;

        [Tooltip("0 disables falloff. 1 is strong continent falloff (edges become ocean).")]
        [Range(0f, 1f)] public float continentFalloffStrength = 0.65f;

        [Tooltip("How round the falloff is. >1 stronger edges, <1 softer.")]
        [Range(0.25f, 4f)] public float continentFalloffPower = 1.5f;

        [Range(0, 8)] public int heightSmoothIterations = 1;

        [Header("Stage 1: Structural Terrain IDs")]
        public int waterTerrainId = 0;
        public int groundTerrainId = 1;

        [Header("Stage 2: Climate Layers (Used for Land Rules)")]
        public NoiseSettings temperatureNoise = NoiseSettings.DefaultSmall;
        [Range(0f, 1f)] public float equatorTemp = 0.85f;
        [Range(0f, 1f)] public float poleTemp = 0.08f;
        [Range(0f, 1f)] public float altitudeCooling = 0.45f;

        [Tooltip("Temperature noise amplitude added after latitude gradient.")]
        [Range(0f, 0.25f)] public float temperatureNoiseAmplitude = 0.10f;

        public NoiseSettings moistureNoise = NoiseSettings.DefaultSmall;

        [Tooltip("How strongly proximity to ocean increases moisture.")]
        [Range(0f, 2f)] public float waterInfluence = 0.9f;

        [Tooltip("Max distance (in tiles) for water influence.")]
        [Range(4, 128)] public int waterInfluenceRadius = 32;

        [Header("Stage 2: Land Terrain Rules (biomes/land types)")]
        public TerrainRuleSetSO landRuleSet;

        [Header("Debug")]
        public bool keepFieldsOnWorldMap = true;
    }

    [Serializable]
    public struct NoiseSettings
    {
        [Min(0.0001f)] public float frequency;
        [Range(1, 8)] public int octaves;
        [Range(0.1f, 1f)] public float persistence;
        [Range(1.5f, 3.5f)] public float lacunarity;
        public Vector2 offset;
        [Range(0.25f, 4f)] public float exponent;

        public static NoiseSettings Default => new NoiseSettings
        {
            frequency = 0.008f,
            octaves = 5,
            persistence = 0.5f,
            lacunarity = 2.0f,
            offset = Vector2.zero,
            exponent = 1.0f
        };

        public static NoiseSettings DefaultSmall => new NoiseSettings
        {
            frequency = 0.012f,
            octaves = 3,
            persistence = 0.55f,
            lacunarity = 2.0f,
            offset = Vector2.zero,
            exponent = 1.0f
        };
    }
}
