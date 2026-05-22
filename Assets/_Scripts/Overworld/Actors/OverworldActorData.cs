using UnityEngine;

namespace Rogue.Overworld
{
    /// <summary>
    /// Per-instance runtime state for an overworld actor.
    /// This is kept separate from MonoBehaviour so it can be saved/serialized independently.
    /// </summary>
    [System.Serializable]
    public sealed class OverworldActorData
    {
        public OverworldActorDefinition Definition { get; private set; }

        public float CurrentHealth { get; set; }
        public Vector3 WorldPosition { get; set; }

        /// <summary>
        /// Example field for AI / behaviour timing. Controllers can repurpose or extend via composition.
        /// </summary>
        public float NextDecisionTime { get; set; }

        public void Initialize(OverworldActorDefinition definition, Vector3 spawnPosition)
        {
            Definition = definition;
            CurrentHealth = definition != null ? definition.maxHealth : 0f;
            WorldPosition = spawnPosition;
            NextDecisionTime = 0f;
        }

        public bool IsDead => CurrentHealth <= 0f;

        public void ApplyDamage(float amount)
        {
            if (amount <= 0f) return;
            CurrentHealth = Mathf.Max(0f, CurrentHealth - amount);
        }
    }
}

