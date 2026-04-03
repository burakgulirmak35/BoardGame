using UnityEngine;
using System.Collections;
using MonopolyGO.Controllers;
using MonopolyGO.Models;
using MonopolyGO.UI;

namespace MonopolyGO.Core
{
    public class GameManager : MonoBehaviour
    {
        [Header("UI")]
        [SerializeField] private RewardPopupUI _rewardPopup;

        [Header("Dice Settings")]
        [SerializeField] private int _maxDiceCount = 6;

        [Header("Reward Timing")]
        [SerializeField] private float _rewardUIDelay = 1f;

        private void Start()
        {
            GameEvents.DicePoolCreated(_maxDiceCount);
        }

        private void OnEnable()
        {
            GameEvents.OnPlayerLanded += HandleLandedOnTile;
        }

        private void OnDisable()
        {
            GameEvents.OnPlayerLanded -= HandleLandedOnTile;
        }

        private void HandleLandedOnTile(int tileIndex, TileView tile)
        {
            if (tile == null) return;

            if (tile.HasReward)
            {
                tile.ApplyReward(InventoryManager.Instance);
                FXManager.Instance.PlayRewardFX(tile.RewardItemType, tile.transform.position);
                GameEvents.ItemCollected(tile.RewardItemType, tile.RewardAmount);
                StartCoroutine(ShowRewardPopupDelayed(tile.RewardItemType, tile.RewardAmount));
            }
        }

        private IEnumerator ShowRewardPopupDelayed(ItemType type, int amount)
        {
            yield return new WaitForSeconds(_rewardUIDelay);
            if (_rewardPopup != null) _rewardPopup.Show(type, amount);
        }
    }
}
