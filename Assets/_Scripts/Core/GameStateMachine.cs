using UnityEngine;

public class GameStateMachine : MonoBehaviour
{
    [SerializeField]
    private GameState initialState = GameState.Boot;

    public GameState CurrentState { get; private set; } = GameState.None;

    private bool _initialized;

    private void Awake()
    {
        Initialize();
    }

    private void OnEnable()
    {
        EventBus<GameStateChangeRequestedEvent>.Subscribe(OnStateChangeRequested);
    }

    private void OnDisable()
    {
        EventBus<GameStateChangeRequestedEvent>.Unsubscribe(OnStateChangeRequested);
    }

    public void Initialize()
    {
        if (_initialized)
        {
            return;
        }

        _initialized = true;
        SetState(initialState, "Initial state");
    }

    public bool SetState(GameState nextState, string reason = null)
    {
        if (nextState == CurrentState)
        {
            return false;
        }

        var previousState = CurrentState;
        CurrentState = nextState;
        EventBus<GameStateChangedEvent>.Publish(new GameStateChangedEvent(previousState, nextState, reason));
        return true;
    }

    private void OnStateChangeRequested(GameStateChangeRequestedEvent evnt)
    {
        SetState(evnt.RequestedState, evnt.Reason);
    }
}
