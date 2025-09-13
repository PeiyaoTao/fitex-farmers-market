
[System.Serializable]
public class Group
{
    // Identifier Fields
    public string groupID;
    public string groupName;

    // Multiplayer Fields
    public string groupChallengeName;
    public string leaderID;
    public string[] memberIDs;
    public int[] memberContributions;
    public Quests challenges;

    public bool isComplete;
    public long expirationDeadline;


    // Constructor
    public Group(string groupID, string groupName)
    {
        // Unique parameters
        this.groupID = groupID;
        this.groupName = groupName;

        // Default parameters
        this.groupChallengeName = null;
        this.leaderID = null;
        this.memberIDs = null;
        this.memberContributions = null;
        this.challenges = null;

        this.isComplete = false;
        this.expirationDeadline = 0;
    }

    // Create a string representation of this Group object
    override
    public string ToString()
    {
        return $"Group ID: {groupID}\nGroup Name: {groupName}";
    }

    // Deep copy
    public Group DeepCopy()
    {
        Group newGroup = new Group(groupID, groupName);

        newGroup.groupChallengeName = groupChallengeName;
        newGroup.leaderID = leaderID;
        newGroup.isComplete = isComplete;
        newGroup.expirationDeadline = expirationDeadline;
        
        if (memberIDs != null)
        {
            newGroup.memberIDs = new string[memberIDs.Length];
            memberIDs.CopyTo(newGroup.memberIDs, 0);
        }

        if (memberContributions != null)
        {
            newGroup.memberContributions = new int[memberContributions.Length];
            memberContributions.CopyTo(newGroup.memberContributions, 0);
        }

        if (challenges != null)
            newGroup.challenges = new Quests(challenges.quests);

        return newGroup;
    }
}
