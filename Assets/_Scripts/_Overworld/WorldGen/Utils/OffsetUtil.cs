using UnityEngine;

namespace Rogue.WorldGen
{
    public static class OffsetUtil
    {
        /// <summary>
        /// Returns the offset to center a grid of the given size at origin (0,0).
        /// E.g. size (width, height) -> (-width/2, -height/2).
        /// </summary>
        public static Vector2 GetCenterOffset(Vector2 size)
        {
            return new Vector2(-size.x / 2f, -size.y / 2f);
        }
    }
}
