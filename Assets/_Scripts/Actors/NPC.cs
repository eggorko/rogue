using System;

[Serializable]
public class NPC : Actor {

    public NPC(ActorDefinition definition) {
        ActorDefinition = definition;
    }

    public override void Move(GridPosition newPos)
    {
        base.Move(newPos);
    }


    public NPC Clone() {
        return new NPC(ActorDefinition);
    }
}