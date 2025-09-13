using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Challenges_UI : MonoBehaviour
{
    public GameObject challengePannel;
    // Start is called before the first frame update
    void Start()
    {
        challengePannel.SetActive(true);
    }

    public void ToggleStore(){
        if(!challengePannel.activeSelf){
            challengePannel.SetActive(true);
            }  
        else
        {
          challengePannel.SetActive(false);   
        }      
    }
}
