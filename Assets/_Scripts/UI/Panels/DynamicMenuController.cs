using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public sealed class DynamicMenuController : MonoBehaviour
{
    [Header("Menu Items (button text + key)")]
    private List<string> menuItems = new()
    {
        "Generate Map",
        "Generate Features"
    };
    
    public GameEvent GenereateMap;
    public GameEvent GenereateFeatures;

    public StringGameEvent StringGameEvent;

    // Lookup map: name/key -> Button instance
    private readonly Dictionary<string, Button> _buttonsByName = new();

    private VisualElement _panel;      // entire menu (title + buttons) – used for show/hide
    private VisualElement _container; // button container only – used for adding buttons

    // Optional: expose events to hook gameplay logic
    public event Action<string> OnMenuItemClicked;


    private void Awake()
    {
        EventBus<ActionPerformedEvent>.Subscribe(OnActionPerformed);
    }


    private void OnEnable()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;

        _panel = root.Q<VisualElement>("panel");
        _container = root.Q<VisualElement>("buttonContainer");
        BuildMenu(menuItems);

        // Example: hook some handlers
        OnMenuItemClicked += HandleMenuItem;
    }

        private void OnDisable()
    {
        EventBus<ActionPerformedEvent>.Unsubscribe(OnActionPerformed);
        OnMenuItemClicked -= HandleMenuItem;
        ClearMenu(); // important to unhook callbacks if re-enabled
        EventBus<ActionPerformedEvent>.Unsubscribe(OnActionPerformed);
    }

    public void BuildMenu(IReadOnlyList<string> items)
    {
        ClearMenu();

        for (int i = 0; i < items.Count; i++)
        {
            var key = items[i];

            // Create button
            var btn = new Button(() => OnMenuItemClicked?.Invoke(key))
            {
                text = key,
                name = $"btn_{key}" // element name in hierarchy (not the map key)
            };

            btn.AddToClassList("menu-button");

            _container.Add(btn);
            _buttonsByName[key] = btn;
        }

        // Optional: focus first button (keyboard/gamepad)
        if (items.Count > 0 && _buttonsByName.TryGetValue(items[0], out var first))
            first.Focus();
    }

    public bool TryGetButton(string key, out Button button)
        => _buttonsByName.TryGetValue(key, out button);

    public void SetButtonEnabled(string key, bool enabled)
    {
        if (_buttonsByName.TryGetValue(key, out var btn))
            btn.SetEnabled(enabled);
    }
    
    public void Start()
    {
        Hide();
    }

    public void Show()
    {
        if (_panel != null)
            _panel.style.display = DisplayStyle.Flex;
    }

    public void Hide()
    {
        if (_panel != null)
            _panel.style.display = DisplayStyle.None;
    }

    public void Toggle()
    {
        if (_panel == null) return;
        _panel.style.display = _panel.style.display == DisplayStyle.None
            ? DisplayStyle.Flex
            : DisplayStyle.None;
    }

    private void ClearMenu()
    {
        // Remove callbacks by clearing the whole container (buttons are GC’d)
        _container?.Clear();
        _buttonsByName.Clear();
    }

    private void HandleMenuItem(string key)
    {
        // Replace with your real logic
        Debug.Log($"Menu clicked: {key}");

        switch (key)
        {
            case "Generate Map":
                GenereateMap.Raise();
                break;

            case "Generate Features":
                // show options screen, etc.
                GenereateFeatures.Raise();
                break;

            case "String Event Test":
                StringGameEvent.Raise("Hello World");
                break;

            case "Quit":
#if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
#else
                Application.Quit();
#endif
                break;
        }
    }

    private void OnActionPerformed(ActionPerformedEvent evt)
    {
        if (evt.ActionName == "Escape")
        {
            Toggle();
        }
    }
}
