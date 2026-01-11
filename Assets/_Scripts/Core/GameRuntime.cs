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

    public MapData currentMapData;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        EventBus.Subscribe<MapGeneratedEvent>(OnMapGenerated);
    }
    private void OnMapGenerated(MapGeneratedEvent mapGeneratedEvent)
    {
        Debug.Log($"Map generated: {mapGeneratedEvent.mapData.width}x{mapGeneratedEvent.mapData.height}");
        currentMapData = mapGeneratedEvent.mapData;
    }

    private void Initialize()
    {
        Debug.Log("Game Bootstrapper initialized");
        SetState(GameState.Boot);
    }

    public void Start(){
        Initialize();
    }
    public void SetState(GameState newState)
    {
        CurrentState = newState;
        EventBus.Publish(new StateChangeEvent(newState));
        Debug.Log($"Game State -> {newState}");
    }
}
