using UnityEngine.UIElements;

public interface IUIController
{
    VisualElement GetRoot();
    void Init(VisualElement root, UIManager ui);
    void Show(object args = null);
    void Hide();
}

public interface IUIScreenController : IUIController
{
}

public interface IUIPopupController : IUIController
{
    void Dispose();
}

public interface IUIOverlayController : IUIController
{
}
