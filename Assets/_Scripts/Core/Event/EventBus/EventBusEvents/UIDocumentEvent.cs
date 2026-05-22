using UnityEngine.UIElements;

public struct UIDocumentEvent
{
    public UIDocument UIDocument { get; }

    public UIDocumentEvent(UIDocument uidocument)
    {
        UIDocument = uidocument;
    }
}