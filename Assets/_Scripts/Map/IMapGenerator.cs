public interface IMapGenerator {
    MapData GenerateMap(int width, int height, bool useRandomSeed, int? seed = null);
}