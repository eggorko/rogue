using UnityEngine;

namespace Interior
{
public class CameraFollow : MonoBehaviour
{
    [Header("Follow Settings")]
    [Tooltip("Speed at which the camera follows the actor (higher = faster)")]
    [SerializeField] private float followSpeed = 5f;
    
    [Tooltip("Offset from the actor's position")]
    [SerializeField] private Vector3 offset = Vector3.zero;
    
    [Tooltip("Z position of the camera (for 2D games, typically -10)")]
    [SerializeField] private float cameraZ = -10f;
    
    [Header("Smoothing")]
    [Tooltip("Enable smooth camera movement")]
    [SerializeField] private bool useSmoothing = true;
    
    [Tooltip("Minimum distance before camera starts moving (reduces jitter)")]
    [SerializeField] private float deadZone = 0.1f;

    private Actor _targetActor;
    private Camera _camera;
    private Vector3 _targetPosition;

    private void Awake()
    {
        _camera = GetComponent<Camera>();
        if (_camera == null)
        {
            _camera = Camera.main;
        }
    }

    private void OnEnable()
    {
        EventBus<ActorCameraBindEvent>.Subscribe(OnActorCameraBind);
        EventBus<ActorMovedEvent>.Subscribe(OnActorMoved);
    }

    private void OnDisable()
    {
        EventBus<ActorCameraBindEvent>.Unsubscribe(OnActorCameraBind);
        EventBus<ActorMovedEvent>.Unsubscribe(OnActorMoved);
    }

    private void Start()
    {
        // Initialize target position to current camera position
        _targetPosition = transform.position;
    }

    private void LateUpdate()
    {
        if (_targetActor == null)
        {
            return;
        }

        UpdateTargetPosition();
        MoveCamera();
    }

    private void OnActorCameraBind(ActorCameraBindEvent evnt)
    {
        _targetActor = evnt.Actor;
        
        if (_targetActor != null)
        {
            // Immediately snap to actor position when binding
            Vector3 worldPos = GridPositionToWorldPosition(_targetActor.GridPosition);
            _targetPosition = worldPos + offset;
            _targetPosition.z = cameraZ;
            
            if (!useSmoothing)
            {
                transform.position = _targetPosition;
            }
        }
    }

    private void OnActorMoved(ActorMovedEvent evnt)
    {
        // Only update if this is our target actor
        if (_targetActor != null && evnt.Actor == _targetActor)
        {
            UpdateTargetPosition();
        }
    }

    private void UpdateTargetPosition()
    {
        if (_targetActor == null)
        {
            return;
        }

        Vector3 worldPos = GridPositionToWorldPosition(_targetActor.GridPosition);
        _targetPosition = worldPos + offset;
        _targetPosition.z = cameraZ;
    }

    private void MoveCamera()
    {
        Vector3 currentPos = transform.position;
        Vector3 desiredPos = _targetPosition;

        if (useSmoothing)
        {
            // Check if we're within dead zone
            float distance = Vector3.Distance(currentPos, desiredPos);
            if (distance < deadZone)
            {
                return;
            }

            // Smoothly interpolate to target position
            transform.position = Vector3.Lerp(currentPos, desiredPos, followSpeed * Time.deltaTime);
        }
        else
        {
            // Instant snap to target
            transform.position = desiredPos;
        }
    }

    /// <summary>
    /// Converts a GridPosition to Unity world position.
    /// For 2D grid games, each grid cell is typically 1 unit in world space.
    /// </summary>
    private Vector3 GridPositionToWorldPosition(GridPosition gridPos)
    {
        // For a standard 2D grid, each cell is 1 unit
        // GridPosition (0, 0) maps to world (0, 0)
        return new Vector3(gridPos.x, gridPos.y, 0);
    }
}
}
