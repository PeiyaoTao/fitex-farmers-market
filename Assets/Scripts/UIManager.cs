using System;
using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    // Static class instance
    public static UIManager instance;

    // Screen object variables
    [Header("UI Screens")]
    public GameObject loadingUI;
    public GameObject loginUI;
    public GameObject registerUI;
    public GameObject mainUI;
    public GameObject inventoryUI;
    public GameObject orderUI;
    public GameObject groupChallengeUI;
    public GameObject friendUI;
    public GameObject addFriendUI;
    public GameObject storeUI;
    public GameObject settingsUI;

    public GameObject activeUI;

    [Header("Pop-Up")]
    public GameObject popUpCanvas;
    public TMP_Text popUpText;

    public bool mainScreenActivated;

    // Private Fields
    private GameObject[] UIArray;


    // Awake called first
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;

            // Aggregate all UIs into an array
            UIArray = new GameObject[] { loadingUI, loginUI, registerUI, mainUI, inventoryUI, orderUI, groupChallengeUI, friendUI, addFriendUI, storeUI, settingsUI };

            // Only enable the login screen
            mainScreenActivated = false;
            DisableAllUIs();
            activeUI = loadingUI;
            LoadingScreen();
        }
        else
        {
            Debug.Log("Instance already exists, destroying object");
            Destroy(this);
        }
    }

    // Open the pop-up window
    public void OpenPopUp(string message)
    {
        popUpCanvas.SetActive(true);
        popUpText.text = message;
    }

    // Close the pop-up window
    public void ClosePopUp()
    {
        popUpText.text = "";
        popUpCanvas.SetActive(false);
    }

    // Disable all UIs
    public void DisableAllUIs()
    {
        foreach (GameObject UI in UIArray)
            UI.SetActive(false);

        activeUI = null;
    }

    public void LoadingScreen()
    {
        if (activeUI != null)
            activeUI.SetActive(false);

        loadingUI.SetActive(true);
        activeUI = loadingUI;
    }

    public void LoginScreen() 
    {
        if (activeUI != null)
            activeUI.SetActive(false);

        mainUI.SetActive(false);
        mainScreenActivated = false;

        loginUI.SetActive(true);
        activeUI = loginUI;
    }

    public void RegisterScreen() 
    {
        if (activeUI != null)
            activeUI.SetActive(false);

        registerUI.SetActive(true);
        activeUI = registerUI;
    }

    public void MainScreen()
    {
        if (activeUI != null)
            activeUI.SetActive(false);

        mainUI.SetActive(true);
        activeUI = null;
        mainScreenActivated = true;
    }

    public void InventoryScreen()
    {
        if (activeUI != null)
            activeUI.SetActive(false);

        inventoryUI.SetActive(true);
        activeUI = inventoryUI;
    }

    public void OrderScreen()
    {
        if (activeUI != null)
            activeUI.SetActive(false);

        orderUI.SetActive(true);
        activeUI = orderUI;
    }

    public void GroupChallengeScreen()
    {
        if (activeUI != null)
            activeUI.SetActive(false);

        groupChallengeUI.SetActive(true);
        activeUI = groupChallengeUI;

        // User is in a group; figure out whether to show details or finished screen
        User mainUser = MainScreenManager.instance.user;
        if (mainUser.groupID != null && mainUser.groupID != "")
        {
            StartCoroutine(DatabaseManager.instance.GetGroupByID(mainUser.groupID, group =>
            {
                if (group == null)
                {
                    Debug.LogError("Failed to get group; group is null");
                    MainScreen();
                    return;
                }

                // If the challenge is complete or the deadline has passed, show the finish screen
                if (group.isComplete || group.expirationDeadline <= new DateTimeOffset(DateTime.Now).ToUnixTimeMilliseconds())
                    GroupUIManager.instance.ChallengeFinishedScreen();
                else
                    GroupUIManager.instance.ChallengeDetailsScreen();
            }));
        }

        // User does not have a group; list available challenges
        else
            GroupUIManager.instance.ListChallengeScreen();
    }

    public void FriendScreen()
    {
        if (activeUI != null)
            activeUI.SetActive(false);

        friendUI.SetActive(true);
        activeUI = friendUI;
    }

    public void AddFriendScreen()
    {
        if (activeUI != null)
            activeUI.SetActive(false);

        addFriendUI.SetActive(true);
        activeUI = addFriendUI;
    }

    public void StoreScreen()
    {
        if (activeUI != null)
            activeUI.SetActive(false);

        storeUI.SetActive(true);
        activeUI = storeUI;
    }

    public void SettingsScreen()
    {
        if (activeUI != null)
            activeUI.SetActive(false);

        settingsUI.SetActive(true);
        activeUI = settingsUI;
    }
}