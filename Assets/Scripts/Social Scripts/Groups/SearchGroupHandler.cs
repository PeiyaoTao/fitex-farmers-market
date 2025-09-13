using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class SearchGroupHandler : MonoBehaviour
{
    // Public fields
    public TMP_Text groupChallengeName;
    public TMP_InputField searchInput;
    public GameObject groupCellPrefab;

    // Private fields
    private List<GameObject> createdCells;

    // Awake called first
    private void Awake()
    {
        createdCells = new List<GameObject>();
    }

    // Search for a group with a matching group name
    public void SearchGroup()
    {
        // Validate input parameters
        if (searchInput.text == null)
        {
            Debug.LogError("Cannot search for group; searchInput is null");
            return;
        }

        // Clear all old results
        foreach (GameObject cell in createdCells)
            Destroy(cell);

        // Grab all groups from the database
        StartCoroutine(DatabaseManager.instance.GetAllGroups(groups =>
        {
            // Validate output
            if (groups == null || groups.Length == 0)
            {
                Debug.LogError("Cannot search for group; groups is null");
                return;
            }

            // Get all matching users and update scroll view
            foreach (Group group in groups)
            {
                if (group.groupName == searchInput.text && !group.isComplete && group.expirationDeadline >= new DateTimeOffset(DateTime.Now).ToUnixTimeMilliseconds())
                {
                    GameObject cell = Instantiate(groupCellPrefab);
                    cell.transform.SetParent(this.gameObject.transform, false);
                    createdCells.Add(cell);

                    cell.transform.GetChild(1).GetComponent<TMP_Text>().text = group.groupName;
                    cell.transform.GetChild(2).GetComponent<TMP_Text>().text = group.groupID;

                    if (group.memberIDs == null)
                        cell.transform.GetChild(4).GetComponent<TMP_Text>().text = "0";
                    else
                        cell.transform.GetChild(4).GetComponent<TMP_Text>().text = $"{group.memberIDs.Length}";

                    if (group.memberIDs != null && group.memberIDs.Length == 6)
                    {
                        cell.transform.GetChild(5).gameObject.SetActive(false);
                        cell.transform.GetChild(6).gameObject.SetActive(true);
                    }

                    break;
                }
            }
        }));
    }
}
