using UnityEngine;
using UnityEngine.Tilemaps;

namespace Rogue.Overworld
{
    /// <summary>
    /// Author-time configuration for an overworld actor (player, NPC, enemy).
    /// Holds immutable data and references used to spawn and control runtime instances.
    /// </summary>
    [CreateAssetMenu(menuName = "Rogue/Overworld/Actor Definition")]
    public sealed class OverworldActorDefinition : ScriptableObject
    {
        [Header("Identity")]
        public string actorId = "actor.player";
        public string displayName = "Player";

        [Header("Visuals")]
        public TileBase visualTile;

        [Header("Stats")]
        [Min(0f)] public float moveSpeed = 5f;
        [Min(0f)] public float maxHealth = 100f;
    }
}
