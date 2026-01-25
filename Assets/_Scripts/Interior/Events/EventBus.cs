using System;
using UnityEngine;
namespace Interior
{
public static class EventBus<TEvent>
{
    // The multicast delegate IS the subscriber list for this TEvent.
    private static event Action<TEvent> _handlers;

    /// <summary>
    /// Subscribe a handler to this event type.
    /// IMPORTANT: Unsubscribe when the subscriber is disabled/destroyed to avoid leaks.
    /// </summary>
    public static void Subscribe(Action<TEvent> handler)
    {
        if (handler == null) return;
        _handlers += handler;
    }

    /// <summary>
    /// Unsubscribe a handler from this event type.
    /// </summary>
    public static void Unsubscribe(Action<TEvent> handler)
    {
        if (handler == null) return;
        _handlers -= handler;
    }

    /// <summary>
    /// Publish an event to all subscribers of this TEvent.
    /// Safe against individual subscriber exceptions (optionally).
    /// </summary>
    public static void Publish(TEvent payload)
    {
        var snapshot = _handlers;
        if (snapshot == null) return;

        // If you prefer "fail fast" (exceptions propagate), replace with: snapshot(payload);
        foreach (var d in snapshot.GetInvocationList())
        {
            try
            {
                ((Action<TEvent>)d).Invoke(payload);
            }
            catch (Exception ex)
            {
                Debug.LogException(ex);
            }
        }
    }

    /// <summary>
    /// Remove all subscribers for this TEvent.
    /// Useful on scene reload, play-mode reset, or when disabling domain reload.
    /// </summary>
    public static void Clear()
    {
        _handlers = null;
    }

    /// <summary>
    /// Introspection/debugging.
    /// </summary>
    public static int SubscriberCount => _handlers?.GetInvocationList().Length ?? 0;
}
}