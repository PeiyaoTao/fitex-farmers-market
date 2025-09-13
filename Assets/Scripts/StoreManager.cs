using UnityEngine.UI;
using TMPro;
using UnityEngine;

public class StoreManager : MonoBehaviour
{
    public void ShowStore()
    {
        User mainUser = MainScreenManager.instance.user;
        Debug.Log($"User hasChicken: {mainUser.hasChicken}");

        if (mainUser.hasChicken)
        {
            GameObject chickenBuy = GameObject.Find("Buy Chicken");
            chickenBuy.transform.Find("Image").GetComponent<Image>().enabled = false;
            chickenBuy.transform.Find("Text (TMP)").GetComponent<TextMeshProUGUI>().enabled = false;
            chickenBuy.transform.Find("Name").GetComponent<TextMeshProUGUI>().enabled = false;
            chickenBuy.GetComponent<Button>().interactable = false;

            GameObject chicken = GameObject.Find("Chicken");
            chicken.transform.Find("Image").GetComponent<Image>().enabled = true;
            chicken.transform.Find("Name").GetComponent<TextMeshProUGUI>().enabled = true;
            chicken.GetComponent<Button>().interactable = true;
        }

        if (mainUser.hasPig)
        {
            GameObject pigBuy = GameObject.Find("Buy Pig");
            pigBuy.transform.Find("Image").GetComponent<Image>().enabled = false;
            pigBuy.transform.Find("Text (TMP)").GetComponent<TextMeshProUGUI>().enabled = false;
            pigBuy.transform.Find("Name").GetComponent<TextMeshProUGUI>().enabled = false;
            pigBuy.GetComponent<Button>().interactable = false;

            GameObject pig = GameObject.Find("Pig");
            pig.transform.Find("Image").GetComponent<Image>().enabled = true;
            pig.transform.Find("Name").GetComponent<TextMeshProUGUI>().enabled = true;
            pig.GetComponent<Button>().interactable = true;
        }

        if (mainUser.hasCow)
        {
            GameObject cowBuy = GameObject.Find("Buy Cow");
            cowBuy.transform.Find("Image").GetComponent<Image>().enabled = false;
            cowBuy.transform.Find("Text (TMP)").GetComponent<TextMeshProUGUI>().enabled = false;
            cowBuy.transform.Find("Name").GetComponent<TextMeshProUGUI>().enabled = false;
            cowBuy.GetComponent<Button>().interactable = false;

            GameObject cow = GameObject.Find("Cow");
            cow.transform.Find("Image").GetComponent<Image>().enabled = true;
            cow.transform.Find("Name").GetComponent<TextMeshProUGUI>().enabled = true;
            cow.GetComponent<Button>().interactable = true;
        }

        if (mainUser.hasHorse)
        {
            GameObject horseBuy = GameObject.Find("Buy Horse");
            horseBuy.transform.Find("Image").GetComponent<Image>().enabled = false;
            horseBuy.transform.Find("Text (TMP)").GetComponent<TextMeshProUGUI>().enabled = false;
            horseBuy.transform.Find("Name").GetComponent<TextMeshProUGUI>().enabled = false;
            horseBuy.GetComponent<Button>().interactable = false;

            GameObject horse = GameObject.Find("Horse");
            horse.transform.Find("Image").GetComponent<Image>().enabled = true;
            horse.transform.Find("Name").GetComponent<TextMeshProUGUI>().enabled = true;
            horse.GetComponent<Button>().interactable = true;
        }
    }

    public void BuyChicken()
    {
        User mainUser = MainScreenManager.instance.user;
        GameObject chickenBuy = GameObject.Find("Buy Chicken");
        GameObject chicken = GameObject.Find("Chicken");

        GameManager gm = GetGameManager();

        if (mainUser.money >= 1000)
        {
            gm.getGold(0 - 1000);
            chickenBuy.transform.Find("Image").GetComponent<Image>().enabled = false;
            chickenBuy.transform.Find("Text (TMP)").GetComponent<TextMeshProUGUI>().enabled = false;
            chickenBuy.transform.Find("Name").GetComponent<TextMeshProUGUI>().enabled = false;
            chickenBuy.GetComponent<Button>().interactable = false;

            chicken.transform.Find("Image").GetComponent<Image>().enabled = true;
            chicken.transform.Find("Name").GetComponent<TextMeshProUGUI>().enabled = true;
            chicken.GetComponent<Button>().interactable = true;

            mainUser.hasChicken = true;
            DatabaseManager.instance.UpdateUserValue(mainUser.userID, "hasChicken", mainUser.hasChicken);
        }
        else
        {
            Debug.LogError("Not Enough Gold");
        }
    }

