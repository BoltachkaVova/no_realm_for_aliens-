using System;
using Cysharp.Threading.Tasks;
using Puzzle.Core.Scripts.Data.App;
using UnityEngine;

namespace Puzzle.Core.Scripts.Services.SaveSystem
{
    public class SaveSystemPlayerPrefs : ISaveSystem
    {
        private const string SaveKey = "Save_System/Puzzle.Core";
        private const string CorruptedKey = SaveKey + "/Corrupted";

        public GameData GetData { get; private set; }

        public UniTask Initialized()
        {
            GetData = PlayerPrefs.HasKey(SaveKey)
                ? LoadData()
                : new GameData();

            return UniTask.CompletedTask;
        }

        public void SaveData()
        {
            try
            {
                var json = JsonUtility.ToJson(GetData);
                PlayerPrefs.SetString(SaveKey, json);
                PlayerPrefs.Save();
            }
            catch (Exception e)
            {
                Debug.LogError($"[Save] Failed to save: {e}");
            }
        }

        private GameData LoadData()
        {
            var json = PlayerPrefs.GetString(SaveKey);

            try
            {
                if (string.IsNullOrWhiteSpace(json))
                    throw new FormatException("Save is empty");

                var data = new GameData();
                JsonUtility.FromJsonOverwrite(json, data);
                return Validate(data);
            }
            catch (Exception e)
            {
                Debug.LogError($"[Save] Corrupted save, reset to default: {e.Message}");
                PlayerPrefs.SetString(CorruptedKey, json); // todo copy 
                return new GameData();
            }
        }

        private static GameData Validate(GameData data)
        {
            data.ProgressLevels ??= new ProgressLevelsData();
            data.SettingsData ??= new SettingsData();
            data.LoopedGameData ??= new LoopedGameData();
            data.RewardsData ??= new RewardsData();
            return data;
        }
    }
}