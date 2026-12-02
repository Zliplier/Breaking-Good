using TMPro;
using UnityEngine;

namespace Gameplay.Inventory
{
    public class InventorySlot : MonoBehaviour
    {
        public TextMeshProUGUI numberText;
        public ItemData item { get; private set; }

        public void SetSlot(ItemData item, int number)
        {
            this.item = item;
            SetNumber(number);
        }

        public void SetNumber(int number)
        {
            numberText.gameObject.SetActive(number > 0);
            numberText.text = number.ToString();
        }
        
        
    }
}