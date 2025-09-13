using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;


public class FarmSystem : MonoBehaviour
{
    public GameObject plantPicker;
    public GameObject plantStatus;
    public GameObject plantConfirmHarvest;

    public PlotManager selectedPlot;

    public Texture2D cropTextures;
    public Sprite[] cropSprites;
    public Sprite emptyPlot;
    public TextAsset cropJsonFile;

    public List<PlotManager> availiblePlots;
    public List<Crop> availibleCrops;

    public static bool initialized;
    public static FarmSystem instance;
    public Crops cropsInJson;


    // Awake
    private void Awake()
    {
        // Load crop sprites
        cropSprites = Resources.LoadAll<Sprite>(cropTextures.name);
        cropsInJson = JsonUtility.FromJson<Crops>(cropJsonFile.text);

        if (!initialized)
            StartCoroutine(Initialize());
    }

    // Initialize class variables at start
    private IEnumerator Initialize()
    {
        // Wait for LevelSystem and user to initialize
        while (!LevelSystem.initialized)
            yield return new WaitForSeconds(0.2f);
        
        // Try to get plots from user
        User mainUser = MainScreenManager.instance.user;
        if (mainUser.userPlots != null && mainUser.userPlots.plots != null)
        {
            availiblePlots = mainUser.userPlots.GetPlotList();
            foreach (PlotManager plot in availiblePlots)
                plot.ActivateButton();
        }
            
        // If not found, this *SHOULD* be a new user. Give them the first plot
        else
        {
            availiblePlots = new List<PlotManager>();
            unlockPlot(LevelSystem.levelsInJson.levels[0].plotReward);
        }

        // Try to get crops from user
        if (mainUser.userCrops != null && mainUser.userCrops.crops != null)
        {
            availibleCrops = mainUser.userCrops.GetCropList();
        }
            
        // If not found, this *SHOULD* be a new user. Give them the first crop
        else
        {
            availibleCrops = new List<Crop>();
            unlockCrop(LevelSystem.levelsInJson.levels[0].cropUnlocked);
        }
            
        // Event Listeners
        EventManager.Instance.AddListener<AddStepsGameEvent>(OnAddSteps);

        selectedPlot = null;
        instance = this;
        initialized = true;
    }

    // Add Step Event Listener
    private void OnAddSteps(AddStepsGameEvent info)
    {
        // Add steps to each plot
        foreach (PlotManager thisPlot in availiblePlots)
        {
            if (thisPlot.status == "growing")
                thisPlot.stepsTracked += info.amount;
        }

        // Update the user and database
        User mainUser = MainScreenManager.instance.user;
        mainUser.userPlots = new Plots(availiblePlots);
        DatabaseManager.instance.UpdateUserValueJson(mainUser.userID, "userPlots", JsonUtility.ToJson(mainUser.userPlots));
    }

    // Update is called once per frame
    void Update()
    {
        // Might have to wait a few frames for Initialize() to finish
        if (availibleCrops == null || availiblePlots == null)
            return;

        // Check if any plots need to be updated
        foreach (PlotManager thisPlot in availiblePlots)
        {
            GameObject plot = thisPlot.GetPlot();
            GameObject attribute = thisPlot.GetAttribute();

            plot.GetComponent<Image>().enabled = true;
            if (thisPlot.status == "empty")
            {
                plot.GetComponent<Image>().sprite = emptyPlot;
                plot.GetComponent<Image>().enabled = true;
            }
            else if (thisPlot.status == "growing")
            {
                double percentGrown = (double)thisPlot.stepsTracked / (double)thisPlot.currentCrop.stepsToGrow;
                if (percentGrown <= 0.5)
                    plot.GetComponent<Image>().sprite = cropSprites[thisPlot.currentCrop.cropStage1];
                else
                    plot.GetComponent<Image>().sprite = cropSprites[thisPlot.currentCrop.cropStage2];

                if (percentGrown >= 1)
                    thisPlot.status = "harvestable";
            }
            else if (thisPlot.status == "harvestable")
            {
                plot.GetComponent<Image>().sprite = cropSprites[thisPlot.currentCrop.cropReadyToHarvest];
                attribute.GetComponent<Image>().enabled = true;
            }
        }
    }

    public Sprite GetCropGrownSprite(string cropName)
    {
        // Find the matching crop in the list
        foreach (Crop crop in cropsInJson.crops)
        {
            if (crop.cropName == cropName)
                return cropSprites[crop.cropHarvested];
        }

        Debug.LogError($"Could not find sprite for crop {cropName}");
        return null;
    }

