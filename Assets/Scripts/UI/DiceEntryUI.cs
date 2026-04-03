using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace MonopolyGO.UI
{
    public class DiceEntryUI : MonoBehaviour
    {
        [SerializeField] private Image _icon;
        [SerializeField] private TMP_InputField _inputField;

        private void Awake()
        {
            if (_inputField == null) return;
            _inputField.contentType = TMP_InputField.ContentType.IntegerNumber;
            _inputField.characterLimit = 1;
            _inputField.onEndEdit.AddListener(OnEndEdit);
        }

        private void OnDestroy()
        {
            if (_inputField != null)
                _inputField.onEndEdit.RemoveListener(OnEndEdit);
        }

        private void OnEndEdit(string input)
        {
            if (string.IsNullOrEmpty(input)) return;
            if (int.TryParse(input, out int val))
                _inputField.text = Mathf.Clamp(val, 1, 6).ToString();
        }

        public void SetValue(int value)
        {
            if (_inputField != null)
                _inputField.text = value.ToString();
        }

        public int GetValue()
        {
            if (_inputField == null) return Random.Range(1, 7);
            if (int.TryParse(_inputField.text, out int val))
                return Mathf.Clamp(val, 1, 6);
            return Random.Range(1, 7);
        }

        public void SetEmpty()
        {
            if (_inputField != null) _inputField.text = string.Empty;
        }
    }
}
