using UnityEngine;
using UnityEngine.UIElements;

public class UIDoc : MonoBehaviour
{
    public UIDocument _uiDocument;

    public void OnEnable()
    {
        //_uiDocument = GetComponent<UIDocument>();
        //EventBus<UIDocumentEvent>.Publish(new UIDocumentEvent(_uiDocument));
    }

    public void Start()
    {
        _uiDocument = GetComponent<UIDocument>();
        EventBus<UIDocumentEvent>.Publish(new UIDocumentEvent(_uiDocument));
        EventBus<ShowOverlayUIEvent>.Publish(new ShowOverlayUIEvent(UIOverlayId.TopBar));
    }
   
}
