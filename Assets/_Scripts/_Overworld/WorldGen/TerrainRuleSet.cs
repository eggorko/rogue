using System;
using System.Collections.Generic;
using UnityEngine;

namespace Rogue.WorldGen
{
    [CreateAssetMenu(menuName = "Rogue/WorldGen/Terrain Rule Set")]
    public sealed class TerrainRuleSet : ScriptableObject
    {
        public List<TerrainRule> rules = new List<TerrainRule>();

        [Tooltip("Bakes curves into LUTs (recommended).")]
        public bool bakeCurves = true;

        [Range(32, 512)]
        public int lutResolution = 256;

        private bool _baked;
        private TerrainRuleRuntimeLegacy[] _runtime;

        public TerrainRuleRuntimeLegacy[] GetRuntime()
        {
            if (_runtime == null || !_baked)
                BakeIfNeeded();
            return _runtime;
        }

        public void BakeIfNeeded()
        {
            if (rules == null) rules = new List<TerrainRule>();

            _runtime = new TerrainRuleRuntimeLegacy[rules.Count];
            for (int i = 0; i < rules.Count; i++)
                _runtime[i] = new TerrainRuleRuntimeLegacy(rules[i], bakeCurves, lutResolution);

            _baked = true;
        }
    }

    [Serializable]
    public sealed class TerrainRule
    {
        public int terrainId;

        [Header("Scoring")]
        public float baseWeight = 1f;

        public AnimationCurve heightWeight = AnimationCurve.Linear(0, 1, 1, 1);
        public AnimationCurve moistureWeight = AnimationCurve.Linear(0, 1, 1, 1);
        public AnimationCurve temperatureWeight = AnimationCurve.Linear(0, 1, 1, 1);

        [Header("Flags to apply on chosen tile")]
        public TileFlags flags = TileFlags.None;

        [Header("Optional hard constraints (0..1 normalized)")]
        public bool useConstraints = false;
        [Range(0, 1)] public float minHeight = 0f;
        [Range(0, 1)] public float maxHeight = 1f;
    }

    public readonly struct TerrainRuleRuntimeLegacy
    {
        public readonly int terrainId;
        public readonly float baseWeight;
        public readonly TileFlags flags;
        public readonly bool useConstraints;
        public readonly float minHeight;
        public readonly float maxHeight;

        private readonly bool _useLut;
        private readonly float[] _hLut;
        private readonly float[] _mLut;
        private readonly float[] _tLut;
        private readonly AnimationCurve _hCurve;
        private readonly AnimationCurve _mCurve;
        private readonly AnimationCurve _tCurve;

        private readonly int _lutMax;

        public TerrainRuleRuntimeLegacy(TerrainRule src, bool useLut, int lutRes)
        {
            terrainId = src.terrainId;
            baseWeight = src.baseWeight;
            flags = src.flags;

            useConstraints = src.useConstraints;
            minHeight = src.minHeight;
            maxHeight = src.maxHeight;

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
                _hLut = null;
                _mLut = null;
                _tLut = null;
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

        public float Score(float h, float m, float t)
        {
            if (useConstraints && (h < minHeight || h > maxHeight))
                return -1f;

            float hw = Eval(_hLut, _hCurve, h);
            float mw = Eval(_mLut, _mCurve, m);
            float tw = Eval(_tLut, _tCurve, t);

            // multiplicative score is stable and curve-friendly
            return baseWeight * hw * mw * tw;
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
