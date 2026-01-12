using System;
using UnityEngine;

[Serializable]
public class MapData {
    
    private int width;
    public int Width { get => width;  private set => width = value; }
    private int height;
    public int Height { get => height; private set => height = value; }
    private int seed;
    public int Seed { get => seed; private set => seed = value; }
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