using System;
using Gameplay.Player;
using UnityEngine;

namespace Gameplay.Interaction
{
    public class HidingPlace : Interactable
    {
        public SpriteRenderer sprite;
        public SpriteRenderer hiddenSprite;
        public bool hideOriginalSprite = false;

        public Transform hidingPoint;

        public bool IsHidden { get; private set; } = false;
        
        public override void Start()
        {
            base.Start();
            hiddenSprite.gameObject.SetActive(false);
        }

        public override void Interact(GameObject interactor)
        {
            base.Interact(interactor);
            
            if (IsHidden)
                Show();
            else
            {
                Warp.Teleport(interactor, new Vector3(hidingPoint.position.x, interactor.transform.position.y, hidingPoint.position.z));
                Hide();
            }
        }

        private void Show()
        {
            IsHidden = false;
            PlayerController.Instance.Show();
            hiddenSprite.gameObject.SetActive(false);
            sprite.gameObject.SetActive(true);
        }

        private void Hide()
        {
            IsHidden = true;
            PlayerController.Instance.Hide();
            hiddenSprite.gameObject.SetActive(true);
            sprite.gameObject.SetActive(!hideOriginalSprite);
        }
    }
}