using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;
using MonopolyGO.Core;

namespace MonopolyGO.UI
{
    public class DiceInputUI : MonoBehaviour
    {
        [Header("Prefabs")]
        [SerializeField] private DiceEntryUI _diceEntryPrefab;
        [SerializeField] private Button _diceCountButtonPrefab;

        [Header("Containers")]
        [SerializeField] private Transform _diceEntriesContainer;
        [SerializeField] private Transform _diceCountButtonsContainer;

        [Header("Dice Count Selector")]
        [SerializeField] private Button _diceSelectButton;

        [Header("Roll")]
        [SerializeField] private Button _rollButton;

        [Header("Animation")]
        [SerializeField] private float _entryAnimDuration = 0.2f;
        [SerializeField] private float _buttonAnimDuration = 0.15f;
        [SerializeField] private float _panelAnimDuration = 0.25f;

        private List<DiceEntryUI> _diceEntries = new List<DiceEntryUI>();
        private List<Button> _diceCountButtons = new List<Button>();

        private int _diceCount = 0;
        private bool _panelOpen = false;
        private Coroutine _panelAnim;

        private bool _pendingReward;
        private bool _isRolling;

        private void OnEnable()
        {
            GameEvents.OnDicePoolCreated           += HandleDicePoolCreated;
            GameEvents.OnDiceSpawnMoveCompleted    += OnDiceReady;
            GameEvents.OnPlayerLanded              += OnPlayerLanded;
            GameEvents.OnRewardAnimationCompleted  += OnRewardAnimationCompleted;
        }

        private void OnDisable()
        {
            GameEvents.OnDicePoolCreated           -= HandleDicePoolCreated;
            GameEvents.OnDiceSpawnMoveCompleted    -= OnDiceReady;
            GameEvents.OnPlayerLanded              -= OnPlayerLanded;
            GameEvents.OnRewardAnimationCompleted  -= OnRewardAnimationCompleted;
        }

        private void Start()
        {
            _rollButton.onClick.AddListener(OnRollPressed);
            _diceSelectButton.onClick.AddListener(ToggleOptionsPanel);
        }

        private void OnDestroy()
        {
            _rollButton.onClick.RemoveListener(OnRollPressed);
            _diceSelectButton.onClick.RemoveListener(ToggleOptionsPanel);
        }

        private void HandleDicePoolCreated(int maxCount)
        {
            SpawnDiceEntries(maxCount);
            SpawnDiceCountButtons(maxCount);
            _diceCountButtonsContainer.gameObject.SetActive(false);
            InitDiceCount(SaveManager.Instance.DiceCount);
        }

        private void OnDiceReady()
        {
            if (!_pendingReward)
                SetInteractable(true);
        }

        private void OnPlayerLanded(int _, Controllers.TileView tile)
        {
            _pendingReward = tile != null && tile.HasReward;
        }

        private void OnRewardAnimationCompleted()
        {
            _pendingReward = false;
            SetInteractable(true);
        }

        private void SpawnDiceEntries(int count)
        {
            for (int i = 0; i < _diceEntries.Count; i++)
                Destroy(_diceEntries[i].gameObject);
            _diceEntries.Clear();

            for (int i = 0; i < count; i++)
            {
                DiceEntryUI entry = Instantiate(_diceEntryPrefab, _diceEntriesContainer);
                entry.gameObject.SetActive(false);
                entry.SetEmpty();
                _diceEntries.Add(entry);
            }
        }

        private void SpawnDiceCountButtons(int count)
        {
            for (int i = 0; i < _diceCountButtons.Count; i++)
                Destroy(_diceCountButtons[i].gameObject);
            _diceCountButtons.Clear();

            for (int i = 0; i < count; i++)
            {
                int captured = i + 1;
                Button btn = Instantiate(_diceCountButtonPrefab, _diceCountButtonsContainer);
                btn.gameObject.SetActive(true);
                btn.GetComponentInChildren<TextMeshProUGUI>().text = captured.ToString();
                btn.onClick.AddListener(() => SelectDiceCount(captured));
                _diceCountButtons.Add(btn);
            }
        }

        private void InitDiceCount(int count)
        {
            _diceCount = count;

            for (int i = 0; i < _diceEntries.Count; i++)
            {
                _diceEntries[i].gameObject.SetActive(i < count);
                _diceEntries[i].GetComponent<RectTransform>().localScale = Vector3.one;
            }

            for (int i = 0; i < _diceCountButtons.Count; i++)
                _diceCountButtons[i].GetComponent<RectTransform>().localScale = new Vector3(1f, 0f, 1f);
        }

        private void SelectDiceCount(int count)
        {
            int previousCount = _diceCount;
            _diceCount = count;
            SaveManager.Instance.DiceCount = count;
            GameEvents.DiceCountChanged(count);

            if (count > previousCount)
                StartCoroutine(OpenEntriesSequentially(previousCount, count));
            else if (count < previousCount)
                StartCoroutine(CloseEntriesSequentially(previousCount, count));

            CloseDiceSelectPanel();
        }

