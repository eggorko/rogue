using UnityEngine;
public abstract class MapGenerator : ScriptableObject, IMapGenerator {
    public abstract MapData GenerateMap(int width, int height, int? seed = null);
}