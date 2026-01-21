public struct SceneUnloadedEvent
{
    public string SceneName { get; }

    public SceneUnloadedEvent(string sceneName)
    {
        SceneName = sceneName;
    }
}
