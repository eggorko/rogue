using UnityEngine.SceneManagement;

public struct SceneLoadCompletedEvent
{
    public string SceneName { get; }
    public SceneLoadMode Mode { get; }
    public bool SetActiveScene { get; }

    public SceneLoadCompletedEvent(string sceneName, SceneLoadMode mode, bool setActiveScene)
    {
        SceneName = sceneName;
        Mode = mode;
        SetActiveScene = setActiveScene;
    }
}
