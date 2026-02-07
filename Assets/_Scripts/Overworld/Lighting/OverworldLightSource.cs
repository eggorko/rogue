using UnityEngine;

namespace Rogue.Overworld.Lighting
{
    [AddComponentMenu("Rogue/Overworld/Lighting/Light Source")]
    public sealed class OverworldLightSource : MonoBehaviour
    {
        [Header("Light")]
        [Min(0f)]
        public float radius = 6f;
        [Range(0f, 1f)]
        public float intensity = 1f;
        [Min(0.01f)]
        public float falloffExponent = 2f;

        private Vector3 _lastPosition;
        private float _lastRadius;
        private float _lastIntensity;
        private float _lastFalloffExponent;

        private void OnEnable()
        {
            CacheState();
            OverworldLightRegistry.Register(this);
            PublishChanged();
        }

        private void OnDisable()
        {
            OverworldLightRegistry.Unregister(this);
            PublishChanged();
        }

        private void Update()
        {
            if (!HasStateChanged())
                return;

            CacheState();
            PublishChanged();
        }

        public float Evaluate(Vector3 worldPosition)
        {
            if (radius <= 0f || intensity <= 0f)
                return 0f;

            float distance = Vector2.Distance(new Vector2(transform.position.x, transform.position.y),
                new Vector2(worldPosition.x, worldPosition.y));

            if (distance >= radius)
                return 0f;

            float normalized = distance / radius;
            float falloff = Mathf.Pow(1f - normalized, falloffExponent);
            return Mathf.Clamp01(intensity * falloff);
        }

        private bool HasStateChanged()
        {
            return transform.position != _lastPosition
                   || !Mathf.Approximately(radius, _lastRadius)
                   || !Mathf.Approximately(intensity, _lastIntensity)
                   || !Mathf.Approximately(falloffExponent, _lastFalloffExponent);
        }

        private void CacheState()
        {
            _lastPosition = transform.position;
            _lastRadius = radius;
            _lastIntensity = intensity;
            _lastFalloffExponent = falloffExponent;
        }

        private void PublishChanged()
        {
            EventBus<OverworldLightChangedEvent>.Publish(new OverworldLightChangedEvent(this));
        }
    }
}