        private IEnumerator OpenEntriesSequentially(int from, int to)
        {
            for (int i = from; i < to; i++)
            {
                _diceEntries[i].gameObject.SetActive(true);
                yield return StartCoroutine(AnimateDiceEntry(_diceEntries[i], 0f, 1f));
            }
        }

        private IEnumerator CloseEntriesSequentially(int from, int to)
        {
            for (int i = from - 1; i >= to; i--)
            {
                yield return StartCoroutine(AnimateDiceEntry(_diceEntries[i], 1f, 0f));
                _diceEntries[i].gameObject.SetActive(false);
            }
        }

        private IEnumerator AnimateDiceEntry(DiceEntryUI entry, float from, float to)
        {
            float elapsed = 0f;
            RectTransform rect = entry.GetComponent<RectTransform>();
            rect.localScale = new Vector3(1f, from, 1f);

            while (elapsed < _entryAnimDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / _entryAnimDuration);
                rect.localScale = new Vector3(1f, Mathf.Lerp(from, to, t), 1f);
                yield return null;
            }

            rect.localScale = new Vector3(1f, to, 1f);
        }

        private void ToggleOptionsPanel()
        {
            if (_panelOpen) CloseDiceSelectPanel();
            else OpenDiceSelectPanel();
        }

        private void OpenDiceSelectPanel()
        {
            _panelOpen = true;
            if (_panelAnim != null) StopCoroutine(_panelAnim);
            _panelAnim = StartCoroutine(OpenPanelThenButtons());
        }

        private void CloseDiceSelectPanel()
        {
            _panelOpen = false;
            if (_panelAnim != null) StopCoroutine(_panelAnim);
            _panelAnim = StartCoroutine(CloseButtonsThenPanel());
        }

        private IEnumerator OpenPanelThenButtons()
        {
            for (int i = 0; i < _diceCountButtons.Count; i++)
                _diceCountButtons[i].GetComponent<RectTransform>().localScale = new Vector3(1f, 0f, 1f);

            _diceCountButtonsContainer.gameObject.SetActive(true);

            StartCoroutine(AnimateScale(_diceCountButtonsContainer, 0f, 1f));
            yield return new WaitForSeconds(_panelAnimDuration * 0.5f);

            for (int i = 0; i < _diceCountButtons.Count; i++)
                yield return StartCoroutine(AnimateButton(_diceCountButtons[i], 0f, 1f));
        }

        private IEnumerator CloseButtonsThenPanel()
        {
            for (int i = _diceCountButtons.Count - 1; i >= 0; i--)
                yield return StartCoroutine(AnimateButton(_diceCountButtons[i], 1f, 0f));

            yield return StartCoroutine(AnimateScale(_diceCountButtonsContainer, 1f, 0f));
            _diceCountButtonsContainer.gameObject.SetActive(false);
        }

        private IEnumerator AnimateScale(Transform target, float from, float to)
        {
            float elapsed = 0f;
            target.localScale = new Vector3(1f, from, 1f);

            while (elapsed < _panelAnimDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / _panelAnimDuration);
                target.localScale = new Vector3(1f, Mathf.Lerp(from, to, t), 1f);
                yield return null;
            }

            target.localScale = new Vector3(1f, to, 1f);
        }

        private IEnumerator AnimateButton(Button btn, float from, float to)
        {
            float elapsed = 0f;
            RectTransform rect = btn.GetComponent<RectTransform>();
            rect.localScale = new Vector3(1f, from, 1f);

            while (elapsed < _buttonAnimDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / _buttonAnimDuration);
                rect.localScale = new Vector3(1f, Mathf.Lerp(from, to, t), 1f);
                yield return null;
            }

            rect.localScale = new Vector3(1f, to, 1f);
        }

        private void OnRollPressed()
        {
            if (_isRolling) return;

            int[] values = new int[_diceCount];
            for (int i = 0; i < _diceCount; i++)
            {
                values[i] = _diceEntries[i].GetValue();
                _diceEntries[i].SetValue(values[i]);
            }

            _isRolling = true;
            SetInteractable(false);
            GameEvents.OnDiceRollCompleted += OnRollFinished;
            GameEvents.RollRequested(values);
        }

        private void OnRollFinished(Models.DiceRollResult _)
        {
            _isRolling = false;
            GameEvents.OnDiceRollCompleted -= OnRollFinished;

            for (int i = 0; i < _diceCount; i++)
                _diceEntries[i].SetEmpty();
        }

        private void SetInteractable(bool state)
        {
            if (_rollButton) _rollButton.interactable = state;
            if (_diceSelectButton) _diceSelectButton.interactable = state;
        }

    }
}