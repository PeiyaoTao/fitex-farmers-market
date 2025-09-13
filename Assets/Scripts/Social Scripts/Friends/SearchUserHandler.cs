using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class SearchUserHandler : MonoBehaviour
{
    // Public fields
    public TMP_InputField searchInput;
    public GameObject userCellPrefab;

    // Private fields
    private List<GameObject> createdCells;


    // Awake called first
    private void Awake()
    {
        createdCells = new List<GameObject>();
    }

    // Search for users with a matching username
    public void SearchUser()
    {
        // Validate input parameters
        string mainUserID = MainScreenManager.instance.user.userID;
        if (mainUserID == null || searchInput.text == null)
        {
            Debug.LogError("Cannot search for user; userID and/or searchInput are null");
            return;
        }

        // Clear all old results
        foreach (GameObject cell in createdCells)
            Destroy(cell);

        // Grab all users from the database
        StartCoroutine(DatabaseManager.instance.GetAllUsers(users => 
        {
            // Validate output
            if (users == null || users.Length == 0)
            {
                Debug.LogError("Cannot search for user; users is null");
                return;
            }

            // Get all matching users and update scroll view
            foreach (User user in users)
            {
                if (!user.userID.Equals(mainUserID) && user.username.Equals(searchInput.text))
                {
                    GameObject cell = Instantiate(userCellPrefab);
                    cell.transform.SetParent(this.gameObject.transform, false);
                    createdCells.Add(cell);

                    cell.transform.GetChild(0).GetComponent<TMP_Text>().text = user.username;
                    cell.transform.GetChild(2).GetComponent<TMP_Text>().text = user.userID;

                    if (user.groupName == null || user.groupName == "")
                        cell.transform.GetChild(4).GetComponent<TMP_Text>().text = "No Group";
                    else
                        cell.transform.GetChild(4).GetComponent<TMP_Text>().text = user.groupName;


                    cell.transform.GetChild(6).GetComponent<TMP_Text>().text = $"{user.totalSteps}";
                    cell.transform.GetChild(8).GetChild(0).GetComponent<TMP_Text>().text = $"{user.levelNumber}";
                }
            }
        }));
    }
}
