using MonopolyGO.Models;

namespace MonopolyGO.Interfaces
{
    public interface IInventoryService
    {
        int GetAmount(ItemType type);
        void AddAmount(ItemType type, int amount);
        void Save();
        void Load();
    }
}
