using UnityEngine;
using UnityEngine.Events;

public class StringGameEventListener : GameEventListener<string, StringGameEvent, UnityEvent<string>> { 

    public void OnEventRaised(string value)
    {
        Debug.Log("StringGameEventListener: " + value);
        base.OnEventRaised(value);
    }
}
