using System.Collections.Generic;
using UnityEngine;

namespace Rogue.WorldGen
{
    [CreateAssetMenu(menuName = "Rogue/WorldGen/POI Set")]
    public sealed class PoiSetSO : ScriptableObject
    {
        public List<PoiDefinitionSO> pois = new List<PoiDefinitionSO>();
    }
}