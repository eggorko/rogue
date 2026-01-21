public struct SceneLoadFailedEvent
{
    public string SceneName { get; }
    public string Error { get; }

    public SceneLoadFailedEvent(string sceneName, string error)
    {
        SceneName = sceneName;
        Error = error;
    }
}
