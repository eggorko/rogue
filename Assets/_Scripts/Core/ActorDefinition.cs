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

}