using UnityEngine;

namespace Rogue.WorldGen
{
    public static class TerrainClassifier
    {
        public static void ClassifyLandOnly(
            WorldTile[] tiles,
            WorldFields fields,
            int w, int h,
            TerrainRuleRuntime[] landRules,
            int seed,
            int seaLevelWaterTerrainId,
            float seaLevel)
        {
            int n = w * h;

            for (int i = 0; i < n; i++)
            {
                // Stage 1 assigned water or ground. Do not overwrite water.
                float height = Mathf.Clamp01(fields.heightField[i]);
                if (height <= seaLevel)
                    continue;

                // Overwrite only "plain" ground (terrainId 0) from stage 1.
                if (tiles[i].terrainId != 0)
                    continue;

                float temp = Mathf.Clamp01(fields.temperatureField[i]);
                float moist = Mathf.Clamp01(fields.moistureField[i]);

                int bestId = tiles[i].terrainId;
                TileFlags bestFlags = (TileFlags)tiles[i].flags;
                float bestScore = float.NegativeInfinity;

                for (int r = 0; r < landRules.Length; r++)
                {
                    if (!landRules[r].IsEligible(height, moist, temp))
                        continue;

                    float s = landRules[r].Score(height, moist, temp);
                    if (s > bestScore)
                    {
                        bestScore = s;
                        bestId = landRules[r].terrainId;
                        bestFlags = landRules[r].flags;
                    }
                }

                if (bestScore == float.NegativeInfinity)
                {
                    // No eligible land rule: keep existing (or set to a default ground id if you prefer)
                    continue;
                }

                tiles[i] = new WorldTile
                {
                    terrainId = bestId,
                    flags = (byte)bestFlags,
                    variant = (byte)(HashUtil.Hash(seed, i) & 0x03),
                    coordinates = tiles[i].coordinates // Preserve coordinates
                };
            }
        }
    }
}
