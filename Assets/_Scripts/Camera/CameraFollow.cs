using UnityEngine;
using Rogue.Overworld;

public class CameraFollow : MonoBehaviour
{
    [Header("Follow Settings")]
    [Tooltip("Actor to follow (assign the player's OverworldActor)")]
    [SerializeField] public OverworldActor targetActor;
    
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

    private Vector3 _targetPosition;

    private void Start()
    {
        _targetPosition = transform.position;
        
        if (targetActor != null)
        {
            UpdateTargetPosition();
            if (!useSmoothing)
            {
                transform.position = _targetPosition;
            }
        }
    }

    private void LateUpdate()
    {
        if (targetActor == null)
        {
            return;
        }

        UpdateTargetPosition();
        MoveCamera();
    }

    /// <summary>
    /// Bind the camera to follow a different actor at runtime.
    /// </summary>
    public void BindTo(OverworldActor actor)
    {
        targetActor = actor;
        if (targetActor != null)
        {
            UpdateTargetPosition();
            if (!useSmoothing)
            {
                transform.position = _targetPosition;
            }
        }
    }

    private void UpdateTargetPosition()
    {
        if (targetActor == null)
        {
            return;
        }

        Vector3 worldPos = targetActor.transform.position;
        _targetPosition = worldPos + offset;
        _targetPosition.z = cameraZ;
    }

    private void MoveCamera()
    {
        Vector3 currentPos = transform.position;
        Vector3 desiredPos = _targetPosition;

        if (useSmoothing)
        {
            float distance = Vector3.Distance(currentPos, desiredPos);
            if (distance < deadZone)
            {
                return;
            }

            transform.position = Vector3.Lerp(currentPos, desiredPos, followSpeed * Time.deltaTime);
        }
        else
        {
            transform.position = desiredPos;
        }
    }
}
