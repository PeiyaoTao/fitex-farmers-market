using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Settings_UI : MonoBehaviour
{
    public GameObject settingsPannel;
    // Start is called before the first frame update
    void Start()
    {
        settingsPannel.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ToggleSettings(){
        if(!settingsPannel.activeSelf){
            settingsPannel.SetActive(true);
            }  
        else
        {
          settingsPannel.SetActive(false);   
        }      
    }
}
