/// <summary>
/// Interface for objects that can block movement.
/// </summary>
public interface IBlocksMovement
{
    /// <summary>
    /// Checks if this object blocks movement for the given GridThing instance.
    /// </summary>
    bool BlocksMovement(GridThingInstance inst);
}
