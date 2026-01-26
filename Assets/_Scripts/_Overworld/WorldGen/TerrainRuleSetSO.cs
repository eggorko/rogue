using System.Collections.Generic;
using UnityEngine;

namespace Rogue.WorldGen
{
    [CreateAssetMenu(menuName = "Rogue/WorldGen/Terrain Rule Set")]
    public sealed class TerrainRuleSetSO : ScriptableObject
    {
        public List<TerrainRuleSO> rules = new List<TerrainRuleSO>();

        [Header("Performance")]
        public bool bakeCurves = true;
        [Range(32, 512)] public int lutResolution = 256;

        private TerrainRuleRuntime[] _runtime;
        private bool _baked;

        public TerrainRuleRuntime[] GetRuntime()
        {
            if (_runtime == null || !_baked) Bake();
            return _runtime;
        }

        public void Bake()
        {
            if (rules == null) rules = new List<TerrainRuleSO>();

            var list = new List<TerrainRuleRuntime>(rules.Count);
            foreach (var r in rules)
            {
                if (r == null) continue;
                list.Add(new TerrainRuleRuntime(r, bakeCurves, lutResolution));
            }

            _runtime = list.ToArray();
            _baked = true;
        }
    }
}
