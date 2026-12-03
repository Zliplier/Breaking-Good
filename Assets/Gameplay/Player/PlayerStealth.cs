using UnityEngine;
using UnityEngine.UI;

namespace Gameplay.Player
{
    public class PlayerStealth : MonoBehaviour
    {
        public GameObject visual;

        public bool IsHiding { get; private set; } = false;

        public void Hide()
        {
            visual.SetActive(false);
            IsHiding = true;
        }

        public void Show()
        {
            visual.SetActive(true);
            IsHiding = false;
        }
    }
}