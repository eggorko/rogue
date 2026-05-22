using System.Collections.Generic;
using UnityEngine;

namespace Rogue.WorldGen
{
    [CreateAssetMenu(menuName = "Rogue/WorldGen/Scatter Feature Set")]
    public sealed class FeatureSet : ScriptableObject
    {
        public FeatureLayer layer;
        public List<FeatureDefinition> features = new List<FeatureDefinition>();
    }
}