using UnityEngine;
using Rogue.WorldGen;

[CreateAssetMenu(menuName = "Rogue/WorldGen/WorldData")]
public class WorldData : ScriptableObject
{
    [SerializeField] private WorldMap _worldMap;
    [SerializeField] private FeaturesMap _featureMap;

    public WorldMap WorldMap
    {
        get => _worldMap;
        set => _worldMap = value;
    }

    public FeaturesMap FeatureMap
    {
        get => _featureMap;
        set => _featureMap = value;
    }

    public override string ToString(){
        return $"WorldData: {name}, WorldMap: {WorldMap.width}x{WorldMap.height}";
    }
}
