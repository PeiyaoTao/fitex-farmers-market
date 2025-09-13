using UnityEngine;
using System.Collections;
using TMPro;

public class ChallengeFinishedHandler: MonoBehaviour
{
    public GameManager manager;

    public GameObject contributorCellPrefab;
    public GameObject contributorPanel;

    public TMP_Text topMessage;
    public GameObject threeStars;
    public GameObject twoStars;
    public GameObject halfStars;
    public GameObject oneStar;
    public TMP_Text description;
    public TMP_Text finalAmount;
    public TMP_Text moneyAwarded;
    public TMP_Text experienceAwarded;


    private void Start()
    {
        StartCoroutine(Initialize());
    }

    IEnumerator Initialize()
    {
        User mainUser = MainScreenManager.instance.user;
        Group mainGroup = null;
        yield return StartCoroutine(DatabaseManager.instance.GetGroupByID(mainUser.groupID, group =>
        {
            if (group == null)
                return;

            mainGroup = group.DeepCopy();
        }));

        if (mainGroup == null)
            yield break;

        mainGroup.isComplete = true;
        DatabaseManager.instance.UpdateGroupValue(mainGroup.groupID, "isComplete", true);

        int numMembers = mainGroup.memberIDs.Length;
        int mainUserContribution = 0;

        for (int i = 0; i < numMembers; i++)
        {
            if (mainGroup.memberIDs[i] == mainUser.userID)
                mainUserContribution = mainGroup.memberContributions[i];

            GameObject cell = Instantiate(contributorCellPrefab);
            cell.transform.SetParent(contributorPanel.transform, false);

            cell.transform.GetChild(0).GetChild(0).GetComponent<TMP_Text>().text = $"{mainGroup.memberContributions[i]}";

            yield return StartCoroutine(DatabaseManager.instance.GetUserByID(mainGroup.memberIDs[i], user =>
            {
                if (user == null)
                    return;

                cell.transform.GetChild(1).GetChild(0).GetComponent<TMP_Text>().text = $"{user.levelNumber}";
                cell.transform.GetChild(2).GetComponent<TMP_Text>().text = user.username;
            }));
        }

        Quest[] challenges = mainGroup.challenges.quests;
        int totalFulfilled = challenges[0].current + challenges[1].current + challenges[2].current + challenges[3].current + challenges[4].current + challenges[5].current;
        int totalOrders = challenges[0].target + challenges[1].target + challenges[2].target + challenges[3].target + challenges[4].target + challenges[5].target;

        float percentFulfilled = (float)totalFulfilled / totalOrders;
        float userContributionPercentage = (float)mainUserContribution / totalFulfilled;

        int fullMoneyReward = 0;
        int fullExperienceReward = 0;

        switch (mainGroup.groupChallengeName)
        {
            case "Farmer Gary's Vegetable Stand":
                fullMoneyReward = 5000;
                fullExperienceReward = 3350;
                break;
            case "Farmer Bob's Vegetable Stand":
                fullMoneyReward = 10000;
                fullExperienceReward = 6700;
                break;
            case "Farmer Joe's Vegetable Stand":
                fullMoneyReward = 15000;
                fullExperienceReward = 10000;
                break;
        }

        int moneyToReward = 0;
        int experienceToReward = 0;

        if (totalFulfilled == totalOrders)
        {
            topMessage.text = "Great Job!";
            description.text = "You Completed All Orders!";
            finalAmount.text = $"{totalFulfilled} / {totalOrders}";
            threeStars.SetActive(true);

            moneyToReward = (int)(fullMoneyReward * userContributionPercentage);
            experienceToReward = (int)(fullExperienceReward * userContributionPercentage);
        }
        else
        {
            topMessage.text = "Better Luck Next Time!";
            description.text = "You Didn't Complete All Orders";
            finalAmount.text = $"{totalFulfilled} / {totalOrders}";

            if (percentFulfilled >= 0.75f)
                twoStars.SetActive(true);
            else if (percentFulfilled >= 0.5f)
                halfStars.SetActive(true);
            else
                oneStar.SetActive(true);

            if (percentFulfilled > 0f && userContributionPercentage > 0f)
            {
                moneyToReward = (int)((fullMoneyReward / 3) * percentFulfilled * userContributionPercentage);
                experienceToReward = (int)((fullExperienceReward / 3) * percentFulfilled * userContributionPercentage);
            }
        }

        moneyAwarded.text = $"${moneyToReward:n0}";
        experienceAwarded.text = $"{experienceToReward:n0}";

        manager.getGold(moneyToReward);
        manager.getEXP(experienceToReward);

        mainUser.groupID = null;
        DatabaseManager.instance.UpdateUserValue(mainUser.userID, "groupID", null);

        mainUser.groupName = null;
        DatabaseManager.instance.UpdateUserValue(mainUser.userID, "groupName", null);
    }
}
