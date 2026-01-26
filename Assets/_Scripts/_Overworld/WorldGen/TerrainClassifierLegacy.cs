using UnityEngine;

namespace Rogue.WorldGen
{
    public static class TerrainClassifierLegacy
    {
        public static void Classify(
            WorldTile[] tiles,
            WorldFields fields,
            int w, int h,
            TerrainRuleRuntime[] rules,
            float seaLevel,
            int seed)
        {
            int n = w * h;

            for (int i = 0; i < n; i++)
            {
                float height = Mathf.Clamp01(fields.heightField[i]);
                float temp = Mathf.Clamp01(fields.temperatureField[i]);
                float moist = Mathf.Clamp01(fields.moistureField[i]);

                int bestId = 0;
                float bestScore = -999f;
                TileFlags bestFlags = TileFlags.None;

                for (int r = 0; r < rules.Length; r++)
                {
                    float s = rules[r].Score(height, moist, temp);
                    if (s > bestScore)
                    {
                        bestScore = s;
                        bestId = rules[r].terrainId;
                        bestFlags = rules[r].flags;
                    }
                }

                // Ensure water flag for below sea level, even if rules forgot it.
                if (height <= seaLevel)
                    bestFlags |= TileFlags.Water;

                // Deterministic variant (0..3)
                byte variant = (byte)(HashUtil.Hash(seed, i) & 0x03);

                tiles[i] = new WorldTile
                {
                    terrainId = bestId,
                    flags = (byte)bestFlags,
                    variant = variant,
                    coordinates = tiles[i].coordinates // Preserve coordinates
                };
            }
        }
    }
}
