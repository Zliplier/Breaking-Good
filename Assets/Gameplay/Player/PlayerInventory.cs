using System;
using System.Collections.Generic;
using Gameplay.Inventory;
using InputSO;
using UnityEngine;
using UnityEngine.InputSystem;
using Zlipacket.Core.Tools.Utilities;
using Zlipacket.Core.UI;

namespace Gameplay.Player
{
    public class PlayerInventory : MonoBehaviour
    {
        public CoverFlowManager flowDisplay;
        public List<InventorySlot> display;
        public InventorySlot slotPrefab;
        
        [Header("Input")]
        [field: SerializeField] public PlayerMapContext playerInputMap { get; private set; }

        private void OnEnable()
        {
            playerInputMap.OnScrollLeft += ScrollLeft;
            playerInputMap.OnScrollRight += ScrollRight;
        }

        private void OnDisable()
        {
            playerInputMap.OnScrollLeft -= ScrollLeft;
            playerInputMap.OnScrollRight -= ScrollRight;
        }

        public void ScrollRight(InputAction.CallbackContext context)
        {
            if (!context.performed || PauseManager.Instance.IsPaused)
                return;
            //Debug.Log("Scroll Right");
            flowDisplay.Next();
        }

        public void ScrollLeft(InputAction.CallbackContext context)
        {
            if (!context.performed || PauseManager.Instance.IsPaused)
                return;
            //Debug.Log("Scroll Left");
            flowDisplay.Previous();
        }

        public void Add(ItemData item)
        {
            Debug.Log($"Adding item {item.name} to inventory.");
            
            InventorySlot slot = display.Find(slot => string.Equals(slot.item.name, item.name, StringComparison.InvariantCultureIgnoreCase));
            
            if (slot != null)
            {
                slot.Add(1);
            }
            else
            {
                CreateSlot(item, 1);
            }
        }

        public ItemData Remove()
        {
            if (flowDisplay.SelectedItem == null)
                return null;
            
            InventorySlot slot = flowDisplay.SelectedItem.GetComponent<InventorySlot>();
            ItemData item = new ItemData(slot.item);
            
            if (slot == null)
                return null;
            
            slot.Add(-1);
            
            Debug.Log($"Removing item {slot.item.name} from inventory.");
            return item;
        }

        public void CreateSlot(ItemData item, int number)
        {
            InventorySlot slot = flowDisplay.AddItem<InventorySlot>(slotPrefab, -1);
            slot.SetSlot(item, number);
            display.Add(slot);
        }
    }
}