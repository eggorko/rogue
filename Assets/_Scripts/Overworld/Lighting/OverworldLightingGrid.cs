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
        [SerializeField] private Material transparentOverlayMaterial;
        [SerializeField] private bool enforceColorPassthrough = true;

        [Header("Lighting")]
        [Range(0f, 1f)]
        [SerializeField] private float baseDarkness = 0.85f;
        public float BaseDarkness => _effectiveBaseDarkness;
        private float _effectiveBaseDarkness;

        /// <summary>Set base darkness at runtime (e.g. for day/night). Ignored when darknessOverTimeOfDay + gameTimeController are set.</summary>
        public void SetBaseDarkness(float value)
        {
            baseDarkness = Mathf.Clamp01(value);
                _effectiveBaseDarkness = baseDarkness;
            if (_gridReady)
                MarkLightingDirtyAll();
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
        private bool _lightingDirty;
        private bool _lightingDirtyAll;
        private readonly HashSet<Vector3Int> _dirtyCells = new HashSet<Vector3Int>();
        private WorldMap _worldMap;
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

            _worldMap = map;
            _worldMap.BuildCoordinateLookup();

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

            MarkLightingDirtyAll();
        }

        private void Update()
        {
            if (!_gridReady)
                return;

            if (_lightingDirty)
            {
                ApplyLighting();
            }
        }

        public void ApplyLighting()
        {
            if (!_gridReady || overlayTilemap == null)
                return;

            UpdateEffectiveBaseDarkness();

            if (_lightingDirtyAll)
            {
                ApplyLightingToAllCells();
            }
            else if (_dirtyCells.Count > 0)
            {
                ApplyLightingToCells(_dirtyCells);
            }

            _lightingDirty = false;
            _lightingDirtyAll = false;
            _dirtyCells.Clear();
            _lastAppliedBaseDarkness = _effectiveBaseDarkness;
            _lastAppliedTileColor = tileColor;
        }

        private void UpdateEffectiveBaseDarkness()
        {
            
                _effectiveBaseDarkness = baseDarkness;
        
        }
                private void MarkLightingDirtyAll()
        {
            _lightingDirty = true;
            _lightingDirtyAll = true;
        }

        private void MarkLightingDirtyCells(IEnumerable<Vector3Int> cells)
        {
            _lightingDirty = true;
            foreach (var cell in cells)
                _dirtyCells.Add(cell);
        }

        private void OnLightChanged(OverworldLightChangedEvent evt)
        {
            if (!_gridReady)
                return;
            MarkLightingDirtyCells(GetAffectedCells(evt));
        }

        private void ApplyLightingToAllCells()
        {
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
        }

        private void ApplyLightingToCells(IEnumerable<Vector3Int> cells)
        {
            IReadOnlyList<OverworldLightSource> sources = OverworldLightRegistry.Sources;
            Color baseColor = tileColor;

            foreach (var cell in cells)
            {
                if (_worldMap == null || !_worldMap.TryGetTileIndex(cell, out int index))
                    continue;

                float lightAmount = 0f;
                Vector3 worldPosition = _cellWorldPositions[index];

                for (int j = 0; j < sources.Count; j++)
                {
                    lightAmount += sources[j].Evaluate(worldPosition);
                    if (lightAmount >= 1f)
                        break;
                }

                float opacity = Mathf.Clamp01(_effectiveBaseDarkness - lightAmount);
                baseColor.a = opacity;
                overlayTilemap.SetColor(cell, baseColor);
                overlayTilemap.RefreshTile(cell);
            }
        }

        private IEnumerable<Vector3Int> GetAffectedCells(OverworldLightChangedEvent evt)
        {
            if (_worldMap == null || overlayTilemap == null)
                yield break;

            foreach (var cell in GetCellsInRadius(evt.PreviousPosition, evt.PreviousRadius))
                yield return cell;

            foreach (var cell in GetCellsInRadius(evt.CurrentPosition, evt.CurrentRadius))
                yield return cell;
        }

        private IEnumerable<Vector3Int> GetCellsInRadius(Vector3 centerWorld, float radius)
        {
            if (radius <= 0f)
                yield break;

            Vector3 minWorld = centerWorld - new Vector3(radius, radius, 0f);
            Vector3 maxWorld = centerWorld + new Vector3(radius, radius, 0f);

            Vector3Int minCell = overlayTilemap.WorldToCell(minWorld);
            Vector3Int maxCell = overlayTilemap.WorldToCell(maxWorld);

            for (int x = minCell.x; x <= maxCell.x; x++)
            {
                for (int y = minCell.y; y <= maxCell.y; y++)
                {
                    var cell = new Vector3Int(x, y, 0);
                    if (!_worldMap.TryGetTileIndex(cell, out int index))
                        continue;

                    Vector3 worldPosition = _cellWorldPositions[index];
                    float distance = Vector2.Distance(
                        new Vector2(centerWorld.x, centerWorld.y),
                        new Vector2(worldPosition.x, worldPosition.y));

                    if (distance <= radius)
                        yield return cell;
                }
            }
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
