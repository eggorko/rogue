using UnityEngine;
using UnityEngine.InputSystem;

namespace Interior
{
[CreateAssetMenu(fileName = "PlayerController", menuName = "Rogue/Interior/Controller/Player")]
public class PlayerController : Controller
{
    [Header("Input Actions")]
    [SerializeField] private InputActionAsset inputActions;
    [SerializeField] private string actionMapName = "Player";
    //[SerializeField] private string uiActionMapName = "UI";
    [SerializeField] private string moveActionName = "Move";
    [SerializeField] private string jumpActionName = "Jump";
    [SerializeField] private string sprintActionName = "Sprint";
    [Header("Movement Options")]
    [Tooltip("If enabled, movement only triggers on key press (not while held)")]
    [SerializeField] private bool oneMovePerKeyPress = false;
    
    [Tooltip("If enabled, allows continuous movement while key is held, with a delay between moves")]
    [SerializeField] private bool allowHeldMovement = false;
    
    [Tooltip("Delay in seconds between moves when key is held (only used if Allow Held Movement is enabled)")]
    [SerializeField] private float heldMovementDelay = 0.2f;
    
    [Tooltip("If enabled, diagonal input is disabled. Only horizontal OR vertical movement allowed")]
    [SerializeField] private bool disableDiagonalInput = true;
    
    private UnityEngine.InputSystem.InputActionMap _actionMap;
    private InputAction _moveAction;
    private InputAction _jumpAction;
    private InputAction _sprintAction;
    
    // State tracking for one-move-per-press and held movement delay
    private Vector2 _previousInput;
    private float _lastMoveTime;
    private bool _sprintHeld;

    private void OnEnable()
    {
        if (inputActions != null)
        {
            _actionMap = inputActions.FindActionMap(actionMapName);
            if (_actionMap != null)
            {
                _moveAction = _actionMap.FindAction(moveActionName);
                _jumpAction = _actionMap.FindAction(jumpActionName);
                _sprintAction = _actionMap.FindAction(sprintActionName);
            }
            
            if (_moveAction != null)
            {
                _moveAction.Enable();
            }
            if (_jumpAction != null)
            {
                _jumpAction.Enable();
            }
            if (_sprintAction != null)
            {
                _sprintAction.Enable();
            }
        }
        
        // Reset state tracking
        _previousInput = Vector2.zero;
        _lastMoveTime = 0f;
        _sprintHeld = false;
    }

    private void OnDisable()
    {
        if (_moveAction != null)
        {
            _moveAction.Disable();
        }
        if (_jumpAction != null)
        {
            _jumpAction.Disable();
        }
        if (_sprintAction != null)
        {
            _sprintAction.Disable();
        }
    }

    public override IActorCommand GetMovementCommand(Actor actor)
    {
        if (_moveAction == null)
        {
            Debug.LogWarning($"Move action not found in {name}. Check InputActions assignment.");
            return null;
        }

        // Check for jump input (held state - jump is held while direction is input)
        bool jumpHeld = false;
        if (_jumpAction != null)
        {
            jumpHeld = _jumpAction.IsPressed();
        }
        
        // Check for sprint input (can be held)
        bool sprintPressed = false;
        if (_sprintAction != null)
        {
            sprintPressed = _sprintAction.IsPressed();
            _sprintHeld = sprintPressed;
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
                return null;
            }
            
            if (wasPressed && isPressed)
            {
                // Key is still held, don't move again until released and pressed again
                _previousInput = currentInput;
                return null;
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
                    return null;
                }
                // Update last move time if we're about to move
                _lastMoveTime = currentTime;
            }
        }
        
        // Update previous input
        _previousInput = currentInput;
        
        // Convert continuous input to discrete grid movement
        // Only move if input magnitude is significant (or if jump is held waiting for direction)
        if (input.magnitude < 0.5f)
        {
            // If jump is held but no direction input yet, wait for direction
            // Return null to wait for next directional input
            return null;
        }

        // Handle diagonal input disabling
        int x = 0;
        int y = 0;
        
        if (input.magnitude >= 0.5f)
        {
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
        }

        GridPosition direction = new GridPosition(x, y);
        
        // Determine movement type based on input
        // If jump is held, the directional input determines a jump in that direction
        MovementType movementType = MovementType.Normal;
        
        if (jumpHeld && direction != GridPosition.Zero)
        {
            // Jump is held and directional input is detected - create jump movement
            movementType = MovementType.Jump;
        }
        else if (sprintPressed && direction != GridPosition.Zero)
        {
            movementType = MovementType.Sprint;
        }

        //Debug.Log($"PlayerController: {movementType} {direction}");

        return new MoveCommand(direction, movementType);
    }
    
    /// <summary>
    /// Helper method to convert input Vector2 to GridPosition direction.
    /// </summary>
    private GridPosition GetDirectionFromInput(Vector2 input)
    {
        int x = 0;
        int y = 0;
        
        if (disableDiagonalInput)
        {
            if (Mathf.Abs(input.x) > Mathf.Abs(input.y))
            {
                x = input.x > 0 ? 1 : -1;
            }
            else
            {
                y = input.y > 0 ? 1 : -1;
            }
        }
        else
        {
            if (Mathf.Abs(input.x) > Mathf.Abs(input.y))
            {
                x = input.x > 0 ? 1 : -1;
            }
            else
            {
                y = input.y > 0 ? 1 : -1;
            }
        }
        
        return new GridPosition(x, y);
    }
}
}
