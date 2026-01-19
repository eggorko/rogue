using System;
using System.Collections.Generic;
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
    public int mapWidth = 24;
    public int mapHeight = 24;
    public int seed = 0;
    public MapGenerator mapGenerator;
    [SerializeField] private int _currentMapSeed;
    private MapData _currentMapData;
    public MapData CurrentMapData => _currentMapData;
    public MapVizualizer mapVizualizer;

    [Header("Actors")]
    public NPCDatabase npcDatabase;

    public ActorDefinition playerDefinition;

    [Header("GridThings")]
    public GridThingDatabase gridThingDatabase;

    [Header("Player")]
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
        SetState(GameState.Boot);
        EventBus<ActorMovedEvent>.Subscribe(OnActorMoved);
    }

    private void OnActorMoved(ActorMovedEvent evnt)
    {
        mapVizualizer.UpdateActorPosition(evnt.Actor, evnt.OldPosition, evnt.NewPosition, _currentMapData);
    }

    public void Start(){
        GenerateMap();

        _player = CreateActorInstance(playerDefinition) as Player;
    
        _currentMapData.AddActor(new GridPosition(-3, -3), _player);
        _currentMapData.PlaceGridThing(gridThingDatabase.gridThings[0], new GridPosition(-2, -2));
        _currentMapData.PlaceGridThing(gridThingDatabase.gridThings[1], new GridPosition(-1, -2));
        
        mapVizualizer.VisualizeActors(_currentMapData);
        mapVizualizer.VisualizeThings(_currentMapData);
    }

    public Actor CreateActorInstance(ActorDefinition definition)
    {
        if (definition == null)
        {
            Debug.LogError("Cannot create actor instance: ActorDefinition is null");
            return null;
        }

        Actor actor;
        
        // Determine if this is a player or NPC based on the definition
        if (definition == playerDefinition)
        {
            actor = new Player(definition);
        }
        else
        {
            actor = new NPC(definition);
        }

        // Set the actor name from the definition
        actor.ActorName = definition.ActorName;

        return actor;
    }

    public void Update()
    {
            _player.ProcessMovement();
            _player.ProcessInteraction();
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
    
    public void SetState(GameState newState)
    {
        CurrentState = newState;
        EventBus<StateChangeEvent>.Publish(new StateChangeEvent(newState));
    }
}
