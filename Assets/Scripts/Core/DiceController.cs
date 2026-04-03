using UnityEngine;
using System.Collections;
using MonopolyGO.Controllers;
using MonopolyGO.Interfaces;
using MonopolyGO.Models;

namespace MonopolyGO.Core
{
    public class DiceController : MonoBehaviour, IDiceRoller
    {
        [Header("Dice Prefab")]
        [SerializeField] private GameObject _dicePrefab;
        [SerializeField] private Transform _playerTransform;

        [Header("Fizik - Atis")]
        [SerializeField] private float _spawnHeight = 2f;
        [SerializeField] private float _diceSpacing = 1.2f;
        [SerializeField] private float _throwForce = 6f;
        [SerializeField] private float _throwSpread = 0.3f;
        [SerializeField] private float _torqueForce = 8f;
        [SerializeField] private float _angularDamping = 1.5f;
        [SerializeField] private float _settleTime = 2.5f;

        [Header("Rotasyon Yonlendirme")]
        [SerializeField] private float _steerThreshold = 6f;
        [SerializeField] private float _steerForce = 20f;

        [Header("Final Duzeltme")]
        [SerializeField] private float _finalAlignDuration = 0.25f;

        private static readonly Vector3[] FaceRotations = new Vector3[]
        {
            Vector3.zero,
            new Vector3(-90,  0,  0),
            new Vector3(  0,  0,  0),
            new Vector3(  0,  0,-90),
            new Vector3(  0,  0, 90),
            new Vector3(180,  0,  0),
            new Vector3( 90,  0,  0),
        };

        private GameObject[] _dice = new GameObject[0];
        private Rigidbody[] _rigidbodies = new Rigidbody[0];

        public bool IsRolling { get; private set; }

        private Vector3 Forward => _playerTransform != null
            ? _playerTransform.forward : Vector3.forward;

        private Vector3 Pivot => _playerTransform != null
            ? _playerTransform.position : Vector3.zero;

        // ─── Events ───────────────────────────────────────────────────────────────

        private void OnEnable()
        {
            GameEvents.OnRollRequested += HandleRollRequested;
            GameEvents.OnDicePoolCreated += HandleDicePoolCreated;
            GameEvents.OnDiceCountChanged += HandleDiceCountChanged;
            GameEvents.OnPlayerMoveStopped += HandlePlayerMoveStopped;
        }

        private void OnDisable()
        {
            GameEvents.OnRollRequested -= HandleRollRequested;
            GameEvents.OnDicePoolCreated -= HandleDicePoolCreated;
            GameEvents.OnDiceCountChanged -= HandleDiceCountChanged;
            GameEvents.OnPlayerMoveStopped -= HandlePlayerMoveStopped;
        }

        private void HandleRollRequested(int[] values) => StartRoll(values);

        private void HandleDicePoolCreated(int maxCount)
        {
            SpawnDice(maxCount);
            UpdateActiveDice(SaveManager.Instance.DiceCount);
        }

        private void HandleDiceCountChanged(int count) => UpdateActiveDice(count);
        private void HandlePlayerMoveStopped() => StartCoroutine(MoveToPlayerRoutine());

        // ─── Spawn / Pool ─────────────────────────────────────────────────────────

        private void SpawnDice(int count)
        {
            for (int i = 0; i < _dice.Length; i++)
                if (_dice[i] != null) Destroy(_dice[i]);

            _dice = new GameObject[count];
            _rigidbodies = new Rigidbody[count];

            for (int i = 0; i < count; i++)
            {
                GameObject die = Instantiate(_dicePrefab, Pivot, Quaternion.identity);
                die.transform.localScale = Vector3.zero;
                die.SetActive(false);

                Rigidbody rb = die.GetComponent<Rigidbody>();
                if (rb == null) rb = die.AddComponent<Rigidbody>();
                rb.isKinematic = true;
                rb.angularDamping = _angularDamping;

                if (!die.TryGetComponent<Collider>(out _))
                    die.AddComponent<BoxCollider>();

                _dice[i] = die;
                _rigidbodies[i] = rb;
            }
        }

        private void UpdateActiveDice(int count)
        {
            for (int i = 0; i < _dice.Length; i++)
            {
                bool active = i < count;
                _dice[i].SetActive(active);
                if (active)
                {
                    _dice[i].transform.localScale = Vector3.zero;
                    _rigidbodies[i].isKinematic = true;
                }
            }
        }

        // ─── Public API ───────────────────────────────────────────────────────────

        public DiceRollResult Roll(int[] requestedValues)
        {
            if (requestedValues == null || requestedValues.Length == 0)
                return new DiceRollResult(new int[0]);
            return new DiceRollResult(requestedValues);
        }

        public void StartRoll(int[] values)
        {
            if (IsRolling) return;
            StartCoroutine(RollRoutine(values));
        }

