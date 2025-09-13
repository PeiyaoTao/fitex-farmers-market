using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System;
using TMPro;
using System.Globalization;

public class QuestGenerator : MonoBehaviour
{

    public GameManager manager;
    public FarmSystem farm;
    public LevelSystem lsystem;
    public Inventory inventory;

    public GameObject DailyOrders;
    public GameObject WeeklyOrders;

    public bool isDaily = true;
    public TMP_Text daily_remaining_time1;
    public TMP_Text daily_remaining_time2;
    public TMP_Text daily_remaining_time3;
    public TMP_Text daily_remaining_time4;
    public TMP_Text dailyQuest1;
    public TMP_Text dailyQuest2;
    public TMP_Text dailyQuest3;
    public TMP_Text dailyQuest4;
    public TMP_Text dailyProgress1;
    public TMP_Text dailyProgress2;
    public TMP_Text dailyProgress3;
    public TMP_Text dailyProgress4;
    public TMP_Text dailyReward1;
    public TMP_Text dailyReward2;
    public TMP_Text dailyReward3;
    public TMP_Text dailyReward4;
    public TMP_Text dailyExp1;
    public TMP_Text dailyExp2;
    public TMP_Text dailyExp3;
    public TMP_Text dailyExp4;
    public Button dailyButton1;
    public Button dailyButton2;
    public Button dailyButton3;
    public Button dailyButton4;
    public Image dailyClaimed1;
    public Image dailyClaimed2;
    public Image dailyClaimed3;
    public Image dailyClaimed4;
    public Image dailyCropImage1;
    public Image dailyCropImage2;
    public Image dailyCropImage3;
    public Image dailyCropImage4;


    public bool isWeekly = false;
    public TMP_Text weekly_remaining_time1;
    public TMP_Text weekly_remaining_time2;
    public TMP_Text weekly_remaining_time3;
    public TMP_Text weekly_remaining_time4;
    public TMP_Text weeklyQuest1;
    public TMP_Text weeklyQuest2;
    public TMP_Text weeklyQuest3;
    public TMP_Text weeklyQuest4;
    public TMP_Text weeklyProgress1;
    public TMP_Text weeklyProgress2;
    public TMP_Text weeklyProgress3;
    public TMP_Text weeklyProgress4;
    public TMP_Text weeklyReward1;
    public TMP_Text weeklyReward2;
    public TMP_Text weeklyReward3;
    public TMP_Text weeklyReward4;
    public TMP_Text weeklyExp1;
    public TMP_Text weeklyExp2;
    public TMP_Text weeklyExp3;
    public TMP_Text weeklyExp4;
    public Button weeklyButton1;
    public Button weeklyButton2;
    public Button weeklyButton3;
    public Button weeklyButton4;
    public Image weeklyClaimed1;
    public Image weeklyClaimed2;
    public Image weeklyClaimed3;
    public Image weeklyClaimed4;
    public Image weeklyCropImage1;
    public Image weeklyCropImage2;
    public Image weeklyCropImage3;
    public Image weeklyCropImage4;

    private List<Quest> dailyQuests;
    private List<Quest> weeklyQuests;

    private DateTime lastDailyRefreshTime;
    public DateTime lastWeeklyRefreshTime;

    public static bool initialized;

    private enum QuestType
    {
        Daily,
        Weekly
    }

    // Start is called before the first frame update
    void Start()
    {
        if (!initialized)
            StartCoroutine(Initialize());
    }

    // Initialize at start
    IEnumerator Initialize()
    {
        // Wait for main user to be loaded
        while (MainScreenManager.instance == null || MainScreenManager.instance.user == null)
            yield return new WaitForSeconds(0.2f);

        // Extract day and week refresh times from the user
        User mainUser = MainScreenManager.instance.user;
        lastDailyRefreshTime = DateTimeOffset.FromUnixTimeMilliseconds(mainUser.questRefreshTimestamp).DateTime;
        lastWeeklyRefreshTime = lastDailyRefreshTime.Date.AddDays(-(int) DateTime.Today.DayOfWeek);

        // Extract inventory from the user
        inventory = mainUser.inventory;

        // Extract daily and weekly quest data from the user
        Quest[] dailyQuestArray = mainUser.dailyQuests.quests;
        if (dailyQuestArray == null || dailyQuestArray.Length == 0)
            dailyQuests = new List<Quest>();
        else
        {
            dailyQuests = new List<Quest>(dailyQuestArray);
            UpdateDailyQuests();
        }
            
        Quest[] weeklyQuestArray = mainUser.weeklyQuests.quests;
        if (weeklyQuestArray == null || weeklyQuestArray.Length == 0)
            weeklyQuests = new List<Quest>();
        else
        {
            weeklyQuests = new List<Quest>(weeklyQuestArray);
            UpdateWeeklyQuests();
        }
           
        initialized = true;
    }

