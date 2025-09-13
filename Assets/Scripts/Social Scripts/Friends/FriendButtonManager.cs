using TMPro;
using UnityEngine;

public class FriendButtonManager : MonoBehaviour
{
    public void AddFriend()
    {
        string mainUserID = MainScreenManager.instance.user.userID;
        string userID = gameObject.transform.GetChild(2).GetComponent<TMP_Text>().text;

        MainScreenManager.instance.user.AddFriend(userID);
        DatabaseManager.instance.AddUserFriend(mainUserID, userID);
        DatabaseManager.instance.AddUserFriend(userID, mainUserID);

        Destroy(gameObject);
    }

    public void RemoveFriend()
    {
        string mainUserID = MainScreenManager.instance.user.userID;
        string userID = gameObject.transform.GetChild(2).GetComponent<TMP_Text>().text;

        MainScreenManager.instance.user.RemoveFriend(userID);
        DatabaseManager.instance.RemoveUserFriend(mainUserID, userID);
        DatabaseManager.instance.RemoveUserFriend(userID, mainUserID);

        Destroy(gameObject);
    }
}
