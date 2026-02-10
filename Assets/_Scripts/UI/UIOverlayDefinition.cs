using UnityEngine;
using UnityEngine.UIElements;

public abstract class UIOverlayDefinition : ScriptableObject
{
    public UIOverlayId Id;
    public VisualTreeAsset Uxml;

    public abstract IUIOverlayController CreateController();
}
