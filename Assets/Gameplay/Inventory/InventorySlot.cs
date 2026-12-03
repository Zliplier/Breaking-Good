using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Gameplay.Inventory
{
    public class InventorySlot : MonoBehaviour
    {
        public Image itemIcon;
        public TextMeshProUGUI numberText;
        public ItemData item { get; private set; }
        public int number = 1;

        public void SetSlot(ItemData item, int number)
        {
            //Debug.Log("Set slot " + item.icon.name);
            this.item = item;
            itemIcon.sprite = this.item.icon;
            SetNumber(number);
        }

        public void Add(int number)
        {
            SetNumber(this.number + number);
        }

        public void SetNumber(int number)
        {
            if (number <= 0)
            {
                Destroy(gameObject);
            }
            this.number = number;
            numberText.gameObject.SetActive(number > 1);
            numberText.text = number.ToString();
        }
    }
}