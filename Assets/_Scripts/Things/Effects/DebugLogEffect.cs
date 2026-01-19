using UnityEngine;

[CreateAssetMenu(fileName = "DebugLogEffect", menuName = "Rogue/Interaction Effects/Debug Log")]
public class DebugLogEffect : InteractionEffect
{
    public string Message;
    public bool LogToConsole = true;

    public override void Execute(GridThingInstance instance, InteractionContext ctx)
    {
        if (LogToConsole)
        {
            string msg = Message
                .Replace("{pos}", instance.Pos.ToString())
                .Replace("{name}", instance.Def.DisplayName)
                .Replace("{state}", instance.State.ToString());
            
            Debug.Log(msg);
        }
    }
}