    void UpdateDailyQuests()
    {
        dailyQuest1.text = dailyQuests[0].description;
        dailyProgress1.text = dailyQuests[0].current + "/" + dailyQuests[0].target;
        dailyReward1.text = "$" + dailyQuests[0].reward;
        dailyExp1.text = dailyQuests[0].exp.ToString();
        dailyCropImage1.GetComponent<Image>().sprite = FarmSystem.instance.GetCropGrownSprite(dailyQuests[0].targetName);

        dailyQuest2.text = dailyQuests[1].description;
        dailyProgress2.text = dailyQuests[1].current + "/" + dailyQuests[1].target;
        dailyReward2.text = "$" + dailyQuests[1].reward;
        dailyExp2.text = dailyQuests[1].exp.ToString();
        dailyCropImage2.GetComponent<Image>().sprite = FarmSystem.instance.GetCropGrownSprite(dailyQuests[1].targetName);

        dailyQuest3.text = dailyQuests[2].description;
        dailyProgress3.text = dailyQuests[2].current + "/" + dailyQuests[2].target;
        dailyReward3.text = "$" + dailyQuests[2].reward;
        dailyExp3.text = dailyQuests[2].exp.ToString();
        dailyCropImage3.GetComponent<Image>().sprite = FarmSystem.instance.GetCropGrownSprite(dailyQuests[2].targetName);

        dailyQuest4.text = dailyQuests[3].description;
        dailyProgress4.text = dailyQuests[3].current + "/" + dailyQuests[3].target;
        dailyReward4.text = "$" + dailyQuests[3].reward;
        dailyExp4.text = dailyQuests[3].exp.ToString();
        dailyCropImage4.GetComponent<Image>().sprite = FarmSystem.instance.GetCropGrownSprite(dailyQuests[3].targetName);
    }

    void UpdateWeeklyQuests()
    {
        weeklyQuest1.text = weeklyQuests[0].description;
        weeklyProgress1.text = weeklyQuests[0].current + "/" + weeklyQuests[0].target;
        weeklyReward1.text = "$" + weeklyQuests[0].reward;
        weeklyExp1.text = weeklyQuests[0].exp.ToString();
        weeklyCropImage1.GetComponent<Image>().sprite = FarmSystem.instance.GetCropGrownSprite(weeklyQuests[0].targetName);

        weeklyQuest2.text = weeklyQuests[1].description;
        weeklyProgress2.text = weeklyQuests[1].current + "/" + weeklyQuests[1].target;
        weeklyReward2.text = "$" + weeklyQuests[1].reward;
        weeklyExp2.text = weeklyQuests[1].exp.ToString();
        weeklyCropImage2.GetComponent<Image>().sprite = FarmSystem.instance.GetCropGrownSprite(weeklyQuests[1].targetName);

        weeklyQuest3.text = weeklyQuests[2].description;
        weeklyProgress3.text = weeklyQuests[2].current + "/" + weeklyQuests[2].target;
        weeklyReward3.text = "$" + weeklyQuests[2].reward;
        weeklyExp3.text = weeklyQuests[2].exp.ToString();
        weeklyCropImage3.GetComponent<Image>().sprite = FarmSystem.instance.GetCropGrownSprite(weeklyQuests[2].targetName);

        weeklyQuest4.text = weeklyQuests[3].description;
        weeklyProgress4.text = weeklyQuests[3].current + "/" + weeklyQuests[3].target;
        weeklyReward4.text = "$" + weeklyQuests[3].reward;
        weeklyExp4.text = weeklyQuests[3].exp.ToString();
        weeklyCropImage4.GetComponent<Image>().sprite = FarmSystem.instance.GetCropGrownSprite(weeklyQuests[3].targetName);
    }

