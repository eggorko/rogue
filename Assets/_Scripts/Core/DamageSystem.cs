using UnityEngine;

/// <summary>
/// System for routing damage to damageable targets (actors and grid things).
/// </summary>
public static class DamageSystem
{
    /// <summary>
    /// Applies damage to a GridThing if it can take damage.
    /// Returns the actual damage dealt.
    /// </summary>
    public static int ApplyDamageToGridThing(GridThingInstance instance, DamageContext ctx)
    {
        if (instance == null || instance.Def == null)
            return 0;
        
        // Call the definition's ApplyDamage method
        return instance.Def.ApplyDamage(instance, ctx);
    }
    
    /// <summary>
    /// Applies damage to an Actor if it implements IDamageable.
    /// Returns the actual damage dealt.
    /// </summary>
    public static int ApplyDamageToActor(Actor actor, DamageContext ctx)
    {
        if (actor == null)
            return 0;
        
        // Actors would implement IDamageable in their own way
        // This is a placeholder - implement based on your Actor damage system
        Debug.Log($"DamageSystem: Applying {ctx.DamageAmount} damage to actor {actor.ActorName}");
        return 0;
    }
}
