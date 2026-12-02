using System;
using Gameplay.Player;
using UnityEngine;

namespace Gameplay.Interaction
{
    public class HidingPlace : Interactable
    {
        public SpriteRenderer hiddenSprite;

        public bool IsHidden { get; private set; } = false;

        private void Start()
        {
            hiddenSprite.gameObject.SetActive(false);
        }

        public override void Interact(GameObject interactor)
        {
            base.Interact(interactor);
            
            if (IsHidden)
                Show();
            else
                Hide();
        }

        private void Show()
        {
            IsHidden = false;
            PlayerController.Instance.Show();
            hiddenSprite.gameObject.SetActive(false);
        }

        private void Hide()
        {
            IsHidden = true;
            PlayerController.Instance.Hide();
            hiddenSprite.gameObject.SetActive(true);
        }
    }
}