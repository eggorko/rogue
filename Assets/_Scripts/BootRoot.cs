using System.Threading.Tasks;
using UnityEngine;

public class BootRoot : MonoBehaviour
{
    [SerializeField] private string initialSceneName = "MainMenu";

    private async void Start()
    {
        SceneLoader sceneLoader = SceneLoader.Instance;

        bool staticLoaded = await sceneLoader.TryLoad("Static");
        bool gameLoaded = await sceneLoader.TryLoad("Game");
        bool ui = await sceneLoader.TryLoad("UI");

        if (staticLoaded && gameLoaded)
        {
            await sceneLoader.TryLoad(initialSceneName);
        }
    }
}
