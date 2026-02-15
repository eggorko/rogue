using UnityEngine;
using UnityEngine.UIElements;

public interface IUIController
{
    void Init();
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

public abstract class AbstractUIOverlayController : MonoBehaviour, IUIOverlayController
{
    protected VisualElement _root;
    

    public virtual void Awake()
    {
        Init();
    }
    
    public virtual void Init()
    {
        Debug.Log("Base Init");
        _root = GetComponent<UIDocument>().rootVisualElement;
    }

    public virtual void Hide()
    {
        _root.style.display = DisplayStyle.None;
    }
    
    public virtual void Show(object args = null)
    {
      _root.style.display = DisplayStyle.Flex;
    }

}
