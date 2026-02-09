using UnityEngine;

namespace Rogue.Overworld
{
    public enum StatType { Health, Hunger, Thirst, Fatigue }

    /// <summary>
    /// Simple container for actor stats with max/current values
    /// and a decrease rate for each stat.
    /// </summary>
    [System.Serializable]
    public sealed class ActorStats
    {
        public float maxHealth;
        public float currentHealth;
        public float healthDecreaseRate;

        public float maxHunger;
        public float currentHunger;
        public float hungerDecreaseRate;

        public float maxThirst;
        public float currentThirst;
        public float thirstDecreaseRate;

        public float maxFatigue;
        public float currentFatigue;
        public float fatigueDecreaseRate;

        /// <summary>
        /// Set all current values to their corresponding max values.
        /// Call this when initializing a new actor.
        /// </summary>
        

        public ActorStats(float maxHealth, float maxHunger, float maxThirst, float maxFatigue)
        {
            this.maxHealth = maxHealth;
            this.maxHunger = maxHunger;
            this.maxThirst = maxThirst;
            this.maxFatigue = maxFatigue;
            InitializeCurrentToMax();
        }

        public void InitializeCurrentToMax()
        {
            currentHealth = maxHealth;
            currentHunger = maxHunger;
            currentThirst = maxThirst;
            currentFatigue = maxFatigue;
        }

        public void SetDecreaseRates(float healthDecreaseRate, float hungerDecreaseRate, float thirstDecreaseRate, float fatigueDecreaseRate)
        {
            this.healthDecreaseRate = healthDecreaseRate;
            this.hungerDecreaseRate = hungerDecreaseRate;
            this.thirstDecreaseRate = thirstDecreaseRate;
            this.fatigueDecreaseRate = fatigueDecreaseRate;
        }

        public void ChangeHealth(float delta)
        {
            currentHealth = Mathf.Clamp(currentHealth + delta, 0f, maxHealth);
        }

        public void ChangeHunger(float delta)
        {
            currentHunger = Mathf.Clamp(currentHunger + delta, 0f, maxHunger);
        }

        public void ChangeThirst(float delta)
        {
            currentThirst = Mathf.Clamp(currentThirst + delta, 0f, maxThirst);
        }

        public void ChangeFatigue(float delta)
        {
            currentFatigue = Mathf.Clamp(currentFatigue + delta, 0f, maxFatigue);
        }

        /// <summary>
        /// Decrease hunger, thirst and fatigue by their decrease rates.
        /// Health is not changed here.
        /// </summary>
        /// <returns>The stat that reached 0 during this call, or null if none did.</returns>
        public StatType? DecreaseNeeds()
        {
            ChangeHunger(-hungerDecreaseRate);
            ChangeThirst(-thirstDecreaseRate);
            ChangeFatigue(-fatigueDecreaseRate);
            return GetStatAtZero();
        }

        /// <summary>
        /// Returns which stat is at 0, or null if none.
        /// </summary>
        public StatType? GetStatAtZero()
        {
            if (currentHealth <= 0f) return StatType.Health;
            if (currentHunger <= 0f) return StatType.Hunger;
            if (currentThirst <= 0f) return StatType.Thirst;
            if (currentFatigue <= 0f) return StatType.Fatigue;
            return null;
        }
    }
}
