namespace Rogue.WorldGen
{
    public static class HashUtil
    {
        // Simple integer hash suitable for deterministic seeds
        public static int Hash(int seed, int v)
        {
            unchecked
            {
                int x = seed;
                x ^= v + (int)0x9e3779b9 + (x << 6) + (x >> 2);
                x *= (int)0x85ebca6b;
                x ^= x >> 13;
                x *= (int)0xc2b2ae35;
                x ^= x >> 16;
                return x;
            }
        }

        public static int Hash(int seed, string s)
        {
            unchecked
            {
                int h = 23;
                for (int i = 0; i < s.Length; i++)
                    h = (h * 31) + s[i];
                return Hash(seed, h);
            }
        }
    }
}
