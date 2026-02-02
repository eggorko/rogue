using System.Collections.Generic;
using UnityEngine;

namespace Rogue.WorldGen
{
    public sealed class FeatureMapGenerator
    {
        public FeaturesMap Generate(WorldMap map, FeatureGenConfig cfg)
        {
            if (map == null) { Debug.LogError("Stage3Generator: map is null"); return null; }
            if (cfg == null) { Debug.LogError("Stage3Generator: cfg is null"); return null; }

            int w = map.width;
            int h = map.height;
            int n = w * h;

            var result = new FeaturesMap(n);

            int seedBase = cfg.useRandomSeedSalt
                ? HashUtil.Hash(HashUtil.Hash(12345, "stage3"), Random.Range(int.MinValue, int.MaxValue))
                : HashUtil.Hash(HashUtil.Hash(12345, "stage3"), cfg.seedSalt);
            // If you want Stage 3 tied to world seed, pass it from your WorldGenConfig when you wire it.
            // For now, we derive from salt only; you can change to Hash(worldSeed, cfg.seedSalt).

            int seedPoi = HashUtil.Hash(seedBase, "poi");
            int seedRocks = HashUtil.Hash(seedBase, "rocks");
            int seedVeg = HashUtil.Hash(seedBase, "veg");

            // Optional: compute distance-to-water from stage 1 if you kept it. If not, we can infer using flags.
            // For stage 3, we use a cheap inference: "water if tile has Water flag".
            bool[] waterMask = BuildWaterMask(map);
            int maxDist = Mathf.Max(cfg.globalNoScatterNearWater, 32);
            int[] distToWater = FieldOps.ComputeDistanceToWater(waterMask, w, h, maxDist);

            if (cfg.placePoisFirst)
            {
                PlacePois(map, cfg, result, seedPoi, distToWater);
                PlaceScatter(map, cfg, result, cfg.rocksSet, FeatureLayer.Rocks, seedRocks, distToWater);
                PlaceScatter(map, cfg, result, cfg.vegetationSet, FeatureLayer.Vegetation, seedVeg, distToWater);
            }
            else
            {
                PlaceScatter(map, cfg, result, cfg.rocksSet, FeatureLayer.Rocks, seedRocks, distToWater);
                PlaceScatter(map, cfg, result, cfg.vegetationSet, FeatureLayer.Vegetation, seedVeg, distToWater);
                PlacePois(map, cfg, result, seedPoi, distToWater);
            }

            return result;
        }

        private static bool[] BuildWaterMask(WorldMap map)
        {
            int n = map.tiles.Length;
            var mask = new bool[n];
            for (int i = 0; i < n; i++)
                mask[i] = (((TileFlags)map.tiles[i].flags) & TileFlags.Water) != 0;
            return mask;
        }

        private static void PlacePois(WorldMap map, FeatureGenConfig cfg, FeaturesMap result, int seedPoi, int[] distToWater)
        {
            if (cfg.poiSet == null || cfg.poiSet.pois == null || cfg.poiSet.pois.Count == 0)
                return;

            int w = map.width;
            int h = map.height;
            Vector2 offset = OffsetUtil.GetCenterOffset(new Vector2(w, h));
            int offsetX = (int)offset.x;
            int offsetY = (int)offset.y;

            foreach (var def in cfg.poiSet.pois)
            {
                if (def == null || def.targetCount <= 0) continue;

                int placed = 0;
                int attempts = 0;
                int maxAttempts = def.targetCount * 200; // conservative; tune later

                while (placed < def.targetCount && attempts < maxAttempts)
                {
                    attempts++;

                    // Deterministic candidate selection (x,y in grid space)
                    int candidateSeed = HashUtil.Hash(seedPoi, HashUtil.Hash(def.poiId.GetHashCode(), attempts));
                    int x = Mathf.Abs(HashUtil.Hash(candidateSeed, 11)) % Mathf.Max(1, (w - def.width));
                    int y = Mathf.Abs(HashUtil.Hash(candidateSeed, 22)) % Mathf.Max(1, (h - def.height));

            
                    if (!FootprintFits(map, cfg, result, def, x, y))
                        continue;

                    if (!RespectsPoiMinDistance(result.pois, def, x + offsetX, y + offsetY))
                        continue;

                    // Weight by climate fields if available
                    float weight = ComputePoiWeight(map, def, x, y);
                    float roll = Hash01(candidateSeed, 33);
                    if (roll > Mathf.Clamp01(weight))
                        continue;

                    // Place (position in world space, same as scatter)
                    var inst = new POIData
                    {
                        poiId = def.poiId,
                        position = new Vector2Int(x + offsetX, y + offsetY),
                        size = new Vector2Int(def.width, def.height),
                        localSeed = HashUtil.Hash(candidateSeed, "local"),
                        tile = def.tileVisual
                    };
                    int poiIndex = result.pois.Count;
                    result.pois.Add(inst);

                    // Map every tile in the footprint to this POI so any occupied tile returns the same PoiInstance
                    for (int fy = y; fy < y + def.height; fy++)
                    {
                        int row = fy * w;
                        for (int fx = x; fx < x + def.width; fx++)
                            result.poiIndexByCell[row + fx] = poiIndex;
                    }

                    ReservePoiArea(map, result, def, x, y, cfg.clearScatterInsidePoiClearance);

                    placed++;
                }
            }
        }