    // Handler to unlock a new crop
    public void unlockCrop(string cName)
    {
        // Find the matching crop in the list
        foreach (Crop crop in cropsInJson.crops)
        {
            if (crop.cropName == cName)
            {
                // Add crop to available crops and update the user
                availibleCrops.Add(crop);

                User mainUser = MainScreenManager.instance.user;
                mainUser.userCrops = new Crops(availibleCrops);
                DatabaseManager.instance.UpdateUserValueJson(mainUser.userID, "userCrops", JsonUtility.ToJson(mainUser.userCrops));

                Debug.Log($"Crop {cName} unlocked!");
                return;
            }
        }

    }

    // Handler to unlock a new plot
    public void unlockPlot(string plotID)
    {
        // Access the new plot from the scene
        PlotManager newPlot = new PlotManager(plotID);

        // Add plot to available plots and update the user
        availiblePlots.Add(newPlot);

        User mainUser = MainScreenManager.instance.user;
        mainUser.userPlots = new Plots(availiblePlots);
        DatabaseManager.instance.UpdateUserValueJson(mainUser.userID, "userPlots", JsonUtility.ToJson(mainUser.userPlots));

        Debug.Log($"Plot {plotID} unlocked!");
    }

    // Button to show seed menu
    public void showSeedMenu()
    {
        plantPicker.SetActive(true);

        for (int i = 0; i < availibleCrops.Count; i++)
        {
            GameObject thisSlot = GameObject.Find("Slot" + i);

            thisSlot.transform.Find("Image").GetComponent<Image>().enabled = true;
            thisSlot.transform.Find("Image").GetComponent<Image>().sprite = cropSprites[availibleCrops[i].cropHarvested];
            thisSlot.transform.Find("Text (TMP)").GetComponent<TextMeshProUGUI>().enabled = true;
            thisSlot.transform.Find("Text (TMP)").GetComponent<TextMeshProUGUI>().text = availibleCrops[i].seedPrice + " G";
            thisSlot.transform.Find("Crop Name").GetComponent<TextMeshProUGUI>().enabled = true;
            thisSlot.transform.Find("Crop Name").GetComponent<TextMeshProUGUI>().text = availibleCrops[i].cropName;
            thisSlot.GetComponent<Button>().interactable = true;

            int temp = i;
            thisSlot.GetComponent<Button>().onClick.AddListener(delegate { chooseSeed(availibleCrops[temp].cropName); });
        }
    }

    // Button to hide seed menu
    public void hideSeedMenu()
    {
        selectedPlot = null;

        //hides and resets the seedMenu for next time
        for (int i = 0; i < availibleCrops.Count; i++)
        {
            GameObject thisSlot = GameObject.Find("Slot" + i);
            thisSlot.transform.Find("Image").GetComponent<Image>().enabled = false;
            thisSlot.transform.Find("Text (TMP)").GetComponent<TextMeshProUGUI>().enabled = false;
            thisSlot.transform.Find("Crop Name").GetComponent<TextMeshProUGUI>().enabled = false;
            thisSlot.GetComponent<Button>().interactable = false;
            thisSlot.GetComponent<Button>().onClick.RemoveAllListeners();
        }
        plantPicker.SetActive(false);
    }

    // Button to choose seed
    public void chooseSeed(string cName)
    {
        selectedPlot.plantCrop(cName);

        // Update the user and database
        User mainUser = MainScreenManager.instance.user;
        mainUser.userPlots = new Plots(availiblePlots);
        DatabaseManager.instance.UpdateUserValueJson(mainUser.userID, "userPlots", JsonUtility.ToJson(mainUser.userPlots));

        hideSeedMenu();
    }

    // Button to show growing status
    public void showGrowingStatus()
    {
        plantStatus.SetActive(true);
        plantStatus.transform.Find("Crop Name").GetComponent<TextMeshProUGUI>().text = selectedPlot.currentCrop.cropName;
        plantStatus.transform.Find("Crop Steps").GetComponent<TextMeshProUGUI>().text = selectedPlot.stepsTracked + " / " + selectedPlot.currentCrop.stepsToGrow;
        plantStatus.transform.Find("Profile").Find("Image").GetComponent<Image>().sprite = cropSprites[selectedPlot.currentCrop.cropHarvested];
    }

    // Button to hide growing status
    public void hideGrowingStatus()
    {
        selectedPlot = null;
        plantStatus.SetActive(false);
    }

    // Button to choose to uproot crop
    public void chooseUproot()
    {
        selectedPlot.uprootCrop();

        // Update the user and database
        User mainUser = MainScreenManager.instance.user;
        mainUser.userPlots = new Plots(availiblePlots);
        DatabaseManager.instance.UpdateUserValueJson(mainUser.userID, "userPlots", JsonUtility.ToJson(mainUser.userPlots));

        hideGrowingStatus();
    }

    // Button to show harvest menu
    public void showHarvestMenu()
    {
        plantConfirmHarvest.SetActive(true);
        plantConfirmHarvest.transform.Find("Crop Name").GetComponent<TextMeshProUGUI>().text = selectedPlot.currentCrop.cropName;
        plantConfirmHarvest.transform.Find("Profile").Find("Image").GetComponent<Image>().sprite = cropSprites[selectedPlot.currentCrop.cropHarvested];
    }

