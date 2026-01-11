using System;
using UnityEngine;

[Serializable]
public readonly struct GridPosition : IEquatable<GridPosition>
{
    public readonly int x;
    public readonly int y;

    public GridPosition(int x, int y)
    {
        this.x = x;
        this.y = y;
    } 

    // ---- Common Presets ----
    public static readonly GridPosition Zero = new GridPosition(0, 0);
    public static readonly GridPosition Up    = new GridPosition(0, 1);
    public static readonly GridPosition Down  = new GridPosition(0, -1);
    public static readonly GridPosition Left  = new GridPosition(-1, 0);
    public static readonly GridPosition Right = new GridPosition(1, 0);

    // ---- Conversions ----
    public Vector2Int ToVector2Int() => new Vector2Int(x, y);
    public Vector3Int ToVector3Int() => new Vector3Int(x, y, 0);

    public static GridPosition FromVector2Int(Vector2Int v)
        => new GridPosition(v.x, v.y);

    // ---- Arithmetic ----
    public static GridPosition operator +(GridPosition a, GridPosition b)
        => new GridPosition(a.x + b.x, a.y + b.y);

    public static GridPosition operator -(GridPosition a, GridPosition b)
        => new GridPosition(a.x - b.x, a.y - b.y);

    public static GridPosition operator *(GridPosition a, int scalar)
        => new GridPosition(a.x * scalar, a.y * scalar);

    // ---- Equality ----
    public bool Equals(GridPosition other)
        => x == other.x && y == other.y;

    public override bool Equals(object obj)
        => obj is GridPosition other && Equals(other);

    public override int GetHashCode()
        => unchecked((x * 397) ^ y);

    public static bool operator ==(GridPosition a, GridPosition b)
        => a.Equals(b);

    public static bool operator !=(GridPosition a, GridPosition b)
        => !a.Equals(b);

    // ---- Utilities ----
    public int ManhattanDistance(GridPosition other)
        => Mathf.Abs(x - other.x) + Mathf.Abs(y - other.y);

    public override string ToString()
        => $"({x}, {y})";
}
