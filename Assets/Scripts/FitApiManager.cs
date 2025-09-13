using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;


// Series of classes used for JSON deserialization
[System.Serializable]
public class LoginURLJson
{
    public string authUrl;
}

// Class to communicate with the Google Fit API
public class FitApiManager : MonoBehaviour
{
    // Static Class Instance
    public static FitApiManager instance;

    // URL Constants
    public const string FITEX_SERVER_BASE_URL = "https://fitex-server.vercel.app";


    // Awake called first
    public void Awake()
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

    // Generate a user's access token (DOES NOT RETURN; ONLY STORES IN DATABASE)
    public IEnumerator GenerateAccessToken(string userID)
    {
        // Build the custom URL based on the user's ID
        string customURL = $"{FITEX_SERVER_BASE_URL}/getURL?userID={userID}";

        // Create and send the GET request
        UnityWebRequest request = UnityWebRequest.Get(customURL);
        yield return request.SendWebRequest();

        // Check the status of the GET request
        bool requestFailed = false;
        switch (request.result)
        {
            case UnityWebRequest.Result.ProtocolError:
                Debug.LogError($"Failed to get URL: Protocol Error: {request.error}");
                requestFailed = true;
                break;
            case UnityWebRequest.Result.ConnectionError:
                Debug.LogError($"Failed to get URL: Connection Error: {request.error}");
                requestFailed = true;
                break;
            case UnityWebRequest.Result.DataProcessingError:
                Debug.LogError($"Failed to get URL: Data Processing Error: {request.error}");
                requestFailed = true;
                break;
            case UnityWebRequest.Result.InProgress:
                Debug.LogError("Failed to get URL: In Progress");
                requestFailed = true;
                break;
            case UnityWebRequest.Result.Success:
                Debug.Log("Successfully retrieved URL");
                break;
        }

        // Continue if the GET request was successful
        if (!requestFailed)
        {
            // Open the URL in the default browser and have the user login
            string loginURL = JsonUtility.FromJson<LoginURLJson>(request.downloadHandler.text).authUrl;
            Application.OpenURL(loginURL);
        }
    }

    // Pull the current day's step count
    public IEnumerator GetDailyStepCount(string userID, Action<int> onCallback)
    {
        // Calculate the time stamps
        long startTimeMillis = new DateTimeOffset(DateTime.Today).ToUnixTimeMilliseconds();
        long endTimeMillis = new DateTimeOffset(DateTime.Today.AddDays(1)).ToUnixTimeMilliseconds();

        // Build the custom URL based on the user's ID
        string customURL = $"{FITEX_SERVER_BASE_URL}/steps?userID={userID}&startTimeMillis={startTimeMillis}&endTimeMillis={endTimeMillis}";

        // Create and send the GET request
        UnityWebRequest request = UnityWebRequest.Get(customURL);
        yield return request.SendWebRequest();

        // Check the status of the POST request
        bool requestFailed = false;
        switch (request.result)
        {
            case UnityWebRequest.Result.ProtocolError:
                Debug.LogError($"Failed to get steps: Protocol Error: {request.error}");
                requestFailed = true;
                break;
            case UnityWebRequest.Result.ConnectionError:
                Debug.LogError($"Failed to get steps: Connection Error: {request.error}");
                requestFailed = true;
                break;
            case UnityWebRequest.Result.DataProcessingError:
                Debug.LogError($"Failed to get steps: Data Processing Error: {request.error}");
                requestFailed = true;
                break;
            case UnityWebRequest.Result.InProgress:
                Debug.LogError("Failed to get steps: In Progress");
                requestFailed = true;
                break;
        }

        // Parse response
        int returnValue = -1;
        if (!requestFailed)
        {
            string response = request.downloadHandler.text;
            if (!response.Contains("Failed"))
                returnValue = int.Parse(response);
            else
                Debug.LogError(response);
        }

        // Return value
        onCallback.Invoke(returnValue);
    }
}
