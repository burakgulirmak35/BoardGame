using UnityEngine;
using System.Collections.Generic;
using MonopolyGO.Interfaces;
using MonopolyGO.Models;
using MonopolyGO.Controllers;

namespace MonopolyGO.Core
{
    public class BoardManager : MonoBehaviour
    {
        public static BoardManager Instance { get; private set; }

        [Header("Board Data")]
        [SerializeField] private string _boardResourcePath = "board_data";

        [Header("Tile Pool")]
        [SerializeField] private GameObject _tileViewPrefab;
        [Tooltip("Toplam görünür tile (tek sayı: sol+orta+sağ, örn. 7)")]
        [SerializeField] private int _visibleTileCount = 7;
        [SerializeField] private float _tileSpacing = 2.5f;

        [Header("TileModel Pool")]
        [SerializeField] private GameObject _startTileModel;
        [SerializeField] private GameObject[] _tileModelPrefabs;
        [SerializeField] private int _tileModelPoolSize = 10;

        [Header("Roots")]
        [SerializeField] private Transform _tilePoolRoot;
        [SerializeField] private Transform _modelPoolRoot;

        // ─── State ────────────────────────────────────────────────────────────────

        private IBoardLoader _loader;
        private BoardData _boardData;

        private readonly List<TileView> _tilePool = new();
        private readonly List<GameObject> _modelPool = new();
        private readonly Dictionary<TileView, GameObject> _tileModelMap = new();

        private int _leftmostAbsolute;

        private int LeftBuffer => (_visibleTileCount - 1) / 2;

        public int TileCount => _boardData?.tiles?.Count ?? 0;
        public IReadOnlyList<TileView> TileViews => _tilePool;

        // ─── Unity ────────────────────────────────────────────────────────────────

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            _loader = new JsonBoardLoader();
        }

        private void Start() => BuildBoard();

        // ─── Build ────────────────────────────────────────────────────────────────

        public void BuildBoard()
        {
            _boardData = _loader.Load(_boardResourcePath);
            if (_boardData == null) return;

            InitModelPool();
            InitTilePool();
        }

        // ─── Model Pool ───────────────────────────────────────────────────────────

        private void InitModelPool()
        {
            foreach (var m in _modelPool)
                if (m != null) Destroy(m);
            _modelPool.Clear();

            for (int i = 0; i < _tileModelPoolSize; i++)
            {
                GameObject prefab = _tileModelPrefabs[Random.Range(0, _tileModelPrefabs.Length)];
                GameObject model = Instantiate(prefab, _modelPoolRoot);
                model.SetActive(false);
                _modelPool.Add(model);
            }
        }

        private GameObject TakeModel()
        {
            foreach (var m in _modelPool)
                if (!m.activeInHierarchy) return m;

            Debug.LogWarning("[BoardManager] TileModel pool doldu, genişletiliyor.");
            GameObject extra = Instantiate(
                _tileModelPrefabs[Random.Range(0, _tileModelPrefabs.Length)], _modelPoolRoot);
            _modelPool.Add(extra);
            return extra;
        }

        private void ReturnModel(TileView tile)
        {
            if (!_tileModelMap.TryGetValue(tile, out GameObject model)) return;
            model.transform.SetParent(_modelPoolRoot);
            model.transform.localPosition = Vector3.zero;
            model.SetActive(false);
            _tileModelMap.Remove(tile);
        }

        private void AttachModel(TileView tile, bool isStart = false)
        {
            GameObject model = isStart && _startTileModel != null
                ? Instantiate(_startTileModel, tile.transform)
                : TakeModel();

            model.transform.SetParent(tile.transform);
            model.transform.localPosition = Vector3.zero;
            model.transform.localRotation = Quaternion.identity;
            model.SetActive(true);
            _tileModelMap[tile] = model;
        }

        // ─── Tile Pool ────────────────────────────────────────────────────────────

        private void InitTilePool()
        {
            foreach (var tv in _tilePool)
            {
                ReturnModel(tv);
                if (tv != null) Destroy(tv.gameObject);
            }
            _tilePool.Clear();
            _tileModelMap.Clear();

            _leftmostAbsolute = -LeftBuffer;

            int spawnCount = Mathf.Min(_visibleTileCount, TileCount);
            for (int i = 0; i < spawnCount; i++)
            {
                int absoluteIndex = _leftmostAbsolute + i;
                Vector3 pos = transform.position + Vector3.right * (absoluteIndex * _tileSpacing);
                TileView view = SpawnTileView(pos, DataAt(absoluteIndex), absoluteIndex);
                AttachModel(view, isStart: absoluteIndex == 0);
                _tilePool.Add(view);
            }
        }

        private TileView SpawnTileView(Vector3 pos, TileData data, int absoluteIndex)
        {
            GameObject go = Instantiate(_tileViewPrefab, pos, Quaternion.identity, _tilePoolRoot);
            go.name = $"Tile_{absoluteIndex}";
            TileView view = go.GetComponent<TileView>();
            view.Initialise(data, absoluteIndex);
            return view;
        }

        // ─── Kayan Pencere ────────────────────────────────────────────────────────

        public void SlideWindowTo(int absolutePlayerIndex)
        {
            while (_leftmostAbsolute < absolutePlayerIndex - LeftBuffer)
                RecycleLeftToRight();
        }

        private void RecycleLeftToRight()
        {
            TileView leftTile = _tilePool[0];
            int newAbsolute = _leftmostAbsolute + _visibleTileCount;

            _tilePool.RemoveAt(0);
            _leftmostAbsolute++;

            ReturnModel(leftTile);

            TileView rightmost = _tilePool[_tilePool.Count - 1];
            leftTile.transform.position = rightmost.transform.position + Vector3.right * _tileSpacing;
            leftTile.gameObject.SetActive(true);
            leftTile.name = $"Tile_{newAbsolute}";
            leftTile.Initialise(DataAt(newAbsolute), newAbsolute);

            AttachModel(leftTile);
            _tilePool.Add(leftTile);
        }

        private TileData DataAt(int absoluteIndex) =>
            _boardData.tiles[((absoluteIndex % TileCount) + TileCount) % TileCount];

        // ─── Public API ───────────────────────────────────────────────────────────

        public TileView GetTileEnsured(int absoluteIndex)
        {
            SlideWindowTo(absoluteIndex);
            return GetTile(absoluteIndex);
        }

        public TileView GetTile(int absoluteIndex)
        {
            foreach (var tv in _tilePool)
                if (tv.gameObject.activeSelf && tv.AbsoluteIndex == absoluteIndex)
                    return tv;
            return null;
        }

        public Vector3 GetTileWorldPosition(int absoluteIndex)
        {
            TileView tv = GetTile(absoluteIndex);
            return tv != null ? tv.transform.position : Vector3.zero;
        }
    }
}
