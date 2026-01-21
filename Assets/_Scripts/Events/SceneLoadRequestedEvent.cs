public struct SceneLoadRequestedEvent
{
    public string SceneName { get; }
    public SceneLoadMode Mode { get; }
    public bool SetActive { get; }

    public SceneLoadRequestedEvent(string sceneName, SceneLoadMode mode, bool setActive)
    {
        SceneName = sceneName;
        Mode = mode;
        SetActive = setActive;
    }
}
