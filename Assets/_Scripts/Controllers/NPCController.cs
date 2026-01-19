using UnityEngine;

[CreateAssetMenu(fileName = "NPCController", menuName = "Rogue/Controller/NPC")]
public class NPCController : Controller
{
    public override IActorCommand GetMovementCommand(Actor actor)
    {
        return null;
    }

    public override IActorCommand GetInteractionCommand(Actor actor)
    {
        return null;
    }
}
