using UnityEngine;

/// <summary>
/// Context information for unlock attempts.
/// </summary>
public struct KeyContext
{
    public Actor Unlocker;
    public int KeyLevel; // The level/power of the key being used
    public string KeyId; // Optional: specific key identifier
    
    public KeyContext(Actor unlocker, int keyLevel = 1, string keyId = null)
    {
        Unlocker = unlocker;
        KeyLevel = keyLevel;
        KeyId = keyId;
    }
}
