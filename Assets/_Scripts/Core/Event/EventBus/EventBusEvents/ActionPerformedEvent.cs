using UnityEngine;


public struct ActionPerformedEvent
{
    public string ActionName { get; }

    public ActionPerformedEvent(string actionName)
    {
      //Debug.Log("ActionPerformedEvent: " + actionName);
        ActionName = actionName;
    }
}
