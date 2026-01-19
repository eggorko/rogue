/// <summary>
/// Interface for objects that can take damage.
/// </summary>
public interface IDamageable
{
    /// <summary>
    /// Checks if damage can be applied in the given context.
    /// </summary>
    bool CanTakeDamage(DamageContext ctx);
    
    /// <summary>
    /// Applies damage and returns the actual damage dealt.
    /// </summary>
    int ApplyDamage(DamageContext ctx);
}
