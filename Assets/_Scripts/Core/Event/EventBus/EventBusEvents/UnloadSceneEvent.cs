
public struct UnloadSceneEvent {

    public string SceneName { get; }

    public UnloadSceneEvent(string sceneName)
    {
        SceneName = sceneName;
    }
}