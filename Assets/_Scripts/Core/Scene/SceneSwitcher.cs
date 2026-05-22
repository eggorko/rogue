using System;
using System.Threading.Tasks;
using UnityEngine;

public class SceneSwitcher : MonoBehaviour
{
    public string initialScene = "MainMenu";

    private Func<SceneSwitchEvent, Task<bool>> _sceneSwitchHandler;

    public void Awake()
    {
        _sceneSwitchHandler = HandleSceneSwitchRequest;
        RequestBus<SceneSwitchEvent, bool>.RegisterHandler(_sceneSwitchHandler);
        EventBus<SceneSwitchEvent>.Subscribe(OnSceneSwitch);
        EventBus<UnloadSceneEvent>.Subscribe(OnUnloadScene);
    }

    private void OnDestroy()
    {
        if (_sceneSwitchHandler != null)
            RequestBus<SceneSwitchEvent, bool>.UnregisterHandler(_sceneSwitchHandler);
    }

    async void Start()
    {
        await SceneLoader.Instance.TryLoad(initialScene);
    }

    private async Task<bool> HandleSceneSwitchRequest(SceneSwitchEvent evt)
    {
        return await SceneLoader.Instance.TryLoad(evt.SceneName);
    }

    private async void OnSceneSwitch(SceneSwitchEvent evt)
    {
        await SceneLoader.Instance.TryLoad(evt.SceneName, evt.setActive);
    }

    private async void OnUnloadScene(UnloadSceneEvent evt)
    {
        await SceneLoader.Instance.TryUnloadScene(evt.SceneName);
    }

    public async void SwitchScene(string sceneName)
    {
        await SceneLoader.Instance.TryLoad(sceneName, true);
    }
}
