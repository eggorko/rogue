using Rogue.WorldGen;
using UnityEngine;

/// <summary>
/// Singleton query system for WorldData. Provides coordinate-based tile queries.
/// </summary>
public class WorldDataQuery : MonoBehaviour
{
    public static WorldDataQuery Instance { get; private set; }

    [SerializeField] private WorldData _worldData;
    
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    public void SetWorldData(WorldData data)
    {
        _worldData = data;
    }

    public bool IsWalkable(int x, int y)
    {
        // if (data?.WorldMap?.tiles == null)
        //     return false;


        if (_worldData == null){
            _worldData = GetComponent<WorldInstance>().worldData;
        }
        
        var map = _worldData.WorldMap;
        if (!InBounds(map, x, y)){
            Debug.LogWarning($"Tile ({x}, {y}) is out of bounds.");
            return false;
        }

        var tile = map.tiles[WorldToLocalIndex(map, x, y)];
        //Debug.Log($"Tile ({x}, {y}) is walkable: {tile.flags & TileFlags.Walkable}");
        return (tile.flags & TileFlags.Walkable) != 0;
    }

    /// <summary>
    /// Returns true if the tile at (x, y) has the Walkable flag set.
    /// Returns false if coordinates are out of bounds or map is null.
    /// </summary>
    public bool IsWalkable(WorldMap map, int x, int y)
    {
        if (map?.tiles == null)
            return false;

        if (!InBounds(map, x, y))
            return false;

        var tile = map.tiles[WorldToLocalIndex(map, x, y)];
        return (tile.flags & TileFlags.Walkable) != 0;
    }

    private bool InBounds(WorldMap map, int x, int y)
    {
        Vector2 offset = OffsetUtil.GetCenterOffset(new Vector2(map.width, map.height));
        int localX = x - (int)offset.x;
        int localY = y - (int)offset.y;
        return (uint)localX < (uint)map.width && (uint)localY < (uint)map.height;
    }

    private int WorldToLocalIndex(WorldMap map, int x, int y)
    {
        Vector2 offset = OffsetUtil.GetCenterOffset(new Vector2(map.width, map.height));
        int localX = x - (int)offset.x;
        int localY = y - (int)offset.y;
        return localX + localY * map.width;
    }
}
