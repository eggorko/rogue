using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    [Header("Input")]
    [SerializeField] private InputActionAsset inputActions;

    [Header("Movement")]
    [Tooltip("If true, one tile move per key press. If false, repeat moves with delay while holding.")]
    [SerializeField] private bool oneMovePerKeyDown = true;
    [Tooltip("Seconds between move events when holding (only used when One Move Per Key Down is false).")]
    [SerializeField] [Min(0.05f)] private float moveRepeatDelay = 0.15f;

    private const string UiActionMapName = "UI";
    private const string PlayerActionMapName = "Player";
    private const string EscapeActionName = "Escape";
    private const string MiddleClickActionName = "MiddleClick";
    private const string MoveActionName = "Move";

    private InputActionMap _uiActionMap;
    private InputActionMap _playerActionMap;
    private InputAction _escapeAction;
    private InputAction _middleClickAction;
    private InputAction _moveAction;

    private Vector2 _previousInput;
    private float _lastMoveTime;

    private void OnEnable()
    {
        if (inputActions == null) return;

        _uiActionMap = inputActions.FindActionMap(UiActionMapName);
        if (_uiActionMap == null) return;

        _escapeAction = _uiActionMap.FindAction(EscapeActionName);
        if (_escapeAction == null) return;

        _middleClickAction = _uiActionMap.FindAction(MiddleClickActionName);

        _playerActionMap = inputActions.FindActionMap(PlayerActionMapName);
        _moveAction = _playerActionMap?.FindAction(MoveActionName);

        _escapeAction.performed += OnActionPerformed;

        _previousInput = Vector2.zero;
        _lastMoveTime = -999f; // Ensures first move when holding is immediate

        // Enable the whole UI map so actions actually receive input (enabling individual actions is not enough)
        _uiActionMap.Enable();
        _playerActionMap?.Enable();
    }

    private void OnDisable()
    {
        _uiActionMap?.Disable();
        _playerActionMap?.Disable();

        if (_escapeAction != null)
            _escapeAction.performed -= OnActionPerformed;
    }

    private void Update()
    {
        ReadMoveInput();
        ReadMiddleClickDrag();
    }

    private void ReadMoveInput()
    {
        if (_moveAction == null) return;

        Vector2 currentInput = _moveAction.ReadValue<Vector2>();

        // Interior-style: use magnitude >= 0.5f threshold to avoid floating point noise
        bool wasPressed = _previousInput.magnitude >= 0.5f;
        bool isPressed = currentInput.magnitude >= 0.5f;

        // One move per key down: only move on transition from not pressed to pressed
        if (oneMovePerKeyDown)
        {
            if (!wasPressed && !isPressed)
            {
                _previousInput = currentInput;
                return;
            }
            if (wasPressed && isPressed)
            {
                _previousInput = currentInput;
                return;
            }
        }
        else
        {
            // Repeat with delay: only move when held and delay elapsed
            if (isPressed)
            {
                float currentTime = Time.time;
                if (currentTime - _lastMoveTime < moveRepeatDelay)
                {
                    _previousInput = currentInput;
                    return;
                }
                _lastMoveTime = currentTime;
            }
        }

        _previousInput = currentInput;

        if (!isPressed)
            return;

        Vector2 cardinal = GetCardinalDirection(currentInput);
        PublishMove(cardinal);
    }

    private static Vector2 GetCardinalDirection(Vector2 direction)
    {
        if (Mathf.Abs(direction.x) >= Mathf.Abs(direction.y))
            return new Vector2(Mathf.Sign(direction.x), 0f);
        return new Vector2(0f, Mathf.Sign(direction.y));
    }

    private void PublishMove(Vector2 direction)
    {
        EventBus<MoveInputEvent>.Publish(new MoveInputEvent(direction));
    }

    private void ReadMiddleClickDrag()
    {
        if (_middleClickAction == null || !_middleClickAction.IsPressed()) return;

        var mouse = Mouse.current;
        if (mouse == null){
            Debug.Log("Mouse: " + "null");
            return;
        } 

        Vector2 delta = mouse.delta.ReadValue();
        if (delta.sqrMagnitude > 0f)
            EventBus<MiddleClickDragEvent>.Publish(new MiddleClickDragEvent(delta));
    }

    private void OnActionPerformed(InputAction.CallbackContext context)
    {   
        EventBus<ActionPerformedEvent>.Publish(new ActionPerformedEvent(context.action.name));
    }
}
