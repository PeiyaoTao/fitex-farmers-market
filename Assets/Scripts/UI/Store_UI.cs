using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Store_UI : MonoBehaviour
{
    public GameObject storePannel;

    // Start is called before the first frame

    void Start()
    {
        storePannel.SetActive(false);
    }
   
    // Update is called once per frame
    void Update()
    {
        
    }

    public void ToggleInventory(){
        if(!storePannel.activeSelf){
            storePannel.SetActive(true);
            }  
        else
        {
          storePannel.SetActive(false);   
        }      
    }

    
}
