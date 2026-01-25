using UnityEngine;

namespace Interior
{
[System.Serializable]
public class TileChance
{
    [Range(0f, 1f)]
    public float chance;
    public TileDefinition tileDefinition;
}
}