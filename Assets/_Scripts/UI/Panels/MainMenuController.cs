using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(UIDocument))]
public sealed class MainMenuController : MonoBehaviour
{
    //[SerializeField] private string gameplaySceneName = "Game";
    private Button _btnPlay;
    private Button _btnOptions;
    private Button _btnQuit;

    private void OnEnable()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;

        _btnPlay = root.Q<Button>("btnPlay");
        _btnOptions = root.Q<Button>("btnOptions");
        _btnQuit = root.Q<Button>("btnQuit");

        _btnPlay.clicked += OnPlayClicked;
        _btnOptions.clicked += OnOptionsClicked;
        _btnQuit.clicked += OnQuitClicked;
    }

    private void OnDisable()
    {
        // Avoid leaks/double wiring when domain reload or enable/disable happens
        if (_btnPlay != null) _btnPlay.clicked -= OnPlayClicked;
        if (_btnOptions != null) _btnOptions.clicked -= OnOptionsClicked;
        if (_btnQuit != null) _btnQuit.clicked -= OnQuitClicked;
    }

    private void OnPlayClicked()
    {
       EventBus<SceneSwitchEvent>.Publish(new SceneSwitchEvent("MapGenerator"));
       EventBus<UnloadSceneEvent>.Publish(new UnloadSceneEvent("MainMenu"));
       EventBus<SceneSwitchEvent>.Publish(new SceneSwitchEvent("UI"));
    }

    private void OnOptionsClicked()
    {
        Debug.Log("Options clicked (we'll implement a screen next).");
    }

    private void OnQuitClicked()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