    // Update is called once per frame
    void Update()
    {
        // Get the main user
        User mainUser = MainScreenManager.instance.user;

        DateTime now = DateTime.Now;
        DateTime midnight = now.Date.AddDays(1).AddTicks(-1);
        TimeSpan d_remaining_time = midnight - now;

        string d_remaining = string.Format("{0:%h}:{0:%m}:{0:%s}", d_remaining_time);
        daily_remaining_time1.text = d_remaining;
        daily_remaining_time2.text = d_remaining;
        daily_remaining_time3.text = d_remaining;
        daily_remaining_time4.text = d_remaining;

        // Check if daily quests need to be regenerated
        bool refreshTime = false;
        if (dailyQuests.Count == 0 || lastDailyRefreshTime < DateTime.Today)
        {
            // Generate new quests
            dailyQuests = GenerateQuests(QuestType.Daily);
            UpdateDailyQuests();

            // Update the user quest data
            mainUser.dailyQuests = new Quests(dailyQuests.ToArray());
            DatabaseManager.instance.UpdateUserValueJson(mainUser.userID, "dailyQuests", JsonUtility.ToJson(mainUser.dailyQuests));

            refreshTime = true;
        }

        DateTime nextSunday = now.AddDays((7 - (int)now.DayOfWeek) % 7).Date.AddHours(23).AddMinutes(59).AddSeconds(59);
        TimeSpan w_remaining_time = nextSunday - now;
        string w_remaining = string.Format("{0:%d} days", w_remaining_time);

        weekly_remaining_time1.text = "Refresh in " + w_remaining;
        weekly_remaining_time2.text = "Refresh in " + w_remaining;
        weekly_remaining_time3.text = "Refresh in " + w_remaining;
        weekly_remaining_time4.text = "Refresh in " + w_remaining;

        // Get the current week number
        CultureInfo culture = CultureInfo.CurrentCulture;
        Calendar calendar = culture.Calendar;
        int currentWeekNumber = calendar.GetWeekOfYear(lastDailyRefreshTime, culture.DateTimeFormat.CalendarWeekRule, culture.DateTimeFormat.FirstDayOfWeek);

        // Get the week number of the last weekly refresh time
        int lastRefreshWeekNumber = calendar.GetWeekOfYear(lastWeeklyRefreshTime, culture.DateTimeFormat.CalendarWeekRule, culture.DateTimeFormat.FirstDayOfWeek);
        
        // Check if weekly quests need to be regenerated
        if (weeklyQuests.Count == 0 || currentWeekNumber > lastRefreshWeekNumber)
        {
            // Generate new quests
            weeklyQuests = GenerateQuests(QuestType.Weekly);
            UpdateWeeklyQuests();

            // Update the user quest data
            mainUser.weeklyQuests = new Quests(weeklyQuests.ToArray());
            DatabaseManager.instance.UpdateUserValueJson(mainUser.userID, "weeklyQuests", JsonUtility.ToJson(mainUser.weeklyQuests));

            // Update the last refresh time
            lastWeeklyRefreshTime = DateTime.Now.AddDays(-(int)DateTime.Now.DayOfWeek).Date;
        }

        // Update timestamp
        if (refreshTime)
        {
            lastDailyRefreshTime = DateTime.Today;
            mainUser.questRefreshTimestamp = new DateTimeOffset(lastDailyRefreshTime).ToUnixTimeMilliseconds();
            DatabaseManager.instance.UpdateUserValue(mainUser.userID, "questRefreshTimestamp", mainUser.questRefreshTimestamp);
        }

        // Update current quantities.
        for (int i = 0; i < 4; i++) 
        {
            dailyQuests[i].current = inventory.GetCropCount(dailyQuests[i].targetName);
            weeklyQuests[i].current = inventory.GetCropCount(weeklyQuests[i].targetName);
        }

        // Update progress text
        dailyProgress1.text = dailyQuests[0].current + "/" + dailyQuests[0].target;
        dailyProgress2.text = dailyQuests[1].current + "/" + dailyQuests[1].target;
        dailyProgress3.text = dailyQuests[2].current + "/" + dailyQuests[2].target;
        dailyProgress4.text = dailyQuests[3].current + "/" + dailyQuests[3].target;

        weeklyProgress1.text = weeklyQuests[0].current + "/" + weeklyQuests[0].target;
        weeklyProgress2.text = weeklyQuests[1].current + "/" + weeklyQuests[1].target;
        weeklyProgress3.text = weeklyQuests[2].current + "/" + weeklyQuests[2].target;
        weeklyProgress4.text = weeklyQuests[3].current + "/" + weeklyQuests[3].target;

        // If quest is completed and not claimed, claim button will be available, reward can be claimed.
        if (isDaily) {

            // Daily 1
            if (dailyQuests[0].IsCompleted()) 
            {
                if (!dailyQuests[0].isClaimed) 
                {
                    daily_remaining_time1.gameObject.SetActive(false);
                    dailyButton1.gameObject.SetActive(true);
                    dailyButton1.enabled = true;
                    dailyClaimed1.enabled = false;
                }
                else 
                {
                    daily_remaining_time1.gameObject.SetActive(true);
                    dailyButton1.gameObject.SetActive(false);
                    dailyButton1.enabled = false;
                    dailyClaimed1.enabled = true;
                }
            }
            else 
            {
                daily_remaining_time1.gameObject.SetActive(true);
                dailyButton1.gameObject.SetActive(false);
                dailyButton1.enabled = false;
                dailyClaimed1.enabled = false;
            }

            // Daily 2
            if (dailyQuests[1].IsCompleted())
            {
                if (!dailyQuests[1].isClaimed)
                {
                    daily_remaining_time2.gameObject.SetActive(false);
                    dailyButton2.gameObject.SetActive(true);
                    dailyButton2.enabled = true;
                    dailyClaimed2.enabled = false;
                }
                else
                {
                    daily_remaining_time2.gameObject.SetActive(true);
                    dailyButton2.gameObject.SetActive(false);
                    dailyButton2.enabled = false;
                    dailyClaimed2.enabled = true;
                }
            }
            else
            {
                daily_remaining_time2.gameObject.SetActive(true);
                dailyButton2.gameObject.SetActive(false);
                dailyButton2.enabled = false;
                dailyClaimed2.enabled = false;
            }

            // Daily 3
            if (dailyQuests[2].IsCompleted())
            {
                if (!dailyQuests[2].isClaimed)
                {
                    daily_remaining_time3.gameObject.SetActive(false);
                    dailyButton3.gameObject.SetActive(true);
                    dailyButton3.enabled = true;
                    dailyClaimed3.enabled = false;
                }
                else
                {
                    daily_remaining_time3.gameObject.SetActive(true);
                    dailyButton3.gameObject.SetActive(false);
                    dailyButton3.enabled = false;
                    dailyClaimed3.enabled = true;
                }
            }
            else
            {
                daily_remaining_time3.gameObject.SetActive(true);
                dailyButton3.gameObject.SetActive(false);
                dailyButton3.enabled = false;
                dailyClaimed3.enabled = false;
            }

            // Daily 4
            if (dailyQuests[3].IsCompleted())
            {
                if (!dailyQuests[3].isClaimed)
                {
                    daily_remaining_time4.gameObject.SetActive(false);
                    dailyButton4.gameObject.SetActive(true);
                    dailyButton4.enabled = true;
                    dailyClaimed4.enabled = false;
                }
                else
                {
                    daily_remaining_time4.gameObject.SetActive(true);
                    dailyButton4.gameObject.SetActive(false);
                    dailyButton4.enabled = false;
                    dailyClaimed4.enabled = true;
                }
            }
            else
            {
                daily_remaining_time4.gameObject.SetActive(true);
                dailyButton4.gameObject.SetActive(false);
                dailyButton4.enabled = false;
                dailyClaimed4.enabled = false;
            }
        }

        // Weekly buttons
        else {

            // Weekly 1
            if (weeklyQuests[0].IsCompleted()) 
            {
                if (!weeklyQuests[0].isClaimed) 
                {
                    weekly_remaining_time1.gameObject.SetActive(false);
                    weeklyButton1.gameObject.SetActive(true);
                    weeklyButton1.enabled = true;
                    weeklyClaimed1.enabled = false;
                }
                else 
                {
                    weekly_remaining_time1.gameObject.SetActive(true);
                    weeklyButton1.gameObject.SetActive(false);
                    weeklyButton1.enabled = false;
                    weeklyClaimed1.enabled = true;
                }
            }
            else
            {
                weekly_remaining_time1.gameObject.SetActive(true);
                weeklyButton1.gameObject.SetActive(false);
                weeklyButton1.enabled = false;
                weeklyClaimed1.enabled = false;
            }

            // Weekly 2
            if (weeklyQuests[1].IsCompleted())
            {
                if (!weeklyQuests[1].isClaimed)
                {
                    weekly_remaining_time2.gameObject.SetActive(false);
                    weeklyButton2.gameObject.SetActive(true);
                    weeklyButton2.enabled = true;
                    weeklyClaimed2.enabled = false;
                }
                else
                {
                    weekly_remaining_time2.gameObject.SetActive(true);
                    weeklyButton2.gameObject.SetActive(false);
                    weeklyButton2.enabled = false;
                    weeklyClaimed2.enabled = true;
                }
            }
            else
            {
                weekly_remaining_time2.gameObject.SetActive(true);
                weeklyButton2.gameObject.SetActive(false);
                weeklyButton2.enabled = false;
                weeklyClaimed2.enabled = false;
            }

            // Weekly 3
            if (weeklyQuests[2].IsCompleted())
            {
                if (!weeklyQuests[2].isClaimed)
                {
                    weekly_remaining_time3.gameObject.SetActive(false);
                    weeklyButton3.gameObject.SetActive(true);
                    weeklyButton3.enabled = true;
                    weeklyClaimed3.enabled = false;
                }
                else
                {
                    weekly_remaining_time3.gameObject.SetActive(true);
                    weeklyButton3.gameObject.SetActive(false);
                    weeklyButton3.enabled = false;
                    weeklyClaimed3.enabled = true;
                }
            }
            else
            {
                weekly_remaining_time3.gameObject.SetActive(true);
                weeklyButton3.gameObject.SetActive(false);
                weeklyButton3.enabled = false;
                weeklyClaimed3.enabled = false;
            }

            // Weekly 4
            if (weeklyQuests[3].IsCompleted())
            {
                if (!weeklyQuests[3].isClaimed)
                {
                    weekly_remaining_time4.gameObject.SetActive(false);
                    weeklyButton4.gameObject.SetActive(true);
                    weeklyButton4.enabled = true;
                    weeklyClaimed4.enabled = false;
                }
                else
                {
                    weekly_remaining_time4.gameObject.SetActive(true);
                    weeklyButton4.gameObject.SetActive(false);
                    weeklyButton4.enabled = false;
                    weeklyClaimed4.enabled = true;
                }
            }
            else
            {
                weekly_remaining_time4.gameObject.SetActive(true);
                weeklyButton4.gameObject.SetActive(false);
                weeklyButton4.enabled = false;
                weeklyClaimed4.enabled = false;
            }
        }
    }

