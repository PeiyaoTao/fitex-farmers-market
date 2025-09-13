using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using TMPro;

public class GroupFriendListHandler: MonoBehaviour
{
    // Public fields
    public GameObject friendCellPrefab;

    // Private fields
    private List<GameObject> createdCells;


    // Awake called first
    private void Awake()
    {
        createdCells = new List<GameObject>();
    }

    private void OnEnable()
    {
        UpdateFriendView();
    }

    // (Re)Create list of friends
    private void UpdateFriendView()
    {
        // Validate input
        User mainUser = MainScreenManager.instance.user;
        if (mainUser == null)
            return;

        string mainUserID = mainUser.userID;
        if (mainUserID == null || mainUserID == "")
            return;

        StartCoroutine(DatabaseManager.instance.GetUserFriends(mainUserID, friends =>
        {
            // Validate output
            if (friends == null || friends.Count == 0)
                return;

            // Clear all old friends
            foreach (GameObject cell in createdCells)
                Destroy(cell);

            // (Re)Create list of friends
            foreach (User friend in friends)
            {
                GameObject cell = Instantiate(friendCellPrefab);
                cell.transform.SetParent(this.gameObject.transform, false);
                createdCells.Add(cell);

                cell.transform.GetChild(0).GetComponent<TMP_Text>().text = friend.username;
                cell.transform.GetChild(2).GetComponent<TMP_Text>().text = friend.userID;

                cell.transform.GetChild(4).GetChild(0).GetComponent<TMP_Text>().text = $"{friend.levelNumber}";
            }
        }));
    }
}
