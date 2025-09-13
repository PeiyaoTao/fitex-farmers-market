using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class FriendListHandler : MonoBehaviour
{
    // Public fields
    public GameObject friendCellPrefab;

    // Private fields
    private List<GameObject> createdCells;
    private float timeElapsed;
    private float delay;


    // Awake called first
    private void Awake()
    {
        createdCells = new List<GameObject>();
        timeElapsed = 1f;
        delay = 1f;
    }


    // Update is called once per frame
    private void Update()
    {
        timeElapsed += Time.deltaTime;
        if (timeElapsed >= delay)
        {
            UpdateFriendView();
            timeElapsed = 0f;
        }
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

                if (friend.groupName == null || friend.groupName == "")
                    cell.transform.GetChild(4).GetComponent<TMP_Text>().text = "No Group";
                else
                    cell.transform.GetChild(4).GetComponent<TMP_Text>().text = friend.groupName;

                cell.transform.GetChild(6).GetComponent<TMP_Text>().text = $"{friend.totalSteps}";
                cell.transform.GetChild(8).GetChild(0).GetComponent<TMP_Text>().text = $"{friend.levelNumber}";
            }
        }));
    }
}
