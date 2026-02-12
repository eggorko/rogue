using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public sealed class TopBarController : MonoBehaviour, IUIOverlayController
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

    private Label _turnLabel;
    private Label _dayLabel;
    private Label _timeOfDayStageLabel;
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
    }

    private void OnDisable()
    {
        UIManager.UnregisterOverlay(_overlayId, this);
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

        _turnLabel = root?.Q<Label>("turnLabel");
        _dayLabel = root?.Q<Label>("dayLabel");
        _timeOfDayStageLabel = root?.Q<Label>("timeOfDayStageLabel");
        _turnImage = root?.Q<Image>("turnIcon");
        _dayImage = root?.Q<Image>("dayIcon");
        _timeOfDayStageImage = root?.Q<Image>("timeOfDayStageIcon");

        ApplyIcons();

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

        BindFromCurrentSnapshot();
    }

    public void Hide()
    {
        if (_root != null)
        {
            _root.style.display = DisplayStyle.None;
        }
    }

    private void BindFromCurrentSnapshot()
    {
        if (_gameTimeController == null)
        {
            return;
        }

        HandleTimeChanged(_gameTimeController.GetSnapshot());
    }

    private void HandleTimeChanged(GameTimeSnapshot snapshot)
    {
        if (_turnLabel != null)
        {
            _turnLabel.text = $"Turn {snapshot.Turn}";
        }

        if (_dayLabel != null)
        {
            _dayLabel.text = $"Day {snapshot.Day}";
        }

        if (_timeOfDayStageLabel != null)
        {
            _timeOfDayStageLabel.text = snapshot.TimeOfDayStage.ToString();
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
