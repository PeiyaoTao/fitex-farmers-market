using UnityEngine;
using System.Collections;
using TMPro;
using System.Collections.Generic;
using UnityEngine.UI;
using System;

public class GroupButtonHandler: MonoBehaviour
{
    // Public fields
    public TMP_InputField groupNameInput;


    // Join an existing group
    public void JoinGroup()
    {
        StartCoroutine(JoinGroupCoroutine());
    }

    IEnumerator JoinGroupCoroutine()
    {
        OverviewGroupChallenges handler = OverviewGroupChallenges.instance;

        string groupID = gameObject.transform.GetChild(2).GetComponent<TMP_Text>().text;
        yield return StartCoroutine(DatabaseManager.instance.GetGroupByID(groupID, group =>
        {
            if (group == null)
            {
                Debug.LogError("Failed to get group members; group is null");
                return;
            }

            handler.tempGroup = group.DeepCopy();
        }));

        if (handler.tempGroup != null)
        {
            // Activate fields
            handler.groupIdText.gameObject.SetActive(true);
            handler.groupMembersLabelText.gameObject.SetActive(true);
            handler.groupMembersValueText.gameObject.SetActive(true);

            handler.groupNameText.text = handler.tempGroup.groupName;
            handler.groupIdText.text = handler.tempGroup.groupID;

            if (handler.tempGroup.memberIDs == null)
                handler.groupMembersValueText.text = "1";
            else
            {
                handler.groupMembersValueText.text = $"{1 + handler.tempGroup.memberIDs.Length}";
                foreach (string userID in handler.tempGroup.memberIDs)
                {
                    yield return StartCoroutine(DatabaseManager.instance.GetUserByID(userID, user =>
                    {
                        if (user == null)
                        {
                            Debug.LogError("Failed to get group members; user is null");
                            return;
                        }

                        GameObject cell = Instantiate(handler.groupMemberCellPrefab);
                        cell.transform.SetParent(handler.groupMemberPanel.transform, false);
                        handler.createdCells.Add(cell);

                        cell.transform.GetChild(1).GetChild(0).GetComponent<TMP_Text>().text = $"{user.levelNumber}";
                        cell.transform.GetChild(2).GetComponent<TMP_Text>().text = user.username;
                    }));
                }
            }
            // Update fields
            handler.startWithGroupButton.interactable = true;

            GroupUIManager.instance.ChallengeScreen();
        }
    }

    // Add a user
    public void AddUser()
    {
        OverviewGroupChallenges handler = OverviewGroupChallenges.instance;

        if (handler.selectedUserIds.Count == 6)
        {
            Debug.LogError("Cannot add user; group is full");
            return;
        }

        string username = gameObject.transform.GetChild(0).GetComponent<TMP_Text>().text;
        string userID = gameObject.transform.GetChild(2).GetComponent<TMP_Text>().text;
        string userLevel = gameObject.transform.GetChild(4).GetChild(0).GetComponent<TMP_Text>().text;

        handler.selectedUserIds.Add(userID);

        GameObject cell = Instantiate(handler.groupMemberCellPrefab);
        cell.transform.SetParent(handler.groupMemberPanel.transform, false);
        handler.createdCells.Add(cell);

        cell.transform.GetChild(1).GetChild(0).GetComponent<TMP_Text>().text = userLevel;
        cell.transform.GetChild(2).GetComponent<TMP_Text>().text = username;
    }

    // Create a new group
    public void CreateGroup()
    {
        if (groupNameInput.text == null || groupNameInput.text == "")
        {
            Debug.LogError("Cannot create group; group name is null");
            return;
        }

        OverviewGroupChallenges handler = OverviewGroupChallenges.instance;

        // Activate fields
        handler.groupIdText.gameObject.SetActive(true);
        handler.groupMembersLabelText.gameObject.SetActive(true);
        handler.groupMembersValueText.gameObject.SetActive(true);

        handler.groupNameText.text = groupNameInput.text;
        handler.groupIdText.text = Guid.NewGuid().ToString();
        handler.groupMembersValueText.text = $"{handler.selectedUserIds.Count}";

        handler.startWithGroupButton.interactable = true;

        handler.createdGroup = true;

        GroupUIManager.instance.ChallengeScreen();
    }
}
