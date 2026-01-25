using System;
using System.Collections.Generic;
using UnityEngine;

namespace Interior
{
[Serializable]
public class MapData {
    
    [Header("Main Data")]
    private int width;
    public int Width { get => width;  private set => width = value; }
    private int height;
    public int Height { get => height; private set => height = value; }
    private int seed;
    public int Seed { get => seed; private set => seed = value; }
    public TileData[,] terrain;
    public TileData[,] environment;
    private Dictionary<GridPosition, List<Actor>> _actors = new Dictionary<GridPosition, List<Actor>>();

    public Dictionary<GridPosition, List<Actor>> Actors { get => _actors; private set => _actors = value; }

    public MapData(int width, int height,TileData[,] tiles, int seed) {
        this.width = width;
        this.height = height;
        this.seed = seed;
        this.terrain = new TileData[width, height];
        this.environment = new TileData[width, height];
    }

    public void AddActor(GridPosition gridPosition, Actor actor) {

        GridPosition? closestGroundTile = MapQuery.FindClosestGroundTile(gridPosition);
        if (closestGroundTile == null) {
            Debug.LogError("No closest ground tile found for actor " + actor.ActorName + " at " + gridPosition);
            return;
        }

        if (!_actors.ContainsKey(closestGroundTile.Value)) {
            _actors[closestGroundTile.Value] = new List<Actor>();
        }
        actor.GridPosition = closestGroundTile.Value;
        Debug.Log("Adding actor to "+ actor.ActorName + " at " + closestGroundTile.Value);
        _actors[closestGroundTile.Value].Add(actor);
    }

    public void RemoveActor(GridPosition gridPosition, Actor actor) {
        _actors[gridPosition].Remove(actor);
    }

}
}