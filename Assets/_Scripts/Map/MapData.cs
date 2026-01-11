using UnityEngine;

[System.Serializable]
public class MapData {
    
    public int width;
    public int height;
    public int seed;
    
    public GridPosition origin;
    public TileData[,] tiles;

    public MapData(int width, int height,TileData[,] tiles, int seed) {
        this.width = width;
        this.height = height;
        this.seed = seed;
        this.origin = new GridPosition(width / 2, height / 2);
        this.tiles = new TileData[width, height];
    }
    
}