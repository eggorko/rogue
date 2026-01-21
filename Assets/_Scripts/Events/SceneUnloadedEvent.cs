using UnityEngine.SceneManagement;

public struct SceneUnloadedEvent
{
    public Scene Scene { get; }

    public SceneUnloadedEvent(Scene scene)
    {
        Scene = scene;
    }
}
