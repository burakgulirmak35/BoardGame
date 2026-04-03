using MonopolyGO.Models;

namespace MonopolyGO.Interfaces
{
    public interface ITileReward
    {
        ItemType RewardItemType { get; }
        int RewardAmount { get; }
        bool HasReward { get; }
        void ApplyReward(IInventoryService inventory);
    }
}
