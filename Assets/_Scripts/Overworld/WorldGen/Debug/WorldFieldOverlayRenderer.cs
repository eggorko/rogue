using UnityEngine;
using UnityEngine.Tilemaps;
using Rogue.WorldGen;

namespace Rogue.WorldGen.DebugView
{
    public sealed class WorldFieldOverlayRenderer
    {
        private readonly Sprite _sprite;

        public WorldFieldOverlayRenderer()
        {
            _sprite = DebugSpriteFactory.GetWhiteSprite();
        }

        public void RenderFieldToTilemap(
            Rogue.WorldGen.WorldMap map,
            Tilemap tilemap,
            WorldFieldOverlayMode mode,
            Vector3Int origin,
            bool clearBeforeRender,
            bool invert = false)
        {
            if (map == null) { Debug.LogError("RenderFieldToTilemap: map is null"); return; }
            if (map.fields == null) { Debug.LogError("RenderFieldToTilemap: map.fields is null (enable keepFieldsOnWorldMap)"); return; }
            if (tilemap == null) { Debug.LogError("RenderFieldToTilemap: tilemap is null"); return; }

            int w = map.width;
            int h = map.height;

            float[] field = mode switch
            {
                WorldFieldOverlayMode.Height => map.fields.heightField,
                WorldFieldOverlayMode.Moisture => map.fields.moistureField,
                WorldFieldOverlayMode.Temperature => map.fields.temperatureField,
                _ => map.fields.heightField
            };

            if (field == null || field.Length != w * h)
            {
                Debug.LogError($"RenderFieldToTilemap: field missing or wrong size for mode={mode}");
                return;
            }

            if (clearBeforeRender)
                tilemap.ClearAllTiles();

            Vector2 offset = OffsetUtil.GetCenterOffset(new Vector2(w, h));
            int offsetX = (int)offset.x;
            int offsetY = (int)offset.y;

            // Optional: tighten bounds so Unity does less internal work.
            tilemap.origin = origin;
            tilemap.size = new Vector3Int(w, h, 1);

            for (int y = 0; y < h; y++)
            {
                int row = y * w;
                for (int x = 0; x < w; x++)
                {
                    int i = row + x;
                    float v = Mathf.Clamp01(field[i]);
                    if (invert) v = 1f - v;

                    // Grayscale mapping
                    var c = new Color(v, v, v, 1f);

                    var tile = RuntimeDebugColorTile.Create(_sprite, c);

                    var cell = new Vector3Int(x + offsetX, y + offsetY, origin.z);
                    tilemap.SetTile(cell, tile);
                }
            }

            tilemap.RefreshAllTiles();
        }
    }
}
