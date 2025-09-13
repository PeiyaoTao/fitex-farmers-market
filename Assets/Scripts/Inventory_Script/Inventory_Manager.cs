using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Inventory_Manager : MonoBehaviour
{
    public void ShowInventory()
    {
        int i = 0;

        // loading in each item from storage
        User mainUser = MainScreenManager.instance.user;
        Dictionary<string, int> mainUserInventory = mainUser.inventory.ToDictionary();

        foreach (KeyValuePair<string, int> item in mainUserInventory)
        {
            GameObject thisSlot = GameObject.Find("Slot" + i);
            
            thisSlot.transform.Find("Image").GetComponent<Image>().enabled = true;
            thisSlot.transform.Find("Image").GetComponent<Image>().sprite = FarmSystem.instance.GetCropGrownSprite(item.Key);
            thisSlot.transform.Find("Text (TMP)").GetComponent<TextMeshProUGUI>().enabled = true;
            thisSlot.transform.Find("Text (TMP)").GetComponent<TextMeshProUGUI>().text = item.Value.ToString();
            thisSlot.transform.Find("Crop Name").GetComponent<TextMeshProUGUI>().enabled = true;
            thisSlot.transform.Find("Crop Name").GetComponent<TextMeshProUGUI>().text = item.Key;

            i++;
        }
    }

    public void HideInventory()
    {
        int i = 0;

        //reset for next time
        User mainUser = MainScreenManager.instance.user;
        Dictionary<string, int> mainUserInventory = mainUser.inventory.ToDictionary();

        foreach (KeyValuePair<string, int> item in mainUserInventory)
        {
            GameObject thisSlot = GameObject.Find("Slot" + i);

            thisSlot.transform.Find("Image").GetComponent<Image>().enabled = false;
            thisSlot.transform.Find("Text (TMP)").GetComponent<TextMeshProUGUI>().enabled = false;
            thisSlot.transform.Find("Crop Name").GetComponent<TextMeshProUGUI>().enabled = false;

            i++;
        }
    }
}
