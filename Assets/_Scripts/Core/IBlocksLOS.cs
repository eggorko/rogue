/// <summary>
/// Interface for objects that can block line of sight.
/// </summary>
public interface IBlocksLOS
{
    /// <summary>
    /// Checks if this object blocks line of sight for the given GridThing instance.
    /// </summary>
    bool BlocksLOS(GridThingInstance inst);
}
