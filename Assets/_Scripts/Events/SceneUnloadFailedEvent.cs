public struct SceneUnloadFailedEvent
{
    public string SceneName { get; }
    public string Error { get; }

    public SceneUnloadFailedEvent(string sceneName, string error)
    {
        SceneName = sceneName;
        Error = error;
    }
}
