using System;

[Serializable]
public class NPC : Actor {

    public NPC(ActorDefinition definition) {
        ActorDefinition = definition;
    }

    public override void Move(GridPosition newPos)
    {
        // Call base implementation if needed
        base.Move(newPos);
        // Add NPC-specific logic here
    }


    public NPC Clone() {
        return new NPC(ActorDefinition);
    }
}