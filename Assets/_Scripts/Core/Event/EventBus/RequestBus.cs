using System;
using System.Threading.Tasks;
using UnityEngine;

/// <summary>
/// Request/response bus: one handler per TRequest returns Task TResult.
/// Use for operations that need a result (e.g. scene switch success/failure).
/// </summary>
public static class RequestBus<TRequest, TResult>
{
    private static Func<TRequest, Task<TResult>> _handler;

    /// <summary>
    /// Register the single handler for this request type. Overwrites any previous handler.
    /// </summary>
    public static void RegisterHandler(Func<TRequest, Task<TResult>> handler)
    {
        _handler = handler;
    }

    /// <summary>
    /// Unregister the handler. Call from OnDestroy to avoid stale references.
    /// </summary>
    public static void UnregisterHandler(Func<TRequest, Task<TResult>> handler)
    {
        if (_handler == handler)
            _handler = null;
    }

    /// <summary>
    /// Send a request and await the result. Returns default(TResult) if no handler is registered.
    /// </summary>
    public static async Task<TResult> RequestAsync(TRequest request)
    {
        if (_handler == null)
        {
            //Debug.LogWarning($"{nameof(RequestBus)}<{typeof(TRequest).Name},{typeof(TResult).Name}>: no handler registered.");
            return default;
        }

        try
        {
            return await _handler(request);
        }
        catch (Exception ex)
        {
            Debug.LogException(ex);
            return default;
        }
    }

    /// <summary>
    /// Remove the handler. Useful on scene reload or domain reload.
    /// </summary>
    public static void Clear()
    {
        _handler = null;
    }

    /// <summary>
    /// True if a handler is currently registered.
    /// </summary>
    public static bool HasHandler => _handler != null;
}
