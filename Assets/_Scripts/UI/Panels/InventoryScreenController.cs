using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public sealed class InventoryScreenController : MonoBehaviour, IUIScreenController
{
    [SerializeField] private UIScreenId _screenId = UIScreenId.Inventory;

    private UIDocument _document;
    private VisualElement _root;
    private UIManager _ui;
    private Button _closeBtn;
    private bool _isInitialized;

    private void Awake()
    {
        _document = GetComponent<UIDocument>();
    }

    private void OnEnable()
    {
        UIManager.RegisterScreen(_screenId, this);
    }

    private void OnDisable()
    {
        if (_closeBtn != null)
        {
            _closeBtn.clicked -= OnClose;
        }

        UIManager.UnregisterScreen(_screenId, this);
        _isInitialized = false;
    }

    public VisualElement GetRoot() => _document != null ? _document.rootVisualElement : null;

    public void Init(VisualElement root, UIManager ui)
    {
        if (_isInitialized)
        {
            return;
        }

        _root = root;
        _ui = ui;

        _closeBtn = _root?.Q<Button>("CloseButton");
        if (_closeBtn != null)
        {
            _closeBtn.clicked += OnClose;
        }

        if (_root != null)
        {
            _root.style.display = DisplayStyle.None;
        }

        _isInitialized = true;
    }

    public void Show(object args = null)
    {
        if (_root != null)
        {
            _root.style.display = DisplayStyle.Flex;
        }
    }

    public void Hide()
    {
        if (_root != null)
        {
            _root.style.display = DisplayStyle.None;
        }
    }

    private void OnClose()
    {
        _ui?.ShowScreen(UIScreenId.WorldHud);
    }
}
