public struct SceneUnloadRequestedEvent
{
    public string SceneName { get; }

    public SceneUnloadRequestedEvent(string sceneName)
    {
        SceneName = sceneName;
    }
}
