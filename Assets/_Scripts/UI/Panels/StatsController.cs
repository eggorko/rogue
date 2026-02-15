using Rogue.Overworld;
using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public sealed class StatsController : AbstractUIOverlayController, IGameEventListener<ActorStats>
{
    [SerializeField] private UIOverlayId _overlayId = UIOverlayId.StatsPanel;

    [Header("Icon Sprites")]
    [SerializeField] private Sprite _healthIcon;
    [SerializeField] private Sprite _hungerIcon;
    [SerializeField] private Sprite _thirstIcon;
    [SerializeField] private Sprite _fatigueIcon;

    [Header("Events")]
    [SerializeField] private ActorStatsGameEvent _statsChangedEvent;

    private Label _healthLabel;
    private Label _hungerLabel;
    private Label _thirstLabel;
    private Label _fatigueLabel;
    private Image _healthImage;
    private Image _hungerImage;
    private Image _thirstImage;
    private Image _fatigueImage;

    public void OnValidate()
    {
        Init();
    }

    private void OnEnable()
    {
        Init();
         _statsChangedEvent?.RegisterListener(this);
        UIManager.RegisterOverlay(_overlayId, this);
        
    }

    private void OnDisable()
    {
        _statsChangedEvent?.UnregisterListener(this);
        UIManager.UnregisterOverlay(_overlayId, this);
    }
    public override void Init()
    {
        base.Init();

        _healthLabel = _root?.Q<Label>("healthLabel");
        _hungerLabel = _root?.Q<Label>("hungerLabel");
        _thirstLabel = _root?.Q<Label>("thirstLabel");
        _fatigueLabel = _root?.Q<Label>("fatigueLabel");
        _healthImage = _root?.Q<Image>("healthIcon");
        _hungerImage = _root?.Q<Image>("hungerIcon");
        _thirstImage = _root?.Q<Image>("thirstIcon");
        _fatigueImage = _root?.Q<Image>("fatigueIcon");

        ApplyIcons();
        Hide();
    }

    public override void Show(object args = null)
    {
        base.Show(args);
        _statsChangedEvent?.RegisterListener(this);
    }

    public override void Hide()
    {
        base.Hide();
        _statsChangedEvent?.UnregisterListener(this);
    }

    public void OnEventRaised(ActorStats value) => HandleStatsChanged(value);

    private void HandleStatsChanged(ActorStats stats)
    {
        if (stats == null) return;

        if (_healthLabel != null)
        {
            _healthLabel.text = $"{stats.currentHealth:F0}/{stats.maxHealth:F0}";
        }

        if (_hungerLabel != null)
        {
            _hungerLabel.text = $"{stats.currentHunger:F0}/{stats.maxHunger:F0}";
        }

        if (_thirstLabel != null)
        {
            _thirstLabel.text = $"{stats.currentThirst:F0}/{stats.maxThirst:F0}";
        }

        if (_fatigueLabel != null)
        {
            _fatigueLabel.text = $"{stats.currentFatigue:F0}/{stats.maxFatigue:F0}";
        }
    }

    private void ApplyIcons()
    {
        
        if (_healthImage != null && _healthIcon != null)
        {
            _healthImage.style.backgroundImage = new StyleBackground(_healthIcon);
        }

        if (_hungerImage != null && _hungerIcon != null)
        {
            _hungerImage.style.backgroundImage = new StyleBackground(_hungerIcon);
        }

        if (_thirstImage != null && _thirstIcon != null)
        {
            _thirstImage.style.backgroundImage = new StyleBackground(_thirstIcon);
        }

        if (_fatigueImage != null && _fatigueIcon != null)
        {
            _fatigueImage.style.backgroundImage = new StyleBackground(_fatigueIcon);
        }
    }
}
