using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "TileDatabase", menuName = "Rogue/Tile Database")]
public class TileDefinitionDatabase : ScriptableObject {
    public List<TileDefinition> tileTypes = new List<TileDefinition>();
}