using System;
using System.Collections.Generic;

namespace MonopolyGO.Models
{
    [Serializable]
    public class TileData
    {
        public int index;
        public string rewardType;
        public int rewardAmount;

        public bool HasReward => !string.IsNullOrEmpty(rewardType) &&
                                  rewardType != "empty" &&
                                  rewardAmount > 0;

        public ItemType GetItemType()
        {
            return rewardType?.ToLower() switch
            {
                "apple"       => ItemType.Apple,
                "pear"        => ItemType.Pear,
                "strawberry"  => ItemType.Strawberry,
                _             => ItemType.None
            };
        }
    }

    [Serializable]
    public class BoardData
    {
        public string boardName;
        public List<TileData> tiles;
    }
}
