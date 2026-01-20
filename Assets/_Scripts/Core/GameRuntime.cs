using System;
using System.Collections.Generic;
using UnityEngine;

public class GameRuntime : MonoBehaviour
{
    public static GameRuntime Instance;

    [Header("Map")]    
    public bool useRandomSeed = true;
    public int mapWidth = 24;
    public int mapHeight = 24;
    public int seed = 0;
    public MapGenerator mapGenerator;
    [SerializeField] private int _currentMapSeed;
    private MapData _currentMapData;
    public MapData CurrentMapData => _currentMapData;
    public MapVizualizer mapVizualizer;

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
        Initialize();
    }

    private void Initialize()
    {
        EventBus<ActorMovedEvent>.Subscribe(OnActorMoved);
    }

    private void OnActorMoved(ActorMovedEvent evnt)
    {
        mapVizualizer.UpdateActorPosition(evnt.Actor, evnt.OldPosition, evnt.NewPosition, _currentMapData);
    }

    public void Start(){
        GenerateMap();

        _player = new Player(playerDefinition);
        _player.ActorName = playerDefinition.ActorName;
        EventBus<ActorCameraBindEvent>.Publish(new ActorCameraBindEvent(_player));
    
        _currentMapData.AddActor(new GridPosition(-3, -3), _player);
        
        mapVizualizer.VisualizeActors(_currentMapData);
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
            _currentMapData = mapGenerator.GenerateMap(mapWidth, mapHeight, true, null);
        } else{
            _currentMapData = mapGenerator.GenerateMap(mapWidth, mapHeight, false, seed);
        }
        MapQuery.SetMapData(_currentMapData);
        if (_currentMapData != null)
        {
            _currentMapSeed = _currentMapData.Seed;
            mapVizualizer.VisualizeMap(_currentMapData);
        }
    }
}
