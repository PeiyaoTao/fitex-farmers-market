[System.Serializable]
public class Levels
{
    public Level[] levels;
}

[System.Serializable]
public class Level
{
    public string levelNumber;
    public int lvlNum;
    public int experienceToNext;
    public int goldReward;
    public string plotReward;
    public string cropUnlocked;
    public string lvlUpMessage;
}