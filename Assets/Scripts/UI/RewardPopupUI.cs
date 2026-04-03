using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;
using MonopolyGO.Core;
using MonopolyGO.Models;

namespace MonopolyGO.UI
{
    public class RewardPopupUI : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private TextMeshProUGUI _rewardText;
        [SerializeField] private Image _rewardIcon;
        [SerializeField] private GameObject _popup;
        [SerializeField] private Animator _animator;

        [Header("Icons")]
        [SerializeField] private ItemIconLibrary _iconLibrary;

        [Header("Coin Pool")]
        [SerializeField] private Image _coinPrefab;
        [SerializeField] private Transform _coinPoolRoot;
        [SerializeField] private int _coinPoolSize = 20;
        [SerializeField] private float _coinInterval = 0.1f;
        [SerializeField] private float _coinFlyDuration = 0.6f;

        [Header("Timing")]
        [SerializeField] private float _playAnimDuration = 0.45f;
        [SerializeField] private float _closeAnimDuration = 0.3f;

        private readonly List<Image> _coinPool = new();

        // ─── Unity ────────────────────────────────────────────────────────────────

        private void Awake()
        {
            _popup.SetActive(false);
            InitCoinPool();
        }

        // ─── Coin Pool ────────────────────────────────────────────────────────────

        private void InitCoinPool()
        {
            for (int i = 0; i < _coinPoolSize; i++)
            {
                Image coin = Instantiate(_coinPrefab, _coinPoolRoot);
                coin.gameObject.SetActive(false);
                _coinPool.Add(coin);
            }
        }

        private Image TakeCoin()
        {
            for (int i = 0; i < _coinPool.Count; i++)
                if (!_coinPool[i].gameObject.activeInHierarchy) return _coinPool[i];

            Image extra = Instantiate(_coinPrefab, _coinPoolRoot);
            extra.gameObject.SetActive(false);
            _coinPool.Add(extra);
            return extra;
        }

        // ─── Public API ───────────────────────────────────────────────────────────

        public void Show(ItemType type, int amount)
        {
            _rewardText.text = $"+{amount}";

            if (_rewardIcon != null && _iconLibrary != null)
                _rewardIcon.sprite = _iconLibrary.GetSprite(type);

            _popup.SetActive(true);
            _animator.Play("Play");

            StartCoroutine(ShowRoutine(type, amount));
        }

        // ─── Routine ──────────────────────────────────────────────────────────────

        private IEnumerator ShowRoutine(ItemType type, int amount)
        {
            // Play animasyonu bitene kadar bekle
            yield return new WaitForSeconds(_playAnimDuration);

            // Close animasyonunu başlat
            _animator.Play("Close");

            // Coin'leri kayıt et ve uçur
            InventoryUI.Instance.RegisterCoins(amount);

            Transform source = _rewardIcon.transform;
            Transform target = InventoryUI.Instance.GetIconTransform(type);
            int pending = amount;

            for (int i = 0; i < amount; i++)
            {
                Image coin = TakeCoin();
                StartCoroutine(FlyRoutine(coin, source, target, type, () => pending--));
                yield return new WaitForSeconds(_coinInterval);
            }

            // Tüm coinler hedefe ulaşana kadar bekle
            yield return new WaitUntil(() => pending <= 0);

            // Close animasyonunun bitmesini bekle
            yield return new WaitForSeconds(_closeAnimDuration);

            _popup.SetActive(false);
            GameEvents.RewardAnimationCompleted();
        }

        private IEnumerator FlyRoutine(Image coin, Transform from, Transform to,
                                       ItemType type, System.Action onComplete)
        {
            coin.sprite = _iconLibrary.GetSprite(type);
            coin.gameObject.SetActive(true);

            Transform coinT = coin.transform;
            Vector3 startPos = from.position;
            coinT.position = startPos;

            float elapsed = 0f;
            while (elapsed < _coinFlyDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / _coinFlyDuration));
                coinT.position = Vector3.Lerp(startPos, to.position, t);
                yield return null;
            }

            coin.gameObject.SetActive(false);
            InventoryUI.Instance.PunchAndIncrement(type);
            onComplete?.Invoke();
        }
    }
}
