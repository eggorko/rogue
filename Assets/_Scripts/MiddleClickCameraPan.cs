using UnityEngine;

/// <summary>
/// Listens to EventBus MiddleClickDragEvent and pans the camera by the mouse delta.
/// Attach to the same GameObject as the Camera, or assign a camera reference.
/// </summary>
[RequireComponent(typeof(Camera))]
public class MiddleClickCameraPan : MonoBehaviour
{
    [Header("Camera")]
    [Tooltip("Camera to pan. If null, uses the Camera on this GameObject.")]
    [SerializeField] private Camera _camera;

    [Header("Pan")]
    [Tooltip("Scale applied to mouse delta (pixels → world movement). Tune for feel.")]
    [SerializeField] private float panSpeed = 1f;

    [Tooltip("If true, pan in world XY only and keep camera Z unchanged.")]
    [SerializeField] private bool preserveCameraZ = true;

    private void Awake()
    {
        if (_camera == null)
            _camera = GetComponent<Camera>();
    }

    private void OnEnable()
    {
        EventBus<MiddleClickDragEvent>.Subscribe(OnMiddleClickDrag);
    }

    private void OnDisable()
    {
        EventBus<MiddleClickDragEvent>.Unsubscribe(OnMiddleClickDrag);
    }

    private void OnMiddleClickDrag(MiddleClickDragEvent evt)
    {
        if (_camera == null) return;

        Vector2 delta = evt.Delta * panSpeed;
        Vector3 worldDelta = PixelDeltaToWorldDelta(delta);

        Vector3 pos = transform.position;
        pos += worldDelta;
        if (preserveCameraZ)
            pos.z = transform.position.z;
        transform.position = pos;
    }

    /// <summary>
    /// Converts a screen-space pixel delta to world-space movement for this camera.
    /// </summary>
    private Vector3 PixelDeltaToWorldDelta(Vector2 pixelDelta)
    {
        if (_camera.orthographic)
        {
            float height = _camera.pixelHeight;
            float width = _camera.pixelWidth;
            if (height <= 0f || width <= 0f) return Vector3.zero;

            float unitsPerPixelY = (2f * _camera.orthographicSize) / height;
            float unitsPerPixelX = (2f * _camera.orthographicSize * _camera.aspect) / width;
            return new Vector3(pixelDelta.x * unitsPerPixelX, pixelDelta.y * unitsPerPixelY, 0f);
        }

        // Perspective: use ScreenToWorldPoint to convert pixel delta to world delta at current distance
        float w = _camera.pixelWidth;
        float h = _camera.pixelHeight;
        float dist = Mathf.Abs(transform.position.z);
        Vector3 screenCenter = new Vector3(0.5f * w, 0.5f * h, dist);
        Vector3 screenOffset = new Vector3(0.5f * w + pixelDelta.x, 0.5f * h + pixelDelta.y, dist);
        Vector3 worldCenter = _camera.ScreenToWorldPoint(screenCenter);
        Vector3 worldOffset = _camera.ScreenToWorldPoint(screenOffset);
        return worldOffset - worldCenter;
    }
}
