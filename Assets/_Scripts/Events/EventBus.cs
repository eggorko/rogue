using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Simple static EventBus for Unity game development.
/// Allows decoupled communication between game components.
/// </summary>
public static class EventBus
{
    private static Dictionary<Type, List<IEventSubscriber>> _subscribers = new Dictionary<Type, List<IEventSubscriber>>();

    /// <summary>
    /// Subscribe to an event type.
    /// </summary>
    /// <typeparam name="T">The event type to subscribe to</typeparam>
    /// <param name="callback">The callback to invoke when the event is published</param>
    public static void Subscribe<T>(Action<T> callback) where T : IEvent
    {
        Type eventType = typeof(T);
        
        if (!_subscribers.ContainsKey(eventType))
        {
            _subscribers[eventType] = new List<IEventSubscriber>();
        }

        var subscriber = new EventSubscriber<T>(callback);
        _subscribers[eventType].Add(subscriber);
    }

    /// <summary>
    /// Unsubscribe from an event type.
    /// </summary>
    /// <typeparam name="T">The event type to unsubscribe from</typeparam>
    /// <param name="callback">The callback to remove</param>
    public static void Unsubscribe<T>(Action<T> callback) where T : IEvent
    {
        Type eventType = typeof(T);
        
        if (!_subscribers.ContainsKey(eventType))
        {
            return;
        }

        var subscribers = _subscribers[eventType];
        for (int i = subscribers.Count - 1; i >= 0; i--)
        {
            if (subscribers[i] is EventSubscriber<T> subscriber && subscriber.Matches(callback))
            {
                subscribers.RemoveAt(i);
                break;
            }
        }
    }

    /// <summary>
    /// Publish an event to all subscribers.
    /// </summary>
    /// <typeparam name="T">The event type</typeparam>
    /// <param name="eventData">The event data to publish</param>
    public static void Publish<T>(T eventData) where T : IEvent
    {
        Type eventType = typeof(T);
        
        if (!_subscribers.ContainsKey(eventType))
        {
            return;
        }

        var subscribers = _subscribers[eventType];
        for (int i = subscribers.Count - 1; i >= 0; i--)
        {
            try
            {
                if (subscribers[i] is EventSubscriber<T> subscriber)
                {
                    subscriber.Invoke(eventData);
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"Error invoking event subscriber for {eventType.Name}: {e}");
            }
        }
    }

    /// <summary>
    /// Clear all subscribers. Useful for cleanup when switching scenes.
    /// </summary>
    public static void Clear()
    {
        _subscribers.Clear();
    }
}

/// <summary>
/// Marker interface for events.
/// </summary>
public interface IEvent { }

/// <summary>
/// Internal interface for event subscribers.
/// </summary>
internal interface IEventSubscriber { }

/// <summary>
/// Internal implementation of event subscriber.
/// </summary>
internal class EventSubscriber<T> : IEventSubscriber where T : IEvent
{
    private readonly Action<T> _callback;

    public EventSubscriber(Action<T> callback)
    {
        _callback = callback;
    }

    public void Invoke(T eventData)
    {
        _callback?.Invoke(eventData);
    }

    public bool Matches(Action<T> callback)
    {
        return _callback == callback;
    }
}