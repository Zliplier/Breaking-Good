using System;
using UnityEngine;

namespace Gameplay.Interaction
{
    public abstract class Interactable : MonoBehaviour
    {
        public SpriteOutlineRenderer outline;
        public GameObject prompt;

        public abstract void Interact(GameObject interactor);

        private void OnEnable()
        {
            Selection(false);
        }

        public virtual void Selection(bool isSelected)
        {
            Debug.Log("Selection: " + isSelected);
            
            if (outline != null)
                outline.SetOutlineEnabled(isSelected);
            if (prompt != null)
                prompt.SetActive(isSelected);
        }
    }
}