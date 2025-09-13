using System;
using System.Collections;
using System.Collections.Generic;
using Firebase.Database;
using UnityEngine;


public class DatabaseManager : MonoBehaviour
{
    // Static class instance
    public static DatabaseManager instance;


    // Awake called first
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Debug.LogWarning("Instance already exists, destroying object");
            Destroy(this);
        }
    }

    /***************************************** User Functions (Create, Get, Modify) *****************************************/

    // Create a new user given a user ID, username, and email
    public bool CreateNewUser(string userID, string username, string email) 
    {
        // Validate input parameters
        if (userID == null || username == null || email == null)
        {
            Debug.Log("Failed to create new user; userID, username, and/or email are null");
            return false;
        }
        
        // Create a new user and JSONify them
        User newUser = new User(userID, username, email);
        string newUserJson = JsonUtility.ToJson(newUser);

        // Update the database
        FirebaseManager.instance.dbReference.Child("UsersByID").Child(userID).SetRawJsonValueAsync(newUserJson);
        return true;
    }

    // Update user by a User object
    public bool UpdateUserByObject(User user)
    {
        // Validate input parameters
        if (user == null || user.userID == null)
        {
            Debug.Log("Failed to update user by Object; user and/or userID are null");
            return false;
        }

        // Update the database
        FirebaseManager.instance.dbReference.Child("UsersByID").Child(user.userID).UpdateChildrenAsync(user.ToDictionary());
        return true;
    }

    // Update a user by a <key, value> pair
    public bool UpdateUserValue(string userID, string key, object value)
    {
        // Validate input parameters
        if (userID == null || key == null)
        {
            Debug.LogError("Failed to update user value; userID and/or key are null");
            return false;
        }

        // Update the database
        FirebaseManager.instance.dbReference.Child("UsersByID").Child(userID).Child(key).SetValueAsync(value);
        return true;
    }

    // Update a user by a <key, value> JSON pair
    public bool UpdateUserValueJson(string userID, string key, string jsonValue)
    {
        // Validate input parameters
        if (userID == null || key == null)
        {
            Debug.LogError("Failed to update user value; userID and/or key are null");
            return false;
        }

        // Update the database
        FirebaseManager.instance.dbReference.Child("UsersByID").Child(userID).Child(key).SetRawJsonValueAsync(jsonValue);
        return true;
    }

    // Add a friend to a user
    public bool AddUserFriend(string userID, string friendID)
    {
        // Validate input parameters
        if (userID == null || friendID == null)
        {
            Debug.LogError("Failed to add friend; userID and/or friendID are null");
            return false;
        }
        else if (userID.Equals(friendID))
        {
            Debug.LogError("Failed to add friend; userID and friendID are the same");
            return false;
        }

        // Get current user
        StartCoroutine(GetUserByID(userID, user => 
        {
            // Validate the user object
            if (user == null)
            {
                Debug.LogError($"Failed to get friends array for user {userID}; user is null");
                return;
            }

            string[] newFriendIDs = null;

            // Create a friends array if necessary
            if (user.friendIDs == null)
            {
                newFriendIDs = new string[1];
                newFriendIDs[0] = friendID;
            }
            // Otherwise, modify the existing friends array
            else
            {
                // Ensure the user is not already friends
                foreach (string existingFriendID in user.friendIDs)
                {
                    if (existingFriendID.Equals(friendID))
                    {
                        Debug.LogError($"User {userID} is already friends with user {friendID}");
                        return;
                    }
                }

                // Create a longer array, copy the old array, and add the new friend to the front
                newFriendIDs = new string[user.friendIDs.Length + 1];
                newFriendIDs[0] = friendID;
                user.friendIDs.CopyTo(newFriendIDs, 1);
            }

            // Update the database
            UpdateUserValue(userID, "friendIDs", newFriendIDs);
        }));

        // Return true (placeholder)
        return true;
    }

    // Remove a friend
    public bool RemoveUserFriend(string userID, string friendID)
    {
        // Validate input parameters
        if (userID == null || friendID == null)
        {
            Debug.LogError("Failed to remove friend; userID and/or friendID are null");
            return false;
        }
        else if (userID.Equals(friendID))
        {
            Debug.LogError("Failed to remove friend; userID and friendID are the same");
            return false;
        }

        // Get current user
        StartCoroutine(GetUserByID(userID, user =>
        {
            // Validate the user object
            if (user == null)
            {
                Debug.LogError($"Failed to get friends array for user {userID}; user is null");
                return;
            }

            // If list is empty, nothing to do
            if (user.friendIDs == null)
            {
                Debug.LogError($"Failed to remove friend for user {userID}; no friends in friend list");
                return;
            }

            // Ensure the user is in the list
            bool userFound = false;
            int index = 0;
            for (; index < user.friendIDs.Length; index++)
            {
                if (user.friendIDs[index].Equals(friendID))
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
            string[] newFriendIDs = new string[user.friendIDs.Length - 1];

            int i = 0;
            int j = 0;
            while (i < user.friendIDs.Length)
            {
                if (i != index)
                {
                    newFriendIDs[j] = user.friendIDs[i];
                    j++;
                }
                i++;
            }

            // Update the database
            UpdateUserValue(userID, "friendIDs", newFriendIDs);
        }));

        // Return true (placeholder)
        return true;
    }

    // Get a single user by ID
    public IEnumerator GetUserByID(string userID, Action<User> onCallback)
    {
        var user = FirebaseManager.instance.dbReference.Child("UsersByID").Child(userID).GetValueAsync();
        yield return new WaitUntil(predicate: () => user.IsCompleted);

        if (user != null)
        {
            DataSnapshot snapshot = user.Result;
            onCallback.Invoke(JsonUtility.FromJson<User>(snapshot.GetRawJsonValue()));
        }
    }

    // Get a single value from a given user
    public IEnumerator GetUserValue<T>(string userID, string key, Action<object> onCallback)
    {
        var value = FirebaseManager.instance.dbReference.Child("UsersByID").Child(userID).Child(key).GetValueAsync();
        yield return new WaitUntil(predicate: () => value.IsCompleted);

        if (value != null)
        {
            DataSnapshot snapshot = value.Result;
            onCallback.Invoke(JsonUtility.FromJson<T>(snapshot.GetRawJsonValue()));
        }
    }

    // Get a list of friends for a given user
    public IEnumerator GetUserFriends(string userID, Action<List<User>> onCallback)
    {
        var user = FirebaseManager.instance.dbReference.Child("UsersByID").Child(userID).GetValueAsync();
        yield return new WaitUntil(predicate: () => user.IsCompleted);

        if (user != null)
        {
            DataSnapshot snapshot = user.Result;
            User mainUser = JsonUtility.FromJson<User>(snapshot.GetRawJsonValue());

            if (mainUser != null && mainUser.friendIDs != null && mainUser.friendIDs.Length != 0)
            {
                List<User> friendList = new List<User>();
                foreach (string friendID in mainUser.friendIDs)
                {
                    var friend = FirebaseManager.instance.dbReference.Child("UsersByID").Child(friendID).GetValueAsync();
                    yield return new WaitUntil(predicate: () => friend.IsCompleted);

                    if (friend != null)
                    {
                        DataSnapshot friendSnapshot = friend.Result;
                        User friendUser = JsonUtility.FromJson<User>(friendSnapshot.GetRawJsonValue());
                        if (friendUser != null)
                            friendList.Add(friendUser);
                    }
                }
                onCallback.Invoke(friendList);
            }
        }
    }

    // Get all users from the database
    public IEnumerator GetAllUsers(Action<User[]> onCallback)
    {
        var allUsers = FirebaseManager.instance.dbReference.Child("UsersByID").GetValueAsync();
        yield return new WaitUntil(predicate: () => allUsers.IsCompleted);

        if (allUsers != null)
        {
            DataSnapshot snapshot = allUsers.Result;
            User[] users = new User[snapshot.ChildrenCount];
            int index = 0;
            foreach(var user in snapshot.Children)
            {
                users[index] = JsonUtility.FromJson<User>(user.GetRawJsonValue());
                index++;
            }

            onCallback.Invoke(users);
        }
    }

    // Delete a user
    public bool DeleteUser(string userID)
    {
        if (userID == null)
        {
            Debug.LogError("Failed to delete user; userID is null");
            return false;
        }

        FirebaseManager.instance.dbReference.Child("UsersByID").Child(userID).SetValueAsync(null);
        return true;
    }

    /***************************************** Group Functions (Create, Get, Modify) *****************************************/

    // Create a new group based on group ID and group name
    public bool CreateNewGroup(string groupID, string groupName)
    {
        if (groupID == null || groupName == null)
        {
            Debug.LogError("Failed to create new group; groupID and/or groupName are null");
            return false;
        }

        // Create a new group and JSONify them
        Group newGroup = new Group(groupID, groupName);
        string newGroupJson = JsonUtility.ToJson(newGroup);

        // Update the database
        FirebaseManager.instance.dbReference.Child("GroupsByID").Child(groupID).SetRawJsonValueAsync(newGroupJson);
        return true;
    }

    // Update a group by JSON file
    public bool UpdateGroupByJson(string groupID, string jsonString)
    {
        // Validate input parameters
        if (groupID == null || jsonString == null)
        {
            Debug.LogError("Failed to update group by JSON; groupID and/or jsonString are null");
            return false;
        }

        // Update the database
        FirebaseManager.instance.dbReference.Child("GroupsByID").Child(groupID).SetRawJsonValueAsync(jsonString);
        return true;
    }

    // Update a group by <key, value> pair
    public bool UpdateGroupValue(string groupID, string key, object value)
    {
        // Validate input parameters
        if (groupID == null || key == null)
        {
            Debug.LogError("Failed to update group value; groupID, key, and/or value are null");
            return false;
        }

        // Update the database
        FirebaseManager.instance.dbReference.Child("GroupsByID").Child(groupID).Child(key).SetValueAsync(value);
        return true;
    }

    // Update a group by <key, value> json pair
    public bool UpdateGroupValueJson(string groupID, string key, string jsonValue)
    {
        // Validate input parameters
        if (groupID == null || key == null)
        {
            Debug.LogError("Failed to update group value; groupID, key, and/or value are null");
            return false;
        }

        // Update the database
        FirebaseManager.instance.dbReference.Child("GroupsByID").Child(groupID).Child(key).SetRawJsonValueAsync(jsonValue);
        return true;
    }

    // Add a member to a group
    public bool AddGroupMember(string groupID, string memberID)
    {
        // Validate input parameters
        if (groupID == null || memberID == null)
        {
            Debug.LogError("Failed to add member; groupID and/or memberID are null");
            return false;
        }

        // Get current group
        StartCoroutine(GetGroupByID(groupID, group =>
        {
            // Validate the group object
            if (group == null)
            {
                Debug.LogError($"Failed to get member array for group {groupID}; group is null");
                return;
            }

            string[] newMemberIDs = null;
            int[] newMemberContributions = null;

            // Create a member array if necessary
            if (group.memberIDs == null)
            {
                newMemberIDs = new string[1];
                newMemberIDs[0] = memberID;

                newMemberContributions = new int[1];
            }
            // Otherwise, modify the existing member array
            else
            {
                // Ensure the group is not full
                if (group.memberIDs.Length == 6)
                {
                    Debug.LogError($"Failed to add member; group is full");
                    return;
                }

                // Ensure the member is not already in the group
                foreach (string existingMemberID in group.memberIDs)
                {
                    if (existingMemberID.Equals(memberID))
                    {
                        Debug.LogError($"User {memberID} is already a member of group {groupID}");
                        return;
                    }
                }

                // Create a longer array, copy the old array, and add the new member to the front
                newMemberIDs = new string[group.memberIDs.Length + 1];
                group.memberIDs.CopyTo(newMemberIDs, 0);
                newMemberIDs[group.memberIDs.Length] = memberID;

                newMemberContributions = new int[group.memberIDs.Length + 1];
                group.memberContributions.CopyTo(newMemberContributions, 0);
                newMemberContributions[group.memberIDs.Length] = 0;
            }

            // Update the database
            UpdateGroupValue(groupID, "memberIDs", newMemberIDs);
            UpdateGroupValue(groupID, "memberContributions", newMemberContributions);
        }));

        // Return true (placeholder)
        return true;
    }

    // Remove a friend
    public bool RemoveGroupMember(string groupID, string memberID)
    {
        // Validate input parameters
        if (groupID == null || memberID == null)
        {
            Debug.LogError("Failed to remove member; groupID and/or memberID are null");
            return false;
        }

        // Get current group
        StartCoroutine(GetGroupByID(groupID, group =>
        {
            // Validate the group object
            if (group == null)
            {
                Debug.LogError($"Failed to get member array for group {groupID}; group is null");
                return;
            }

            // If list is empty, nothing to do
            if (group.memberIDs == null)
            {
                Debug.LogError($"Failed to remove member for group {groupID}; no members in members list");
                return;
            }

            // Ensure the member is in the list
            bool userFound = false;
            int index = 0;
            for (; index < group.memberIDs.Length; index++)
            {
                if (group.memberIDs[index].Equals(memberID))
                {
                    userFound = true;
                    break;
                }
            }

            // If a match wasn't found, nothing to do
            if (!userFound)
            {
                Debug.LogError($"Failed to remove member for group {groupID}; member does not exist in group");
                return;
            }

            // Create a shorter array, excluding the member
            string[] newMemberIDs = new string[group.memberIDs.Length - 1];
            int[] newMemberContributions = new int[group.memberIDs.Length - 1];

            int i = 0;
            int j = 0;
            while (i < group.memberIDs.Length)
            {
                if (i != index)
                {
                    newMemberIDs[j] = group.memberIDs[i];
                    newMemberContributions[j] = group.memberContributions[i];
                    j++;
                }
                i++;
            }

            // Update the database
            UpdateGroupValue(groupID, "memberIDs", newMemberIDs);
            UpdateGroupValue(groupID, "memberContributions", newMemberContributions);
        }));

        // Return true (placeholder)
        return true;
    }

    // Get a single group by ID
    public IEnumerator GetGroupByID(string groupID, Action<Group> onCallback)
    {
        var group = FirebaseManager.instance.dbReference.Child("GroupsByID").Child(groupID).GetValueAsync();
        yield return new WaitUntil(predicate: () => group.IsCompleted);

        if (group != null)
        {
            DataSnapshot snapshot = group.Result;
            onCallback.Invoke(JsonUtility.FromJson<Group>(snapshot.GetRawJsonValue()));
        }
    }

    // Get all groups from the database
    public IEnumerator GetAllGroups(Action<Group[]> onCallback)
    {
        var allGroups = FirebaseManager.instance.dbReference.Child("GroupsByID").GetValueAsync();
        yield return new WaitUntil(predicate: () => allGroups.IsCompleted);

        if (allGroups != null)
        {
            DataSnapshot snapshot = allGroups.Result;
            Group[] groups = new Group[snapshot.ChildrenCount];
            int index = 0;
            foreach (var group in snapshot.Children)
            {
                groups[index] = JsonUtility.FromJson<Group>(group.GetRawJsonValue());
                index++;
            }

            onCallback.Invoke(groups);
        }
    }

    // Delete a group
    public bool DeleteGroup(string groupID)
    {
        if (groupID == null)
        {
            Debug.LogError("Failed to delete group; groupID is null");
            return false;
        }

        FirebaseManager.instance.dbReference.Child("GroupsByID").Child(groupID).SetValueAsync(null);
        return true;
    }
}
