using UnityEngine;

/// <summary>
/// System for handling interactions between actors and interactable objects.
/// </summary>
public static class InteractionSystem
{
    /// <summary>
    /// Attempts to interact with a GridThing at the specified position.
    /// Returns true if interaction was successful.
    /// </summary>
    public static bool TryInteract(GridPosition position, Actor interactor)
    {
        if (interactor == null)
            return false;
        
        GridThingInstance instance = MapQuery.GetGridThing(position);
        if (instance == null || instance.Def == null)
            return false;
        
        InteractionContext ctx = new InteractionContext(interactor, position);
        
        if (!instance.Def.CanInteract(instance, ctx))
        {
            Debug.Log($"Cannot interact with GridThing at {position}");
            return false;
        }
        
        instance.Def.Interact(instance, ctx);
        return true;
    }
    
    /// <summary>
    /// Attempts to unlock a GridThing at the specified position.
    /// Returns true if unlock was successful.
    /// </summary>
    public static bool TryUnlock(GridPosition position, Actor unlocker, int keyLevel = 1, string keyId = null)
    {
        if (unlocker == null)
            return false;
        
        GridThingInstance instance = MapQuery.GetGridThing(position);
        if (instance == null || instance.Def == null)
            return false;
        
        KeyContext ctx = new KeyContext(unlocker, keyLevel, keyId);
        return instance.Def.TryUnlock(instance, ctx);
    }
}
