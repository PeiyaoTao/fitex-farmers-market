using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

public class Group_Challenges : MonoBehaviour
{
    public User mainUser;
    public Group mainGroup;
    public List<Quest> challenges;
    public int mainUserIndexInGroup;

    public TMP_Text remainingTimeValue;

    public Button Button1;
    public Button Button2;
    public Button Button3;
    public Button Button4;
    public Button Button5;
    public Button Button6;

    public TMP_Text CropName1;
    public TMP_Text CropName2;
    public TMP_Text CropName3;
    public TMP_Text CropName4;
    public TMP_Text CropName5;
    public TMP_Text CropName6;

    public TMP_Text Progress1;
    public TMP_Text Progress2;
    public TMP_Text Progress3;
    public TMP_Text Progress4;
    public TMP_Text Progress5;
    public TMP_Text Progress6;

    public Image CropImage1;
    public Image CropImage2;
    public Image CropImage3;
    public Image CropImage4;
    public Image CropImage5;
    public Image CropImage6;

    public GameObject groupContributorPanel;
    public GameObject groupContributorPrefab;
    public List<GameObject> createdCells;

    public TMP_Text Total_Orders;

    public static bool initialized;


    private void Start()
    {
        if (!initialized)
            StartCoroutine(Initialize());
    }

    IEnumerator Initialize()
    {
        while (MainScreenManager.instance == null || MainScreenManager.instance.user == null)
            yield return new WaitForSeconds(0.2f);

        mainUser = MainScreenManager.instance.user;

        yield return StartCoroutine(DatabaseManager.instance.GetGroupByID(mainUser.groupID, group =>
        {
            if (group != null)
                mainGroup = group.DeepCopy();
        }));

        challenges = new List<Quest>(mainGroup.challenges.quests);
        createdCells = new List<GameObject>();

        for (int i = 0; i < mainGroup.memberIDs.Length; i++)
        {
            if (mainGroup.memberIDs[i] == mainUser.userID)
                mainUserIndexInGroup = i;
        }

        while (!FarmSystem.initialized || FarmSystem.instance == null)
            yield return new WaitForSeconds(0.2f);

        FarmSystem farm = FarmSystem.instance;
        Crop[] crops = farm.cropsInJson.crops;

        CropName1.text = challenges[0].targetName;
        CropName2.text = challenges[1].targetName;
        CropName3.text = challenges[2].targetName;
        CropName4.text = challenges[3].targetName;
        CropName5.text = challenges[4].targetName;
        CropName6.text = challenges[5].targetName;

        CropImage1.GetComponent<Image>().sprite = farm.cropSprites[crops[challenges[0].crop_index].cropHarvested];
        CropImage2.GetComponent<Image>().sprite = farm.cropSprites[crops[challenges[1].crop_index].cropHarvested];
        CropImage3.GetComponent<Image>().sprite = farm.cropSprites[crops[challenges[2].crop_index].cropHarvested];
        CropImage4.GetComponent<Image>().sprite = farm.cropSprites[crops[challenges[3].crop_index].cropHarvested];
        CropImage5.GetComponent<Image>().sprite = farm.cropSprites[crops[challenges[4].crop_index].cropHarvested];
        CropImage6.GetComponent<Image>().sprite = farm.cropSprites[crops[challenges[5].crop_index].cropHarvested];

        yield return StartCoroutine(UpdateScreen());

        initialized = true;
    }

    void OnEnable()
    {
        if (initialized)
        {
            // Update the database
            StartCoroutine(DatabaseManager.instance.GetGroupByID(mainGroup.groupID, group =>
            {
                if (group != null)
                {
                    mainGroup = group.DeepCopy();
                    challenges.Clear();
                    challenges = new List<Quest>(mainGroup.challenges.quests);
                    StartCoroutine(UpdateScreen());
                }
            }));
        }
    }

    public void ButtonClicked(int slotNumber)
    {
        StartCoroutine(UpdateGroup(slotNumber));
    }

