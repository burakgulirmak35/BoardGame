using System;

namespace MonopolyGO.Models
{
    [Serializable]
    public class InventoryData
    {
        public int apples;
        public int pears;
        public int strawberries;

        public int GetAmount(ItemType type)
        {
            return type switch
            {
                ItemType.Apple       => apples,
                ItemType.Pear        => pears,
                ItemType.Strawberry  => strawberries,
                _                    => 0
            };
        }

        public void AddAmount(ItemType type, int amount)
        {
            switch (type)
            {
                case ItemType.Apple:      apples      += amount; break;
                case ItemType.Pear:       pears       += amount; break;
                case ItemType.Strawberry: strawberries += amount; break;
            }
        }
    }
}
