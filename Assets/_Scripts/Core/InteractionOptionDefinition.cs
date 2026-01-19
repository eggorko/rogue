using UnityEngine;

/// <summary>
/// Defines a type of interaction that can be performed on a GridThing.
/// Examples: Open, Close, Lock, Unlock, PickLock, etc.
/// </summary>
[CreateAssetMenu(fileName = "InteractionOptionDefinition", menuName = "Rogue/Interaction Option")]
public class InteractionOptionDefinition : ScriptableObject
{
    [Header("Identity")]
    [Tooltip("Unique identifier for this interaction type")]
    public string Id;
    
    [Tooltip("Display name shown to players (e.g., 'Open', 'Close', 'Pick Lock')")]
    public string DisplayName;
    
    [Tooltip("Optional description of what this interaction does")]
    [TextArea(2, 4)]
    public string Description;
}
