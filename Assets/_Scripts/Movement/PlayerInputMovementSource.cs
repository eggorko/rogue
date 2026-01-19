using UnityEngine;
using UnityEngine.InputSystem;

[CreateAssetMenu(fileName = "PlayerInputMovementSource", menuName = "Rogue/Movement Source/Player Input")]
public class PlayerInputMovementSource : MovementSource
{
    [Header("Input Actions")]
    [SerializeField] private InputActionAsset inputActions;
    [SerializeField] private string actionMapName = "Player";
    [SerializeField] private string uiActionMapName = "UI";
    [SerializeField] private string moveActionName = "Move";
    [SerializeField] private string jumpActionName = "Jump";
    [SerializeField] private string sprintActionName = "Sprint";
    [SerializeField] private string interactActionName = "Interact";
    [SerializeField] private string circleInteractionActionName = "CircleInteraction";
    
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
    private InputActionMap _uiActionMap;
    private InputAction _moveAction;
    private InputAction _jumpAction;
    private InputAction _sprintAction;
    private InputAction _interactAction;
    private InputAction _circleInteractionAction;
    
    // State tracking for one-move-per-press and held movement delay
    private Vector2 _previousInput;
    private float _lastMoveTime;
    private bool _sprintHeld;
    
    // State tracking for interaction cycling
    private System.Collections.Generic.List<GridPosition> _currentInteractables = new System.Collections.Generic.List<GridPosition>();
    private int _currentInteractableIndex = -1;
    private bool _previousInteractPressed = false;
    
    // State tracking for interaction option cycling per instance
    private System.Collections.Generic.Dictionary<GridThingInstance, int> _interactionOptionIndices = new System.Collections.Generic.Dictionary<GridThingInstance, int>();
    private bool _previousCircleInteractionPressed = false;
    
