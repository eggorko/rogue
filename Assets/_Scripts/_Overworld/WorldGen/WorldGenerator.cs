using UnityEngine;

namespace Rogue.WorldGen
{
    public sealed class WorldGenerator
    {
        public WorldMap Generate(WorldGenConfig cfg)
        {
            int w = cfg.width;
            int h = cfg.height;

            var map = new WorldMap(w, h, cfg.keepFieldsOnWorldMap);
            var fields = map.fields ?? new WorldFields(w, h);

            // Seed split (deterministic, pass-safe)
            int seedHeight = HashUtil.Hash(cfg.seed, "height");
            int seedTemp = HashUtil.Hash(cfg.seed, "temp");
            int seedMoist = HashUtil.Hash(cfg.seed, "moist");
            int seedClassify = HashUtil.Hash(cfg.seed, "classify");

            // 1) Height
            NoiseUtil.FillFBm01(fields.heightField, w, h, seedHeight, cfg.heightNoise);
            FieldOps.Normalize01(fields.heightField);
            FieldOps.ApplyContinentFalloff(fields.heightField, w, h, cfg.continentFalloffStrength, cfg.continentFalloffPower);

            if (cfg.heightSmoothIterations > 0)
                FieldOps.Smooth(fields.heightField, w, h, cfg.heightSmoothIterations);

            // 2) Temperature
            // start with latitude gradient
            FieldOps.FillLatitudeGradient(fields.temperatureField, w, h, cfg.poleTemp, cfg.equatorTemp);
            // add temp noise (small)
            NoiseUtil.AddFBmSigned(fields.temperatureField, w, h, seedTemp, cfg.temperatureNoise, amplitude: 0.15f);
            // altitude cooling (land only, but safe to apply everywhere)
            FieldOps.ApplyAltitudeCooling(fields.temperatureField, fields.heightField, cfg.altitudeCooling, cfg.seaLevel);
            FieldOps.Clamp01(fields.temperatureField);

            // 3) Moisture
            NoiseUtil.FillFBm01(fields.moistureField, w, h, seedMoist, cfg.moistureNoise);
            FieldOps.Clamp01(fields.moistureField);

            // water proximity increases moisture
            FieldOps.ApplyWaterProximityMoisture(
                fields.moistureField, fields.heightField, w, h,
                cfg.seaLevel, cfg.waterInfluence, cfg.waterInfluenceRadius
            );
            FieldOps.Clamp01(fields.moistureField);

            // 4) Terrain classification (curves)
            var ruleSet = cfg.terrainRuleSet;
            if (ruleSet == null)
            {
                Debug.LogError("WorldGenConfig: terrainRuleSet is null.");
                return map;
            }

            ruleSet.BakeIfNeeded();
            var rules = ruleSet.GetRuntime();

            TerrainClassifier.Classify(map.tiles, fields, w, h, rules, cfg.seaLevel, seedClassify);

            // If map.fields wasn't assigned (keepFieldsOnWorldMap = false), we can drop fields now.
            if (!cfg.keepFieldsOnWorldMap)
                map.fields = null;

            return map;
        }
    }
}
