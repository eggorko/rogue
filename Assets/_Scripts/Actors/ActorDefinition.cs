using System;
using UnityEngine;
using UnityEngine.Tilemaps;

[Serializable]
[CreateAssetMenu(fileName = "ActorDefinition", menuName = "Rogue/ActorDefinition")]
public class ActorDefinition : ScriptableObject
{
    public string ActorName;
    public TileBase Visual;
    public MovementSource MovementSource;
    public int JumpStrength = 2;
    public int SprintDistance = 1;

}