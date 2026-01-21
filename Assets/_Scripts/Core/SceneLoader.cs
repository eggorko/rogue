using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class SceneLoader
{
    private struct SceneLoadRequest
    {
        public SceneLoadMode Mode { get; }
        public bool SetActive { get; }

        public SceneLoadRequest(SceneLoadMode mode, bool setActive)
        {
            Mode = mode;
            SetActive = setActive;
        }
    }

    private static readonly Dictionary<string, SceneLoadRequest> PendingRequests = new Dictionary<string, SceneLoadRequest>();
    private static bool _initialized;

    public static AsyncOperation LoadScene(string sceneName, SceneLoadMode mode = SceneLoadMode.Replace, bool setActive = true)
    {
        EnsureInitialized();

        if (string.IsNullOrWhiteSpace(sceneName))
        {
            EventBus<SceneLoadFailedEvent>.Publish(new SceneLoadFailedEvent(sceneName, "Scene name is null or empty."));
            return null;
        }

        if (!Application.CanStreamedLevelBeLoaded(sceneName))
        {
            EventBus<SceneLoadFailedEvent>.Publish(new SceneLoadFailedEvent(sceneName, "Scene cannot be loaded. Check build settings."));
            return null;
        }

        PendingRequests[sceneName] = new SceneLoadRequest(mode, setActive);
        EventBus<SceneLoadRequestedEvent>.Publish(new SceneLoadRequestedEvent(sceneName, mode, setActive));

        var unityMode = mode == SceneLoadMode.Additive ? LoadSceneMode.Additive : LoadSceneMode.Single;
        var operation = SceneManager.LoadSceneAsync(sceneName, unityMode);

        if (operation == null)
        {
            PendingRequests.Remove(sceneName);
            EventBus<SceneLoadFailedEvent>.Publish(new SceneLoadFailedEvent(sceneName, "LoadSceneAsync returned null."));
        }

        return operation;
    }

    public static AsyncOperation UnloadScene(string sceneName)
    {
        EnsureInitialized();

        if (string.IsNullOrWhiteSpace(sceneName))
        {
            EventBus<SceneLoadFailedEvent>.Publish(new SceneLoadFailedEvent(sceneName, "Scene name is null or empty."));
            return null;
        }

        var scene = SceneManager.GetSceneByName(sceneName);
        if (!scene.IsValid() || !scene.isLoaded)
        {
            EventBus<SceneLoadFailedEvent>.Publish(new SceneLoadFailedEvent(sceneName, "Scene is not loaded."));
            return null;
        }

        EventBus<SceneUnloadRequestedEvent>.Publish(new SceneUnloadRequestedEvent(sceneName));
        return SceneManager.UnloadSceneAsync(sceneName);
    }

    private static void EnsureInitialized()
    {
        if (_initialized)
        {
            return;
        }

        _initialized = true;
        SceneManager.sceneLoaded += OnSceneLoaded;
        SceneManager.sceneUnloaded += OnSceneUnloaded;
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        var setActive = true;
        var loadMode = mode == LoadSceneMode.Additive ? SceneLoadMode.Additive : SceneLoadMode.Replace;

        if (PendingRequests.TryGetValue(scene.name, out var request))
        {
            loadMode = request.Mode;
            setActive = request.SetActive;
            PendingRequests.Remove(scene.name);
        }

        if (setActive)
        {
            SceneManager.SetActiveScene(scene);
        }

        EventBus<SceneLoadedEvent>.Publish(new SceneLoadedEvent(scene, loadMode, setActive));
    }

    private static void OnSceneUnloaded(Scene scene)
    {
        EventBus<SceneUnloadedEvent>.Publish(new SceneUnloadedEvent(scene));
    }
}
