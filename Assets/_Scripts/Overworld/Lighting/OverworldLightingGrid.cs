using System.Collections.Generic;
using Rogue.WorldGen;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Rogue.Overworld.Lighting
{
    [AddComponentMenu("Rogue/Overworld/Lighting/Lighting Grid")]
    public sealed class OverworldLightingGrid : MonoBehaviour
    {
        [Header("Tilemap")]
        [SerializeField] private Tilemap overlayTilemap;
        [SerializeField] private Color tileColor = Color.black;
        [Tooltip("Optional: assign a material with Transparent render mode if per-cell alpha is ignored. Leave empty to use default.")]
        [SerializeField] private Material transparentOverlayMaterial;
        [Tooltip("Ensures Tilemap uses white color so per-cell SetColor opacity is not multiplied/overridden.")]
        [SerializeField] private bool enforceColorPassthrough = true;

        [Header("Lighting")]
        [Range(0f, 1f)]
        [SerializeField] private float baseDarkness = 0.85f;
        [Tooltip("Optional: darkness curve over time-of-day (0=midnight, 0.5=noon). If null, uses baseDarkness.")]
        [SerializeField] private AnimationCurve darknessOverTimeOfDay;
        [Tooltip("Optional: when set, base darkness is driven by time-of-day curve in real time.")]
        [SerializeField] private GameTimeController gameTimeController;
        [Min(0f)]
        [SerializeField] private float refreshInterval = 0f;
        [SerializeField] private bool updateContinuously = true;

        /// <summary>Base darkness (0=fully lit, 1=fully dark). Updated in real time when driven by time-of-day curve.</summary>
        public float BaseDarkness => _effectiveBaseDarkness;
        private float _effectiveBaseDarkness;

        /// <summary>Set base darkness at runtime (e.g. for day/night). Ignored when darknessOverTimeOfDay + gameTimeController are set.</summary>
        public void SetBaseDarkness(float value)
        {
            baseDarkness = Mathf.Clamp01(value);
            if (gameTimeController == null || darknessOverTimeOfDay == null || darknessOverTimeOfDay.length == 0)
                _effectiveBaseDarkness = baseDarkness;
            if (_gridReady)
                MarkLightingDirty();
        }

        /// <summary>Sets base darkness according to the given time-of-day stage. Use with TimeOfDayStageGameEventListener.</summary>
        public void SetBaseDarknessFromTimeOfDayStage(TimeOfDayStage stage)
        {
            float darkness = stage switch
            {
                TimeOfDayStage.Night => 0.99f,
                TimeOfDayStage.Dawn => 0.65f,
                TimeOfDayStage.Morning => 0.00f,
                TimeOfDayStage.Noon => 0.00f,
                TimeOfDayStage.Afternoon => 0.00f,
                TimeOfDayStage.Evening => 0.35f,
                TimeOfDayStage.Dusk => 0.75f,
                _ => baseDarkness
            };
            SetBaseDarkness(darkness);
        }

        private Tile _overlayTile;
        private Vector3Int[] _cells;
        private Vector3[] _cellWorldPositions;
        private bool _gridReady;
        private float _timeSinceRefresh;
        private bool _lightingDirty;
        private float _lastAppliedBaseDarkness;
        private Color _lastAppliedTileColor;
        private const float BaseDarknessEpsilon = 0.001f;

        private void OnEnable()
        {
            EventBus<OverworldLightChangedEvent>.Subscribe(OnLightChanged);
        }

        private void OnDisable()
        {
            EventBus<OverworldLightChangedEvent>.Unsubscribe(OnLightChanged);
        }

        public void HandleWorldDataGenerated(WorldData data)
        {
            if (data == null || data.WorldMap == null)
            {
                Debug.LogWarning("LightingGrid: WorldData is missing or empty.");
                return;
            }

            BuildGrid(data.WorldMap);
        }

        public void BuildGrid(WorldMap map)
        {
            if (overlayTilemap == null)
            {
                Debug.LogError("LightingGrid: overlay tilemap is not assigned.");
                return;
            }

            if (map == null)
            {
                Debug.LogError("LightingGrid: world map is null.");
                return;
            }

            EnsureTile();

            if (enforceColorPassthrough)
                EnsureColorPassthrough();

            overlayTilemap.ClearAllTiles();

            int tileCount = map.tiles.Length;
            _cells = new Vector3Int[tileCount];
            _cellWorldPositions = new Vector3[tileCount];

            for (int i = 0; i < tileCount; i++)
            {
                var cell = map.tiles[i].coordinates;
                _cells[i] = cell;
                overlayTilemap.SetTile(cell, _overlayTile);
                _cellWorldPositions[i] = overlayTilemap.GetCellCenterWorld(cell);
            }

            overlayTilemap.RefreshAllTiles();
            _gridReady = true;

            MarkLightingDirty();
        }

        private void Update()
        {
            if (!_gridReady)
                return;

            if (updateContinuously)
            {
                UpdateEffectiveBaseDarkness();
                if (HasGridSettingsChanged())
                    MarkLightingDirty();
            }

            if (_lightingDirty)
            {
                if (refreshInterval > 0f)
                {
                    _timeSinceRefresh += Time.deltaTime;
                    if (_timeSinceRefresh < refreshInterval)
                        return;
                }

                _timeSinceRefresh = 0f;
                ApplyLighting();
            }
        }

        public void ApplyLighting()
        {
            if (!_gridReady || overlayTilemap == null)
                return;

            UpdateEffectiveBaseDarkness();

            IReadOnlyList<OverworldLightSource> sources = OverworldLightRegistry.Sources;
            Color baseColor = tileColor;

            for (int i = 0; i < _cells.Length; i++)
            {
                float lightAmount = 0f;
                Vector3 worldPosition = _cellWorldPositions[i];

                for (int j = 0; j < sources.Count; j++)
                {
                    lightAmount += sources[j].Evaluate(worldPosition);
                    if (lightAmount >= 1f)
                        break;
                }

                float opacity = Mathf.Clamp01(_effectiveBaseDarkness - lightAmount);
                baseColor.a = opacity;
                overlayTilemap.SetColor(_cells[i], baseColor);
            }

            overlayTilemap.RefreshAllTiles();
            _lightingDirty = false;
            _lastAppliedBaseDarkness = _effectiveBaseDarkness;
            _lastAppliedTileColor = tileColor;
        }

        private void UpdateEffectiveBaseDarkness()
        {
            if (gameTimeController != null && darknessOverTimeOfDay != null && darknessOverTimeOfDay.length > 0)
            {
                float t = gameTimeController.NormalizedTimeOfDay;
                _effectiveBaseDarkness = Mathf.Clamp01(darknessOverTimeOfDay.Evaluate(t));
            }
            else
            {
                _effectiveBaseDarkness = baseDarkness;
            }
        }

        private bool HasGridSettingsChanged()
        {
            return Mathf.Abs(_effectiveBaseDarkness - _lastAppliedBaseDarkness) > BaseDarknessEpsilon
                   || _lastAppliedTileColor != tileColor;
        }

        private void MarkLightingDirty()
        {
            _lightingDirty = true;
        }

        private void OnLightChanged(OverworldLightChangedEvent evt)
        {
            if (!_gridReady)
                return;

            MarkLightingDirty();
        }

        private void EnsureColorPassthrough()
        {
            if (overlayTilemap == null) return;

            overlayTilemap.color = Color.black;

            var renderer = overlayTilemap.GetComponent<TilemapRenderer>();
            if (renderer == null) return;

            if (transparentOverlayMaterial != null)
                renderer.material = transparentOverlayMaterial;
            else if (renderer.material != null)
                renderer.material.renderQueue = 3000;
        }

        private void EnsureTile()
        {
            if (_overlayTile != null)
                return;

            var texture = new Texture2D(1, 1, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point
            };
            texture.SetPixel(0, 0, Color.black);
            texture.Apply();

            var sprite = Sprite.Create(texture, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 1f);
            var tile = ScriptableObject.CreateInstance<Tile>();
            tile.sprite = sprite;
            tile.colliderType = Tile.ColliderType.None;
            tile.color = Color.black;
            tile.flags = UnityEngine.Tilemaps.TileFlags.None;
            _overlayTile = tile;
        }
    }
}
