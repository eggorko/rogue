using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class SceneLoader
{
    private const string RunnerName = "SceneLoader";
    private static SceneLoaderRunner _runner;

    public static void LoadScene(string sceneName, SceneLoadMode mode = SceneLoadMode.Single, bool setActiveScene = true)
    {
        if (string.IsNullOrWhiteSpace(sceneName))
        {
            PublishLoadFailed(sceneName, "Scene name is null or empty.");
            return;
        }

        EventBus<SceneLoadRequestedEvent>.Publish(new SceneLoadRequestedEvent(sceneName, mode, setActiveScene));

        if (!Application.CanStreamedLevelBeLoaded(sceneName))
        {
            PublishLoadFailed(sceneName, $"Scene '{sceneName}' cannot be loaded. Ensure it is in Build Settings.");
            return;
        }

        if (mode == SceneLoadMode.Additive)
        {
            var existingScene = SceneManager.GetSceneByName(sceneName);
            if (existingScene.IsValid() && existingScene.isLoaded)
            {
                PublishLoadFailed(sceneName, $"Scene '{sceneName}' is already loaded.");
                return;
            }
        }

        GetRunner().StartLoad(sceneName, mode, setActiveScene);
    }

    public static void UnloadScene(string sceneName)
    {
        if (string.IsNullOrWhiteSpace(sceneName))
        {
            PublishUnloadFailed(sceneName, "Scene name is null or empty.");
            return;
        }

        EventBus<SceneUnloadRequestedEvent>.Publish(new SceneUnloadRequestedEvent(sceneName));

        var scene = SceneManager.GetSceneByName(sceneName);
        if (!scene.IsValid() || !scene.isLoaded)
        {
            PublishUnloadFailed(sceneName, $"Scene '{sceneName}' is not loaded.");
            return;
        }

        GetRunner().StartUnload(sceneName);
    }

    private static SceneLoaderRunner GetRunner()
    {
        if (_runner != null)
        {
            return _runner;
        }

        _runner = Object.FindObjectOfType<SceneLoaderRunner>();
        if (_runner != null)
        {
            return _runner;
        }

        var runnerObject = new GameObject(RunnerName);
        Object.DontDestroyOnLoad(runnerObject);
        _runner = runnerObject.AddComponent<SceneLoaderRunner>();
        return _runner;
    }

    private static void PublishLoadFailed(string sceneName, string error)
    {
        Debug.LogError(error);
        EventBus<SceneLoadFailedEvent>.Publish(new SceneLoadFailedEvent(sceneName, error));
    }

    private static void PublishUnloadFailed(string sceneName, string error)
    {
        Debug.LogError(error);
        EventBus<SceneUnloadFailedEvent>.Publish(new SceneUnloadFailedEvent(sceneName, error));
    }

    private sealed class SceneLoaderRunner : MonoBehaviour
    {
        public void StartLoad(string sceneName, SceneLoadMode mode, bool setActiveScene)
        {
            StartCoroutine(LoadSceneRoutine(sceneName, mode, setActiveScene));
        }

        public void StartUnload(string sceneName)
        {
            StartCoroutine(UnloadSceneRoutine(sceneName));
        }

        private IEnumerator LoadSceneRoutine(string sceneName, SceneLoadMode mode, bool setActiveScene)
        {
            EventBus<SceneLoadStartedEvent>.Publish(new SceneLoadStartedEvent(sceneName, mode, setActiveScene));

            var operation = SceneManager.LoadSceneAsync(sceneName, mode);
            if (operation == null)
            {
                PublishLoadFailed(sceneName, "LoadSceneAsync returned null.");
                yield break;
            }

            while (!operation.isDone)
            {
                EventBus<SceneLoadProgressEvent>.Publish(
                    new SceneLoadProgressEvent(sceneName, mode, operation.progress)
                );
                yield return null;
            }

            EventBus<SceneLoadProgressEvent>.Publish(new SceneLoadProgressEvent(sceneName, mode, 1f));

            if (setActiveScene)
            {
                var loadedScene = SceneManager.GetSceneByName(sceneName);
                if (loadedScene.IsValid())
                {
                    SceneManager.SetActiveScene(loadedScene);
                }
            }

            EventBus<SceneLoadCompletedEvent>.Publish(
                new SceneLoadCompletedEvent(sceneName, mode, setActiveScene)
            );
        }

        private IEnumerator UnloadSceneRoutine(string sceneName)
        {
            EventBus<SceneUnloadStartedEvent>.Publish(new SceneUnloadStartedEvent(sceneName));

            var operation = SceneManager.UnloadSceneAsync(sceneName);
            if (operation == null)
            {
                PublishUnloadFailed(sceneName, "UnloadSceneAsync returned null.");
                yield break;
            }

            while (!operation.isDone)
            {
                EventBus<SceneUnloadProgressEvent>.Publish(
                    new SceneUnloadProgressEvent(sceneName, operation.progress)
                );
                yield return null;
            }

            EventBus<SceneUnloadProgressEvent>.Publish(new SceneUnloadProgressEvent(sceneName, 1f));
            EventBus<SceneUnloadedEvent>.Publish(new SceneUnloadedEvent(sceneName));
        }
    }
}