    // Button to hide harvest menu
    public void hideHarvestMenu()
    {
        selectedPlot = null;
        plantConfirmHarvest.SetActive(false);
    }

    // Button to choose to harvest crop
    public void chooseHarvest()
    {
        selectedPlot.harvestCrop();

        // Update the user and database
        User mainUser = MainScreenManager.instance.user;
        mainUser.userPlots = new Plots(availiblePlots);
        DatabaseManager.instance.UpdateUserValueJson(mainUser.userID, "userPlots", JsonUtility.ToJson(mainUser.userPlots));

        hideHarvestMenu();
    }
}

/* ~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~ */

[System.Serializable]
public class Crops
{
    public Crop[] crops;

    public Crops(List<Crop> cropList)
    {
        crops = cropList.ToArray();
    }

    public List<Crop> GetCropList()
    {
        if (crops != null && crops.Length > 0)
            return new List<Crop>(crops);

        return new List<Crop>();
    }
}

[System.Serializable]
public class Crop
{
    public string cropName;
    public int unlockLevel;

    public int cropStage1;
    public int cropStage2;
    public int cropReadyToHarvest;
    public int cropHarvested;

    public int stepsToGrow;

    public int seedPrice;
    public int harvestReward;
}

/* ~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~ */

[System.Serializable]
public class Plots
{
    public PlotManager[] plots;

    public Plots(List<PlotManager> plotList)
    {
        plots = plotList.ToArray();
    }

    public List<PlotManager> GetPlotList()
    {
        if (plots != null && plots.Length > 0)
            return new List<PlotManager>(plots);

        return new List<PlotManager>();
    }
}

[System.Serializable]
public class PlotManager
{
    // Public fields
    public Crop currentCrop;
    public string plotID;
    public string status;
    public int stepsTracked;


    // Constructor
    public PlotManager(string plotID)
    {
        this.plotID = plotID;

        ActivateButton();

        // New plot manager fields
        status = "empty";
        currentCrop = null;
        stepsTracked = 0;
    }

    public void ActivateButton()
    {
        GameObject plot = GetPlot();

        plot.GetComponent<Button>().interactable = true;
        plot.GetComponent<Button>().onClick.AddListener(manageCrop);
    }

    public GameManager GetGameManager()
    {
        return GameObject.FindGameObjectWithTag("GMtag").GetComponent<GameManager>();
    }

    public FarmSystem GetFarmSystem()
    {
        return GameObject.Find("FarmSystem").GetComponent<FarmSystem>();
    }

    public CurrencySystem GetCurrencySystem()
    {
        return GameObject.Find("CurrencySystem").GetComponent<CurrencySystem>();
    }

    public GameObject GetPlot()
    {
        return GameObject.Find("Plot " + plotID);
    }

    public GameObject GetAttribute()
    {
        return GameObject.Find("Attribute " + plotID);
    }

    // Function on button press of a plot manager which will pull different actions depending on status
    public void manageCrop()
    {
        FarmSystem fs = GetFarmSystem();

        fs.selectedPlot = this;
        if (status == "empty")
            fs.showSeedMenu();
        else if (status == "growing")
            fs.showGrowingStatus();
        else if (status == "harvestable")
            fs.showHarvestMenu();
    }

    // Plant crop handler
    public void plantCrop(string cName)
    {
        FarmSystem fs = GetFarmSystem();
        GameManager gm = GetGameManager();
                
        foreach (Crop crop in fs.cropsInJson.crops)
        {
            if (crop.cropName == cName)
            {
                User mainUser = MainScreenManager.instance.user;
                if (mainUser.money >= crop.seedPrice)
                {
                    gm.getGold(0 - crop.seedPrice);
                    status = "growing";
                    currentCrop = crop;
                    return;
                }
                else
                {
                    Debug.LogError("Not Enough Gold");
                }
            }
        }
    }

    // Harvest crop handler
    public void harvestCrop()
    {
        GameObject attribute = GetAttribute();

        attribute.GetComponent<Image>().enabled = false;
        
        // Update the user's inventory
        User mainUser = MainScreenManager.instance.user;
        mainUser.inventory.AddCrop(currentCrop.cropName, 1);
        DatabaseManager.instance.UpdateUserValueJson(mainUser.userID, "inventory", JsonUtility.ToJson(mainUser.inventory));

        // Reset plot
        status = "empty";
        currentCrop = null;
        stepsTracked = 0;
    }

    // Uproot crop handler
    public void uprootCrop()
    {
        GameObject attribute = GetAttribute();

        attribute.GetComponent<Image>().enabled = false;
        status = "empty";
        currentCrop = null;
        stepsTracked = 0;
    }

    /* ~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~ */
}
