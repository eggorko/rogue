using UnityEngine;
using UnityEngine.InputSystem;

namespace Rogue.Overworld
{
    /// <summary>
    /// Player-controlled overworld actor controller using the new Input System.
    /// Mirrors the Interior.PlayerController pattern but drives a scene GameObject.
    /// </summary>
    [AddComponentMenu("Rogue/Overworld/Controller/Player")]
    public sealed class OverworldPlayerController : OverworldActorControllerBase
    {
        public OverworldActor actor;

        public override void Initialize(OverworldActor actor)
        {
            this.actor = actor;
        }

        private void OnEnable()
        {
            EventBus<MoveInputEvent>.Subscribe(OnMoveInput);
        }

        private void OnDisable()
        {
            EventBus<MoveInputEvent>.Unsubscribe(OnMoveInput);
        }

        private void OnMoveInput(MoveInputEvent evt)
        {
            if (actor != null)
                actor.Move(evt.Direction);
        }

        public override bool Act()
        {
            return false;
        }


    }
}
