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
        public int seed = 12345;

        [Header("Sea")]
        [Range(0f, 1f)] public float seaLevel = 0.45f;

        [Header("Height")]
        public NoiseSettings heightNoise = NoiseSettings.Default;
        [Tooltip("0 disables falloff. 1 is strong continent falloff (edges become ocean).")]
        [Range(0f, 1f)] public float continentFalloffStrength = 0.65f;
        [Tooltip("How round the falloff is. >1 makes stronger edges, <1 makes softer.")]
        [Range(0.25f, 4f)] public float continentFalloffPower = 1.5f;
        [Tooltip("Optional: smooth height a bit (0 = off).")]
        [Range(0, 8)] public int heightSmoothIterations = 1;

        [Header("Temperature")]
        public NoiseSettings temperatureNoise = NoiseSettings.DefaultSmall;
        [Tooltip("Temperature at equator (latitude 0.5).")]
        [Range(0f, 1f)] public float equatorTemp = 0.85f;
        [Tooltip("Temperature at poles (latitude 0 or 1).")]
        [Range(0f, 1f)] public float poleTemp = 0.1f;
        [Tooltip("How much altitude reduces temperature.")]
        [Range(0f, 1f)] public float altitudeCooling = 0.5f;

        [Header("Moisture")]
        public NoiseSettings moistureNoise = NoiseSettings.DefaultSmall;
        [Tooltip("How strongly proximity to ocean increases moisture.")]
        [Range(0f, 2f)] public float waterInfluence = 0.9f;
        [Tooltip("Max distance (in tiles) for water influence. Larger = broader humid regions.")]
        [Range(4, 128)] public int waterInfluenceRadius = 32;

        [Header("Terrain Classification")]
        public TerrainRuleSet terrainRuleSet;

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

        [Tooltip("World-space offset applied before sampling.")]
        public Vector2 offset;

        [Tooltip("Remap: value = value^exponent (1 = unchanged).")]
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
