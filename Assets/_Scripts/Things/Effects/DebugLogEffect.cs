using UnityEngine;

// Plain C# class implementation
public class DebugLogEffect : InteractionEffect
{
    public string Message;
    public bool LogToConsole;

    public DebugLogEffect(string message, bool logToConsole = true)
    {
        Message = message;
        LogToConsole = logToConsole;
    }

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
