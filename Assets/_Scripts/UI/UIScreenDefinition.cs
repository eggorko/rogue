using UnityEngine;
using UnityEngine.UIElements;

public abstract class UIScreenDefinition : ScriptableObject
{
    public UIScreenId Id;
    public VisualTreeAsset Uxml;

    public abstract IUIScreenController CreateController();
}