        // ─── Roll Routine ─────────────────────────────────────────────────────────

        private IEnumerator RollRoutine(int[] values)
        {
            IsRolling = true;
            GameEvents.DiceRollStarted(values);

            int count = Mathf.Min(_dice.Length, values.Length);
            Vector3 pivot = Pivot;
            Vector3 forward = Forward;

            for (int i = 0; i < count; i++)
            {
                float offset = (i - (count - 1) / 2f) * _diceSpacing;
                Vector3 right = Vector3.Cross(Vector3.up, forward).normalized;
                Vector3 spawnPos = pivot + right * offset + Vector3.up * _spawnHeight;

                _dice[i].SetActive(true);
                _dice[i].transform.position = spawnPos;
                _dice[i].transform.localScale = Vector3.zero;
                _dice[i].transform.rotation = Random.rotation;
                _rigidbodies[i].linearVelocity = Vector3.zero;
                _rigidbodies[i].angularVelocity = Vector3.zero;
                _rigidbodies[i].isKinematic = true;
            }

            yield return StartCoroutine(ScaleAllDice(count, 0f, 1f, 0.2f));

            for (int i = 0; i < count; i++)
            {
                FXManager.Instance.PlayDustFX(_dice[i].transform.position);

                _rigidbodies[i].isKinematic = false;

                Vector3 spread = Random.insideUnitSphere * _throwSpread;
                spread.y = 0f;
                Vector3 dir = (forward + spread).normalized;

                _rigidbodies[i].AddForce(dir * _throwForce, ForceMode.Impulse);
                _rigidbodies[i].AddTorque(Random.insideUnitSphere * _torqueForce, ForceMode.Impulse);
            }

            Coroutine[] steerRoutines = new Coroutine[count];
            for (int i = 0; i < count; i++)
                steerRoutines[i] = StartCoroutine(SteerToFace(i, values[i]));

            yield return new WaitForSeconds(_settleTime);

            for (int i = 0; i < count; i++)
                if (steerRoutines[i] != null) StopCoroutine(steerRoutines[i]);

            Coroutine[] alignRoutines = new Coroutine[count];
            for (int i = 0; i < count; i++)
            {
                _rigidbodies[i].angularVelocity = Vector3.zero;
                _rigidbodies[i].isKinematic = true;
                alignRoutines[i] = StartCoroutine(FinalAlign(_dice[i], values[i]));
            }

            for (int i = 0; i < alignRoutines.Length; i++)
                yield return alignRoutines[i];

            IsRolling = false;
            GameEvents.DiceRollCompleted(Roll(values));
        }

        // ─── Rotasyon Yönlendirme ─────────────────────────────────────────────────

        private IEnumerator SteerToFace(int index, int targetFace)
        {
            Rigidbody rb = _rigidbodies[index];
            Quaternion target = Quaternion.Euler(FaceRotations[Mathf.Clamp(targetFace, 1, 6)]);

            while (true)
            {
                float angularSpeed = rb.angularVelocity.magnitude;

                if (angularSpeed < _steerThreshold)
                {
                    float t = 1f - Mathf.Clamp01(angularSpeed / _steerThreshold);
                    float strength = t * t * _steerForce;

                    Quaternion delta = target * Quaternion.Inverse(rb.rotation);
                    delta.ToAngleAxis(out float angle, out Vector3 axis);
                    if (angle > 180f) angle -= 360f;

                    if (axis.sqrMagnitude > 0.001f)
                        rb.AddTorque(axis.normalized * (angle * Mathf.Deg2Rad * strength), ForceMode.Acceleration);
                }

                yield return null;
            }
        }

        // ─── Final Hizalama ───────────────────────────────────────────────────────

        private IEnumerator FinalAlign(GameObject die, int targetFace)
        {
            Quaternion startRot = die.transform.rotation;
            Quaternion endRot = Quaternion.Euler(FaceRotations[Mathf.Clamp(targetFace, 1, 6)]);
            float elapsed = 0f;

            while (elapsed < _finalAlignDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / _finalAlignDuration));
                die.transform.rotation = Quaternion.Lerp(startRot, endRot, t);
                yield return null;
            }

            die.transform.rotation = endRot;
        }

        // ─── Helpers ──────────────────────────────────────────────────────────────

        private IEnumerator ScaleAllDice(int count, float from, float to, float duration)
        {
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float s = Mathf.Lerp(from, to, Mathf.Clamp01(elapsed / duration));
                for (int i = 0; i < count; i++)
                    _dice[i].transform.localScale = new Vector3(s, s, s);
                yield return null;
            }
            for (int i = 0; i < count; i++)
                _dice[i].transform.localScale = Vector3.one;
        }

        private IEnumerator MoveToPlayerRoutine()
        {
            yield return new WaitForSeconds(0.1f);
            GameEvents.DiceSpawnMoveCompleted();
        }
    }
}
