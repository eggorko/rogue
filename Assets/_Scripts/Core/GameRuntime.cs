using UnityEngine;

public class GameRuntime : MonoBehaviour
{
    public static GameRuntime Instance;

    [Header("Map")]
    public bool useRandomSeed;
    public int mapWidth;
    public int mapHeight;
    public int seed = 0;
    public MapGenerator mapGenerator;
    public int _currentMapSeed;
    private MapData _currentMapData;
    public MapData CurrentMapData => _currentMapData;
    public MapVizualizer mapVizualizer;
    private MapGenerationSystem _mapGenerationSystem;
    private GameStateMachine _stateMachine;

    [Header("Player")]
    public ActorDefinition playerDefinition;
    private Player _player;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        EnsureMapGenerationSystem();
        EnsureStateMachine();
    }

    private void OnEnable()
    {
        EventBus<MapGeneratedEvent>.Subscribe(OnMapGenerated);
    }

    private void OnDisable()
    {
        EventBus<MapGeneratedEvent>.Unsubscribe(OnMapGenerated);
    }

    private void EnsureMapGenerationSystem()
    {
        if (_mapGenerationSystem == null)
        {
            _mapGenerationSystem = GetComponent<MapGenerationSystem>();
        }

        if (_mapGenerationSystem == null)
        {
            _mapGenerationSystem = gameObject.AddComponent<MapGenerationSystem>();
        }

        _mapGenerationSystem.Configure(mapGenerator);
    }

    private void EnsureStateMachine()
    {
        if (_stateMachine == null)
        {
            _stateMachine = GetComponent<GameStateMachine>();
        }

        if (_stateMachine == null)
        {
            _stateMachine = gameObject.AddComponent<GameStateMachine>();
        }
    }

    public void Start()
    {
        EventBus<GameStateChangeRequestedEvent>.Publish(
            new GameStateChangeRequestedEvent(GameState.Loading, "Generating map")
        );

        GenerateMap();

        if (_currentMapData == null)
        {
            Debug.LogError("Cannot spawn player: map data is not ready.");
            return;
        }

        _player = new Player(playerDefinition);
        _player.ActorName = playerDefinition.ActorName;
        EventBus<ActorCameraBindEvent>.Publish(new ActorCameraBindEvent(_player));

        _currentMapData.AddActor(new GridPosition(-3, -3), _player);
        EventBus<ActorSpawnedEvent>.Publish(new ActorSpawnedEvent(_player, _player.GridPosition, _currentMapData));
    }

    public void Update()
    {
        if (_player != null)
        {
            _player.ProcessMovement();
        }
    }

    public void GenerateMap()
    {
        EnsureMapGenerationSystem();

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

        int? requestedSeed = useRandomSeed ? null : seed;
        EventBus<MapGenerationRequestedEvent>.Publish(
            new MapGenerationRequestedEvent(mapWidth, mapHeight, useRandomSeed, requestedSeed)
        );
    }

    private void OnMapGenerated(MapGeneratedEvent evnt)
    {
        _currentMapData = evnt.MapData;
        if (_currentMapData == null)
        {
            Debug.LogError("Generated map data is null.");
            return;
        }

        _currentMapSeed = _currentMapData.Seed;
        MapQuery.SetMapData(_currentMapData);
        EventBus<GameStateChangeRequestedEvent>.Publish(
            new GameStateChangeRequestedEvent(GameState.Playing, "Map ready")
        );
    }
}
