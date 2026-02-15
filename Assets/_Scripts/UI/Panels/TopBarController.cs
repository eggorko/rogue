using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public sealed class TopBarController : AbstractUIOverlayController, IGameEventListener<GameTimeSnapshot>
{
    [SerializeField] private UIOverlayId _overlayId = UIOverlayId.TopBar;

    [Header("Icon Sprites")]
    [SerializeField] private Sprite _turnIcon;
    [SerializeField] private Sprite _dayIcon;
    [SerializeField] private Sprite _timeOfDayStageIcon;

    [Header("Events")]
    [SerializeField] private GameTimeSnapshotGameEvent _timeChangedEvent;
    
    private Label _turnLabel;
    private Label _dayLabel;
    private Label _timeOfDayStageLabel;
    private Image _turnImage;
    private Image _dayImage;
    private Image _timeOfDayStageImage;

      public void OnValidate()
    {
        Init();
    }

    public override void Awake()
    {
        base.Awake();
    }

    private void OnEnable()
    {
        Init();
        _timeChangedEvent?.RegisterListener(this);
        UIManager.RegisterOverlay(_overlayId, this);
                    EventBus<ShowOverlayUIEvent>.Publish(new ShowOverlayUIEvent(UIOverlayId.TopBar));

    }

    private void OnDisable()
    {
        _timeChangedEvent?.UnregisterListener(this);
        UIManager.UnregisterOverlay(_overlayId, this);
    }

    public override void Init()
    {
        base.Init();
        _turnLabel = _root?.Q<Label>("turnLabel");
        _dayLabel = _root?.Q<Label>("dayLabel");
        _timeOfDayStageLabel = _root?.Q<Label>("timeOfDayStageLabel");
        _turnImage = _root?.Q<Image>("turnIcon");
        _dayImage = _root?.Q<Image>("dayIcon");
        _timeOfDayStageImage = _root?.Q<Image>("timeOfDayStageIcon");

        ApplyIcons();
        Hide();
    }

    public override void Show(object args = null)
    {
        base.Show(args);
        _timeChangedEvent?.RegisterListener(this);
    }

    public override void Hide()
    {
        base.Hide();
        _timeChangedEvent?.UnregisterListener(this);
    }

    public void OnEventRaised(GameTimeSnapshot value) => HandleTimeChanged(value);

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
