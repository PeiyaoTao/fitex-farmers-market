using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Inventory_UI : MonoBehaviour
{
    public GameObject inventoryPannel;

    // Start is called before the first frame

    void Start()
    {
        inventoryPannel.SetActive(false);
    }
   
    // Update is called once per frame
    void Update()
    {
        
    }

    public void ToggleInventory(){
        if(!inventoryPannel.activeSelf){
            inventoryPannel.SetActive(true);
            }  
        else
        {
          inventoryPannel.SetActive(false);   
        }      
    }

    
}
