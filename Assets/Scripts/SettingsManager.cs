using TMPro;
using UnityEngine;

public class SettingsManager : MonoBehaviour
{
    // Log out the user
    public void LogOut()
    {
        // Update main screen
        MainScreenManager.instance.SetUser(null);

        // Delete user ID file
        AuthenticationManager.instance.DeleteUserFile();

        // Go back to the login screen
        UIManager.instance.LoginScreen();
    }
}
