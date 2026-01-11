public interface IMapGenerator {
    MapData GenerateMap(int width, int height, int? seed = null);
}