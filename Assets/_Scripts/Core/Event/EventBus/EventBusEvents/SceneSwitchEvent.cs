using UnityEngine;

public struct SceneSwitchEvent
{
    public string SceneName { get; }
    public bool setActive { get; }
        public SceneSwitchEvent(string sceneName, bool setActive)
    {
        Debug.Log("SceneSwitchEvent: " + sceneName);
        SceneName = sceneName;
        this.setActive = setActive;
    }
}
