using UnityEngine;
using UnityEngine.Events;

public abstract class GameEventListener<T, TEvent, TUnityEvent> : MonoBehaviour, IGameEventListener<T>
    where TEvent : GameEvent<T>
    where TUnityEvent : UnityEvent<T>
{
    [SerializeField] private TEvent gameEvent;
    [SerializeField] private TUnityEvent response;

    private void OnEnable()
    {
        if (gameEvent != null)
            gameEvent.RegisterListener(this);
    }

    private void OnDisable()
    {
        if (gameEvent != null)
            gameEvent.UnregisterListener(this);
    }

    public void OnEventRaised(T value)
    {
        response?.Invoke(value);
    }
}