    public void BuyPig()
    {
        User mainUser = MainScreenManager.instance.user;
        GameObject pigBuy = GameObject.Find("Buy Pig");
        GameObject pig = GameObject.Find("Pig");

        GameManager gm = GetGameManager();

        if (mainUser.money >= 2500)
        {
            gm.getGold(0 - 2500);
            pigBuy.transform.Find("Image").GetComponent<Image>().enabled = false;
            pigBuy.transform.Find("Text (TMP)").GetComponent<TextMeshProUGUI>().enabled = false;
            pigBuy.transform.Find("Name").GetComponent<TextMeshProUGUI>().enabled = false;
            pigBuy.GetComponent<Button>().interactable = false;

            pig.transform.Find("Image").GetComponent<Image>().enabled = true;
            pig.transform.Find("Name").GetComponent<TextMeshProUGUI>().enabled = true;
            pig.GetComponent<Button>().interactable = true;

            mainUser.hasPig = true;
            DatabaseManager.instance.UpdateUserValue(mainUser.userID, "hasPig", mainUser.hasPig);
        }
        else
        {
            Debug.LogError("Not Enough Gold");
        }
    }

    public void BuyCow()
    {
        User mainUser = MainScreenManager.instance.user;
        GameObject cowBuy = GameObject.Find("Buy Cow");
        GameObject cow = GameObject.Find("Cow");

        GameManager gm = GetGameManager();

        if (mainUser.money >= 5000)
        {
            gm.getGold(0 - 5000);
            cowBuy.transform.Find("Image").GetComponent<Image>().enabled = false;
            cowBuy.transform.Find("Text (TMP)").GetComponent<TextMeshProUGUI>().enabled = false;
            cowBuy.transform.Find("Name").GetComponent<TextMeshProUGUI>().enabled = false;
            cowBuy.GetComponent<Button>().interactable = false;

            cow.transform.Find("Image").GetComponent<Image>().enabled = true;
            cow.transform.Find("Name").GetComponent<TextMeshProUGUI>().enabled = true;
            cow.GetComponent<Button>().interactable = true;

            mainUser.hasCow = true;
            DatabaseManager.instance.UpdateUserValue(mainUser.userID, "hasCow", mainUser.hasCow);
        }
        else
        {
            Debug.LogError("Not Enough Gold");
        }
    }

    public void BuyHorse()
    {
        User mainUser = MainScreenManager.instance.user;
        GameObject horseBuy = GameObject.Find("Buy Horse");
        GameObject horse = GameObject.Find("Horse");

        GameManager gm = GetGameManager();

        if (mainUser.money >= 10000)
        {
            gm.getGold(0 - 10000);
            horseBuy.transform.Find("Image").GetComponent<Image>().enabled = false;
            horseBuy.transform.Find("Text (TMP)").GetComponent<TextMeshProUGUI>().enabled = false;
            horseBuy.transform.Find("Name").GetComponent<TextMeshProUGUI>().enabled = false;
            horseBuy.GetComponent<Button>().interactable = false;

            horse.transform.Find("Image").GetComponent<Image>().enabled = true;
            horse.transform.Find("Name").GetComponent<TextMeshProUGUI>().enabled = true;
            horse.GetComponent<Button>().interactable = true;

            mainUser.hasHorse = true;
            DatabaseManager.instance.UpdateUserValue(mainUser.userID, "hasHorse", mainUser.hasHorse);
        }
        else
        {
            Debug.LogError("Not Enough Gold");
        }
    }

    public GameManager GetGameManager()
    {
        return GameObject.FindGameObjectWithTag("GMtag").GetComponent<GameManager>();
    }
}