    IEnumerator UpdateGroup(int slotNumber)
    {
        // Pull from the database
        yield return StartCoroutine(DatabaseManager.instance.GetGroupByID(mainGroup.groupID, group =>
        {
            if (group != null)
            { 
                mainGroup = group.DeepCopy();
                challenges.Clear();
                challenges = new List<Quest>(mainGroup.challenges.quests);
            }
        }));

        // Push to the database
        if (!challenges[slotNumber].IsCompleted() && mainUser.inventory.RemoveCrop(challenges[slotNumber].targetName, 1))
        {
            challenges[slotNumber].current++;
            DatabaseManager.instance.UpdateUserValueJson(mainUser.userID, "inventory", JsonUtility.ToJson(mainUser.inventory));

            mainGroup.challenges = new Quests(challenges.ToArray());
            DatabaseManager.instance.UpdateGroupValueJson(mainGroup.groupID, "challenges", JsonUtility.ToJson(mainGroup.challenges));

            mainGroup.memberContributions[mainUserIndexInGroup]++;
            DatabaseManager.instance.UpdateGroupValue(mainGroup.groupID, "memberContributions", mainGroup.memberContributions);
        }

        // Update UI
        yield return StartCoroutine(UpdateScreen());
    }

    public IEnumerator UpdateScreen()
    {
        DateTime now = DateTime.Now;
        DateTime endTime = DateTimeOffset.FromUnixTimeMilliseconds(mainGroup.expirationDeadline).LocalDateTime;
        TimeSpan remaining_time = endTime - now;
        string remaining = string.Format("{0:%d}", remaining_time);

        remainingTimeValue.text = remaining;

        int current = challenges[0].current + challenges[1].current + challenges[2].current + challenges[3].current + challenges[4].current + challenges[5].current;
        int orders = challenges[0].target + challenges[1].target + challenges[2].target + challenges[3].target + challenges[4].target + challenges[5].target;

        if (mainGroup.isComplete || mainGroup.expirationDeadline <= new DateTimeOffset(DateTime.Now).ToUnixTimeMilliseconds() || current >= orders)
        {
            GroupUIManager.instance.ChallengeFinishedScreen();
            yield break;
        }
            
        Progress1.text = challenges[0].current + "/" + challenges[0].target;
        Progress2.text = challenges[1].current + "/" + challenges[1].target;
        Progress3.text = challenges[2].current + "/" + challenges[2].target;
        Progress4.text = challenges[3].current + "/" + challenges[3].target;
        Progress5.text = challenges[4].current + "/" + challenges[4].target;
        Progress6.text = challenges[5].current + "/" + challenges[5].target;

        if (!challenges[0].IsCompleted()) { Button1.enabled = true; } else { Button1.enabled = false; }
        if (!challenges[1].IsCompleted()) { Button2.enabled = true; } else { Button2.enabled = false; }
        if (!challenges[2].IsCompleted()) { Button3.enabled = true; } else { Button3.enabled = false; }
        if (!challenges[3].IsCompleted()) { Button4.enabled = true; } else { Button4.enabled = false; }
        if (!challenges[4].IsCompleted()) { Button5.enabled = true; } else { Button5.enabled = false; }
        if (!challenges[5].IsCompleted()) { Button6.enabled = true; } else { Button6.enabled = false; }

        Total_Orders.text = current + "/" + orders;

        if (createdCells.Count != mainGroup.memberIDs.Length)
        {
            createdCells.Clear();
            for (int i = 0; i < mainGroup.memberIDs.Length; i++)
            {
                GameObject cell = Instantiate(groupContributorPrefab);
                cell.transform.SetParent(groupContributorPanel.transform, false);
                createdCells.Add(cell);

                cell.transform.GetChild(0).GetChild(0).GetComponent<TMP_Text>().text = $"{mainGroup.memberContributions[i]}";

                yield return StartCoroutine(DatabaseManager.instance.GetUserByID(mainGroup.memberIDs[i], user =>
                {
                    if (user == null)
                        return;

                    cell.transform.GetChild(1).GetChild(0).GetComponent<TMP_Text>().text = $"{user.levelNumber}";
                    cell.transform.GetChild(2).GetComponent<TMP_Text>().text = user.username;
                }));
            }
        }
        else
        {
            for (int i = 0; i < mainGroup.memberIDs.Length; i++)
                createdCells[i].transform.GetChild(0).GetChild(0).GetComponent<TMP_Text>().text = mainGroup.memberContributions[i].ToString();
        }
    }
}
