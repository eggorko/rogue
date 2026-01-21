using UnityEngine.SceneManagement;

public struct SceneLoadStartedEvent
{
    public string SceneName { get; }
    public SceneLoadMode Mode { get; }
    public bool SetActiveScene { get; }

    public SceneLoadStartedEvent(string sceneName, SceneLoadMode mode, bool setActiveScene)
    {
        SceneName = sceneName;
        Mode = mode;
        SetActiveScene = setActiveScene;
    }
}
