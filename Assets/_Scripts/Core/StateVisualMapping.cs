using System;
using UnityEngine;
using UnityEngine.Tilemaps;

/// <summary>
/// Maps a GridThing state combination to a visual tile.
/// Uses required/forbidden masks and priority for flexible visual resolution.
/// </summary>
[Serializable]
public class StateVisualMapping
{
    [Tooltip("State flags that must be present for this mapping to apply")]
    public GridThingState Required = GridThingState.None;
    
    [Tooltip("State flags that must NOT be present for this mapping to apply")]
    public GridThingState Forbidden = GridThingState.None;
    
    [Tooltip("The tile to display when this mapping matches")]
    public TileBase Tile;
    
    [Tooltip("Higher priority mappings are checked first. Use this to ensure specific states override general ones (e.g., Destroyed should have high priority)")]
    public int Priority = 0;
    
    /// <summary>
    /// Checks if this mapping applies to the given state.
    /// </summary>
    public bool Matches(GridThingState state)
    {
        // Must have all required flags
        if ((state & Required) != Required)
            return false;
        
        // Must not have any forbidden flags
        if ((state & Forbidden) != GridThingState.None)
            return false;
        
        return true;
    }
}
