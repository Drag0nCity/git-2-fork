
using UnityEngine;
using System;

public class SaveService
{
    private const string SaveKey = "PuzzleWorld_Save";
    private const int TotalLevels = 6;

    public SaveData Data { get; private set; }

    public SaveService()
    {
        Load();
    }

    public void Load()
    {
        if (PlayerPrefs.HasKey(SaveKey))
        {
            string json = PlayerPrefs.GetString(SaveKey);
            Data = JsonUtility.FromJson<SaveData>(json);
        }

        if (Data == null)
            Data = new SaveData();

        Data.unlockedLevel = Mathf.Max(1, Data.unlockedLevel);
        Data.completedLevels = Mathf.Max(0, Data.completedLevels);
        Data.currentLevel = Mathf.Max(1, Data.currentLevel);
        Data.totalMemories = Mathf.Max(0, Data.totalMemories);

        if (Data.memoriesPerLevel == null)
            Data.memoriesPerLevel = new int[TotalLevels];

        if (Data.memoriesPerLevel.Length < TotalLevels)
            Array.Resize(ref Data.memoriesPerLevel, TotalLevels);

        for (int i = 0; i < Data.memoriesPerLevel.Length; i++)
            Data.memoriesPerLevel[i] = Mathf.Max(0, Data.memoriesPerLevel[i]);

        Save();
    }

    public void Save()
    {
        string json = JsonUtility.ToJson(Data);
        PlayerPrefs.SetString(SaveKey, json);
        PlayerPrefs.Save();
    }

    public void SetCurrentLevel(int levelNumber)
    {
        Data.currentLevel = Mathf.Max(1, levelNumber);
        Save();
    }

    public void CompleteLevel(int levelNumber)
    {
        if (levelNumber < 1)
            return;

        if (levelNumber >= Data.unlockedLevel)
            Data.unlockedLevel = levelNumber + 1;

        Data.completedLevels = Mathf.Max(
            Data.completedLevels,
            levelNumber
        );

        Save();
    }

    public void AwardMemories(int levelNumber, int amount)
    {
        if (levelNumber < 1 ||
            levelNumber > Data.memoriesPerLevel.Length)
            return;

        amount = Mathf.Clamp(amount, 0, 3);

        int index = levelNumber - 1;
        int previousAmount = Data.memoriesPerLevel[index];

        if (amount <= previousAmount)
            return;

        int difference = amount - previousAmount;

        Data.memoriesPerLevel[index] = amount;
        Data.totalMemories += difference;

        Save();

        Debug.Log(
            "Memories awarded: +" + difference +
            ". Total: " + Data.totalMemories
        );
    }

    public int GetMemoriesForLevel(int levelNumber)
    {
        if (levelNumber < 1 ||
            levelNumber > Data.memoriesPerLevel.Length)
            return 0;

        return Data.memoriesPerLevel[levelNumber - 1];
    }

    public bool SpendMemories(int amount)
    {
        if (amount <= 0 || Data.totalMemories < amount)
            return false;

        Data.totalMemories -= amount;
        Save();

        return true;
    }

    public bool IsLevelUnlocked(int levelNumber)
    {
        return levelNumber >= 1 &&
               levelNumber <= Data.unlockedLevel;
    }

    public void ResetProgress()
    {
        Data = new SaveData();
        Save();
    }

    public bool SkipLevel(int levelNumber, int cost)
    {
        
        if (levelNumber < 1 || levelNumber >= 6)
            return false;

        if (Data.totalMemories < cost)
            return false;
                
        Data.totalMemories -= cost;

        int nextLevel = levelNumber + 1;

        Data.unlockedLevel = Mathf.Max(
            Data.unlockedLevel,
            nextLevel
        );

        Data.currentLevel = nextLevel;

        Save();

        return true;
    }
}


