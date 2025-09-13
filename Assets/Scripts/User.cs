using System;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class User
{
    // Identifier Fields
    public string userID;
    public string username;
    public string email;

    // Personal Fields
    public int money;
    public int levelNumber;
    public int experience;
    public int totalSteps;
    public int stepGoal;

    public int dailyStepTotal;
    public long dayStartTimestamp;
    public long weekStartTimestamp;

    // Multiplayer Fields
    public string[] friendIDs;
    public string groupID;
    public string groupName;

    // Game Related Fields
    public Plots userPlots;
    public Crops userCrops;
    public Inventory inventory;

    public long questRefreshTimestamp;
    public Quests dailyQuests;
    public Quests weeklyQuests;


    public bool hasChicken;
    public bool hasPig;
    public bool hasCow;
    public bool hasHorse;


    // Constructor
    public User(string userID, string username, string email) 
    {
        // Unique parameters
        this.userID = userID;
        this.username = username;
        this.email = email;

        // Default personal parameters
        this.money = 0;
        this.experience = 0;
        this.levelNumber = 0;
        this.totalSteps = 0;
        this.stepGoal = 10000;

        this.dailyStepTotal = 0;
        this.dayStartTimestamp = new DateTimeOffset(DateTime.Today).ToUnixTimeMilliseconds();
        this.weekStartTimestamp = new DateTimeOffset(DateTime.Today.AddDays(-(int)DateTime.Today.DayOfWeek)).ToUnixTimeMilliseconds();

        // Default multiplayer parameters
        this.friendIDs = null;
        this.groupID = null;
        this.groupName = null;

        // Default game related fields
        this.userPlots = null;
        this.userCrops = null;
        this.inventory = new Inventory();

        this.questRefreshTimestamp = 0;
        this.dailyQuests = null;
        this.weeklyQuests = null;

        this.hasChicken = false;
        this.hasPig = false;
        this.hasCow = false;
        this.hasHorse = false;
    }

    // Add friend
    public void AddFriend(string friendID)
    {
        // Validate inputs
        if (friendID == null)
        {
            Debug.Log($"Failed to add friend for user {userID}; userID is null");
            return;
        }

        if (friendIDs != null)
        {
            // Ensure the user is not already friends
            foreach (string existingFriendID in friendIDs)
            {
                if (existingFriendID.Equals(friendID))
                {
                    Debug.LogError($"User {userID} is already friends with user {friendID}");
                    return;
                }
            }

            // Create a longer array, copy the old array, and add the new friend to the front
            string[] newFriendIDs = new string[friendIDs.Length + 1];
            newFriendIDs[0] = friendID;
            friendIDs.CopyTo(newFriendIDs, 1);
            friendIDs = newFriendIDs;
            return;
        }

        // Create a new array with the friendID
        friendIDs = new string[] { friendID };
    }

    // Remove friend
    public void RemoveFriend(string friendID)
    {
        // Validate inputs
        if (friendID == null)
        {
            Debug.Log($"Failed to remove friend for user {userID}; userID is null");
            return;
        }

        // If list is empty, nothing to do
        if (friendIDs == null)
        {
            Debug.LogError($"Failed to remove friend for user {userID}; no friends in friend list");
            return;
        }

        // Ensure the user is in the list
        bool userFound = false;
        int index = 0;
        for (; index < friendIDs.Length; index++)
        {
            if (friendIDs[index].Equals(friendID))
            {
                userFound = true;
                break;
            }
        }

        // If a match wasn't found, nothing to do
        if (!userFound)
        {
            Debug.LogError($"Failed to remove friend for user {userID}; users are not friends");
            return;
        }

        // Create a shorter array, excluding the friend
        string[] newFriendIDs = new string[friendIDs.Length - 1];

        int i = 0;
        int j = 0;
        while (i < friendIDs.Length)
        {
            if (i != index)
            {
                newFriendIDs[j] = friendIDs[i];
                j++;
            }
            i++;
        }

        friendIDs = newFriendIDs;
    }


    // Create a string representation of this User object
    override
    public string ToString()
    {
        return $"User ID: {userID}\nUsername: {username}\nEmail: {email}";
    }

    // Create a dictionary representation of this User object
    public Dictionary<string, object> ToDictionary()
    {
        return new Dictionary<string, object>
        {
            { "userID", userID },
            { "username", username },
            { "email", email },
            { "money", money },
            { "experience", experience },
            { "levelNumber", levelNumber },
            { "totalSteps", totalSteps },
            { "stepGoal", stepGoal },
            { "dailyStepTotal", dailyStepTotal },
            { "dayStartTimestamp", dayStartTimestamp },
            { "friendIDs", friendIDs },
            { "groupID", groupID },
            { "groupName", groupName },
            { "userPlots", userPlots },
            { "userCrops", userCrops },
            { "inventory", inventory },
            { "questRefreshTimestamp", questRefreshTimestamp },
            { "dailyQuests", dailyQuests },
            { "weeklyQuests", weeklyQuests },
            { "hasChicken", hasChicken },
            { "hasPig", hasPig },
            { "hasCow", hasCow },
            { "hasHorse", hasHorse }
        };
    }

    // Create a deep copy of all the fields of a given user
    public User DeepCopy()
    {
        User newUser = new User(userID, username, email);

        newUser.money = money;
        newUser.levelNumber = levelNumber;
        newUser.experience = experience;
        newUser.totalSteps = totalSteps;
        newUser.stepGoal = stepGoal;
        newUser.groupID = groupID;
        newUser.groupName = groupName;
        newUser.dailyStepTotal = dailyStepTotal;
        newUser.dayStartTimestamp = dayStartTimestamp;
        newUser.questRefreshTimestamp = questRefreshTimestamp;
        newUser.hasChicken = hasChicken;
        newUser.hasPig = hasPig;
        newUser.hasCow = hasCow;
        newUser.hasHorse = hasHorse;

        if (friendIDs != null)
        {
            newUser.friendIDs = new string[friendIDs.Length];
            friendIDs.CopyTo(newUser.friendIDs, 0);
        }

        if (userPlots != null && userPlots.plots != null)
            newUser.userPlots = new Plots(userPlots.GetPlotList());

        if (userCrops != null && userCrops.crops != null)
            newUser.userCrops = new Crops(userCrops.GetCropList());

        if (inventory != null)
            newUser.inventory = inventory.DeepCopy();

        if (dailyQuests != null)
            newUser.dailyQuests = new Quests(dailyQuests.quests);

        if (weeklyQuests != null)
            newUser.weeklyQuests = new Quests(weeklyQuests.quests);
        
        return newUser;
    }
}
