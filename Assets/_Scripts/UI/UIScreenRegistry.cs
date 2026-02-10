using System.Linq;
using UnityEngine;

[CreateAssetMenu(menuName = "UI/Screen Registry")]
public class UIScreenRegistry : ScriptableObject
{
    [SerializeField] private UIScreenDefinition[] _screens;
    [SerializeField] private UIPopupDefinition[] _popups;
    [SerializeField] private UIOverlayDefinition[] _overlays;

    public UIScreenDefinition GetScreen(UIScreenId id)
        => _screens.FirstOrDefault(s => s.Id == id);

    public UIPopupDefinition GetPopup(UIPopupId id)
        => _popups.FirstOrDefault(p => p.Id == id);

    public UIOverlayDefinition GetOverlay(UIOverlayId id)
        => _overlays.FirstOrDefault(o => o.Id == id);
}
