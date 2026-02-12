using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public sealed class TopBarController : MonoBehaviour, IUIOverlayController, IGameEventListener<GameTimeSnapshot>
{
    [SerializeField] private UIOverlayId _overlayId = UIOverlayId.TopBar;

    [Header("Icon Sprites")]
    [SerializeField] private Sprite _turnIcon;
    [SerializeField] private Sprite _dayIcon;
    [SerializeField] private Sprite _timeOfDayStageIcon;

    [Header("Data Source")]
    [SerializeField] private GameTimeController _gameTimeController;

    private UIDocument _document;
    private VisualElement _root;
    private TopBarViewModel _viewModel;

    private Image _turnImage;
    private Image _dayImage;
    private Image _timeOfDayStageImage;
    private bool _isInitialized;

    private void Awake()
    {
        _document = GetComponent<UIDocument>();

        if (_gameTimeController == null)
        {
            _gameTimeController = FindFirstObjectByType<GameTimeController>();
        }
    }

    private void OnEnable()
    {
        UIManager.RegisterOverlay(_overlayId, this);

        if (_gameTimeController?.onTimeChanged != null)
        {
            _gameTimeController.onTimeChanged.RegisterListener(this);
        }
    }

    private void OnDisable()
    {
        if (_gameTimeController?.onTimeChanged != null)
        {
            _gameTimeController.onTimeChanged.UnregisterListener(this);
        }

        UIManager.UnregisterOverlay(_overlayId, this);
        _isInitialized = false;
    }

    public void OnEventRaised(GameTimeSnapshot value)
    {
        _viewModel?.UpdateFromSnapshot(value);
    }

    public VisualElement GetRoot() => _document != null ? _document.rootVisualElement : null;

    public void Init(VisualElement root, UIManager ui)
    {
        if (_isInitialized)
        {
            return;
        }

        _root = root;
        _viewModel = new TopBarViewModel();

        if (root != null)
        {
            root.dataSource = _viewModel;
        }

        _turnImage = root?.Q<Image>("turnIcon");
        _dayImage = root?.Q<Image>("dayIcon");
        _timeOfDayStageImage = root?.Q<Image>("timeOfDayStageIcon");

        ApplyIcons();

        if (_root != null)
        {
            _root.style.display = DisplayStyle.None;
        }

        if (_gameTimeController != null)
        {
            _viewModel.UpdateFromSnapshot(_gameTimeController.GetSnapshot());
        }

        _isInitialized = true;
    }

    public void Show(object args = null)
    {
        if (_root != null)
        {
            _root.style.display = DisplayStyle.Flex;
        }

        if (_gameTimeController != null && _viewModel != null)
        {
            _viewModel.UpdateFromSnapshot(_gameTimeController.GetSnapshot());
        }
    }

    public void Hide()
    {
        if (_root != null)
        {
            _root.style.display = DisplayStyle.None;
        }
    }

    private void ApplyIcons()
    {
        if (_turnImage != null && _turnIcon != null)
        {
            _turnImage.style.backgroundImage = new StyleBackground(_turnIcon);
        }

        if (_dayImage != null && _dayIcon != null)
        {
            _dayImage.style.backgroundImage = new StyleBackground(_dayIcon);
        }

        if (_timeOfDayStageImage != null && _timeOfDayStageIcon != null)
        {
            _timeOfDayStageImage.style.backgroundImage = new StyleBackground(_timeOfDayStageIcon);
        }
    }
}
