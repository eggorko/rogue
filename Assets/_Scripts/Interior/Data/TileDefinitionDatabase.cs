using UnityEngine;
using System.Collections.Generic;
using System.Linq;

namespace Interior
{
[CreateAssetMenu(fileName = "TileDatabase", menuName = "Rogue/Interior/Tile Database")]
public class TileDefinitionDatabase : ScriptableObject {
    public List<TileDefinition> tileTypes = new List<TileDefinition>();

    public TileDefinition GetDefinition(TileType type) {
        return tileTypes.FirstOrDefault(t => t.Type == type);
    }
}
}