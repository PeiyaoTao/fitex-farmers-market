using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class OverviewGroupChallenges : MonoBehaviour
{
    // Static instance
    public static OverviewGroupChallenges instance;

    // Public fields
    public List<Quest> Challenges;
    public int Quest_Level;
    public QuestGenerator generator;
    public Crop[] crops;

    public TMP_Text groupChallengeName;
    public TMP_Text groupNameText;
    public TMP_Text groupIdText;
    public TMP_Text groupMembersLabelText;
    public TMP_Text groupMembersValueText;

    public Button startWithGroupButton;

    public GameObject groupMemberPanel;
    public GameObject groupMemberCellPrefab;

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

    public List<GameObject> createdCells;
    public List<string> selectedUserIds;
    public bool createdGroup;

    public Group tempGroup;


    // Start
    private void Start()
    {
        if (instance == null)
        {            
            createdGroup = false;

            User mainUser = MainScreenManager.instance.user;
            selectedUserIds = new List<string>() { mainUser.userID };

            GameObject mainUserCell = Instantiate(groupMemberCellPrefab);
            mainUserCell.transform.SetParent(groupMemberPanel.transform, false);
            createdCells.Add(mainUserCell);

            mainUserCell.transform.GetChild(1).GetChild(0).GetComponent<TMP_Text>().text = $"{mainUser.levelNumber}";
            mainUserCell.transform.GetChild(2).GetComponent<TMP_Text>().text = mainUser.username;

            instance = this;
        }
            
        else
            Destroy(this);
    }
  
    // Start with selected (joined or created) group
    public void StartWithGroup()
    {
        // Update user
        User mainUser = MainScreenManager.instance.user;
        mainUser.groupName = groupNameText.text;
        mainUser.groupID = groupIdText.text;

        // Created group
        if (createdGroup)
        {
            Group newGroup = new Group(groupIdText.text, groupNameText.text);
            
            newGroup.leaderID = mainUser.userID;
            newGroup.groupChallengeName = groupChallengeName.text;
            newGroup.memberIDs = selectedUserIds.ToArray();
            newGroup.memberContributions = new int[selectedUserIds.Count];
            newGroup.challenges = new Quests(Challenges.ToArray());

            DateTime now = DateTime.Now;
            DateTime nextSunday = now.AddDays((7 - (int)now.DayOfWeek) % 7).Date.AddHours(23).AddMinutes(59).AddSeconds(59);
            newGroup.expirationDeadline = new DateTimeOffset(nextSunday).ToUnixTimeMilliseconds();

            DatabaseManager.instance.UpdateGroupByJson(newGroup.groupID, JsonUtility.ToJson(newGroup));

            mainUser.groupID = groupIdText.text;
            mainUser.groupName = groupNameText.text;
            DatabaseManager.instance.UpdateUserValue(mainUser.userID, "groupID", mainUser.groupID);
            DatabaseManager.instance.UpdateUserValue(mainUser.userID, "groupName", mainUser.groupName);

            foreach (string userID in selectedUserIds)
            {
                // TODO: update this on client side? This won't propogate until the app is restarted...
                DatabaseManager.instance.UpdateUserValue(userID, "groupID", mainUser.groupID);
                DatabaseManager.instance.UpdateUserValue(userID, "groupName", mainUser.groupName);
            }
        }
        // Joined group
        else
        {
            // Update database (WARNING: will result in race condition if multiple users join at same time)
            DatabaseManager.instance.AddGroupMember(tempGroup.groupID, mainUser.userID);

            mainUser.groupID = tempGroup.groupID;
            mainUser.groupName = tempGroup.groupName;
            DatabaseManager.instance.UpdateUserValue(mainUser.userID, "groupID", mainUser.groupID);
            DatabaseManager.instance.UpdateUserValue(mainUser.userID, "groupName", mainUser.groupName);
        }
    }

    /* ~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~ */

    public void UpdateQuests(int Quest_Level)
    {
        FarmSystem farm = FarmSystem.instance;
        crops = farm.cropsInJson.crops;

        Challenges = GenerateQuests(Quest_Level);

        CropName1.text = Challenges[0].targetName;
        CropName2.text = Challenges[1].targetName;
        CropName3.text = Challenges[2].targetName;
        CropName4.text = Challenges[3].targetName;
        CropName5.text = Challenges[4].targetName;
        CropName6.text = Challenges[5].targetName;

        CropImage1.GetComponent<Image>().sprite = farm.cropSprites[crops[Challenges[0].crop_index].cropHarvested];
        CropImage2.GetComponent<Image>().sprite = farm.cropSprites[crops[Challenges[1].crop_index].cropHarvested];
        CropImage3.GetComponent<Image>().sprite = farm.cropSprites[crops[Challenges[2].crop_index].cropHarvested];
        CropImage4.GetComponent<Image>().sprite = farm.cropSprites[crops[Challenges[3].crop_index].cropHarvested];
        CropImage5.GetComponent<Image>().sprite = farm.cropSprites[crops[Challenges[4].crop_index].cropHarvested];
        CropImage6.GetComponent<Image>().sprite = farm.cropSprites[crops[Challenges[5].crop_index].cropHarvested];

        Progress1.text = Challenges[0].target.ToString();
        Progress2.text = Challenges[1].target.ToString();
        Progress3.text = Challenges[2].target.ToString();
        Progress4.text = Challenges[3].target.ToString();
        Progress5.text = Challenges[4].target.ToString();
        Progress6.text = Challenges[5].target.ToString();
    }

    public List<Quest> GenerateQuests(int Quest_Level)
    {
        List<Quest> quests = new List<Quest>();

        int crop_index = 0;
        switch (Quest_Level)
        {
            case 5:
                crop_index = 0;
                groupChallengeName.text = "Farmer Gary's Vegetable Stand";
                break;
            case 15:
                crop_index = 6;
                groupChallengeName.text = "Farmer Bob's Vegetable Stand";
                break;
            case 20:
                crop_index = 9;
                groupChallengeName.text = "Farmer Joe's Vegetable Stand";
                break;
            default:
                break;
        }

        for (int i = crop_index; i < crop_index + 6; i++)
        {
            string targetName = crops[i].cropName;
            int target = 0;
            switch (i - crop_index)
            {
                case 0:
                    target = 100;
                    break;
                case 1:
                    target = 75;
                    break;
                case 2:
                    target = 50;
                    break;
                case 3:
                    target = 25;
                    break;
                case 4:
                    target = 15;
                    break;
                case 5:
                    target = 10;
                    break;
                default:
                    break;
            }

            // Create a new quest with the generated difficulty and target
            Quest quest = new Quest(targetName, target, 0, 0);
            quest.crop_index = i;
            quests.Add(quest);
        }

        return quests;
    }
}
