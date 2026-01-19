using System.Collections.Generic;
using System.Linq;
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
    public static bool TryInteract(GridPosition position, Actor interactor, InteractionOptionDefinition interactionType = null)
    {
        if (interactor == null)
            return false;
        
        GridThingInstance instance = MapQuery.GetGridThing(position);
        if (instance == null || instance.Def == null)
            return false;
        
        InteractionContext ctx = new InteractionContext(interactor, position, interactionType);
        
        if (!instance.Def.CanInteract(instance, ctx))
        {
            Debug.Log($"Cannot interact with GridThing at {position}");
            return false;
        }
        
        instance.Def.Interact(instance, ctx);
        return true;
    }
    
    /// <summary>
    /// Finds all interactable GridThings within the actor's interaction radius.
    /// Returns a list of positions with interactable GridThings.
    /// </summary>
    public static List<GridPosition> FindInteractablesInRadius(Actor actor)
    {
        if (actor == null)
            return new List<GridPosition>();
        
        List<GridPosition> interactables = new List<GridPosition>();
        GridPosition actorPos = actor.GridPosition;
        int radius = actor.InteractionRadius;
        
        // Check all positions within radius (8 directions + center)
        for (int dx = -radius; dx <= radius; dx++)
        {
            for (int dy = -radius; dy <= radius; dy++)
            {
                // Skip center position (actor's own position)
                if (dx == 0 && dy == 0)
                    continue;
                
                // Check if within interaction radius (Manhattan distance)
                GridPosition checkPos = new GridPosition(actorPos.x + dx, actorPos.y + dy);
                int distance = actorPos.ManhattanDistance(checkPos);
                
                if (distance <= radius)
                {
                    GridThingInstance instance = MapQuery.GetGridThing(checkPos);
                    if (instance != null && instance.Def != null)
                    {
                        // Check if it can be interacted with
                        InteractionContext testCtx = new InteractionContext(actor, checkPos);
                        if (instance.Def.CanInteract(instance, testCtx))
                        {
                            interactables.Add(checkPos);
                        }
                    }
                }
            }
        }
        //Debug.Log($"Interactables: {string.Join(", ", interactables)}");
        return interactables;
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

    /// <summary>
    /// Gets a list of valid interaction options for a specific GridThing.
    /// </summary>
    public static List<InteractionOptionDefinition> GetValidInteractions(GridPosition position, Actor interactor)
    {
        GridThingInstance instance = MapQuery.GetGridThing(position);
        if (instance == null || instance.Def == null)
            return new List<InteractionOptionDefinition>();
            
        InteractionContext ctx = new InteractionContext(interactor, position);
        return instance.Def.GetValidInteractions(instance, ctx);
    }
}
