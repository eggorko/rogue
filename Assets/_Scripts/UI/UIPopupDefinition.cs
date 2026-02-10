using UnityEngine;
using UnityEngine.UIElements;

public abstract class UIPopupDefinition : ScriptableObject
{
    public UIPopupId Id;
    public VisualTreeAsset Uxml;

    public abstract IUIController CreateController();
}
