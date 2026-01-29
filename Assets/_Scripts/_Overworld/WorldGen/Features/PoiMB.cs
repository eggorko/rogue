using UnityEngine;
using UnityEngine.Tilemaps;

namespace Rogue.WorldGen
{
    /// <summary>
    /// MonoBehaviour that holds a <see cref="PoiInstance"/> and displays it with a SpriteRenderer on a child.
    /// Position is the root (bottom-left) tile; footprint size extends right and up.
    /// Grid is 16x16 pixels per tile; world scale assumes 1 unit = 1 tile by default.
    /// </summary>
    public sealed class PoiMB : MonoBehaviour
    {
        public const int PixelsPerTile = 16;

        [Header("Data")]
        [SerializeField] private PoiInstance _poiInstance;

        [Header("Grid")]
        [Tooltip("World units per tile (e.g. 1 if 1 tile = 1 unit).")]
        [Min(0.0001f)] public float tileWorldSize = 1f;

        private SpriteRenderer _spriteRenderer;

        public PoiInstance PoiInstance
        {
            get => _poiInstance;
            set
            {
                _poiInstance = value;
                ApplyFootprintToSprite();
            }
        }

        private void OnValidate()
        {
            if (_spriteRenderer == null)
                CacheSpriteRenderer();
            if (_spriteRenderer != null && _poiInstance.size.x >= 1 && _poiInstance.size.y >= 1)
                ApplyFootprintToSprite();
        }

        /// <summary>Prefer SpriteRenderer on a child so we can offset it without moving the root.</summary>
        private void CacheSpriteRenderer()
        {
            foreach (Transform child in transform)
            {
                var sr = child.GetComponent<SpriteRenderer>();
                if (sr != null)
                {
                    _spriteRenderer = sr;
                    return;
                }
            }
            _spriteRenderer = GetComponent<SpriteRenderer>();
        }

        /// <summary>
        /// Snaps this object's position to the 16x16 tile grid.
        /// Root (bottom-left) tile position is used; position is floored to tile coordinates.
        /// </summary>
        public void SnapToGrid()
        {
            Vector3 pos = transform.position;
            float s = tileWorldSize;
            transform.position = new Vector3(
                Mathf.Floor(pos.x / s) * s,
                Mathf.Floor(pos.y / s) * s,
                pos.z
            );
        }

        /// <summary>
        /// Sets position from POI tile coordinates (root = bottom-left), then applies footprint and snaps.
        /// </summary>
        public void ApplyFromPoiInstance(PoiInstance instance)
        {
            _poiInstance = instance;
            transform.position = new Vector3(instance.position.x * tileWorldSize, instance.position.y * tileWorldSize, transform.position.z);
            ApplyFootprintToSprite();
            SnapToGrid();
        }

        /// <summary>
        /// Configures the SpriteRenderer draw mode and size from <see cref="PoiInstance.size"/>.
        /// Root tile is bottom-left; size extends right (x) and up (y).
        /// </summary>
        public void ApplyFootprintToSprite()
        {
            if (_spriteRenderer == null) CacheSpriteRenderer();
            if (_spriteRenderer == null) return;

            if (_poiInstance.tile is Tile tile)
                _spriteRenderer.sprite = tile.sprite;

            Vector2Int size = _poiInstance.size;
            if (size.x < 1) size.x = 1;
            if (size.y < 1) size.y = 1;

            float w = size.x * tileWorldSize;
            float h = size.y * tileWorldSize;

            if (size.x == 1 && size.y == 1)
            {
                _spriteRenderer.drawMode = SpriteDrawMode.Simple;
                _spriteRenderer.size = new Vector2(w, h);
            }
            else
            {
                _spriteRenderer.drawMode = SpriteDrawMode.Sliced;
                _spriteRenderer.size = new Vector2(w, h);
                _spriteRenderer.tileMode = SpriteTileMode.Continuous;
            }

            if (_spriteRenderer.transform != transform)
                _spriteRenderer.transform.localPosition = new Vector3(w * 0.5f, h * 0.5f, 0f);
        }
    }
}
