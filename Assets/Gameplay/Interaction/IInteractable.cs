using UnityEngine;

namespace Gameplay.Interaction
{
    public interface IInteractable
    {
        Transform transform { get; }
        public void Interact();
    }
}