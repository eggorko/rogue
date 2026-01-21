public struct SceneUnloadProgressEvent
{
    public string SceneName { get; }
    public float Progress { get; }

    public SceneUnloadProgressEvent(string sceneName, float progress)
    {
        SceneName = sceneName;
        Progress = progress;
    }
}
