using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ModifyStateEffect", menuName = "Rogue/Interaction Effects/Modify State")]
public class ModifyStateEffect : InteractionEffect
{
    [Header("State Changes")]
    [Tooltip("States to add to the object")]
    public GridThingState StatesToAdd;
    
    [Tooltip("States to remove from the object")]
    public GridThingState StatesToRemove;
    
    [Tooltip("If true, toggles the specified states (Add if missing, Remove if present)")]
    public bool ToggleMode = false;

    public override void Execute(GridThingInstance instance, InteractionContext ctx)
    {
        if (instance == null) return;

        if (ToggleMode)
        {
            // Toggle Logic: XOR
            // If bit is set in StatesToAdd, flip it in instance.State
            // Note: Using StatesToAdd as the "Toggle Mask"
            instance.State ^= StatesToAdd;
        }
        else
        {
            // Remove first, then add
            instance.RemoveState(StatesToRemove);
            instance.AddState(StatesToAdd);
        }

        // Notify system of change
        if (GameRuntime.Instance != null && GameRuntime.Instance.CurrentMapData != null)
        {
            GameRuntime.Instance.CurrentMapData.SetGridThingState(instance.InstanceId, instance.State);
        }
        
        Debug.Log($"Modified state of {instance.Def.DisplayName} at {instance.Pos}. New State: {instance.State}");
    }
}
