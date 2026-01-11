using UnityEngine;
public class Debugger: MonoBehaviour
{
    public static Debugger Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        EventBus.Subscribe<StateChangeEvent>(OnStateChange);
    }

    private void OnStateChange(StateChangeEvent stateChangeEvent)
    {
        Debug.Log($"Caught event: StateChangeEvent -> {stateChangeEvent.NewState}");
    }
}