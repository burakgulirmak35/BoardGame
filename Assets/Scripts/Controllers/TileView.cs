using UnityEngine;
using UnityEngine.UI;
using TMPro;
using MonopolyGO.Interfaces;
using MonopolyGO.Models;

namespace MonopolyGO.Controllers
{
    public class TileView : MonoBehaviour, ITileReward
    {
        [Header("UI References")]
        [SerializeField] private TextMeshProUGUI _indexLabel;
        [SerializeField] private GameObject _rewardRoot;
        [SerializeField] private Image _rewardIcon;
        [SerializeField] private TextMeshProUGUI _rewardLabel;

        [Header("Icons")]
        [SerializeField] private ItemIconLibrary _iconLibrary;

        // ─── ITileReward ──────────────────────────────────────────────────────────
        public ItemType RewardItemType { get; private set; }
        public int RewardAmount { get; private set; }
        public bool HasReward { get; private set; }

        public void ApplyReward(IInventoryService inventory)
        {
            if (!HasReward) return;
            inventory.AddAmount(RewardItemType, RewardAmount);
        }

        // ─── Internal ─────────────────────────────────────────────────────────────
        public int AbsoluteIndex { get; private set; }

        public void Initialise(TileData data, int absoluteIndex)
        {
            AbsoluteIndex = absoluteIndex;
            RewardItemType = data.GetItemType();
            RewardAmount = data.rewardAmount;
            HasReward = data.HasReward;

            if (_indexLabel != null)
                _indexLabel.text = data.index.ToString();

            if (_rewardRoot != null)
                _rewardRoot.SetActive(HasReward);

            if (HasReward)
            {
                if (_rewardLabel != null)
                    _rewardLabel.text = $"+{RewardAmount}";

                if (_rewardIcon != null && _iconLibrary != null)
                    _rewardIcon.sprite = _iconLibrary.GetSprite(RewardItemType);
            }
        }
    }
}
