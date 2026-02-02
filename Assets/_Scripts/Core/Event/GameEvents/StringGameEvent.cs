using UnityEngine;

[CreateAssetMenu(menuName = "Rogue/Core/Events/String Game Event")]
public class StringGameEvent : GameEvent<string> {

    public void Raise(string value)
    {   
        Debug.Log("StringGameEvent: " + value);
        base.Raise(value);
    }
 }
