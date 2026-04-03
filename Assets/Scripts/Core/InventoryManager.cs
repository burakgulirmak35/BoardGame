using UnityEngine;
using System;
using MonopolyGO.Interfaces;
using MonopolyGO.Models;

namespace MonopolyGO.Core
{
    public class InventoryManager : MonoBehaviour, IInventoryService
    {
        public static InventoryManager Instance { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }

        public int GetAmount(ItemType type) => type switch
        {
            ItemType.Apple      => SaveManager.Instance.Apples,
            ItemType.Pear       => SaveManager.Instance.Pears,
            ItemType.Strawberry => SaveManager.Instance.Strawberries,
            _                   => 0
        };

        public void AddAmount(ItemType type, int amount)
        {
            if (amount <= 0) return;

            switch (type)
            {
                case ItemType.Apple:      SaveManager.Instance.Apples      += amount; break;
                case ItemType.Pear:       SaveManager.Instance.Pears       += amount; break;
                case ItemType.Strawberry: SaveManager.Instance.Strawberries += amount; break;
            }

            GameEvents.InventoryChanged();
        }

        public void Save() => SaveManager.Instance.Save();
        public void Load() => SaveManager.Instance.Load();

        [ContextMenu("Reset Inventory")]
        public void ResetInventory()
        {
            SaveManager.Instance.Apples       = 0;
            SaveManager.Instance.Pears        = 0;
            SaveManager.Instance.Strawberries = 0;
            GameEvents.InventoryChanged();
        }
    }
}
