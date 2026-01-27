using System.Collections.Generic;
using UnityEngine;

namespace Rogue.WorldGen
{
    [CreateAssetMenu(menuName = "Rogue/WorldGen/Scatter Feature Set")]
    public sealed class ScatterFeatureSetSO : ScriptableObject
    {
        public FeatureLayer layer;
        public List<ScatterFeatureDefinitionSO> features = new List<ScatterFeatureDefinitionSO>();
    }
}