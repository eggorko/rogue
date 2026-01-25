using System;

namespace Rogue.WorldGen
{
    [Serializable]
    public sealed class WorldFields
    {
        public readonly int width;
        public readonly int height;

        public float[] heightField;
        public float[] temperatureField;
        public float[] moistureField;

        public WorldFields(int w, int h)
        {
            width = w;
            height = h;

            int n = w * h;
            heightField = new float[n];
            temperatureField = new float[n];
            moistureField = new float[n];
        }

        public int Index(int x, int y) => x + y * width;

        public bool InBounds(int x, int y) => (uint)x < (uint)width && (uint)y < (uint)height;

        public float Get(float[] field, int x, int y) => field[Index(x, y)];
        public void Set(float[] field, int x, int y, float v) => field[Index(x, y)] = v;
    }
}
