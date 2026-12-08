using Gameplay.Scene;
using UnityEngine;

namespace Gameplay.Interaction
{
    public class ExtractPoint : Interactable
    {
        public SpriteRenderer promptDenied;
        
        public override void Selection(bool isSelected)
        {
            base.Selection(isSelected);
            
            promptDenied.gameObject.SetActive(HeistScene.Instance.Mode == HeistMode.Steal && isSelected);
        }

        public override void Interact(GameObject interactor)
        {
            base.Interact(interactor);
            
            if (HeistScene.Instance.Mode == HeistMode.Escape)
                HeistScene.Instance.Win();
        }
    }
}