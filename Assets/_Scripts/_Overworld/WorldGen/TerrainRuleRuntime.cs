using UnityEngine;

namespace Rogue.WorldGen
{
    public readonly struct TerrainRuleRuntime
    {
        public readonly int terrainId;
        public readonly TileFlags flags;

        private readonly RangeMode _hGate, _mGate, _tGate;
        private readonly float _hMin, _hMax, _mMin, _mMax, _tMin, _tMax;

        private readonly float _baseWeight;
        private readonly bool _useLut;
        private readonly int _lutMax;
        private readonly float[] _hLut, _mLut, _tLut;
        private readonly AnimationCurve _hCurve, _mCurve, _tCurve;

        public TerrainRuleRuntime(TerrainRuleSO src, bool useLut, int lutRes)
        {
            terrainId = src.terrainId;
            flags = src.flags;

            _hGate = src.heightGate; _hMin = src.minHeight; _hMax = src.maxHeight;
            _mGate = src.moistureGate; _mMin = src.minMoisture; _mMax = src.maxMoisture;
            _tGate = src.temperatureGate; _tMin = src.minTemperature; _tMax = src.maxTemperature;

            _baseWeight = src.baseWeight;

            _useLut = useLut;
            _hCurve = src.heightWeight;
            _mCurve = src.moistureWeight;
            _tCurve = src.temperatureWeight;

            if (_useLut)
            {
                int n = Mathf.Clamp(lutRes, 32, 512);
                _lutMax = n - 1;
                _hLut = Bake(_hCurve, n);
                _mLut = Bake(_mCurve, n);
                _tLut = Bake(_tCurve, n);
            }
            else
            {
                _lutMax = 0;
                _hLut = null; _mLut = null; _tLut = null;
            }
        }

        private static float[] Bake(AnimationCurve c, int n)
        {
            var arr = new float[n];
            for (int i = 0; i < n; i++)
            {
                float x = (float)i / (n - 1);
                arr[i] = Mathf.Max(0f, c.Evaluate(x));
            }
            return arr;
        }

        public bool IsEligible(float h, float m, float t)
        {
            if (_hGate == RangeMode.MinMax && (h < _hMin || h > _hMax)) return false;
            if (_mGate == RangeMode.MinMax && (m < _mMin || m > _mMax)) return false;
            if (_tGate == RangeMode.MinMax && (t < _tMin || t > _tMax)) return false;
            return true;
        }

        public float Score(float h, float m, float t)
        {
            float hw = Eval(_hLut, _hCurve, h);
            float mw = Eval(_mLut, _mCurve, m);
            float tw = Eval(_tLut, _tCurve, t);
            return _baseWeight * hw * mw * tw;
        }

        private float Eval(float[] lut, AnimationCurve curve, float x)
        {
            x = Mathf.Clamp01(x);
            if (!_useLut)
                return Mathf.Max(0f, curve.Evaluate(x));
            int idx = Mathf.Clamp(Mathf.RoundToInt(x * _lutMax), 0, _lutMax);
            return lut[idx];
        }
    }
}
