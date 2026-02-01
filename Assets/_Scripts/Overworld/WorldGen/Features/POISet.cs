using System.Collections.Generic;
using UnityEngine;

namespace Rogue.WorldGen
{
    [CreateAssetMenu(menuName = "Rogue/WorldGen/POI Set")]
    public sealed class POISet : ScriptableObject
    {
        public List<POIDefenition> pois = new List<POIDefenition>();
    }
}