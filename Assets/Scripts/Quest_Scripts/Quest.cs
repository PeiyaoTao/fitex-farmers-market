using UnityEngine;

[System.Serializable]
public class Quests
{
    public Quest[] quests;

    public Quests(Quest[] quests)
    {
        this.quests = quests;
    }
}

[System.Serializable]
public class Quest
{
    public string description;
    public string targetName;
    public int target;
    public int current;
    public int reward;
    public int exp;
    public bool isClaimed;
    public int crop_index;

    public Quest(string targetName, int target, int reward, int exp)
    {
        this.target = target;
        this.description = this.targetName = targetName;

        //if (target > 1 && !targetName.EndsWith('s'))
        //    this.description += 's';

        this.reward = reward;
        this.exp = exp;
    }

    public bool IsCompleted()
    {
        return current >= target || isClaimed;
    }
}
