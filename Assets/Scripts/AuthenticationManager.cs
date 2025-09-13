using System.Collections;
using UnityEngine;
using TMPro;
using Firebase;
using Firebase.Auth;
using System.IO;


// Handle user authentication from Firebase
public class AuthenticationManager : MonoBehaviour
{
    // Static class instance
    public static AuthenticationManager instance;

    // Firebase Variables
    [Header("Firebase")]
    public FirebaseUser FireUser;

    // Login Variables
    [Header("Login")]
    public TMP_InputField emailLoginField;
    public TMP_InputField passwordLoginField;

    // Register Variables
    [Header("Register")]
    public TMP_InputField usernameRegisterField;
    public TMP_InputField emailRegisterField;
    public TMP_InputField passwordRegisterField;
    public TMP_InputField passwordRegisterVerifyField;

    // Private fields
    private string USER_ID_FILE_PATH;


    // Awake
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            USER_ID_FILE_PATH = Path.Join(Application.persistentDataPath, "user.conf");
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
        StartCoroutine(TryLoginWithCredentials());
    }

    // Check if login credentials exist; if so, check if they are valid
    private IEnumerator TryLoginWithCredentials()
    {
        // Ensure file exists
        if (File.Exists(USER_ID_FILE_PATH))
        {
            // Ensure the file is not empty
            string userID = File.ReadAllText(USER_ID_FILE_PATH);
            if (userID != null && userID != "")
            {
                // Wait for all of the managers to finish loading
                while (FitApiManager.instance == null || DatabaseManager.instance == null || FirebaseManager.instance == null || UIManager.instance == null || MainScreenManager.instance == null)
                    yield return new WaitForSeconds(1f);

                // Get the user
                yield return StartCoroutine(DatabaseManager.instance.GetUserByID(userID, user =>
                {
                    if (user != null)
                    {
                        // Deep copy
                        Debug.Log($"User imported:\n{user}");
                        UIManager.instance.MainScreen();
                        MainScreenManager.instance.SetUser(user.DeepCopy());
                    }
                }));
            }
        }

        if (!UIManager.instance.mainScreenActivated)
        {
            Debug.Log("No User Data Imported");
            UIManager.instance.LoginScreen();
        }
    }

    // Delete user ID file
    public void DeleteUserFile()
    {
        if (File.Exists(USER_ID_FILE_PATH))
            File.Delete(USER_ID_FILE_PATH);
    }

    // Login button
    public void LoginButton()
    {
        StartCoroutine(Login(emailLoginField.text, passwordLoginField.text));
    }

    // Register button
    public void RegisterButton()
    {
        StartCoroutine(Register(emailRegisterField.text, passwordRegisterField.text, usernameRegisterField.text));
    }

    // Firebase login functionality logic
    private IEnumerator Login(string _email, string _password)
    {
        // Call the Firebase auth sign-in function, passing the email and password args
        var LoginTask = FirebaseManager.instance.auth.SignInWithEmailAndPasswordAsync(_email, _password);

        // Wait until the task completes
        yield return new WaitUntil(predicate: () => LoginTask.IsCompleted);

        if (LoginTask.Exception != null)
        {
            // Handle any errors
            Debug.LogWarning($"Failed to login task with {LoginTask.Exception}");
            FirebaseException firebaseEx = LoginTask.Exception.GetBaseException() as FirebaseException;
            AuthError errorCode = (AuthError) firebaseEx.ErrorCode;

            string message = "Login Failed";
            switch(errorCode)
            {
                case AuthError.MissingEmail:
                    message = "Missing Email";
                    break;
                case AuthError.InvalidEmail:
                    message = "Invalid Email";
                    break;
                case AuthError.MissingPassword:
                    message = "Missing Password";
                    break;
                case AuthError.WrongPassword:
                    message = "Wrong Password";
                    break;
                case AuthError.UserNotFound:
                    message = "Account Does Not Exist";
                    break;
            }
            UIManager.instance.OpenPopUp(message);
        }
        else
        {
            // User is now logged in with Firebase Auth
            UIManager.instance.LoadingScreen();
            FireUser = LoginTask.Result;

            if (FireUser != null)
            {
                // Make sure the user's OAuth2 tokens are valid
                yield return StartCoroutine(FitApiManager.instance.GetDailyStepCount(FireUser.UserId, steps => {
                    
                    // If invalid steps returned, try to re-login with OAuth
                    if (steps == -1)
                        StartCoroutine(FitApiManager.instance.GenerateAccessToken(FireUser.UserId));
                }));

                yield return StartCoroutine(DatabaseManager.instance.GetUserByID(FireUser.UserId, user =>
                {
                    if (user != null)
                    {
                        // Deep copy
                        MainScreenManager.instance.SetUser(user.DeepCopy());

                        // Write userID to file
                        File.WriteAllText(USER_ID_FILE_PATH, user.userID);

                        // Update UIs
                        UIManager.instance.MainScreen();
                    }
                    else
                    {
                        UIManager.instance.LoginScreen();
                        UIManager.instance.OpenPopUp("Failed to Login; Please try again.");
                    }
                }));
            }
            else
            {
                UIManager.instance.LoginScreen();
                UIManager.instance.OpenPopUp("Failed to Login; Please try again.");
            }
        }
    }

    // Firebase register functionality logic
    private IEnumerator Register(string _email, string _password, string _username)
    {
        // Validate inputs
        if (_username == null || _username == "")
        {
            UIManager.instance.OpenPopUp("Missing Username");
        }
        else if (passwordRegisterField.text != passwordRegisterVerifyField.text)
        {
            UIManager.instance.OpenPopUp("Password Does Not Match");
        }
        else
        {
            // Call the Firebase auth create user function, passing the email and password args
            var RegisterTask = FirebaseManager.instance.auth.CreateUserWithEmailAndPasswordAsync(_email, _password);

            // Wait until the task completes
            yield return new WaitUntil(predicate: () => RegisterTask.IsCompleted);

            if (RegisterTask.Exception != null)
            {
                // Handle any errors
                Debug.LogWarning($"Failed to register task with {RegisterTask.Exception}");
                FirebaseException firebaseEx = RegisterTask.Exception.GetBaseException() as FirebaseException;
                AuthError errorCode = (AuthError) firebaseEx.ErrorCode;

                string message = "Register Failed";
                switch (errorCode)
                {
                    case AuthError.MissingEmail:
                        message = "Missing Email";
                        break;
                    case AuthError.InvalidEmail:
                        message = "Invalid Email";
                        break;
                    case AuthError.MissingPassword:
                        message = "Missing Password";
                        break;
                    case AuthError.WeakPassword:
                        message = "Weak Password";
                        break;
                    case AuthError.EmailAlreadyInUse:
                        message = "Email Already In Use";
                        break;
                }
                UIManager.instance.OpenPopUp(message);
            }
            else
            {
                // User is now registered with Firebase Auth
                FireUser = RegisterTask.Result;

                if (FireUser != null)
                {
                    // Create a user profile and set the username
                    UserProfile profile = new UserProfile {  DisplayName = _username };

                    // Call the Firebase Auth update user profile function passing the profile with the username
                    var ProfileTask = FireUser.UpdateUserProfileAsync(profile);

                    // Wait until the task completes
                    yield return new WaitUntil(predicate: () => ProfileTask.IsCompleted);

                    if (ProfileTask.Exception != null)
                    {
                        // Handle any errors
                        Debug.LogWarning($"Failed to profile task with {ProfileTask.Exception}");
                        UIManager.instance.OpenPopUp("Username Set Failed");
                    }
                    else
                    {
                        // Add the new user to the Firebase Realtime Database
                        DatabaseManager.instance.CreateNewUser(FireUser.UserId, FireUser.DisplayName, FireUser.Email);

                        // Register the user with Google OAuth2
                        StartCoroutine(FitApiManager.instance.GenerateAccessToken(FireUser.UserId));

                        // Username is now set; now return to the login screen
                        UIManager.instance.OpenPopUp("Success! Please Log In");
                        UIManager.instance.LoginScreen();
                    }
                }
            }
        }
    }
}
