using UnityEngine;

namespace Rogue.Overworld
{
    /// <summary>
    /// Contract for anything that can drive an overworld actor (player input, AI, scripted cutscenes, etc.).
    /// </summary>
    public interface IOverworldActorController
    {
        void Initialize(OverworldActor actor);

        bool Act();

    }

    public abstract class OverworldActorControllerBase : MonoBehaviour, IOverworldActorController
    {
        public virtual void Initialize(OverworldActor actor)
        {
        }

        public virtual bool Act()
        {
            return false;
        }
    }
}
