using UnityEngine;
using System.Collections;
using MonopolyGO.Core;
using MonopolyGO.Models;

namespace MonopolyGO.Controllers
{
    public class PlayerController : MonoBehaviour
    {
        [Header("Movement Settings")]
        [SerializeField] private float _stepDuration = 0.18f;
        [SerializeField] private float _hopHeight = 0.6f;
        [SerializeField] private float _landDelay = 0.4f;
        [SerializeField] private float _groundHeight = 1f;

        [Header("Player Models")]
        [SerializeField] private GameObject _baseModel;
        [SerializeField] private GameObject[] _playerModels;

        [Header("Squash & Stretch")]
        [SerializeField] private float _stretchY = 0.35f;
        [SerializeField] private float _squashXZ = 0.15f;
        [SerializeField] private float _landSquashY = 0.72f;
        [SerializeField] private float _landSquashDuration = 0.12f;

        [Header("Model Rotation")]
        [SerializeField] private Vector3 _idleRotation = new Vector3(0f, 90f, 0f);
        [SerializeField] private Vector3 _moveRotation = new Vector3(0f, 0f, 0f);
        [SerializeField] private float _rotationDuration = 0.2f;

        public bool IsMoving { get; private set; }

        private int _absoluteIndex = 0;
        private TileView _currentTile;
        private Transform _modelTransform;

        public int CurrentDataIndex => BoardManager.Instance != null
            ? _absoluteIndex % BoardManager.Instance.TileCount
            : 0;

        // ─── Unity ────────────────────────────────────────────────────────────────

        private void OnEnable()
        {
            GameEvents.OnDiceRollCompleted += HandleRollCompleted;
        }

        private void OnDisable()
        {
            GameEvents.OnDiceRollCompleted -= HandleRollCompleted;
        }

        private void HandleRollCompleted(DiceRollResult result) => MoveBySteps(result.Sum);

        private void Start()
        {
            if (_baseModel != null) _baseModel.SetActive(false);

            if (_playerModels != null && _playerModels.Length > 0)
            {
                int index = Random.Range(0, _playerModels.Length);
                GameObject spawned = Instantiate(_playerModels[index], transform.position, transform.rotation, transform);
                _modelTransform = spawned.transform;
                _modelTransform.localRotation = Quaternion.Euler(_idleRotation);
            }
        }

        // ─── Public API ───────────────────────────────────────────────────────────

        public void MoveBySteps(int steps)
        {
            if (IsMoving || steps <= 0) return;
            StartCoroutine(MoveRoutine(steps));
        }

        // ─── Move Routine ─────────────────────────────────────────────────────────

        private IEnumerator MoveRoutine(int steps)
        {
            IsMoving = true;
            GameEvents.PlayerMoveStarted();

            yield return RotateModelTo(_moveRotation);

            for (int s = 0; s < steps; s++)
            {
                _absoluteIndex++;

                TileView nextTile = BoardManager.Instance.GetTileEnsured(_absoluteIndex);
                if (nextTile == null) continue;

                Vector3 from = transform.position;
                Vector3 to = nextTile.transform.position + Vector3.up * _groundHeight;

                yield return HopTo(from, to);
                yield return LandSquash();

                if (FXManager.Instance != null)
                {
                    FXManager.Instance.PlayJumpFX(nextTile.transform.position + new Vector3(0f, 1f, 0f));

                    int tileCount = BoardManager.Instance.TileCount;
                    if (_absoluteIndex > 0 && _absoluteIndex % tileCount == 0)
                        FXManager.Instance.PlayConfettiFX(nextTile.transform.position);
                }
            }

            _currentTile = BoardManager.Instance.GetTile(_absoluteIndex);

            StartCoroutine(RotateModelTo(_idleRotation));
            yield return new WaitForSeconds(_landDelay);

            IsMoving = false;
            GameEvents.PlayerLanded(CurrentDataIndex, _currentTile);
            GameEvents.PlayerMoveStopped();
        }

        // ─── Hop ──────────────────────────────────────────────────────────────────

        private IEnumerator HopTo(Vector3 from, Vector3 to)
        {
            float elapsed = 0f;
            while (elapsed < _stepDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / _stepDuration);
                float arc = Mathf.Sin(t * Mathf.PI);

                Vector3 pos = Vector3.Lerp(from, to, t);
                pos.y += _hopHeight * arc;
                transform.position = pos;

                if (_modelTransform != null)
                {
                    float sy = 1f + _stretchY * arc;
                    float sxz = 1f - _squashXZ * arc;
                    _modelTransform.localScale = new Vector3(sxz, sy, sxz);
                }

                yield return null;
            }

            transform.position = to;
            if (_modelTransform != null)
                _modelTransform.localScale = Vector3.one;
        }

        // ─── Model Rotation ───────────────────────────────────────────────────────

        private IEnumerator RotateModelTo(Vector3 targetEuler)
        {
            if (_modelTransform == null) yield break;

            Quaternion from = _modelTransform.localRotation;
            Quaternion to = Quaternion.Euler(targetEuler);
            float elapsed = 0f;

            while (elapsed < _rotationDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / _rotationDuration);
                _modelTransform.localRotation = Quaternion.Lerp(from, to, t);
                yield return null;
            }

            _modelTransform.localRotation = to;
        }

        // ─── Land Squash ──────────────────────────────────────────────────────────

        private IEnumerator LandSquash()
        {
            if (_modelTransform == null) yield break;

            float squashXZ = 1f + (1f - _landSquashY) * 1.5f;
            float half = _landSquashDuration * 0.5f;
            float elapsed = 0f;

            while (elapsed < half)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / half);
                float sy = Mathf.Lerp(1f, _landSquashY, t);
                float sxz = Mathf.Lerp(1f, squashXZ, t);
                _modelTransform.localScale = new Vector3(sxz, sy, sxz);
                yield return null;
            }

            elapsed = 0f;

            while (elapsed < half)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / half);
                float sy = Mathf.Lerp(_landSquashY, 1f, t);
                float sxz = Mathf.Lerp(squashXZ, 1f, t);
                _modelTransform.localScale = new Vector3(sxz, sy, sxz);
                yield return null;
            }

            _modelTransform.localScale = Vector3.one;
        }
    }
}