        private static float ComputePoiWeight(WorldMap map, POIDefenition def, int x, int y)
        {
            if (map.fields == null) return 1f; // if you dropped fields, don't weight
            int w = map.width;
            int idx = x + y * w;

            float t = Mathf.Clamp01(map.fields.temperatureField[idx]);
            float m = Mathf.Clamp01(map.fields.moistureField[idx]);

            float tw = Mathf.Max(0f, def.tempWeight.Evaluate(t));
            float mw = Mathf.Max(0f, def.moistWeight.Evaluate(m));

            // Normalize-ish to 0..1 by clamping.
            return Mathf.Clamp01(def.baseWeight * tw * mw);
        }

        private static bool FootprintFits(WorldMap map, FeatureGenConfig cfg, FeaturesMap result, POIDefenition def, int x0, int y0)
        {
            int w = map.width;
            int h = map.height;

            // Bounds
            if (x0 < 0 || y0 < 0 || x0 + def.width > w || y0 + def.height > h)
                return false;

            // Footprint check: terrain eligibility + not reserved
            for (int y = y0; y < y0 + def.height; y++)
            {
                int row = y * w;
                for (int x = x0; x < x0 + def.width; x++)
                {
                    int i = row + x;

                    if (result.reservedMask[i])
                        return false;

                    int terrainId = map.tiles[i].terrainId;
                    if (!def.AllowsTerrain(terrainId))
                        return false;

                    // Optional global blocked terrains (e.g., water/coast)
                    if (cfg.blockedTerrainIds != null && cfg.blockedTerrainIds.Contains(terrainId))
                        return false;

                    // Prevent placing on water by default if your terrainId list is empty but flags say water
                    if ((((TileFlags)map.tiles[i].flags) & TileFlags.Water) != 0)
                        return false;
                }
            }

            return true;
        }

        private static bool RespectsPoiMinDistance(List<POIData> existing, POIDefenition def, int x, int y)
        {
            if (def.minDistance <= 0) return true;

            var p = new Vector2Int(x, y);
            int minD2 = def.minDistance * def.minDistance;

            for (int i = 0; i < existing.Count; i++)
            {
                if (existing[i].poiId != def.poiId) continue;

                Vector2Int q = existing[i].position;
                int dx = p.x - q.x;
                int dy = p.y - q.y;
                int d2 = dx * dx + dy * dy;
                if (d2 < minD2)
                    return false;
            }

            return true;
        }

        private static void ReservePoiArea(WorldMap map, FeaturesMap result, POIDefenition def, int x0, int y0, bool includeClearance)
        {
            int w = map.width;
            int h = map.height;

            int minX = x0;
            int minY = y0;
            int maxX = x0 + def.width - 1;
            int maxY = y0 + def.height - 1;

            int clearance = includeClearance ? def.clearanceRadius : 0;

            int rx0 = Mathf.Max(0, minX - clearance);
            int ry0 = Mathf.Max(0, minY - clearance);
            int rx1 = Mathf.Min(w - 1, maxX + clearance);
            int ry1 = Mathf.Min(h - 1, maxY + clearance);

            for (int y = ry0; y <= ry1; y++)
            {
                int row = y * w;
                for (int x = rx0; x <= rx1; x++)
                {
                    int i = row + x;
                    result.reservedMask[i] = true;
                }
            }
        }

