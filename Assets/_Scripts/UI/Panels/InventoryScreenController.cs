using UnityEngine.UIElements;

public sealed class InventoryScreenController : IUIScreenController
{
    private VisualElement _root;
    private UIManager _ui;
    private Button _closeBtn;

    public void Init(VisualElement root, UIManager ui)
    {
        _root = root;
        _ui = ui;

        _closeBtn = _root.Q<Button>("CloseButton");
        if (_closeBtn != null)
        {
            _closeBtn.clicked += OnClose;
        }

        _root.style.display = DisplayStyle.None;
    }

    public void Show(object args = null)
    {
        _root.style.display = DisplayStyle.Flex;
    }

    public void Hide()
    {
        _root.style.display = DisplayStyle.None;
    }

    private void OnClose()
    {
        _ui.ShowScreen(UIScreenId.WorldHud);
    }
}
