using UnityEngine;
using TMPro;
using System.Collections;
using System.Collections.Generic;
using MonopolyGO.Core;
using MonopolyGO.Models;

namespace MonopolyGO.UI
{
    public class InventoryUI : MonoBehaviour
    {
        public static InventoryUI Instance { get; private set; }

        [Header("Apple")]
        [SerializeField] private RectTransform _appleIcon;
        [SerializeField] private TextMeshProUGUI _appleLabel;

        [Header("Pear")]
        [SerializeField] private RectTransform _pearIcon;
        [SerializeField] private TextMeshProUGUI _pearLabel;

        [Header("Strawberry")]
        [SerializeField] private RectTransform _strawberryIcon;
        [SerializeField] private TextMeshProUGUI _strawberryLabel;

        [Header("Punch")]
        [SerializeField] private float _punchScale = 1.1f;
        [SerializeField] private float _punchDuration = 0.15f;

        private readonly Dictionary<ItemType, int> _displayed = new();
        private readonly Dictionary<ItemType, Coroutine> _punchRoutines = new();

        private int _coinsInFlight;

        // ─── Unity ────────────────────────────────────────────────────────────────

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }

        private void OnEnable() => GameEvents.OnInventoryChanged += OnInventoryChanged;
        private void OnDisable() => GameEvents.OnInventoryChanged -= OnInventoryChanged;
        private void Start() => ForceRefresh();

        // ─── Refresh ──────────────────────────────────────────────────────────────

        private void OnInventoryChanged()
        {
            if (_coinsInFlight > 0) return;
            ForceRefresh();
        }

        private void ForceRefresh()
        {
            UpdateDisplayed(ItemType.Apple, InventoryManager.Instance.GetAmount(ItemType.Apple));
            UpdateDisplayed(ItemType.Pear, InventoryManager.Instance.GetAmount(ItemType.Pear));
            UpdateDisplayed(ItemType.Strawberry, InventoryManager.Instance.GetAmount(ItemType.Strawberry));
        }

        private void UpdateDisplayed(ItemType type, int amount)
        {
            _displayed[type] = amount;
            SetLabel(GetLabel(type), amount);
        }

        private static void SetLabel(TextMeshProUGUI label, int amount)
        {
            if (label != null) label.text = $"x{amount}";
        }

        // ─── Public API ───────────────────────────────────────────────────────────

        public RectTransform GetIconTransform(ItemType type) => type switch
        {
            ItemType.Apple => _appleIcon,
            ItemType.Pear => _pearIcon,
            ItemType.Strawberry => _strawberryIcon,
            _ => null
        };

        public void RegisterCoins(int count) => _coinsInFlight += count;

        public void PunchAndIncrement(ItemType type)
        {
            _displayed.TryGetValue(type, out int current);
            _displayed[type] = current + 1;
            SetLabel(GetLabel(type), _displayed[type]);

            if (_punchRoutines.TryGetValue(type, out Coroutine running) && running != null)
            {
                StopCoroutine(running);
                GetIcon(type).localScale = Vector3.one;
            }
            _punchRoutines[type] = StartCoroutine(PunchRoutine(GetIcon(type)));

            _coinsInFlight = Mathf.Max(0, _coinsInFlight - 1);
            if (_coinsInFlight == 0)
                ForceRefresh();
        }

        // ─── Punch Coroutine ──────────────────────────────────────────────────────

        private IEnumerator PunchRoutine(RectTransform icon)
        {
            float half = _punchDuration * 0.5f;
            float elapsed = 0f;

            while (elapsed < half)
            {
                elapsed += Time.deltaTime;
                float s = Mathf.Lerp(1f, _punchScale, elapsed / half);
                icon.localScale = new Vector3(s, s, s);
                yield return null;
            }

            elapsed = 0f;
            while (elapsed < half)
            {
                elapsed += Time.deltaTime;
                float s = Mathf.Lerp(_punchScale, 1f, elapsed / half);
                icon.localScale = new Vector3(s, s, s);
                yield return null;
            }

            icon.localScale = Vector3.one;
        }

        // ─── Helpers ──────────────────────────────────────────────────────────────

        private RectTransform GetIcon(ItemType type) => type switch
        {
            ItemType.Apple => _appleIcon,
            ItemType.Pear => _pearIcon,
            ItemType.Strawberry => _strawberryIcon,
            _ => null
        };

        private TextMeshProUGUI GetLabel(ItemType type) => type switch
        {
            ItemType.Apple => _appleLabel,
            ItemType.Pear => _pearLabel,
            ItemType.Strawberry => _strawberryLabel,
            _ => null
        };
    }
}
