using UnityEngine;
using UnityEngine.UIElements;

public sealed class TopBarController : IUIOverlayController, IGameEventListener<GameTimeSnapshot>
{
    private VisualElement _root;
    private UIManager _ui;
    private GameTimeSnapshotGameEvent _timeChangedEvent;

    private Sprite _turnIcon;
    private Sprite _dayIcon;
    private Sprite _timeOfDayStageIcon;

    private Label _turnLabel;
    private Label _dayLabel;
    private Label _timeOfDayStageLabel;
    private Image _turnImage;
    private Image _dayImage;
    private Image _timeOfDayStageImage;

    public void SetIcons(Sprite turnIcon, Sprite dayIcon, Sprite timeOfDayStageIcon)
    {
        _turnIcon = turnIcon;
        _dayIcon = dayIcon;
        _timeOfDayStageIcon = timeOfDayStageIcon;
    }

    public void SetTimeEvent(GameTimeSnapshotGameEvent timeChangedEvent)
    {
        _timeChangedEvent = timeChangedEvent;
    }

    public void Init(VisualElement root, UIManager ui)
    {
        _root = root;
        _ui = ui;

        _turnLabel = root.Q<Label>("turnLabel");
        _dayLabel = root.Q<Label>("dayLabel");
        _timeOfDayStageLabel = root.Q<Label>("timeOfDayStageLabel");
        _turnImage = root.Q<Image>("turnIcon");
        _dayImage = root.Q<Image>("dayIcon");
        _timeOfDayStageImage = root.Q<Image>("timeOfDayStageIcon");

        ApplyIcons();
    }

    public void Show(object args = null)
    {
        _root.style.display = DisplayStyle.Flex;
        _timeChangedEvent?.RegisterListener(this);
    }

    public void Hide()
    {
        _timeChangedEvent?.UnregisterListener(this);
        _root.style.display = DisplayStyle.None;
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
