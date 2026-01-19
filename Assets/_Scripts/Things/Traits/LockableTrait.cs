using UnityEngine;

[CreateAssetMenu(fileName = "LockableTrait", menuName = "Rogue/Traits/Lockable")]
public class LockableTrait : GridThingTrait
{
    public int DefaultLockLevel = 1;
    public bool StartsLocked = true;

    public override void OnInitialize(GridThingInstance instance)
    {
        if (StartsLocked)
            instance.AddState(GridThingState.Locked);
        
        // We use a counter for lock level to allow runtime modification
        instance.LockLevel = DefaultLockLevel;
    }

    public override bool IsLocked(GridThingInstance instance)
    {
        return instance.HasState(GridThingState.Locked);
    }

    public override bool TryUnlock(GridThingInstance instance, KeyContext ctx)
    {
        if (!IsLocked(instance)) return true;

        int required = instance.LockLevel ?? DefaultLockLevel;
        if (ctx.KeyLevel >= required)
        {
            instance.RemoveState(GridThingState.Locked);
            Debug.Log("Unlocked!");
            
            if (GameRuntime.Instance != null && GameRuntime.Instance.CurrentMapData != null)
            {
                GameRuntime.Instance.CurrentMapData.SetGridThingState(instance.InstanceId, instance.State);
            }
            return true;
        }
        
        Debug.Log("Key level too low.");
        return false;
    }
}
