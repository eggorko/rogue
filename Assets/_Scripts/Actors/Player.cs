using UnityEngine;

public class Player : Actor {
    public Player(ActorDefinition definition) {
        ActorDefinition = definition;
    }

    public override void Move(GridPosition newPos) {
        base.Move(newPos);
    }

        public NPC Clone() {
        return new NPC(ActorDefinition);
    }
}