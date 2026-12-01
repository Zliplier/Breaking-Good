using System.Collections.Generic;
using Gameplay.Inventory;
using UnityEngine;

namespace Gameplay.Player
{
    public class PlayerInventory : MonoBehaviour
    {
        public List<ItemData> inventory;
        
        public void Add(ItemData item)
        {
            Debug.Log($"Adding item {item.name}");
            inventory.Add(item);
        }
        
        
    }
}