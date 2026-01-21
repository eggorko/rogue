using UnityEngine.SceneManagement;

public struct SceneLoadRequestedEvent
{
    public string SceneName { get; }
    public SceneLoadMode Mode { get; }
    public bool SetActiveScene { get; }

    public SceneLoadRequestedEvent(string sceneName, SceneLoadMode mode, bool setActiveScene)
    {
        SceneName = sceneName;
        Mode = mode;
        SetActiveScene = setActiveScene;
    }
}
