
public class LevelCompletedSignal
{
    public int LevelNumber { get; }
    public int MemoriesAwarded { get; }

    public LevelCompletedSignal(int levelNumber, int memoriesAwarded)
    {
        LevelNumber = levelNumber;
        MemoriesAwarded = memoriesAwarded;
    }
}
