using UnityEngine;

public struct WorldDataEvent
{
    public WorldData Data { get; }

    public WorldDataEvent(WorldData data)
    {
        Debug.Log("WorldDataEvent: " + data.ToString());
        Data = data;
    }
}
