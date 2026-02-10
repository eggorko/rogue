using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public sealed class UIManager : MonoBehaviour
{
    public static UIManager I { get; private set; }

    [Header("UI Documents / Roots")]
    [SerializeField] private UIDocument _uiDocument;
    [SerializeField] private string _screensRootName = "ScreensRoot";
    [SerializeField] private string _overlaysRootName = "OverlaysRoot";
    [SerializeField] private string _popupsRootName = "PopupsRoot";

    [Header("Screen Definitions")]
    [SerializeField] private UIScreenRegistry _screenRegistry;

    public StringGameEvent _stringGameEvent;

    private VisualElement _screensRoot;
    private VisualElement _overlaysRoot;
    private VisualElement _popupsRoot;

    private readonly Dictionary<UIOverlayId, IUIOverlayController> _overlayCache = new();
    private readonly Dictionary<UIScreenId, IUIScreenController> _screenCache = new();
    private readonly Stack<IUIScreenController> _screenHistory = new();
    private IUIScreenController _activeScreen;

    private readonly Stack<IUIPopupController> _popupStack = new();

    public event Action<string> ToastRequested;
    public event Action<string> TooltipRequested;
    public event Action<string> ModalRequested;

    private void Awake()
    {
        EventBus<UIDocumentEvent>.Subscribe(OnUIDocumentEvent);
        EventBus<ShowOverlayUIEvent>.Subscribe(OnShowOverlayUIEvent);
    }

    public void Start()
    {
        _stringGameEvent.Raise("UI"); 
    }

    public void Init(){
     if (I != null && I != this)
        {
            Destroy(gameObject);
            return;
        }

        I = this;

        if (_uiDocument == null)
        {
            Debug.LogError("UIManager is missing UIDocument reference.");
            return;
        }

        var root = _uiDocument.rootVisualElement;
        _screensRoot = root.Q<VisualElement>(_screensRootName);
        _overlaysRoot = root.Q<VisualElement>(_overlaysRootName);
        _popupsRoot = root.Q<VisualElement>(_popupsRootName);

        if (_screensRoot == null || _overlaysRoot == null || _popupsRoot == null)
        {
            Debug.LogError("UI root containers not found. Check UXML root names.");
        }
    }

    private void OnDestroy()
    {
        if (I == this)
        {
            I = null;
        }
    }

    public void ShowScreen(UIScreenId id, object args = null, bool addToHistory = true)
    {
        var nextScreen = GetOrCreateScreen(id);
        if (nextScreen == null)
        {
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
        var popup = CreatePopup(id);
        if (popup == null)
        {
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

    public VisualElement GetOverlayRoot() => _overlaysRoot;

    public void ShowOverlay(UIOverlayId id)
    {
        var overlay = GetOrCreateOverlay(id);
        if (overlay != null)
        {
            overlay.Show();
        }
    }

    public void HideOverlay(UIOverlayId id)
    {
        if (_overlayCache.TryGetValue(id, out var overlay))
        {
            overlay.Hide();
        }
    }

    public IUIOverlayController GetOverlay(UIOverlayId id)
    {
        return _overlayCache.TryGetValue(id, out var overlay) ? overlay : null;
    }

    private IUIOverlayController GetOrCreateOverlay(UIOverlayId id)
    {
        if (_overlayCache.TryGetValue(id, out var cached))
        {
            return cached;
        }

        var def = _screenRegistry.GetOverlay(id);
        if (def == null)
        {
            Debug.LogError($"No UIOverlayDefinition registered for overlay id {id}.");
            return null;
        }

        var ve = def.Uxml.CloneTree();
        _overlaysRoot.Add(ve);

        var controller = def.CreateController();
        controller.Init(ve, this);

        _overlayCache[id] = controller;
        return controller;
    }

    public void ShowTooltip(string text)
    {
        TooltipRequested?.Invoke(text);
    }

    public void ShowModal(string text)
    {
        ModalRequested?.Invoke(text);
    }

    public void ShowToast(string text)
    {
        ToastRequested?.Invoke(text);
    }

    private IUIScreenController GetOrCreateScreen(UIScreenId id)
    {
        if (_screenCache.TryGetValue(id, out var cached))
        {
            return cached;
        }

        var def = _screenRegistry.GetScreen(id);
        if (def == null)
        {
            Debug.LogError($"No UIScreenDefinition registered for screen id {id}.");
            return null;
        }

        var ve = def.Uxml.CloneTree();
        _screensRoot.Add(ve);

        var controller = def.CreateController();
        controller.Init(ve, this);

        _screenCache[id] = controller;
        return controller;
    }

    private IUIPopupController CreatePopup(UIPopupId id)
    {
        var def = _screenRegistry.GetPopup(id);
        if (def == null)
        {
            Debug.LogError($"No UIPopupDefinition registered for popup id {id}.");
            return null;
        }

        var ve = def.Uxml.CloneTree();
        _popupsRoot.Add(ve);

        var controller = def.CreateController() as IUIPopupController;
        if (controller == null)
        {
            Debug.LogError($"Popup definition for id {id} did not create an IUIPopupController.");
            return null;
        }

        controller.Init(ve, this);
        return controller;
    }

    private void OnUIDocumentEvent(UIDocumentEvent evt)
    {
        _uiDocument = evt.UIDocument;
        Init();
    }

    private void OnShowOverlayUIEvent(ShowOverlayUIEvent evt)
    {
        ShowOverlay(evt.overlayId);
    }
}
