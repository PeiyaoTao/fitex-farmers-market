using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Friends_UI : MonoBehaviour
{

    public GameObject friendPannel;

    // Start is called before the first frame update
    void Start()
    {
        friendPannel.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ToggleFriends(){
        if(!friendPannel.activeSelf){
            friendPannel.SetActive(true);
            }  
        else
        {
          friendPannel.SetActive(false);   
        }      
    }
}
