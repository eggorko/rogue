using UnityEngine;

/// <summary>
/// Context information for damage application.
/// </summary>
public struct DamageContext
{
    public int DamageAmount;
    public Actor Source; // Optional: who/what caused the damage
    public DamageType DamageType;
    
    public DamageContext(int damageAmount, Actor source = null, DamageType damageType = DamageType.Physical)
    {
        DamageAmount = damageAmount;
        Source = source;
        DamageType = damageType;
    }
}

/// <summary>
/// Types of damage that can be applied.
/// </summary>
public enum DamageType
{
    Physical,
    Fire,
    Cold,
    Lightning,
    Poison,
    Magic
}
