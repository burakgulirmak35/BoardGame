using UnityEngine;
using MonopolyGO.Interfaces;
using MonopolyGO.Models;

namespace MonopolyGO.Core
{
    public class JsonBoardLoader : IBoardLoader
    {
        public BoardData Load(string resourcePath)
        {
            TextAsset asset = Resources.Load<TextAsset>(resourcePath);

            if (asset == null)
            {
                Debug.LogError($"[JsonBoardLoader] Could not find resource at: {resourcePath}");
                return null;
            }

            BoardData data = JsonUtility.FromJson<BoardData>(asset.text);

            if (data == null || data.tiles == null || data.tiles.Count == 0)
            {
                Debug.LogError($"[JsonBoardLoader] Parsed board is empty or invalid.");
                return null;
            }

            for (int i = 0; i < data.tiles.Count; i++)
                data.tiles[i].index = i;

            return data;
        }
    }
}
