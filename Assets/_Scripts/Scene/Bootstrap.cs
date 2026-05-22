using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Bootstrap : MonoBehaviour
{
    [Tooltip("Scenes to load in order (additive). Use scene name or path.")]
    public List<string> initialScenes = new List<string>();

    void Start()
    {
        StartCoroutine(LoadInitialScenes());
    }

    private IEnumerator LoadInitialScenes()
    {
        for (int i = 0; i < initialScenes.Count; i++)
        {
            string sceneNameOrPath = initialScenes[i];
            if (string.IsNullOrEmpty(sceneNameOrPath))
                continue;   

            AsyncOperation op = SceneManager.LoadSceneAsync(sceneNameOrPath, LoadSceneMode.Additive);
            if (op == null)
            {
                Debug.LogWarning($"[Bootstrap] Failed to load scene: {sceneNameOrPath}");
                continue;
            }

            yield return op;
        }
    }
}
