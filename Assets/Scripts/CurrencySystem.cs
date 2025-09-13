using System.Collections;
using UnityEngine;
using TMPro;

public class CurrencySystem : MonoBehaviour
{
    public TMP_Text moneyText;

    private static bool initialized;


    // Start
    private void Start()
    {
        if (!initialized)
            StartCoroutine(Initialize());
    }

    // Initialize
    IEnumerator Initialize()
    {
        // Wait for player to be loaded
        while (FitApiManager.instance == null || DatabaseManager.instance == null || FirebaseManager.instance == null || UIManager.instance == null || MainScreenManager.instance == null || MainScreenManager.instance.user == null)
            yield return new WaitForSeconds(1);

        // Grab user money amount
        User user = MainScreenManager.instance.user;

        // Update UI
        moneyText.text = $"{user.money} G";

        // Event handlers
        EventManager.Instance.AddListener<CurrencyChangeGameEvent>(OnCurrencyChange);
        EventManager.Instance.AddListener<NotEnoughCurrencyGameEvent>(OnNotEnough);

        initialized = true;
    }

    // Currency Change Event Handler
    private void OnCurrencyChange(CurrencyChangeGameEvent info) 
    {
        // Update user 
        User mainUser = MainScreenManager.instance.user;
        mainUser.money += info.amount;
        DatabaseManager.instance.UpdateUserValue(mainUser.userID, "money", mainUser.money);

        // Update UI
        moneyText.text = $"{mainUser.money} G";
        Debug.Log($"Added {info.amount} G");
    }

    // Not Enough Currency Event Handler
    private void OnNotEnough(NotEnoughCurrencyGameEvent info) 
    {
        Debug.Log("You don't have enough");
    }
}
