
using System;

[Serializable]
public class SaveData
{
    public int unlockedLevel = 1;
    public int completedLevels = 0;
    public int currentLevel = 1;

    public int totalMemories = 0;
    public int[] memoriesPerLevel = new int[6];
}
