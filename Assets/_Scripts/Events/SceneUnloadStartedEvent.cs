public struct SceneUnloadStartedEvent
{
    public string SceneName { get; }

    public SceneUnloadStartedEvent(string sceneName)
    {
        SceneName = sceneName;
    }
}
