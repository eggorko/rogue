using UnityEngine;
using UnityEngine.Tilemaps;

namespace Rogue.WorldGen.DebugView
{
    public sealed class WorldFieldDebugOverlays : MonoBehaviour
    {
        [Header("Tilemaps (assign in Inspector)")]
        public Tilemap heightTilemap;
        public Tilemap moistureTilemap;
        public Tilemap temperatureTilemap;

        [Header("Placement")]
        public Vector3Int origin = Vector3Int.zero;

        [Header("Defaults")]
        public bool clearBeforeRender = true;

        [Tooltip("If true, we render immediately on Render(map). If false, we only update when you call Render* explicitly.")]
        public bool renderAllOnRenderCall = true;

        private WorldFieldOverlayRenderer _renderer;

        public bool renderDebug = false;

        private void Awake()
        {
            _renderer = new WorldFieldOverlayRenderer();

            // Disabled by default, as requested.
            SetOverlaysActive(false, false, false);
        }

        public void SetOverlaysActive(bool height, bool moisture, bool temperature)
        {
            if (heightTilemap != null) heightTilemap.gameObject.SetActive(height);
            if (moistureTilemap != null) moistureTilemap.gameObject.SetActive(moisture);
            if (temperatureTilemap != null) temperatureTilemap.gameObject.SetActive(temperature);
        }

        public void RenderAll(Rogue.WorldGen.WorldMap map)
        {

            if(!renderDebug) return;
            if(map.fields == null){
                Debug.LogError("map.fields is not null");
            return;
        }
            RenderHeight(map);
            RenderMoisture(map);
            RenderTemperature(map);
        }

        public void Render(Rogue.WorldGen.WorldMap map)
        {
            if (!renderAllOnRenderCall) return;
            RenderAll(map);
        }

        [ContextMenu("Clear Overlays")]
        public void ClearOverlays()
        {
            if (heightTilemap != null) heightTilemap.ClearAllTiles();
            if (moistureTilemap != null) moistureTilemap.ClearAllTiles();
            if (temperatureTilemap != null) temperatureTilemap.ClearAllTiles();
        }

        public void RenderHeight(Rogue.WorldGen.WorldMap map)
        {
            if (heightTilemap == null) { Debug.LogError("heightTilemap is null"); return; }
            _renderer.RenderFieldToTilemap(map, heightTilemap, WorldFieldOverlayMode.Height, origin, clearBeforeRender);
        }

        public void RenderMoisture(Rogue.WorldGen.WorldMap map)
        {
            if (moistureTilemap == null) { Debug.LogError("moistureTilemap is null"); return; }
            _renderer.RenderFieldToTilemap(map, moistureTilemap, WorldFieldOverlayMode.Moisture, origin, clearBeforeRender);
        }

        public void RenderTemperature(Rogue.WorldGen.WorldMap map)
        {
            if (temperatureTilemap == null) { Debug.LogError("temperatureTilemap is null"); return; }
            _renderer.RenderFieldToTilemap(map, temperatureTilemap, WorldFieldOverlayMode.Temperature, origin, clearBeforeRender);
        }
    }
}
