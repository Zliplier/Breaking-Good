using System;
using Gameplay.Interaction;
using UnityEngine;

namespace Gameplay.Inventory
{
    [CreateAssetMenu(menuName = "Gameplay/Item", fileName = "New Item")]
    public class InventoryItem : ScriptableObject
    {
        public ItemData data;
    }

    [Serializable]
    public class ItemData
    {
        public string name;
        public Sprite sprite;
        public Sprite icon;
        public ItemHolder prefab;
    }
}