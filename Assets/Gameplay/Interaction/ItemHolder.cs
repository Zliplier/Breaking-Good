using System;
using System.Collections.Generic;
using Gameplay.Inventory;
using Gameplay.Player;
using Gameplay.Scene;
using UnityEngine;
using UnityEngine.Events;
using Random = UnityEngine.Random;

namespace Gameplay.Interaction
{
    public class ItemHolder : Interactable
    {
        public SpriteRenderer itemDisplay;
        public SpriteOutlineRenderer itemOutline;

        public List<InventoryItem> itemPool;
        
        public ItemData originalItem { get; private set; }
        public ItemData holdItem { get; private set; } = null;

        public UnityEvent onSteal;

        private void Awake()
        {
            if (itemPool.Count > 0)
            {
                ItemData data = itemPool[Random.Range(0, itemPool.Count)].data;
                Add(data);
                originalItem = new ItemData(data);
            }
        }

        public override void Selection(bool isSelected)
        {
            if (HeistManager.Instance.Mode == HeistMode.Steal && holdItem == null)
                return;
            
            if (outline != null)
                outline.SetOutlineEnabled(isSelected);
            if (prompt != null)
                prompt.SetActive(isSelected);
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
            
            onSteal?.Invoke();
            
            Selection(false);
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

        public bool CheckItem()
        {
            if (holdItem == null)
                return false;

            return string.Equals(originalItem.name, holdItem.name, StringComparison.InvariantCultureIgnoreCase);
        }
    }
}