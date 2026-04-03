using System;
using MonopolyGO.Models;
using MonopolyGO.Controllers;

namespace MonopolyGO.Core
{
    public static class GameEvents
    {
        // ─── Dice ──────────────────────────────────────────────────────────────
        public static event Action<int[]> OnRollRequested;
        public static void RollRequested(int[] values) => OnRollRequested?.Invoke(values);

        public static event Action<int> OnDicePoolCreated;
        public static void DicePoolCreated(int maxCount) => OnDicePoolCreated?.Invoke(maxCount);

        public static event Action<int[]> OnDiceRollStarted;
        public static void DiceRollStarted(int[] values) => OnDiceRollStarted?.Invoke(values);

        public static event Action<DiceRollResult> OnDiceRollCompleted;
        public static void DiceRollCompleted(DiceRollResult result) => OnDiceRollCompleted?.Invoke(result);

        public static event Action<int> OnDiceCountChanged;
        public static void DiceCountChanged(int count) => OnDiceCountChanged?.Invoke(count);

        public static event Action OnDiceSpawnMoveCompleted;
        public static void DiceSpawnMoveCompleted() => OnDiceSpawnMoveCompleted?.Invoke();

        public static event Action OnRewardAnimationCompleted;
        public static void RewardAnimationCompleted() => OnRewardAnimationCompleted?.Invoke();

        // ─── Player ────────────────────────────────────────────────────────────
        public static event Action OnPlayerMoveStarted;
        public static void PlayerMoveStarted() => OnPlayerMoveStarted?.Invoke();

        public static event Action OnPlayerMoveStopped;
        public static void PlayerMoveStopped() => OnPlayerMoveStopped?.Invoke();

        public static event Action<int, TileView> OnPlayerLanded;
        public static void PlayerLanded(int tileIndex, TileView tile) => OnPlayerLanded?.Invoke(tileIndex, tile);

        // ─── Inventory ─────────────────────────────────────────────────────────
        public static event Action<ItemType, int> OnItemCollected;
        public static void ItemCollected(ItemType type, int amount) => OnItemCollected?.Invoke(type, amount);

        public static event Action OnInventoryChanged;
        public static void InventoryChanged() => OnInventoryChanged?.Invoke();
    }
}