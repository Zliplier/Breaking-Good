using System;
using System.Collections.Generic;
using Gameplay.Inventory;
using Gameplay.Player;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Gameplay.Interaction
{
    public class ItemHolder : Interactable
    {
        public SpriteRenderer itemDisplay;
        public SpriteOutlineRenderer itemOutline;

        public List<InventoryItem> itemPool;
        
        private ItemData originalItem;
        public ItemData holdItem { get; private set; } = null;

        private void Start()
        {
            if (itemPool.Count > 0)
            {
                Add(itemPool[Random.Range(0, itemPool.Count)].data);
            }
        }

        public override void Selection(bool isSelected)
        {
            base.Selection(isSelected);
            if (itemOutline != null)
                itemOutline.SetOutlineEnabled(isSelected);
        }

        public override void Interact(GameObject interactor)
        {
            if (holdItem == null)
                return;
            
            onInteract?.Invoke();
            
            PlayerController.Instance.playerInventory.Add(holdItem);
            PlayerController.Instance.Steal();
            Remove();
        }

        public void Add(ItemData item)
        {
            if (holdItem != null)
                return;
            
            holdItem = item;
            itemDisplay.sprite = item.sprite;
        }

        public void Remove()
        {
            if (holdItem == null)
                return;
            
            holdItem = null;
            itemDisplay.sprite = null;
        }
    }
}