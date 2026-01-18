using UnityEngine;
using UnityEngine.InputSystem;

[CreateAssetMenu(fileName = "PlayerInputMovementSource", menuName = "Rogue/Movement Source/Player Input")]
public class PlayerInputMovementSource : MovementSource
{
    [Header("Input Actions")]
    [SerializeField] private InputActionAsset inputActions;
    [SerializeField] private string actionMapName = "Player";
    [SerializeField] private string moveActionName = "Move";
    
    [Header("Movement Options")]
    [Tooltip("If enabled, movement only triggers on key press (not while held)")]
    [SerializeField] private bool oneMovePerKeyPress = false;
    
    [Tooltip("If enabled, allows continuous movement while key is held, with a delay between moves")]
    [SerializeField] private bool allowHeldMovement = false;
    
    [Tooltip("Delay in seconds between moves when key is held (only used if Allow Held Movement is enabled)")]
    [SerializeField] private float heldMovementDelay = 0.2f;
    
    [Tooltip("If enabled, diagonal input is disabled. Only horizontal OR vertical movement allowed")]
    [SerializeField] private bool disableDiagonalInput = true;
    
    private InputActionMap _actionMap;
    private InputAction _moveAction;
    
    // State tracking for one-move-per-press and held movement delay
    private Vector2 _previousInput;
    private float _lastMoveTime;

    private void OnEnable()
    {
        if (inputActions != null)
        {
            _actionMap = inputActions.FindActionMap(actionMapName);
            if (_actionMap != null)
            {
                _moveAction = _actionMap.FindAction(moveActionName);
            }
            
            if (_moveAction != null)
            {
                _moveAction.Enable();
            }
        }
        
        // Reset state tracking
        _previousInput = Vector2.zero;
        _lastMoveTime = 0f;
    }

    private void OnDisable()
    {
        if (_moveAction != null)
        {
            _moveAction.Disable();
        }
    }

    public override GridPosition GetMovementIntent(Actor actor)
    {
        if (_moveAction == null)
        {
            Debug.LogWarning($"Move action not found in {name}. Check InputActions assignment.");
            return GridPosition.Zero;
        }

        Vector2 input = _moveAction.ReadValue<Vector2>();
        Vector2 currentInput = input;
        
        // Handle one-move-per-key-press: only move on key press, not while held
        if (oneMovePerKeyPress)
        {
            // Check if this is a new press (was zero, now non-zero)
            bool wasPressed = _previousInput.magnitude >= 0.5f;
            bool isPressed = currentInput.magnitude >= 0.5f;
            
            // Only allow movement if key was just pressed (transition from not pressed to pressed)
            if (!wasPressed && !isPressed)
            {
                _previousInput = currentInput;
                return GridPosition.Zero;
            }
            
            if (wasPressed && isPressed)
            {
                // Key is still held, don't move again until released and pressed again
                _previousInput = currentInput;
                return GridPosition.Zero;
            }
        }
        
        // Handle held movement delay: allow movement while held, but with delay
        if (allowHeldMovement && !oneMovePerKeyPress)
        {
            float currentTime = Time.time;
            if (currentInput.magnitude >= 0.5f)
            {
                // Check if enough time has passed since last move
                if (currentTime - _lastMoveTime < heldMovementDelay)
                {
                    _previousInput = currentInput;
                    return GridPosition.Zero;
                }
                // Update last move time if we're about to move
                _lastMoveTime = currentTime;
            }
        }
        
        // Update previous input
        _previousInput = currentInput;
        
        // Convert continuous input to discrete grid movement
        // Only move if input magnitude is significant
        if (input.magnitude < 0.5f)
        {
            return GridPosition.Zero;
        }

        // Handle diagonal input disabling
        int x = 0;
        int y = 0;
        
        if (disableDiagonalInput)
        {
            // Force only horizontal OR vertical, never both
            // Use the axis with stronger input
            if (Mathf.Abs(input.x) > Mathf.Abs(input.y))
            {
                // Horizontal movement is stronger
                x = input.x > 0 ? 1 : -1;
                y = 0; // Explicitly set to 0
            }
            else
            {
                // Vertical movement is stronger
                x = 0; // Explicitly set to 0
                y = input.y > 0 ? 1 : -1;
            }
        }
        else
        {
            // Allow diagonal movement (though GridPosition will clamp to one direction)
            // Use the existing priority-based logic
            if (Mathf.Abs(input.x) > Mathf.Abs(input.y))
            {
                x = input.x > 0 ? 1 : -1;
            }
            else
            {
                y = input.y > 0 ? 1 : -1;
            }
        }

        Debug.Log($"PlayerInputMovementSource: {x}, {y}");

        return new GridPosition(x, y);
    }
}
