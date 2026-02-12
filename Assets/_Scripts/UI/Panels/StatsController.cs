using Rogue.Overworld;
using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public sealed class StatsController : MonoBehaviour, IUIOverlayController, IGameEventListener<ActorStats>
{
    [SerializeField] private UIOverlayId _overlayId = UIOverlayId.StatsPanel;

    [Header("Icon Sprites")]
    [SerializeField] private Sprite _healthIcon;
    [SerializeField] private Sprite _hungerIcon;
    [SerializeField] private Sprite _thirstIcon;
    [SerializeField] private Sprite _fatigueIcon;

    [Header("Events")]
    [SerializeField] private ActorStatsGameEvent _statsChangedEvent;

    private UIDocument _document;
    private VisualElement _root;

    private Label _healthLabel;
    private Label _hungerLabel;
    private Label _thirstLabel;
    private Label _fatigueLabel;
    private Image _healthImage;
    private Image _hungerImage;
    private Image _thirstImage;
    private Image _fatigueImage;
    private bool _isInitialized;

    private void Awake()
    {
        _document = GetComponent<UIDocument>();
    }

    private void OnEnable()
    {
        UIManager.RegisterOverlay(_overlayId, this);
    }

    private void OnDisable()
    {
        _statsChangedEvent?.UnregisterListener(this);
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

        _healthLabel = root?.Q<Label>("healthLabel");
        _hungerLabel = root?.Q<Label>("hungerLabel");
        _thirstLabel = root?.Q<Label>("thirstLabel");
        _fatigueLabel = root?.Q<Label>("fatigueLabel");
        _healthImage = root?.Q<Image>("healthIcon");
        _hungerImage = root?.Q<Image>("hungerIcon");
        _thirstImage = root?.Q<Image>("thirstIcon");
        _fatigueImage = root?.Q<Image>("fatigueIcon");

        ApplyIcons();

        if (_root != null)
        {
            _root.style.display = DisplayStyle.None;
        }

        _isInitialized = true;
    }

    public void Show(object args = null)
    {
        Debug.Log("Show Stats");
        if (_root != null)
        {
            _root.style.display = DisplayStyle.Flex;
        }

        _statsChangedEvent?.RegisterListener(this);
    }

    public void Hide()
    {
        _statsChangedEvent?.UnregisterListener(this);

        if (_root != null)
        {
            _root.style.display = DisplayStyle.None;
        }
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
