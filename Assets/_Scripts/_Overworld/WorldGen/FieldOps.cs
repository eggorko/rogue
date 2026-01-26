using System;
using System.Collections.Generic;
using UnityEngine;

namespace Rogue.WorldGen
{
    public static class FieldOps
    {
        public static void Normalize01(float[] f)
        {
            float min = float.PositiveInfinity;
            float max = float.NegativeInfinity;

            for (int i = 0; i < f.Length; i++)
            {
                float v = f[i];
                if (v < min) min = v;
                if (v > max) max = v;
            }

            float range = max - min;
            if (range <= 1e-6f)
            {
                for (int i = 0; i < f.Length; i++) f[i] = 0.5f;
                return;
            }

            float inv = 1f / range;
            for (int i = 0; i < f.Length; i++)
                f[i] = Mathf.Clamp01((f[i] - min) * inv);
        }

        public static void Clamp01(float[] f)
        {
            for (int i = 0; i < f.Length; i++)
                f[i] = Mathf.Clamp01(f[i]);
        }

        public static void ApplyContinentFalloff(float[] height, int w, int h, float strength, float power)
        {
            if (strength <= 0f) return;

            float cx = (w - 1) * 0.5f;
            float cy = (h - 1) * 0.5f;
            float invMax = 1f / Mathf.Sqrt(cx * cx + cy * cy);

            for (int y = 0; y < h; y++)
            {
                int row = y * w;
                float dy = (y - cy);
                for (int x = 0; x < w; x++)
                {
                    float dx = (x - cx);
                    float d = Mathf.Sqrt(dx * dx + dy * dy) * invMax;
                    float fall = Mathf.Pow(Mathf.Clamp01(d), power);
                    float mult = Mathf.Lerp(1f, 0f, fall * strength);
                    height[row + x] = Mathf.Clamp01(height[row + x] * mult);
                }
            }
        }

        public static void Smooth(float[] f, int w, int h, int iterations)
        {
            if (iterations <= 0) return;

            var tmp = new float[f.Length];

            for (int it = 0; it < iterations; it++)
            {
                Array.Copy(f, tmp, f.Length);

                for (int y = 0; y < h; y++)
                {
                    int row = y * w;
                    for (int x = 0; x < w; x++)
                    {
                        float sum = 0f;
                        int count = 0;

                        for (int oy = -1; oy <= 1; oy++)
                        {
                            int yy = y + oy;
                            if ((uint)yy >= (uint)h) continue;

                            int r2 = yy * w;
                            for (int ox = -1; ox <= 1; ox++)
                            {
                                int xx = x + ox;
                                if ((uint)xx >= (uint)w) continue;

                                sum += tmp[r2 + xx];
                                count++;
                            }
                        }

                        f[row + x] = sum / Mathf.Max(1, count);
                    }
                }
            }
        }

        public static void FillLatitudeGradient(float[] temp, int w, int h, float pole, float equator)
        {
            for (int y = 0; y < h; y++)
            {
                float lat = (float)y / (h - 1);
                float distToEquator = Mathf.Abs(lat - 0.5f) * 2f; // 0 equator, 1 poles
                float t = Mathf.Lerp(equator, pole, distToEquator);

                int row = y * w;
                for (int x = 0; x < w; x++)
                    temp[row + x] = t;
            }
        }

        public static void ApplyAltitudeCooling(float[] temp, float[] height, float coolingStrength, float seaLevel)
        {
            if (coolingStrength <= 0f) return;

            float denom = Mathf.Max(0.0001f, (1f - seaLevel));
            for (int i = 0; i < temp.Length; i++)
            {
                float above = Mathf.Clamp01((height[i] - seaLevel) / denom);
                temp[i] = temp[i] - (above * coolingStrength);
            }
        }

        /// <summary>
        /// Computes 4-neighborhood distance-to-water for every cell.
        /// waterMask[i] == true means seed distance 0.
        /// Unreachable cells get int.MaxValue (should not occur if any water exists).
        /// </summary>
        public static int[] ComputeDistanceToWater(bool[] waterMask, int w, int h, int maxDistance)
        {
            int n = w * h;
            var dist = new int[n];
            for (int i = 0; i < n; i++) dist[i] = int.MaxValue;

            var q = new Queue<int>(capacity: Mathf.Min(n, 4096));

            for (int i = 0; i < n; i++)
            {
                if (!waterMask[i]) continue;
                dist[i] = 0;
                q.Enqueue(i);
            }

            while (q.Count > 0)
            {
                int idx = q.Dequeue();
                int d = dist[idx];
                if (d >= maxDistance) continue;

                int x = idx % w;
                int y = idx / w;

                TryVisit(x - 1, y, d + 1);
                TryVisit(x + 1, y, d + 1);
                TryVisit(x, y - 1, d + 1);
                TryVisit(x, y + 1, d + 1);
            }

            return dist;

            void TryVisit(int nx, int ny, int nd)
            {
                if ((uint)nx >= (uint)w || (uint)ny >= (uint)h) return;

                int ni = nx + ny * w;
                if (nd < dist[ni])
                {
                    dist[ni] = nd;
                    q.Enqueue(ni);
                }
            }
        }

        public static void ApplyWaterProximityMoisture(
            float[] moisture,
            int[] distToWater,
            int radius,
            float influence)
        {
            if (influence <= 0f || radius <= 0) return;

            int n = moisture.Length;
            for (int i = 0; i < n; i++)
            {
                int d = distToWater[i];
                if (d == int.MaxValue || d > radius) continue;

                float t = 1f - (d / (float)radius); // 1 near water -> 0 far
                t = t * t * (3f - 2f * t);          // smoothstep
                moisture[i] = Mathf.Clamp01(moisture[i] + t * influence);
            }
        }
    }
}
