using UnityEngine;

namespace Rogue.WorldGen
{
    public static class NoiseUtil
    {
        // Fills [0..1] fBm
        public static void FillFBm01(float[] dst, int w, int h, int seed, NoiseSettings ns)
        {
            Vector2 baseOff = ns.offset + SeedOffset(seed);
            float freq = ns.frequency;

            int n = w * h;
            for (int i = 0; i < n; i++) dst[i] = 0f;

            float amp = 1f;
            float ampSum = 0f;
            float f = freq;

            for (int o = 0; o < ns.octaves; o++)
            {
                for (int y = 0; y < h; y++)
                {
                    float yy = (y + baseOff.y) * f;
                    int row = y * w;
                    for (int x = 0; x < w; x++)
                    {
                        float xx = (x + baseOff.x) * f;
                        float p = Mathf.PerlinNoise(xx, yy); // 0..1
                        dst[row + x] += p * amp;
                    }
                }

                ampSum += amp;
                amp *= ns.persistence;
                f *= ns.lacunarity;
            }

            float inv = ampSum > 0f ? 1f / ampSum : 1f;

            for (int i = 0; i < n; i++)
            {
                float v = dst[i] * inv; // 0..1
                if (ns.exponent != 1f) v = Mathf.Pow(Mathf.Clamp01(v), ns.exponent);
                dst[i] = Mathf.Clamp01(v);
            }
        }

        // Adds signed fBm noise in [-amplitude..+amplitude]
        public static void AddFBmSigned(float[] dst, int w, int h, int seed, NoiseSettings ns, float amplitude)
        {
            Vector2 baseOff = ns.offset + SeedOffset(seed);
            float freq = ns.frequency;

            float amp = 1f;
            float ampSum = 0f;
            float f = freq;

            // accumulate to a temp scalar then apply; avoid allocations by doing octave sum directly into dst
            // but we must preserve dst base, so compute a signed noise and add.
            for (int o = 0; o < ns.octaves; o++)
            {
                for (int y = 0; y < h; y++)
                {
                    float yy = (y + baseOff.y) * f;
                    int row = y * w;
                    for (int x = 0; x < w; x++)
                    {
                        float xx = (x + baseOff.x) * f;
                        float p = Mathf.PerlinNoise(xx, yy);      // 0..1
                        float s = (p * 2f) - 1f;                  // -1..1
                        dst[row + x] += s * amp * amplitude;      // accumulate
                    }
                }

                ampSum += amp;
                amp *= ns.persistence;
                f *= ns.lacunarity;
            }

            // optional exponent for “shape”; apply lightly
            if (ns.exponent != 1f)
            {
                int n = w * h;
                for (int i = 0; i < n; i++)
                {
                    float v = dst[i];
                    float sign = Mathf.Sign(v);
                    float abs = Mathf.Abs(v);
                    abs = Mathf.Pow(Mathf.Clamp01(abs), ns.exponent);
                    dst[i] = sign * abs;
                }
            }
        }

        private static Vector2 SeedOffset(int seed)
        {
            // large-ish offsets to decorrelate streams
            int a = HashUtil.Hash(seed, 101);
            int b = HashUtil.Hash(seed, 202);
            float ox = (a & 0xFFFF) * 0.01f;
            float oy = (b & 0xFFFF) * 0.01f;
            return new Vector2(ox, oy);
        }
    }
}
