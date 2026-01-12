using NUnit.Framework;

public enum TileType {
    Void,
    Ground
}

public class TileData {
      public TileType type;

      public bool isWalkable;
}