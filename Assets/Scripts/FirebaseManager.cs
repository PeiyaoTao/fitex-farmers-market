using Firebase;
using Firebase.Database;
using Firebase.Auth;
using UnityEngine;

public class FirebaseManager : MonoBehaviour
{
    // Static class instance
    public static FirebaseManager instance;

    // Firebase Variables
    [Header("Firebase")]
    public DependencyStatus dependencyStatus;
    public FirebaseAuth auth;
    public FirebaseApp app;
    public DatabaseReference dbReference;


    // Called first
    private void Awake()
    {
        if (instance == null)
        {
            // Ensure Firebase is Working
            FirebaseApp.CheckAndFixDependenciesAsync().ContinueWith(task =>
            {
                dependencyStatus = task.Result;
                if (dependencyStatus == DependencyStatus.Available)
                {
                    // If all goes well, initialize firebase
                    auth = FirebaseAuth.DefaultInstance;
                    app = FirebaseApp.DefaultInstance;
                    dbReference = FirebaseDatabase.DefaultInstance.RootReference;
                    instance = this;

                    Debug.Log("Firebase Manager Successfully Started");
                }
                else
                {
                    Debug.LogError($"Could not resolve all Firebase dependencies: {dependencyStatus}");
                    Application.Quit();
                }
            });
        }
        else
        {
            Debug.LogWarning("Instance already exists, destroying object");
            Destroy(this);
        }
    }

    // On Destroy
    void OnDestroy()
    {
        instance = null;
        auth = null;
        app = null;
        dbReference = null;
    }
}