        private static void PlaceScatter(
            WorldMap map,
            FeatureGenConfig cfg,
            FeaturesMap result,
            FeatureSet set,
            FeatureLayer layer,
            int seedLayer,
            int[] distToWater)
        {
            if (set == null || set.features == null || set.features.Count == 0)
                return;

            int w = map.width;
            int h = map.height;
            Vector2 offset = OffsetUtil.GetCenterOffset(new Vector2(w, h));
            int offsetX = (int)offset.x;
            int offsetY = (int)offset.y;

            // Track placements per layer for spacing
            var occupied = new bool[w * h];

            var placements = new List<FeatureData>(capacity: (w * h) / 8);

            foreach (var def in set.features)
            {
                if (def == null) continue;

                int seedFeature = HashUtil.Hash(seedLayer, def.featureId);

                for (int y = 0; y < h; y++)
                {
                    int row = y * w;
                    for (int x = 0; x < w; x++)
                    {
                        int i = row + x;

                        // Global reserved mask (POIs)
                        if (result.reservedMask[i]) continue;

                        // Global blocked terrain ids
                        int terrainId = map.tiles[i].terrainId;
                        if (cfg.blockedTerrainIds != null && cfg.blockedTerrainIds.Contains(terrainId))
                            continue;

                        // Never place on water by default
                        if ((((TileFlags)map.tiles[i].flags) & TileFlags.Water) != 0)
                            continue;

                        // Optional global no-scatter near water
                        if (cfg.globalNoScatterNearWater > 0 && distToWater[i] <= cfg.globalNoScatterNearWater)
                            continue;

                        // Feature terrain filter
                        if (!def.AllowsTerrain(terrainId)) continue;

                        // Climate range constraints
                        if (map.fields != null)
                        {
                            float t = Mathf.Clamp01(map.fields.temperatureField[i]);
                            float m = Mathf.Clamp01(map.fields.moistureField[i]);

                            if (def.useTempRange && (t < def.minTemp || t > def.maxTemp)) continue;
                            if (def.useMoistRange && (m < def.minMoist || m > def.maxMoist)) continue;
                        }

                        // Spacing check
                        if (def.minSpacing > 0 && HasNeighborOccupied(occupied, w, h, x, y, def.minSpacing))
                            continue;

                        // Compute chance
                        float chance = def.baseChance;

                        if (map.fields != null)
                        {
                            float height01 = Mathf.Clamp01(map.fields.heightField[i]);
                            float temp01 = Mathf.Clamp01(map.fields.temperatureField[i]);
                            float moist01 = Mathf.Clamp01(map.fields.moistureField[i]);

                            chance *= Mathf.Max(0f, def.heightDensity.Evaluate(height01));
                            chance *= Mathf.Max(0f, def.tempDensity.Evaluate(temp01));
                            chance *= Mathf.Max(0f, def.moistDensity.Evaluate(moist01));
                        }

                        if (def.useNearWater)
                        {
                            float dn = Mathf.Clamp01(distToWater[i] / (float)Mathf.Max(1, def.nearWaterNormalizeDistance));
                            chance *= Mathf.Max(0f, def.nearWaterMultiplier.Evaluate(dn));
                        }

                        chance = Mathf.Clamp01(chance);
                        if (chance <= 0f) continue;

                        // Deterministic roll
                        float roll = Hash01(seedFeature, i);
                        if (roll > chance) continue;

                        // Place
                        var tile = def.PickTile(seedFeature, i);
                        if (tile == null) continue;

                        placements.Add(new FeatureData
                        {
                            x = x + offsetX,
                            y = y + offsetY,
                            layer = layer,
                            featureId = def.featureId,
                            tile = tile
                        });

                        occupied[i] = true;
                    }
                }
            }

            // Commit to result
            if (layer == FeatureLayer.Vegetation)
                result.vegetation = placements.ToArray();
            else if (layer == FeatureLayer.Rocks)
                result.rocks = placements.ToArray();
        }

        private static bool HasNeighborOccupied(bool[] occ, int w, int h, int x, int y, int r)
        {
            for (int dy = -r; dy <= r; dy++)
            {
                int yy = y + dy;
                if ((uint)yy >= (uint)h) continue;

                int row = yy * w;
                for (int dx = -r; dx <= r; dx++)
                {
                    int xx = x + dx;
                    if ((uint)xx >= (uint)w) continue;
                    if (dx == 0 && dy == 0) continue;

                    // Manhattan spacing (tighter and faster than Euclidean here)
                    if (Mathf.Abs(dx) + Mathf.Abs(dy) > r) continue;

                    if (occ[row + xx])
                        return true;
                }
            }
            return false;
        }

        private static float Hash01(int seed, int v)
        {
            int h = HashUtil.Hash(seed, v);
            // Convert to [0..1)
            uint u = (uint)h;
            return (u & 0x00FFFFFF) / (float)0x01000000;
        }
    }
}