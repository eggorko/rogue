using UnityEngine.SceneManagement;

public struct SceneLoadedEvent
{
    public Scene Scene { get; }
    public SceneLoadMode Mode { get; }
    public bool SetActive { get; }

    public SceneLoadedEvent(Scene scene, SceneLoadMode mode, bool setActive)
    {
        Scene = scene;
        Mode = mode;
        SetActive = setActive;
    }
}
