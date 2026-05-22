using UnityEngine;

namespace Rogue.WorldGen.DebugView
{
    public static class DebugSpriteFactory
    {
        private static Sprite _whiteSprite;

        public static Sprite GetWhiteSprite()
        {
            if (_whiteSprite != null) return _whiteSprite;

            var tex = new Texture2D(1, 1, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Point;
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.SetPixel(0, 0, Color.white);
            tex.Apply();

            _whiteSprite = Sprite.Create(
                tex,
                new Rect(0, 0, 1, 1),
                new Vector2(0.5f, 0.5f),
                pixelsPerUnit: 1f
            );

            _whiteSprite.name = "RuntimeWhiteDebugSprite";
            return _whiteSprite;
        }
    }
}
