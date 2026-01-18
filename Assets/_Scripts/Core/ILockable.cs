/// <summary>
/// Interface for objects that can be locked/unlocked.
/// </summary>
public interface ILockable
{
    /// <summary>
    /// Whether the object is currently locked.
    /// </summary>
    bool IsLocked { get; }
    
    /// <summary>
    /// Attempts to unlock the object with the given key context.
    /// Returns true if successful.
    /// </summary>
    bool TryUnlock(KeyContext ctx);
}
