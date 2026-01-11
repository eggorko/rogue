using UnityEngine;

public enum GameState
{
    Boot,
    MainMenu,
    RunSetup,
    InRun,
    Paused,
    RunEnd
}
public class GameRuntime : MonoBehaviour
{
    public static GameRuntime Instance { get; private set; }

    public GameState CurrentState { get; private set; }

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        Initialize();
    }

    private void Initialize()
    {
        Debug.Log("Game Bootstrapper initialized");
        SetState(GameState.Boot);
    }

    public void SetState(GameState newState)
    {
        CurrentState = newState;
        EventBus.Publish(new StateChangeEvent(newState));
        Debug.Log($"Game State -> {newState}");

        // Later: broadcast state change event
    }
}
