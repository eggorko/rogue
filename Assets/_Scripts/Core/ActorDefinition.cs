using System;
using UnityEngine;
using UnityEngine.Tilemaps;

[Serializable]
[CreateAssetMenu(fileName = "ActorDefinition", menuName = "Rogue/ActorDefinition")]
public class ActorDefinition : ScriptableObject
{
    public string ActorName;
    public TileBase Visual;
    public TileMovementFlags AllowedMovement;
    
    [Header("Movement")]
    [Tooltip("Source of movement input for this actor. Leave null for actors that don't move via this system.")]
    public MovementSource MovementSource;
    
    [Header("Movement Properties")]
    [Tooltip("Number of tiles to jump when performing a jump movement. Default is 2.")]
    public int JumpStrength = 2;
    
    [Tooltip("Number of tiles to move when performing a sprint movement. Default is 1.")]
    public int SprintDistance = 1;

}