    // Track actor position to only update interactables when position changes
    private GridPosition _lastActorPosition = new GridPosition(int.MinValue, int.MinValue);
    private Actor _trackedActor = null;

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
                _interactAction = _actionMap.FindAction(interactActionName);
            }
            
            _uiActionMap = inputActions.FindActionMap(uiActionMapName);
            if (_uiActionMap != null)
            {
                _circleInteractionAction = _uiActionMap.FindAction(circleInteractionActionName);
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
            if (_interactAction != null)
            {
                _interactAction.Enable();
            }
            if (_circleInteractionAction != null)
            {
                _circleInteractionAction.Enable();
            }
        }
        
        // Reset state tracking
        _previousInput = Vector2.zero;
        _lastMoveTime = 0f;
        _sprintHeld = false;
        _lastActorPosition = new GridPosition(int.MinValue, int.MinValue);
        _trackedActor = null;
        _currentInteractables.Clear();
        _currentInteractableIndex = -1;
        _interactionOptionIndices.Clear();
        _previousCircleInteractionPressed = false;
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
        if (_interactAction != null)
        {
            _interactAction.Disable();
        }
        if (_circleInteractionAction != null)
        {
            _circleInteractionAction.Disable();
        }
    }

    public override MovementIntent? GetMovementIntent(Actor actor)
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

        //Debug.Log($"PlayerInputMovementSource: {movementType} {direction}");

        return new MovementIntent(direction, movementType);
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
    
    public override InteractionIntent? GetInteractionIntent(Actor actor)
    {
        if (_interactAction == null)
        {
            return null;
        }
        
        bool interactPressed = _interactAction.WasPressedThisFrame();
        
        // Check if actor position has changed - only find interactables when position changes
        bool positionChanged = false;
        if (actor != _trackedActor || actor.GridPosition != _lastActorPosition)
        {
            positionChanged = true;
            _trackedActor = actor;
            _lastActorPosition = actor.GridPosition;
        }
        
        // Find interactables in radius only when position changes
        System.Collections.Generic.List<GridPosition> interactables;
        if (positionChanged)
        {
            interactables = InteractionSystem.FindInteractablesInRadius(actor);
            _currentInteractables = interactables;
            _currentInteractableIndex = -1;
        }
        else
        {
            // Use cached interactables
            interactables = _currentInteractables;
        }
        
        // Handle CircleInteraction input to cycle through interaction options
        // This needs to run every frame, not just when interact is pressed
        bool circleInteractionPressed = false;
        if (_circleInteractionAction != null)
        {
            circleInteractionPressed = _circleInteractionAction.WasPressedThisFrame();
        }
        
        if (circleInteractionPressed && !_previousCircleInteractionPressed)
        {
            // Determine which interactable to cycle options for
            int targetInteractableIndex = -1;
            if (interactables.Count == 1)
            {
                // If there's only one interactable, use it
                targetInteractableIndex = 0;
            }
            else if (interactables.Count > 1 && _currentInteractableIndex >= 0 && _currentInteractableIndex < interactables.Count)
            {
                // If there are multiple interactables, use the currently selected one
                targetInteractableIndex = _currentInteractableIndex;
            }
            
            // Cycle through interaction options if we have a valid interactable
            if (targetInteractableIndex >= 0)
            {
                GridThingInstance instance = MapQuery.GetGridThing(interactables[targetInteractableIndex]);
                if (instance != null && instance.Def != null && 
                    instance.Def.InteractionOptions != null && instance.Def.InteractionOptions.Count > 1)
                {
                    // Initialize index for this instance if not present
                    if (!_interactionOptionIndices.ContainsKey(instance))
                    {
                        _interactionOptionIndices[instance] = 0;
                    }
                    
                    int currentIndex = _interactionOptionIndices[instance];
                    int optionCount = instance.Def.InteractionOptions.Count;
                    
                    // Check which control was active to determine direction
                    // Up arrow cycles forward, down arrow cycles backward
                    if (_circleInteractionAction.activeControl != null)
                    {
                        string controlPath = _circleInteractionAction.activeControl.path;
                        if (controlPath.Contains("upArrow"))
                        {
                            // Up arrow - cycle forward
                            currentIndex = (currentIndex + 1) % optionCount;
                        }
                        else if (controlPath.Contains("downArrow"))
                        {
                            // Down arrow - cycle backward
                            currentIndex = (currentIndex - 1 + optionCount) % optionCount;
                        }
                        else
                        {
                            // Default to forward if we can't determine
                            currentIndex = (currentIndex + 1) % optionCount;
                        }
                    }
                    else
                    {
                        // Default to forward if no active control
                        currentIndex = (currentIndex + 1) % optionCount;
                    }
                    
                    Debug.Log($"Cycled to interaction option: {instance.Def.InteractionOptions[currentIndex].DisplayName}");
                    _interactionOptionIndices[instance] = currentIndex;
                }
            }
        }
        
        _previousCircleInteractionPressed = circleInteractionPressed;
        
        // If interact button was just pressed
        if (interactPressed && !_previousInteractPressed)
        {
            if (interactables.Count == 0)
            {
                // No interactables available
                _previousInteractPressed = true;
                return null;
            }
            else if (interactables.Count == 1)
            {
                // Only one interactable - interact with it directly
                _currentInteractableIndex = 0;
                _previousInteractPressed = true;
                GridThingInstance instance = MapQuery.GetGridThing(interactables[0]);
                InteractionOptionDefinition interactionType = GetInteractionTypeForInstance(instance);
                return new InteractionIntent(interactables[0], interactionType);
            }
            else
            {
                // Multiple interactables - cycle through them
                _currentInteractableIndex = (_currentInteractableIndex + 1) % interactables.Count;
                _previousInteractPressed = true;
                GridThingInstance instance = MapQuery.GetGridThing(interactables[_currentInteractableIndex]);
                InteractionOptionDefinition interactionType = GetInteractionTypeForInstance(instance);
                return new InteractionIntent(interactables[_currentInteractableIndex], interactionType);
            }
        }
        
        _previousInteractPressed = interactPressed;
        return null;
    }
    
    /// <summary>
    /// Gets the appropriate interaction type for a GridThing instance.
    /// Gets InteractionOptionDefinition from GridThingDefinition.
    /// Returns the currently selected interaction option (selected via CircleInteraction).
    /// </summary>
    private InteractionOptionDefinition GetInteractionTypeForInstance(GridThingInstance instance)
    {
        if (instance == null || instance.Def == null)
            return null;
        
        // Get interaction options from the GridThingDefinition
        if (instance.Def.InteractionOptions == null || instance.Def.InteractionOptions.Count == 0)
        {
            // Return null if no interaction options are available (uses default interaction)
            return null;
        }
        
        // Initialize index for this instance if not present
        if (!_interactionOptionIndices.ContainsKey(instance))
        {
            _interactionOptionIndices[instance] = 0;
        }
        
        // Return the currently selected interaction option
        int selectedIndex = _interactionOptionIndices[instance];
        return instance.Def.InteractionOptions[selectedIndex];
    }
    
    /// <summary>
    /// Helper method to check if two lists of GridPosition are equal.
    /// </summary>
    private bool ListsEqual(System.Collections.Generic.List<GridPosition> list1, System.Collections.Generic.List<GridPosition> list2)
    {
        if (list1 == null && list2 == null)
            return true;
        if (list1 == null || list2 == null)
            return false;
        if (list1.Count != list2.Count)
            return false;
        
        for (int i = 0; i < list1.Count; i++)
        {
            if (list1[i] != list2[i])
                return false;
        }
        
        return true;
    }
}