    private List<Quest> GenerateQuests(QuestType questType)
    {
        List<Quest> quests = new List<Quest>();
        User mainUser = MainScreenManager.instance.user;
        int difficulty = Mathf.Max(1, Mathf.FloorToInt(mainUser.levelNumber / 5f));

        if (questType == QuestType.Daily)
        {
            dailyQuests.Clear();
            for (int i = 0; i < 4; i++)
            {
                // Generate a random type of crop to grow
                int random = UnityEngine.Random.Range(0, farm.availibleCrops.Count);

                Crop targetCrop = farm.availibleCrops[random];
                string cropName = targetCrop.cropName;
                int target = difficulty * UnityEngine.Random.Range(1, 3);
                int questReward = target * targetCrop.harvestReward;
                int experience = questReward / 2;

                // Create a new quest with the generated difficulty and target
                Quest quest = new Quest(cropName, target, questReward, experience);
                quests.Add(quest);
            }
        }
        else
        {
            weeklyQuests.Clear();
            difficulty *= 7;

            for (int i = 0; i < 2; i++)
            {
                // Generate a random type of crop to grow
                int random = UnityEngine.Random.Range(0, farm.availibleCrops.Count);

                Crop targetCrop = farm.availibleCrops[random];
                string cropName = targetCrop.cropName;
                int target = difficulty * UnityEngine.Random.Range(1, 3);
                int questReward = target * targetCrop.harvestReward;
                int experience = questReward * 2 / 3;

                // Create a new quest with the generated difficulty and target
                Quest quest = new Quest(cropName, target, questReward, experience);
                quests.Add(quest);
            }

            Crop target3 = null;
            Crop target4 = null;
            for (int i = 0; i < farm.cropsInJson.crops.Length; i++)
            {
                if (farm.cropsInJson.crops[i].unlockLevel <= mainUser.levelNumber + 1)
                    target3 = farm.cropsInJson.crops[i];

                if (farm.cropsInJson.crops[i].unlockLevel <= mainUser.levelNumber + 2)
                    target4 = farm.cropsInJson.crops[i];
            }

            string target3CropName = target3.cropName;
            int target3target = 7;
            int target3QuestReward = target3target * target3.harvestReward;
            int target3Experience = target3QuestReward * 2 / 3;

            Quest quest_one_higher = new Quest(target3CropName, target3target, target3QuestReward, target3Experience);
            quests.Add(quest_one_higher);

            string target4CropName = target4.cropName;
            int target4target = 7;
            int target4QuestReward = target4target * target4.harvestReward;
            int target4Experience = target4QuestReward * 2 / 3;

            Quest quest_two_higher = new Quest(target4CropName, target4target, target4QuestReward, target4Experience);
            quests.Add(quest_two_higher);
        }


        return quests;
    }

