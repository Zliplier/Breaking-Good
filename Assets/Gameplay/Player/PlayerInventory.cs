using System.Collections.Generic;
using Gameplay.Inventory;
using UnityEngine;
using Zlipacket.Core.UI;

namespace Gameplay.Player
{
    public class PlayerInventory : MonoBehaviour
    {
        public CoverFlowManager flowDisplay;
        public List<InventorySlot> display;
        public InventorySlot slotPrefab;
        
        [Header("Inventory")]
        public List<ItemData> inventory;
        
        public void Add(ItemData item)
        {
            Debug.Log($"Adding item {item.name}");
            inventory.Add(item);
        }

        public void SyncDisplay()
        {
            foreach (var item in inventory)
            {
                
                
                
                
            }
        }

        public void CreateSlot(ItemData item, int number)
        {
            
        }
    }
}