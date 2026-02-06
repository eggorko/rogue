using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public sealed class TopBarController : MonoBehaviour
{
    [Header("Icon Sprites")]
    [SerializeField] private Sprite turnIcon;
    [SerializeField] private Sprite dayIcon;
    [SerializeField] private Sprite timeOfDayStageIcon;

    private Label _turnLabel;
    private Label _dayLabel;
    private Label _timeOfDayStageLabel;
    private Image _turnImage;
    private Image _dayImage;
    private Image _timeOfDayStageImage;

    private void OnEnable()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;

        _turnLabel = root.Q<Label>("turnLabel");
        _dayLabel = root.Q<Label>("dayLabel");
        _timeOfDayStageLabel = root.Q<Label>("timeOfDayStageLabel");
        _turnImage = root.Q<Image>("turnIcon");
        _dayImage = root.Q<Image>("dayIcon");
        _timeOfDayStageImage = root.Q<Image>("timeOfDayStageIcon");

        ApplyIcons();
    }

    public void HandleTimeChanged(GameTimeSnapshot snapshot)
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
        if (_turnImage != null && turnIcon != null)
        {
            _turnImage.style.backgroundImage = new StyleBackground(turnIcon);
        }

        if (_dayImage != null && dayIcon != null)
        {
            _dayImage.style.backgroundImage = new StyleBackground(dayIcon);
        }

        if (_timeOfDayStageImage != null && timeOfDayStageIcon != null)
        {
            _timeOfDayStageImage.style.backgroundImage = new StyleBackground(timeOfDayStageIcon);
        }
    }
}
