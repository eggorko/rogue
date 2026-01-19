using System.Diagnostics;
using UnityEngine;

/// <summary>
/// Definition for door GridThings.
/// Each ScriptableObject instance can have different settings (lock level, etc.).
/// </summary>
[CreateAssetMenu(fileName = "DoorThingDefinition", menuName = "Rogue/GridThing Definitions/Door")]
public class DoorThingDefinition : GridThingDefinition
{
    [Header("Door Settings")]
    [Tooltip("Default lock level for this door. 0 = unlocked by default")]
    public int DefaultLockLevel = 0;
    
    [Tooltip("Whether this door starts locked")]
    public bool StartsLocked = false;
    
    public override bool CanInteract(GridThingInstance instance, InteractionContext ctx)
    {
        if (instance == null)
            return false;
        
        // Cannot interact if destroyed
        if (instance.HasState(GridThingState.Destroyed))
            return false;
        
        // Can always interact with doors (to open/close)
        return true;
    }
    
    public override void Interact(GridThingInstance instance, InteractionContext ctx)
    {
        if (!CanInteract(instance, ctx))
            return;
        
        // // If locked, cannot open
        // if (IsLocked(instance))
        // {
        //     Debug.Log($"Door at {instance.Pos} is locked and cannot be opened");
        //     return;
        // }

        switch(ctx.InteractionType.DisplayName){
            case "Open":
                instance.RemoveState(GridThingState.Closed);
                instance.AddState(GridThingState.Open);
                break;
            case "Close":
                instance.RemoveState(GridThingState.Open);
                instance.AddState(GridThingState.Closed);
                break;
            case "Inspect":
                    instance.InspectResponce();
                break;
            default:
                return;
        }

        
        // // Toggle open/closed
        // if (instance.HasState(GridThingState.Closed))
        // {
        //     instance.RemoveState(GridThingState.Closed);
        //     instance.AddState(GridThingState.Open);
        //         UnityEngine.Debug.Log($"Door at {instance.Pos} opened");
        // }
        // else
        // {
        //     instance.RemoveState(GridThingState.Open);
        //     instance.AddState(GridThingState.Closed);
        //     //Debug.Log($"Door at {instance.Pos} closed");
        // }
        
        // Publish state change event
        if (GameRuntime.Instance != null && GameRuntime.Instance.CurrentMapData != null)
        {
            GameRuntime.Instance.CurrentMapData.SetGridThingState(instance.InstanceId, instance.State);
        }
    }
    
    public override bool IsLocked(GridThingInstance instance)
    {
        return instance != null && instance.HasState(GridThingState.Locked);
    }
    
    public override bool TryUnlock(GridThingInstance instance, KeyContext ctx)
    {
        if (!IsLocked(instance))
            return true; // Already unlocked
        
        if (instance == null)
            return false;
        
        // Check if key level is sufficient
        int requiredLevel = instance.LockLevel ?? DefaultLockLevel;
        if (ctx.KeyLevel >= requiredLevel)
        {
            instance.RemoveState(GridThingState.Locked);
            UnityEngine.Debug.Log($"Door at {instance.Pos} unlocked with key level {ctx.KeyLevel}");
            
            // Publish state change
            if (GameRuntime.Instance != null && GameRuntime.Instance.CurrentMapData != null)
            {
                GameRuntime.Instance.CurrentMapData.SetGridThingState(instance.InstanceId, instance.State);
            }
            
            return true;
        }
        
        UnityEngine.Debug.Log($"Key level {ctx.KeyLevel} insufficient to unlock door (requires {requiredLevel})");
        return false;
    }
    
    public override bool BlocksMovement(GridThingInstance instance)
    {
        if (instance == null)
            return false;
        
        // Blocks movement when closed and not destroyed
        return instance.HasState(GridThingState.Closed) && !instance.HasState(GridThingState.Destroyed);
    }
    
    public override bool BlocksLOS(GridThingInstance instance)
    {
        if (instance == null)
            return false;
        
        // Blocks LOS when closed and not destroyed
        return instance.HasState(GridThingState.Closed) && !instance.HasState(GridThingState.Destroyed);
    }
    
    /// <summary>
    /// Called when a door instance is created. Sets up initial state.
    /// </summary>
    public override void InitializeInstance(GridThingInstance instance)
    {
        if (instance == null)
            return;
        
        // Set lock level if specified
        if (DefaultLockLevel > 0)
        {
            instance.LockLevel = DefaultLockLevel;
        }
        
        // Set locked state if specified
        if (StartsLocked)
        {
            instance.AddState(GridThingState.Locked);
        }
    }
}
