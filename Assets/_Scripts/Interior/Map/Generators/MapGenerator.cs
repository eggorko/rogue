using UnityEngine;
namespace Interior
{
public abstract class MapGenerator : ScriptableObject {
   public abstract MapData GenerateMap(int width, int height, bool useRandomSeed, int? seed = null);
}
}