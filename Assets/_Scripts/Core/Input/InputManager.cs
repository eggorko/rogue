using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    [Header("Input")]
    [SerializeField] private InputActionAsset inputActions;

    private const string UiActionMapName = "UI";
    private const string EscapeActionName = "Escape";
    private const string MiddleClickActionName = "MiddleClick";

    private InputActionMap _uiActionMap;
    private InputAction _escapeAction;
    private InputAction _middleClickAction;

    private void OnEnable()
    {
        if (inputActions == null) return;

        _uiActionMap = inputActions.FindActionMap(UiActionMapName);
        if (_uiActionMap == null) return;

        _escapeAction = _uiActionMap.FindAction(EscapeActionName);
        if (_escapeAction == null) return;

        _middleClickAction = _uiActionMap.FindAction(MiddleClickActionName);

        _escapeAction.performed += OnActionPerformed;

        // Enable the whole UI map so actions actually receive input (enabling individual actions is not enough)
        _uiActionMap.Enable();
    }

    private void OnDisable()
    {
        _uiActionMap?.Disable();

        if (_escapeAction != null)
            _escapeAction.performed -= OnActionPerformed;
    }

    private void Update()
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
//        Debug.Log("ActionPerformed: " + context.action.name);
        EventBus<ActionPerformedEvent>.Publish(new ActionPerformedEvent(context.action.name));
    }
}
