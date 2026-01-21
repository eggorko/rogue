using UnityEngine.SceneManagement;

public struct SceneLoadProgressEvent
{
    public string SceneName { get; }
    public SceneLoadMode Mode { get; }
    public float Progress { get; }

    public SceneLoadProgressEvent(string sceneName, SceneLoadMode mode, float progress)
    {
        SceneName = sceneName;
        Mode = mode;
        Progress = progress;
    }
}
