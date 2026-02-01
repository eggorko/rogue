using System.Collections.Generic;
using UnityEngine;

namespace Rogue.WorldGen
{
    [CreateAssetMenu(menuName = "Rogue/WorldGen/Terrain Palette")]
    public sealed class TerrainPalette : ScriptableObject
    {
        public List<TerrainDefinition> terrains = new List<TerrainDefinition>();

        private Dictionary<int, TerrainDefinition> _byId;

        public void BuildLookup()
        {
            _byId = new Dictionary<int, TerrainDefinition>(terrains.Count);
            foreach (var t in terrains)
            {
                if (t == null) continue;
                _byId[t.terrainId] = t;
            }
        }

        public TerrainDefinition Get(int terrainId)
        {
            if (_byId == null) BuildLookup();
            _byId.TryGetValue(terrainId, out var def);
            return def;
        }
    }
}
