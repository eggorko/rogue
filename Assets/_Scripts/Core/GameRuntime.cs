using Unity.VisualScripting;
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
    public static GameRuntime Instance;
    private GameState _currentState;
    public GameState CurrentState { get => _currentState; private set => _currentState = value; }

    [Header("Map")]    

    public bool useRandomSeed = true;
    public int seed = 0;
    public MapGenerator mapGenerator;
    [SerializeField] private int _currentMapSeed;
    private MapData _currentMapData;
    public MapData CurrentMapData => _currentMapData;
    public MapVizualizer mapVizualizer;

    [Header("Actors")]
    public NPCDatabase npcDatabase;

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
        SetState(GameState.Boot);
    }

    public void Start(){
        GenerateMap();
    }

    public void GenerateMap()
    {
        if (mapGenerator == null)
        {
            Debug.LogError("MapGenerator is not assigned!");
            return;
        }

        if (mapVizualizer == null)
        {
            Debug.LogError("MapVizualizer is not assigned!");
            return;
        }

        if(useRandomSeed) {
            _currentMapData = mapGenerator.GenerateMap(24, 24, true, null);
        } else{
            _currentMapData = mapGenerator.GenerateMap(24, 24, false, seed);
        }
        
        if (_currentMapData != null)
        {
            _currentMapSeed = _currentMapData.Seed;
            mapVizualizer.VisualizeMap(_currentMapData);
        }
    }
    
    public void SetState(GameState newState)
    {
        CurrentState = newState;
        EventBus<StateChangeEvent>.Publish(new StateChangeEvent(newState));
    }
}
