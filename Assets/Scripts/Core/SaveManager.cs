using System;
using System.IO;
using UnityEngine;

namespace MonopolyGO.Core
{
    public class SaveManager : MonoBehaviour
    {
        public static SaveManager Instance { get; private set; }

        private const string SaveFileName = "save.json";
        private string SavePath => Path.Combine(Application.persistentDataPath, SaveFileName);

        private SaveData _data;

        private void Awake()
        {
            if (Instance != null) { Destroy(gameObject); return; }
            Instance = this;
            Load();
        }

        // ─── Inventory ─────────────────────────────────────────────────────────
        public int Apples
        {
            get => _data.apples;
            set { _data.apples = value; Save(); }
        }

        public int Pears
        {
            get => _data.pears;
            set { _data.pears = value; Save(); }
        }

        public int Strawberries
        {
            get => _data.strawberries;
            set { _data.strawberries = value; Save(); }
        }

        // ─── Dice ──────────────────────────────────────────────────────────────
        public int DiceCount
        {
            get => _data.diceCount;
            set { _data.diceCount = value; Save(); }
        }

        // ─── IO ────────────────────────────────────────────────────────────────
        public void Save()
        {
            string json = JsonUtility.ToJson(_data);
            File.WriteAllText(SavePath, json);
        }

        public void Load()
        {
            if (!File.Exists(SavePath))
            {
                _data = new SaveData();
                return;
            }

            string json = File.ReadAllText(SavePath);
            _data = JsonUtility.FromJson<SaveData>(json);
        }

        [ContextMenu("Reset Save")]
        public void ResetSave()
        {
            _data = new SaveData();
            Save();
        }

        [Serializable]
        private class SaveData
        {
            public int apples = 0;
            public int pears = 0;
            public int strawberries = 0;
            public int diceCount = 2;
        }
    }
}