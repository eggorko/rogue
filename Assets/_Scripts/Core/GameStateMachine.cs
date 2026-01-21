using System.Collections.Generic;
using UnityEngine;

public class GameStateMachine : MonoBehaviour
{
    [SerializeField] private GameStateId initialState = GameStateId.Boot;
    [SerializeField] private bool autoRegisterStates = true;
    [SerializeField] private bool autoInitialize = true;

    private readonly Dictionary<GameStateId, IGameState> _states = new Dictionary<GameStateId, IGameState>();

    public GameStateId CurrentStateId { get; private set; } = GameStateId.None;
    public IGameState CurrentState { get; private set; }

    private void Awake()
    {
        if (autoRegisterStates)
        {
            RegisterStatesOnGameObject();
        }
    }

    private void Start()
    {
        if (autoInitialize && initialState != GameStateId.None)
        {
            Initialize(initialState);
        }
    }

    private void Update()
    {
        if (CurrentState != null)
        {
            CurrentState.Tick(Time.deltaTime);
        }
    }

    public void RegisterState(IGameState state)
    {
        if (state == null)
        {
            return;
        }

        if (_states.ContainsKey(state.Id))
        {
            Debug.LogWarning($"GameStateMachine already has state '{state.Id}'. Overwriting registration.");
        }

        _states[state.Id] = state;
    }

    public void UnregisterState(GameStateId stateId)
    {
        _states.Remove(stateId);
    }

    public bool HasState(GameStateId stateId)
    {
        return _states.ContainsKey(stateId);
    }

    public bool Initialize(GameStateId stateId, string reason = null)
    {
        if (stateId == GameStateId.None)
        {
            Debug.LogWarning("GameStateMachine cannot initialize to None.");
            return false;
        }

        if (CurrentStateId != GameStateId.None)
        {
            Debug.LogWarning($"GameStateMachine is already initialized to {CurrentStateId}.");
            return false;
        }

        return TransitionTo(stateId, reason);
    }

    public bool RequestStateChange(GameStateId stateId, string reason = null)
    {
        if (stateId == CurrentStateId)
        {
            return false;
        }

        EventBus<GameStateChangeRequestedEvent>.Publish(
            new GameStateChangeRequestedEvent(CurrentStateId, stateId, reason)
        );

        return TransitionTo(stateId, reason);
    }

    public bool TransitionTo(GameStateId stateId, string reason = null)
    {
        if (stateId == CurrentStateId)
        {
            return false;
        }

        if (!_states.TryGetValue(stateId, out var nextState))
        {
            Debug.LogError($"GameStateMachine does not contain state '{stateId}'.");
            return false;
        }

        var transition = new GameStateTransition(CurrentStateId, stateId, reason);
        CurrentState?.OnExit(transition);

        var previousState = CurrentStateId;
        CurrentStateId = stateId;
        CurrentState = nextState;

        CurrentState.OnEnter(transition);

        EventBus<GameStateChangedEvent>.Publish(
            new GameStateChangedEvent(previousState, stateId, reason)
        );

        return true;
    }

    private void RegisterStatesOnGameObject()
    {
        var behaviours = GetComponents<MonoBehaviour>();
        foreach (var behaviour in behaviours)
        {
            if (behaviour is IGameState state)
            {
                RegisterState(state);
            }
        }
    }
}
