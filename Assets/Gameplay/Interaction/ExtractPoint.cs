using Gameplay.Scene;
using UnityEngine;

namespace Gameplay.Interaction
{
    public class ExtractPoint : Interactable
    {
        public SpriteRenderer openSprite;
        public SpriteRenderer closeSprite;
        public SpriteOutlineRenderer openOutline;
        
        public SpriteRenderer promptDenied;

        public override void Start()
        {
            base.Start();
            
            openSprite.gameObject.SetActive(false);
            closeSprite.gameObject.SetActive(true);
            
            HeistScene.Instance.onModeChanged.AddListener((HeistMode mode) =>
            {
                if (mode == HeistMode.Escape)
                {
                    openSprite.gameObject.SetActive(true);
                    closeSprite.gameObject.SetActive(false);
                }
            });
        }

        public override void Selection(bool isSelected)
        {
            if (outline != null)
                outline.SetOutlineEnabled(isSelected);
            
            prompt.gameObject.SetActive(HeistScene.Instance.Mode == HeistMode.Escape && isSelected);
            openOutline.SetOutlineEnabled(isSelected);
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