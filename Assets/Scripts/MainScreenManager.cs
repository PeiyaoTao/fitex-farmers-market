using System;
using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MainScreenManager : MonoBehaviour
{
    // Static Class Instance
    public static MainScreenManager instance;

    // Public Fields
    [Header("Main Menu")]
    public TMP_Text dateText;
    public TMP_Text stepCountText;
    public Slider stepProgressBar;
    public TMP_Text progressBarGoal;

    [Header("Settings")]
    public TMP_Text settingsUsername;
    public TMP_Text settingsUserID;
    public TMP_Text totalSteps;
    public TMP_InputField stepGoalInput;
    public TMP_Text groupName;
    public TMP_Text groupID;

    public User user;

    public GameObject tutorialUI;

    public string removeFriendID;

    public bool userSet;

    // Private Fields
    private float timeElapsed;
    private float delay;


    // Awake called first
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Debug.Log("Instance already exists, destroying object");
            Destroy(this);
        }
    }

    // Start
    private void Start()
    {
        // Initialize fields
        user = null;
        removeFriendID = null;
        timeElapsed = 0f;
        delay = 5f;

        stepCountText.text = "0";
        stepProgressBar.value = 0f;
        progressBarGoal.text = "10,000";
        dateText.text = DateTime.Now.ToString("dddd, MMMM dd");
    }

    public void ActivateTutorial()
    {
        tutorialUI.SetActive(true);
    }

    // Set this class's user
    public void SetUser(User newUser)
    {
        user = newUser;
        if (user == null)
        {
            settingsUsername.text = "";
            settingsUserID.text = "";
            stepCountText.text = "-1";
        }
        else
        {
            UpdateSettings();

            stepCountText.text = $"{user.dailyStepTotal:n0}";
            stepProgressBar.value = (float) user.dailyStepTotal / user.stepGoal;
            progressBarGoal.text = $"{user.stepGoal:n0}";

            if (user.totalSteps == 0)
                ActivateTutorial();
        }
        userSet = true;
    }

    public void UpdateSettings()
    {
        if (user == null)
            return;

        settingsUsername.text = user.username;
        settingsUserID.text = user.userID;
        totalSteps.text = $"{user.totalSteps:n0}";
        stepGoalInput.text = user.stepGoal.ToString();

        if (user.groupName != null && user.groupName != "")
            groupName.text = user.groupName;
        else
            groupName.text = "No Group";

        if (user.groupID != null && user.groupID != "")
            groupID.text = user.groupID;
        else
            groupID.text = "";
    }

    public void UpdateStepCount()
    {
        if (user == null)
            return;

        int stepGoal = int.Parse(stepGoalInput.text);
        if (stepGoal <= 0)
            return;

        user.stepGoal = stepGoal;
        DatabaseManager.instance.UpdateUserValue(user.userID, "stepGoal", user.stepGoal);

        stepProgressBar.value = (float) user.dailyStepTotal / stepGoal;
        progressBarGoal.text = $"{stepGoal:n0}";
    }

    // Update is called once per frame
    void Update()
    {
        if (user != null && user.userID != null && userSet)
        {
            timeElapsed += Time.deltaTime;
            if (timeElapsed >= delay)
            {
                // Reset values if it's a new day
                long dayStartTimeMillis = new DateTimeOffset(DateTime.Today).ToUnixTimeMilliseconds();
                if (dayStartTimeMillis > user.dayStartTimestamp)
                {
                    // Update user values
                    user.dayStartTimestamp = dayStartTimeMillis;
                    user.dailyStepTotal = 0;

                    // Update UI
                    stepCountText.text = "0";
                    stepProgressBar.value = 0f;
                    dateText.text = DateTime.Now.ToString("dddd, MMMM dd", new CultureInfo("en-US"));

                    // Update database values
                    DatabaseManager.instance.UpdateUserValue(user.userID, "dayStartTimestamp", user.dayStartTimestamp);
                    DatabaseManager.instance.UpdateUserValue(user.userID, "dailyStepTotal", user.dailyStepTotal);
                }

                // Reset values if it's a new week
                long weekStartTimeMilis = new DateTimeOffset(DateTime.Today.AddDays(-(int)DateTime.Today.DayOfWeek)).ToUnixTimeMilliseconds();
                if (weekStartTimeMilis > user.weekStartTimestamp)
                {
                    // Update user values
                    user.weekStartTimestamp = weekStartTimeMilis;

                    // Update database values
                    DatabaseManager.instance.UpdateUserValue(user.userID, "weekStartTimestamp", user.weekStartTimestamp);
                }

                // Update step count
                StartCoroutine(FitApiManager.instance.GetDailyStepCount(user.userID, steps =>
                {
                    int stepDelta = steps - user.dailyStepTotal;
                    if (stepDelta > 0)
                    {
                        // Update user values
                        user.dailyStepTotal = steps;
                        user.totalSteps += stepDelta;

                        // Update database values
                        DatabaseManager.instance.UpdateUserValue(user.userID, "dailyStepTotal", user.dailyStepTotal);
                        DatabaseManager.instance.UpdateUserValue(user.userID, "totalSteps", user.totalSteps);

                        // Update UI
                        stepCountText.text = $"{steps:n0}";
                        stepProgressBar.value = (float) steps / user.stepGoal;

                        // Update plant steps
                        EventManager.Instance.QueueEvent(new AddStepsGameEvent(stepDelta));
                    }

                    Debug.Log($"Update: {user.dailyStepTotal} daily steps, {stepDelta} delta");
                }));

                timeElapsed = 0f;
            }
        }
    }
}
