using System;
using UnityEngine;

namespace Rogue.WorldGen
{
    public sealed class WorldMapGenerator
    {
        public WorldMap Generate(WorldGenConfig cfg)
        {
            int w = cfg.width;
            int h = cfg.height;

            var map = new WorldMap(w, h, cfg.keepFieldsOnWorldMap);
            map.waterTerrainId = cfg.waterTerrainId;
            map.groundTerrainId = cfg.groundTerrainId;
            var fields = map.fields ?? new WorldFields(w, h);

            Vector2 offset = OffsetUtil.GetCenterOffset(new Vector2(w, h));
            int offsetX = (int)offset.x;
            int offsetY = (int)offset.y;

            int actualSeed = cfg.useRandomSeed ? UnityEngine.Random.Range(int.MinValue, int.MaxValue) : cfg.seed;

            int seedHeight = HashUtil.Hash(actualSeed, "height");
            int seedTemp = HashUtil.Hash(actualSeed, "temp");
            int seedMoist = HashUtil.Hash(actualSeed, "moist");
            int seedClassify = HashUtil.Hash(actualSeed, "classify");

            // =========================
            // Stage 1: Landmass (Height)
            // =========================
            GenerateLandmass(cfg, fields, map.tiles, w, h, offsetX, offsetY, seedHeight, out bool[] waterMask, out int[] distToWater);

            // Snapshot landmass (water + ground only) before rules overwrite tiles; used for base-ground layer.
            Array.Copy(map.tiles, map.landmassTiles, map.tiles.Length);

            // ===================================
            // Stage 2: Climate + Land Assignment
            // ===================================
            GenerateClimate(cfg, fields, w, h, seedTemp, seedMoist, distToWater);

            AssignLandTerrains(cfg, fields, map.tiles, w, h, offsetX, offsetY, seedClassify);

            if (!cfg.keepFieldsOnWorldMap)
                map.fields = null;

            return map;
        }

        private static void GenerateLandmass(
            WorldGenConfig cfg,
            WorldFields fields,
            WorldTile[] tiles,
            int w, int h,
            int offsetX, int offsetY,
            int seedHeight,
            out bool[] waterMask,
            out int[] distToWater)
        {
            // Height noise
            NoiseUtil.FillFBm01(fields.heightField, w, h, seedHeight, cfg.heightNoise);
            FieldOps.Normalize01(fields.heightField);
            FieldOps.ApplyContinentFalloff(fields.heightField, w, h, cfg.continentFalloffStrength, cfg.continentFalloffPower);

            if (cfg.heightSmoothIterations > 0)
                FieldOps.Smooth(fields.heightField, w, h, cfg.heightSmoothIterations);

            // Water mask + initial structural terrainId assignment (water or ground only)
            int n = w * h;
            waterMask = new bool[n];

            for (int i = 0; i < n; i++)
            {
                int x = i % w;
                int y = i / w;
                float height = fields.heightField[i];
                bool isWater = height <= cfg.seaLevel;
                waterMask[i] = isWater;

                tiles[i] = new WorldTile
                {
                    terrainId = isWater ? cfg.waterTerrainId : cfg.groundTerrainId,
                    flags = (byte)(isWater ? TileFlags.Water : TileFlags.None),
                    variant = 0,
                    coordinates = new Vector3Int(x + offsetX, y + offsetY, 0)
                };
            }

            distToWater = FieldOps.ComputeDistanceToWater(waterMask, w, h, cfg.waterInfluenceRadius);
        }

        private static void GenerateClimate(
            WorldGenConfig cfg,
            WorldFields fields,
            int w, int h,
            int seedTemp,
            int seedMoist,
            int[] distToWater)
        {
            // Temperature: latitude gradient + noise + altitude cooling
            FieldOps.FillLatitudeGradient(fields.temperatureField, w, h, cfg.poleTemp, cfg.equatorTemp);

            NoiseUtil.AddFBmSigned(
                fields.temperatureField,
                w, h,
                seedTemp,
                cfg.temperatureNoise,
                amplitude: cfg.temperatureNoiseAmplitude
            );

            FieldOps.ApplyAltitudeCooling(fields.temperatureField, fields.heightField, cfg.altitudeCooling, cfg.seaLevel);
            FieldOps.Clamp01(fields.temperatureField);

            // Moisture: noise + proximity-to-water
            NoiseUtil.FillFBm01(fields.moistureField, w, h, seedMoist, cfg.moistureNoise);
            FieldOps.Clamp01(fields.moistureField);

            FieldOps.ApplyWaterProximityMoisture(fields.moistureField, distToWater, cfg.waterInfluenceRadius, cfg.waterInfluence);
            FieldOps.Clamp01(fields.moistureField);
        }

        private static void AssignLandTerrains(
            WorldGenConfig cfg,
            WorldFields fields,
            WorldTile[] tiles,
            int w, int h,
            int offsetX, int offsetY,
            int seedClassify)
        {
            if (cfg.landRuleSet == null)
            {
                Debug.LogError("WorldGenConfig: landRuleSet is null.");
                return;
            }

            cfg.landRuleSet.Bake();
            var landRules = cfg.landRuleSet.GetRuntime();

            // Only overwrite ground; never water.
            int n = w * h;
            for (int i = 0; i < n; i++)
            {
                if (tiles[i].terrainId != cfg.groundTerrainId)
                    continue; // keep water (and any other structural ids)

                float height = Mathf.Clamp01(fields.heightField[i]);
                if (height <= cfg.seaLevel)
                    continue;

                float temp = Mathf.Clamp01(fields.temperatureField[i]);
                float moist = Mathf.Clamp01(fields.moistureField[i]);

                int bestId = cfg.groundTerrainId;
                TileFlags bestFlags = TileFlags.None;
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
                    continue;

                // Preserve coordinates when updating tile
                Vector3Int coords = tiles[i].coordinates;
                tiles[i] = new WorldTile
                {
                    terrainId = bestId,
                    flags = (byte)bestFlags,
                    variant = (byte)(HashUtil.Hash(seedClassify, i) & 0x03),
                    coordinates = coords
                };
            }
        }
    }
}
