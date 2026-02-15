using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class UIManager : MonoBehaviour
{
    public static UIManager I { get; private set; }

    public StringGameEvent _showUIPanel;

    private readonly Dictionary<UIOverlayId, IUIOverlayController> _overlayControllers = new();
    private readonly Dictionary<UIScreenId, IUIScreenController> _screenControllers = new();
    private readonly Dictionary<UIPopupId, IUIPopupController> _popupControllers = new();

    private readonly Stack<IUIScreenController> _screenHistory = new();
    private IUIScreenController _activeScreen;

    private readonly Stack<IUIPopupController> _popupStack = new();

    private static readonly List<Action<UIManager>> PendingRegistrations = new();

    public event Action<string> ToastRequested;
    public event Action<string> TooltipRequested;
    public event Action<string> ModalRequested;

    private void Awake()
    {
        if (I != null && I != this)
        {
            Destroy(gameObject);
            return;
        }

        I = this;

        EventBus<ShowOverlayUIEvent>.Subscribe(OnShowOverlayUIEvent);
        FlushPendingRegistrations();
    }

    private void Start()
    {
        _showUIPanel?.Raise("UI");

        foreach (var overlay in _overlayControllers)
        {
            overlay.Value.Hide();
        }
    }

    private void OnDestroy()
    {
        EventBus<ShowOverlayUIEvent>.Unsubscribe(OnShowOverlayUIEvent);

        if (I == this)
        {
            I = null;
        }
    }

    public static void RegisterScreen(UIScreenId id, IUIScreenController controller, bool replaceExisting = true)
        => RegisterOrQueue(ui => ui.RegisterScreenInternal(id, controller, replaceExisting));

    public static void UnregisterScreen(UIScreenId id, IUIScreenController controller)
    {
        if (I == null)
        {
            return;
        }

        I.UnregisterScreenInternal(id, controller);
    }

    public static void RegisterOverlay(UIOverlayId id, IUIOverlayController controller, bool replaceExisting = true)
        => RegisterOrQueue(ui => ui.RegisterOverlayInternal(id, controller, replaceExisting));

    public static void UnregisterOverlay(UIOverlayId id, IUIOverlayController controller)
    {
        if (I == null)
        {
            return;
        }

        I.UnregisterOverlayInternal(id, controller);
    }

    public static void RegisterPopup(UIPopupId id, IUIPopupController controller, bool replaceExisting = true)
        => RegisterOrQueue(ui => ui.RegisterPopupInternal(id, controller, replaceExisting));

    public static void UnregisterPopup(UIPopupId id, IUIPopupController controller)
    {
        if (I == null)
        {
            return;
        }

        I.UnregisterPopupInternal(id, controller);
    }

    public void ShowScreen(UIScreenId id, object args = null, bool addToHistory = true)
    {
        if (!_screenControllers.TryGetValue(id, out var nextScreen))
        {
            Debug.LogError($"No registered screen controller for id {id}.");
            return;
        }

        if (_activeScreen != null)
        {
            if (addToHistory)
            {
                _screenHistory.Push(_activeScreen);
            }

            _activeScreen.Hide();
        }

        _activeScreen = nextScreen;
        _activeScreen.Show(args);
    }

    public bool NavigateBack(object args = null)
    {
        if (_screenHistory.Count == 0)
        {
            return false;
        }

        _activeScreen?.Hide();

        _activeScreen = _screenHistory.Pop();
        _activeScreen.Show(args);

        return true;
    }

    public void PushPopup(UIPopupId id, object args = null)
    {
        if (!_popupControllers.TryGetValue(id, out var popup))
        {
            Debug.LogError($"No registered popup controller for id {id}.");
            return;
        }

        _popupStack.Push(popup);
        popup.Show(args);
    }

    public void PopPopup()
    {
        if (_popupStack.Count == 0)
        {
            return;
        }

        var top = _popupStack.Pop();
        top.Hide();
        top.Dispose();
    }

    public void ShowOverlay(UIOverlayId id)
    {
        if (!_overlayControllers.TryGetValue(id, out var overlay))
        {
            Debug.LogError($"No registered overlay controller for id {id}.");
            return;
        }

        overlay.Show();
    }

    public void HideOverlay(UIOverlayId id)
    {
        if (_overlayControllers.TryGetValue(id, out var overlay))
        {
            overlay.Hide();
        }
    }

    public IUIOverlayController GetOverlay(UIOverlayId id)
        => _overlayControllers.TryGetValue(id, out var overlay) ? overlay : null;

    public void ShowTooltip(string text) => TooltipRequested?.Invoke(text);

    public void ShowModal(string text) => ModalRequested?.Invoke(text);

    public void ShowToast(string text) => ToastRequested?.Invoke(text);

    private static void RegisterOrQueue(Action<UIManager> registration)
    {
        if (I != null)
        {
            registration(I);
            return;
        }

        PendingRegistrations.Add(registration);
    }

    private void FlushPendingRegistrations()
    {
        for (var i = 0; i < PendingRegistrations.Count; i++)
        {
            PendingRegistrations[i](this);
        }

        PendingRegistrations.Clear();
    }

    private void RegisterScreenInternal(UIScreenId id, IUIScreenController controller, bool replaceExisting)
    {
        RegisterController(_screenControllers, id, controller, replaceExisting);
        //controller.Init();
    }

    private void UnregisterScreenInternal(UIScreenId id, IUIScreenController controller)
    {
        UnregisterController(_screenControllers, id, controller);

        if (_activeScreen == controller)
        {
            _activeScreen = null;
        }
    }

    private void RegisterOverlayInternal(UIOverlayId id, IUIOverlayController controller, bool replaceExisting)
    {
        RegisterController(_overlayControllers, id, controller, replaceExisting);
        //controller.Init();
    }

    private void UnregisterOverlayInternal(UIOverlayId id, IUIOverlayController controller)
    {
        UnregisterController(_overlayControllers, id, controller);
    }

    private void RegisterPopupInternal(UIPopupId id, IUIPopupController controller, bool replaceExisting)
    {
        RegisterController(_popupControllers, id, controller, replaceExisting);
        //controller.Init();
    }

    private void UnregisterPopupInternal(UIPopupId id, IUIPopupController controller)
    {
        UnregisterController(_popupControllers, id, controller);
    }

    private static void RegisterController<TId, TController>(Dictionary<TId, TController> map, TId id, TController controller, bool replaceExisting)
    {
        if (controller == null)
        {
            return;
        }

        if (!replaceExisting && map.ContainsKey(id))
        {
            Debug.LogWarning($"UI controller for id {id} is already registered. Skipping.");
            return;
        }

        map[id] = controller;
    }

    private static void UnregisterController<TId, TController>(Dictionary<TId, TController> map, TId id, TController controller)
    {
        if (!map.TryGetValue(id, out var current) || !ReferenceEquals(current, controller))
        {
            return;
        }

        map.Remove(id);
    }

    private void OnShowOverlayUIEvent(ShowOverlayUIEvent evt)
    {
        ShowOverlay(evt.overlayId);
    }
}
