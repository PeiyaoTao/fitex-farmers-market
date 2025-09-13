using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Linq;

public class LevelSystem : MonoBehaviour
{
    FarmSystem fs;

    public GameObject lvlPop;
    public GameObject farmCanvas;

    public TextAsset jsonFile;

    public int EXPToNext;

    [SerializeField] private Slider slider;
    [SerializeField] private TextMeshProUGUI xpText;
    [SerializeField] private TextMeshProUGUI lvlText;

    public static bool initialized;
    public static Levels levelsInJson;


    // Start
    private void Start()
    {
        if (!initialized)
            StartCoroutine(Initialize());
    }

    // Initialize
    IEnumerator Initialize()
    {
        fs = GameObject.Find("FarmSystem").GetComponent<FarmSystem>();
        levelsInJson = JsonUtility.FromJson<Levels>(jsonFile.text);

        // Wait for player to be loaded
        while (!UIManager.instance.mainScreenActivated || MainScreenManager.instance == null || !MainScreenManager.instance.userSet)
            yield return new WaitForSeconds(0.2f);

        // Grab level and XP data from player
        User mainUser = MainScreenManager.instance.user;

        // Calculate required experience for next level
        EXPToNext = levelsInJson.levels[mainUser.levelNumber].experienceToNext;

        // Set up listeners
        EventManager.Instance.AddListener<XPAddedGameEvent>(OnXpAdded);
        EventManager.Instance.AddListener<LevelChangedGameEvent>(OnLevelChanged);

        UpdateUI();

        initialized = true;
    }

    // Update UI
    private void UpdateUI()
    {
        User mainUser = MainScreenManager.instance.user;

        lvlText.text = $"{mainUser.levelNumber}";
        slider.value = (float) mainUser.experience / EXPToNext;
        xpText.text = $"{mainUser.experience} / {EXPToNext}";
    }

    // On XP Added 
    private void OnXpAdded(XPAddedGameEvent info) 
    {
        // Update current XP
        User mainUser = MainScreenManager.instance.user;
        mainUser.experience += info.amount;
        DatabaseManager.instance.UpdateUserValue(mainUser.userID, "experience", mainUser.experience);

        // Update user level
        while (mainUser.experience >= EXPToNext) 
        {
            mainUser.levelNumber++;
            DatabaseManager.instance.UpdateUserValue(mainUser.userID, "levelNumber", mainUser.levelNumber);

            LevelChangedGameEvent levelChange = new LevelChangedGameEvent(mainUser.levelNumber);
            EventManager.Instance.TriggerEvent(levelChange);
        }

        // Update UI
        UpdateUI();
    }

    // On Level Changed
    private void OnLevelChanged(LevelChangedGameEvent info) 
    {
        // Update current XP
        User mainUser = MainScreenManager.instance.user;
        mainUser.experience -= EXPToNext;
        DatabaseManager.instance.UpdateUserValue(mainUser.userID, "experience", mainUser.experience);

        // Update required XP
        EXPToNext = levelsInJson.levels[info.newLvl].experienceToNext;
        lvlText.text = (info.newLvl + 1).ToString();

        // Update the UI
        UpdateUI();

        // Get crops
        if (levelsInJson.levels[info.newLvl].cropUnlocked != "")
            fs.unlockCrop(levelsInJson.levels[info.newLvl].cropUnlocked);

        // Get plots
        if (levelsInJson.levels[info.newLvl].plotReward != "") 
            fs.unlockPlot(levelsInJson.levels[info.newLvl].plotReward);

        // Get money 
        CurrencyChangeGameEvent currencyInfo = new CurrencyChangeGameEvent(levelsInJson.levels[info.newLvl].goldReward);
        EventManager.Instance.QueueEvent(currencyInfo);

        // Level Up Pop-Up
        //GameObject lvlPop = Instantiate(lvlUpPrefab);
        //lvlPop.transform.SetParent(farmCanvas.transform, false);

        //lvlPop.transform.Find("Level Up Message").GetComponent<TextMeshProUGUI>().text = levelsInJson.levels[info.newLvl].lvlUpMessage;

        lvlPop.SetActive(true);

        string rewardText = levelsInJson.levels[info.newLvl].goldReward + " G!\n";
        if (levelsInJson.levels[info.newLvl].plotReward != "")
            rewardText += "New farm plot!";

        rewardText += "\n";
        if (levelsInJson.levels[info.newLvl].cropUnlocked != "")
        {
            rewardText += levelsInJson.levels[info.newLvl].cropUnlocked + " seed!";
            lvlPop.transform.Find("Slot").GetComponent<Image>().enabled = true;
            lvlPop.transform.Find("Slot").Find("Image").GetComponent<Image>().enabled = true;
            lvlPop.transform.Find("Slot").Find("Image").GetComponent<Image>().sprite = fs.cropSprites[fs.availibleCrops.Last().cropHarvested];
        }
        lvlPop.transform.Find("Level Up Rewards").GetComponent<TextMeshProUGUI>().text = rewardText;
    }
}
