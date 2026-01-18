using System.Collections.Generic;

/// <summary>
/// Interface for objects that can contain items/loot.
/// </summary>
public interface IContainer
{
    /// <summary>
    /// Gets the loot/inventory reference for this container.
    /// Returns null if empty or not applicable.
    /// </summary>
    List<object> GetContents();
    
    /// <summary>
    /// Checks if the container has any contents.
    /// </summary>
    bool HasContents();
}
