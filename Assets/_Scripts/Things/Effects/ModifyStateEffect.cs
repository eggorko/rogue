using UnityEngine;

// Plain C# class implementation
public class ModifyStateEffect : InteractionEffect
{
    public GridThingState StatesToAdd;
    public GridThingState StatesToRemove;
    public bool ToggleMode;

    public ModifyStateEffect(GridThingState toAdd = GridThingState.None, GridThingState toRemove = GridThingState.None, bool toggle = false)
    {
        StatesToAdd = toAdd;
        StatesToRemove = toRemove;
        ToggleMode = toggle;
    }

    public override void Execute(GridThingInstance instance, InteractionContext ctx)
    {
        if (instance == null) return;

        if (ToggleMode)
        {
            instance.State ^= StatesToAdd;
        }
        else
        {
            instance.RemoveState(StatesToRemove);
            instance.AddState(StatesToAdd);
        }

        // Notify system
        if (GameRuntime.Instance != null && GameRuntime.Instance.CurrentMapData != null)
        {
            GameRuntime.Instance.CurrentMapData.SetGridThingState(instance.InstanceId, instance.State);
        }
        
        Debug.Log($"Modified state of {instance.Def.DisplayName} at {instance.Pos}. New State: {instance.State}");
    }
}
