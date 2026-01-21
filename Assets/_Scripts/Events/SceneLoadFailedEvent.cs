public struct SceneLoadFailedEvent
{
    public string SceneName { get; }
    public string Reason { get; }

    public SceneLoadFailedEvent(string sceneName, string reason)
    {
        SceneName = sceneName;
        Reason = reason;
    }
}
