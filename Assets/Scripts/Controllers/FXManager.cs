using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using MonopolyGO.Models;

namespace MonopolyGO.Controllers
{
    public class FXManager : MonoBehaviour
    {
        public static FXManager Instance { get; private set; }

        [Header("Prefabs")]
        [SerializeField] private ParticleSystem _jumpFXPrefab;
        [SerializeField] private ParticleSystem _dustFXPrefab;
        [SerializeField] private ParticleSystem _rewardAppleFXPrefab;
        [SerializeField] private ParticleSystem _rewardPearFXPrefab;
        [SerializeField] private ParticleSystem _rewardStrawberryFXPrefab;
        [SerializeField] private ParticleSystem _confettiFXPrefab;

        [Header("Reward FX")]
        [SerializeField] private Vector3 _rewardFXOffset = Vector3.zero;

        [Header("Pool Sizes")]
        [SerializeField] private int _jumpPoolSize = 6;
        [SerializeField] private int _dustPoolSize = 4;
        [SerializeField] private int _rewardPoolSize = 4;
        [SerializeField] private int _confettiPoolSize = 2;

        private Pool _jumpPool;
        private Pool _dustPool;
        private Pool _rewardApplePool;
        private Pool _rewardPearPool;
        private Pool _rewardStrawberryPool;
        private Pool _confettiPool;

        // ─── Unity ────────────────────────────────────────────────────────────────

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;

            _jumpPool = new Pool(_jumpFXPrefab, _jumpPoolSize, transform);
            _dustPool = new Pool(_dustFXPrefab, _dustPoolSize, transform);
            _rewardApplePool = new Pool(_rewardAppleFXPrefab, _rewardPoolSize, transform);
            _rewardPearPool = new Pool(_rewardPearFXPrefab, _rewardPoolSize, transform);
            _rewardStrawberryPool = new Pool(_rewardStrawberryFXPrefab, _rewardPoolSize, transform);
            _confettiPool = new Pool(_confettiFXPrefab, _confettiPoolSize, transform);
        }

        // ─── Public API ───────────────────────────────────────────────────────────

        public void PlayJumpFX(Vector3 tileWorldPos)
        {
            Vector3 pos = new(tileWorldPos.x, 0.5f, tileWorldPos.z);
            PlayFromPool(_jumpPool, pos);
        }

        public void PlayDustFX(Vector3 pivotWorldPos)
        {
            PlayFromPool(_dustPool, pivotWorldPos);
        }

        public void PlayConfettiFX(Vector3 worldPos)
        {
            PlayFromPool(_confettiPool, new Vector3(worldPos.x, 1f, worldPos.z));
        }

        public void PlayRewardFX(ItemType type, Vector3 worldPos)
        {
            Pool pool = type switch
            {
                ItemType.Apple => _rewardApplePool,
                ItemType.Pear => _rewardPearPool,
                ItemType.Strawberry => _rewardStrawberryPool,
                _ => null
            };
            if (pool == null) return;

            PlayFromPool(pool, worldPos + _rewardFXOffset);
        }

        // ─── Pool Helpers ─────────────────────────────────────────────────────────

        private void PlayFromPool(Pool pool, Vector3 pos)
        {
            ParticleSystem ps = pool.Take();
            if (ps == null) return;

            ps.transform.position = pos;
            ps.gameObject.SetActive(true);
            ps.Play();
            StartCoroutine(ReturnWhenDone(ps, pool));
        }

        private IEnumerator ReturnWhenDone(ParticleSystem ps, Pool pool)
        {
            yield return new WaitWhile(() => ps.isPlaying);
            ps.gameObject.SetActive(false);
            pool.Return(ps);
        }

        // ─── Pool ─────────────────────────────────────────────────────────────────

        private class Pool
        {
            private readonly List<ParticleSystem> _items = new();
            private readonly ParticleSystem _prefab;
            private readonly Transform _root;

            public Pool(ParticleSystem prefab, int size, Transform root)
            {
                _prefab = prefab;
                _root = root;
                if (prefab == null) return;

                for (int i = 0; i < size; i++)
                {
                    ParticleSystem ps = Instantiate(prefab, root);
                    ps.gameObject.SetActive(false);
                    _items.Add(ps);
                }
            }

            public ParticleSystem Take()
            {
                if (_prefab == null) return null;

                for (int i = 0; i < _items.Count; i++)
                    if (!_items[i].gameObject.activeInHierarchy) return _items[i];

                ParticleSystem extra = Instantiate(_prefab, _root);
                extra.gameObject.SetActive(false);
                _items.Add(extra);
                return extra;
            }

            public void Return(ParticleSystem _) { }
        }
    }
}
