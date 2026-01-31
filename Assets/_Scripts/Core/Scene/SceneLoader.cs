using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour, ISceneLoader
{
    private static SceneLoader _instance;
    
    public string sceneFolderPath = "Assets/Scenes";

    public GameEvent onSceneLoaded;
    
    private readonly HashSet<Scene> _loadedScenes = new HashSet<Scene>();
    
    public static SceneLoader Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindFirstObjectByType<SceneLoader>();
                if (_instance == null)
                {
                    GameObject go = new GameObject("SceneLoader");
                    _instance = go.AddComponent<SceneLoader>();
                }
            }
            return _instance;
        }
    }
    
    private void Awake()
    {
        if (_instance == null)
        {
            _instance = this;
        }
        else if (_instance != this)
        {
            Destroy(gameObject);
        }
    }

    public void Start()
    {
        //onSceneLoaded.Raise();
    }
    
    public async Task<bool> TryLoad(string sceneName, bool setActive = true)
    {
        IReadOnlyCollection<string> scenePaths = GetScenePathsAt(sceneFolderPath);
        
        foreach (string scenePath in scenePaths)
        {
            int lastSlashIndex = scenePath.LastIndexOf('/');
            string fileNameWithExt = lastSlashIndex >= 0 
                ? scenePath.Substring(lastSlashIndex + 1) 
                : scenePath;
            
            string fileName = fileNameWithExt.EndsWith(".unity") 
                ? fileNameWithExt.Substring(0, fileNameWithExt.Length - 6) 
                : fileNameWithExt;
            
            if (string.Equals(fileName, sceneName, System.StringComparison.OrdinalIgnoreCase))
            {
                await LoadSceneAsync(scenePath, setActive);
                return true;
            }
        }
        
        return false;
    }
    
    public async Task<bool> TryUnloadScene(string sceneName)
    {
        IReadOnlyCollection<string> scenePaths = GetScenePathsAt(sceneFolderPath);
        
        foreach (string scenePath in scenePaths)
        {
            int lastSlashIndex = scenePath.LastIndexOf('/');
            string fileNameWithExt = lastSlashIndex >= 0 
                ? scenePath.Substring(lastSlashIndex + 1) 
                : scenePath;
            
            string fileName = fileNameWithExt.EndsWith(".unity") 
                ? fileNameWithExt.Substring(0, fileNameWithExt.Length - 6) 
                : fileNameWithExt;
            
            if (string.Equals(fileName, sceneName, System.StringComparison.OrdinalIgnoreCase))
            {
                await UnloadSceneAsync(scenePath);
                return true;
            }
        }
        
        return false;
    }
    
    public async Task LoadSceneAsync(string scenePath, bool setActive = true)
    {
        string fullPath = scenePath;
        if (!string.IsNullOrEmpty(sceneFolderPath) && !scenePath.StartsWith(sceneFolderPath))
        {
            fullPath = $"{sceneFolderPath}/{scenePath}";
        }
        
        if (!fullPath.EndsWith(".unity"))
        {
            fullPath += ".unity";
        }
        
        if (IsSceneLoaded(fullPath))
        {
            return;
        }
        
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(fullPath, LoadSceneMode.Additive);
        
        while (!asyncLoad.isDone)
        {
            await Task.Yield();
        }
        
        Scene loadedScene = SceneManager.GetSceneByPath(fullPath);
        if (loadedScene.IsValid())
        {
            _loadedScenes.Add(loadedScene);
            
            if (setActive)
            {
                SceneManager.SetActiveScene(loadedScene);
            }
        }
    }
    
    public async Task UnloadSceneAsync(string scenePath)
    {
        string fullPath = scenePath;
        if (!string.IsNullOrEmpty(sceneFolderPath) && !scenePath.StartsWith(sceneFolderPath))
        {
            fullPath = $"{sceneFolderPath}/{scenePath}";
        }
        
        if (!fullPath.EndsWith(".unity"))
        {
            fullPath += ".unity";
        }
        
        Scene scene = SceneManager.GetSceneByPath(fullPath);
        if (!scene.IsValid() || !scene.isLoaded)
        {
            return;
        }
        
        AsyncOperation asyncUnload = SceneManager.UnloadSceneAsync(scene);
        
        while (!asyncUnload.isDone)
        {
            await Task.Yield();
        }
        
        _loadedScenes.Remove(scene);
    }
    
    public bool IsSceneLoaded(string scenePath)
    {
        string fullPath = scenePath;
        if (!string.IsNullOrEmpty(sceneFolderPath) && !scenePath.StartsWith(sceneFolderPath))
        {
            fullPath = $"{sceneFolderPath}/{scenePath}";
        }
        
        if (!fullPath.EndsWith(".unity"))
        {
            fullPath += ".unity";
        }
        
        Scene scene = SceneManager.GetSceneByPath(fullPath);
        return scene.IsValid() && scene.isLoaded;
    }
    
    public IReadOnlyCollection<Scene> GetLoadedScenes()
    {
        _loadedScenes.RemoveWhere(scene => !scene.IsValid() || !scene.isLoaded);
        return _loadedScenes.ToList().AsReadOnly();
    }
    
    public IReadOnlyCollection<string> GetScenePathsAt(string pathPrefix)
    {
        List<string> scenePaths = new List<string>();
        
        string normalizedPrefix = pathPrefix.Replace("Assets/", "").Replace(".unity", "");
        string folderPath = Path.Combine(Application.dataPath, normalizedPrefix);
        
        if (!Directory.Exists(folderPath))
        {
            return scenePaths.AsReadOnly();
        }
        
        string[] unityFiles = Directory.GetFiles(folderPath, "*.unity", SearchOption.AllDirectories);
        
        foreach (string fullPath in unityFiles)
        {
            string relativePath = fullPath.Replace(Application.dataPath, "Assets").Replace("\\", "/");
            
            scenePaths.Add(relativePath);
        }
        
        return scenePaths.AsReadOnly();
    }
}
