using UnityEngine;

public struct SceneSwitchEvent
{
    public string SceneName { get; }
        public SceneSwitchEvent(string sceneName)
    {
        Debug.Log("SceneSwitchEvent: " + sceneName);
        SceneName = sceneName;
    }
}