    public void DailyButton()
    {
        DailyOrders.gameObject.SetActive(true);
        WeeklyOrders.gameObject.SetActive(false);

        isDaily = true;
        isWeekly = false;
    }

    public void WeeklyButton()
    {
        DailyOrders.gameObject.SetActive(false);
        WeeklyOrders.gameObject.SetActive(true);

        isDaily = false;
        isWeekly = true;
    }

    public void ClaimDailyButton(int dailyQuestNumber) 
    {
        User mainUser = MainScreenManager.instance.user;

        // Update quest data
        Quest dailyQuest = dailyQuests[dailyQuestNumber];
        dailyQuest.isClaimed = true;
        mainUser.dailyQuests = new Quests(dailyQuests.ToArray());
        DatabaseManager.instance.UpdateUserValueJson(mainUser.userID, "dailyQuests", JsonUtility.ToJson(mainUser.dailyQuests));

        // Update gold / XP data (automatically updates user and database)
        manager.getGold(dailyQuest.reward);
        manager.getEXP(dailyQuest.exp);

        // Update inventory data
        inventory.RemoveCrop(dailyQuest.targetName, dailyQuest.target);
        mainUser.inventory = inventory.DeepCopy();
        DatabaseManager.instance.UpdateUserValueJson(mainUser.userID, "inventory", JsonUtility.ToJson(mainUser.inventory));
    }

    public void ClaimWeeklyButton(int weeklyQuestNumber) 
    {
        User mainUser = MainScreenManager.instance.user;

        // Update quest data
        Quest weeklyQuest = weeklyQuests[weeklyQuestNumber];
        weeklyQuest.isClaimed = true;
        mainUser.weeklyQuests = new Quests(weeklyQuests.ToArray());
        DatabaseManager.instance.UpdateUserValueJson(mainUser.userID, "weeklyQuests", JsonUtility.ToJson(mainUser.weeklyQuests));

        // Update gold / XP data (automatically updates user and database)
        manager.getGold(weeklyQuest.reward);
        manager.getEXP(weeklyQuest.exp);

        // Update inventory data
        inventory.RemoveCrop(weeklyQuest.targetName, weeklyQuest.target);
        mainUser.inventory = inventory.DeepCopy();
        DatabaseManager.instance.UpdateUserValueJson(mainUser.userID, "inventory", JsonUtility.ToJson(mainUser.inventory));
    }
}
