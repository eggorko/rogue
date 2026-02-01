using System;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.Serialization;

namespace Interior
{
[Serializable]
[CreateAssetMenu(fileName = "ActorDefinition", menuName = "Rogue/Interior/ActorDefinition")]
public class ActorDefinition : ScriptableObject
{
    public string ActorName;
    public TileBase Visual;
    [FormerlySerializedAs("MovementSource")]
    public Controller Controller;
    public int JumpStrength = 2;
    public int SprintDistance = 1;

}
}
