using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine.SceneManagement;

public interface ISceneLoader
{
    Task LoadSceneAsync(string scenePath, bool setActive = true);

    Task UnloadSceneAsync(string scenePath);

    bool IsSceneLoaded(string scenePath);

    IReadOnlyCollection<Scene> GetLoadedScenes();

    IReadOnlyCollection<string> GetScenePathsAt(string pathPrefix);
}
