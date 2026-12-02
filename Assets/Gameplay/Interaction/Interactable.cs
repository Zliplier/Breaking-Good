using System;
using UnityEngine;
using UnityEngine.Events;

namespace Gameplay.Interaction
{
    public abstract class Interactable : MonoBehaviour
    {
        public SpriteOutlineRenderer outline;
        public GameObject prompt;
        
        public UnityEvent onInteract;

        public virtual void Interact(GameObject interactor)
        {
            onInteract?.Invoke();
        }

        private void OnEnable()
        {
            Selection(false);
        }

        public virtual void Selection(bool isSelected)
        {
            if (outline != null)
                outline.SetOutlineEnabled(isSelected);
            if (prompt != null)
                prompt.SetActive(isSelected);
        }
    }
}