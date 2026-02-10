using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(UIDocument))]
public sealed class MainMenuController : MonoBehaviour
{
    private Button _btnPlay;
    private Button _btnOptions;
    private Button _btnQuit;
    public StringGameEvent _stringGameEvent;

    public StringGameEvent onMusicChanged;
    public StringGameEvent onPlayClicked;
    
    private void OnEnable()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;

        _btnPlay = root.Q<Button>("btnPlay");
        _btnOptions = root.Q<Button>("btnOptions");
        _btnQuit = root.Q<Button>("btnQuit");

        _btnPlay.clicked += OnPlayClickedEvent;
        _btnOptions.clicked += OnPlayClickedEvent;
        _btnQuit.clicked += OnPlayClickedEvent;

        _btnPlay.clicked += OnPlayClicked;
        _btnOptions.clicked += OnOptionsClicked;
        _btnQuit.clicked += OnQuitClicked;
    }

    public void Start(){
        onMusicChanged.Raise("Menu");
    }

    private void OnDisable()
    {
        // Avoid leaks/double wiring when domain reload or enable/disable happens
        if (_btnPlay != null) {_btnPlay.clicked -= OnPlayClicked;
        _btnPlay.clicked -= OnPlayClickedEvent;}
        if (_btnOptions != null) {_btnOptions.clicked -= OnOptionsClicked;
        _btnOptions.clicked -= OnPlayClickedEvent;}
        if (_btnQuit != null) {_btnQuit.clicked -= OnQuitClicked;
        _btnQuit.clicked -= OnPlayClickedEvent;}
        onMusicChanged.Raise(null);
    }

    private void OnPlayClicked()
    {
        _stringGameEvent.Raise("GameWorld");
       EventBus<UnloadSceneEvent>.Publish(new UnloadSceneEvent("MainMenu"));
       //EventBus<SceneSwitchEvent>.Publish(new SceneSwitchEvent("UI", true));
       //_stringGameEvent.Raise("UI");
    }

    public void OnPlayClickedEvent()
    {
        onPlayClicked.Raise("Click");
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
