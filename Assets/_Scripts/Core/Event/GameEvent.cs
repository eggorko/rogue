using System.Collections.Generic;
using UnityEngine;

public abstract class GameEventBase : ScriptableObject { }

[CreateAssetMenu(menuName = "Rogue/Core/Events/GameEvent")]
public class GameEvent : GameEventBase
{
    private readonly List<IGameEventListener> _listeners = new();

    public void Raise()
    {
        for (int i = _listeners.Count - 1; i >= 0; i--)
            _listeners[i].OnEventRaised();
    }

    public void RegisterListener(IGameEventListener listener)
    {
        if (listener == null) return;
        if (_listeners.Contains(listener)) return;
        _listeners.Add(listener);
    }

    public void UnregisterListener(IGameEventListener listener)
    {
        if (listener == null) return;
        _listeners.Remove(listener);
    }

#if UNITY_EDITOR
    private void OnDisable() => _listeners.Clear();
#endif
}

public abstract class GameEvent<T> : GameEventBase
{
    private readonly List<IGameEventListener<T>> _listeners = new();

    public void Raise(T value)
    {
        for (int i = _listeners.Count - 1; i >= 0; i--)
            _listeners[i].OnEventRaised(value);
    }

    public void RegisterListener(IGameEventListener<T> listener)
    {
        if (listener == null) return;
        if (_listeners.Contains(listener)) return;
        _listeners.Add(listener);
    }

    public void UnregisterListener(IGameEventListener<T> listener)
    {
        if (listener == null) return;
        _listeners.Remove(listener);
    }

#if UNITY_EDITOR
    private void OnDisable() => _listeners.Clear();
#endif
}
