using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "GridThingDatabase", menuName = "Rogue/GridThingDatabase")]
public class GridThingDatabase : ScriptableObject {
    public List<GridThingDefinition> gridThings = new List<GridThingDefinition>();
}
