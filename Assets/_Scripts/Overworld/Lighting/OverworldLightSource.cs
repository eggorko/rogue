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

        private void OnEnable()
        {
            OverworldLightRegistry.Register(this);
        }

        private void OnDisable()
        {
            OverworldLightRegistry.Unregister(this);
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
    }
}
