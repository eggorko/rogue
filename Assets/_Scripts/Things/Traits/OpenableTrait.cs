using UnityEngine;

[CreateAssetMenu(fileName = "OpenableTrait", menuName = "Rogue/Traits/Openable")]
public class OpenableTrait : GridThingTrait
{
    [Header("Openable Settings")]
    public bool StartsOpen = false;
    public bool BlocksMovementWhenClosed = true;
    public bool BlocksLOSWhenClosed = true;
    
    public override void OnInitialize(GridThingInstance instance)
    {
        if (StartsOpen)
            instance.AddState(GridThingState.Open);
        else
            instance.AddState(GridThingState.Closed);
    }

    public override bool CanInteract(GridThingInstance instance, InteractionContext ctx)
    {
        // Can always try to open/close unless destroyed
        return !instance.HasState(GridThingState.Destroyed);
    }

    public override void OnInteract(GridThingInstance instance, InteractionContext ctx)
    {
        // Check if locked (other traits might handle this check, but usually the coordinator does)
        // In this decoupled system, we might need a way to check if interaction was consumed or blocked.
        // For now, let's assume we check for Locked state directly on the instance.
        
        if (instance.HasState(GridThingState.Locked))
        {
            Debug.Log("It's locked.");
            return;
        }

        // Simple toggle logic or specific intent
        bool open = false;
        
        if (ctx.InteractionType != null)
        {
            if (ctx.InteractionType.DisplayName == "Open" && instance.HasState(GridThingState.Closed)) open = true;
            else if (ctx.InteractionType.DisplayName == "Close" && instance.HasState(GridThingState.Open)) open = false;
            else return; // Not a relevant interaction
        }
        else
        {
            // Toggle
            if (instance.HasState(GridThingState.Closed)) open = true;
            else open = false;
        }

        if (open)
        {
            instance.RemoveState(GridThingState.Closed);
            instance.AddState(GridThingState.Open);
            // Debug.Log("Opened.");
        }
        else
        {
            instance.RemoveState(GridThingState.Open);
            instance.AddState(GridThingState.Closed);
            // Debug.Log("Closed.");
        }
        
        // Notify changes
        if (GameRuntime.Instance != null && GameRuntime.Instance.CurrentMapData != null)
        {
            GameRuntime.Instance.CurrentMapData.SetGridThingState(instance.InstanceId, instance.State);
        }
    }

    public override bool? BlocksMovement(GridThingInstance instance)
    {
        if (instance.HasState(GridThingState.Destroyed)) return false;
        if (BlocksMovementWhenClosed && instance.HasState(GridThingState.Closed)) return true;
        return false;
    }

    public override bool? BlocksLOS(GridThingInstance instance)
    {
        if (instance.HasState(GridThingState.Destroyed)) return false;
        if (BlocksLOSWhenClosed && instance.HasState(GridThingState.Closed)) return true;
        return false;
    }
}
