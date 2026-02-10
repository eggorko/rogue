using UnityEngine;
using UnityEngine.UIElements;

[CreateAssetMenu(menuName = "UI/Overlay Definition/Top Bar")]
public sealed class TopBarOverlayDefinition : UIOverlayDefinition
{
    [Header("Icon Sprites")]
    [SerializeField] private Sprite _turnIcon;
    [SerializeField] private Sprite _dayIcon;
    [SerializeField] private Sprite _timeOfDayStageIcon;

    [Header("Events")]
    [SerializeField] private GameTimeSnapshotGameEvent _timeChangedEvent;

    public override IUIOverlayController CreateController()
    {
        var controller = new TopBarController();
        controller.SetIcons(_turnIcon, _dayIcon, _timeOfDayStageIcon);
        controller.SetTimeEvent(_timeChangedEvent);
        return controller;
    }
}
