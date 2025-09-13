using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SceneManager : MonoBehaviour
{
    GameManager gm;
    //FarmSystem fs;

    private void Start() {
        gm = GameObject.FindGameObjectWithTag("GMtag").GetComponent<GameManager>();
        //fs = GameObject.Find("FarmSystem").GetComponent<FarmSystem>();
    }

    public void AddGoldTester() {
        Debug.Log("gold button pressed");
        gm.getGold(50);
    }

    public void AddExpTester() {
        Debug.Log("exp button pressed");
        gm.getEXP(15);
    }

    public void AddSteps() {
        Debug.Log("step button pressed");
        gm.addSteps(400);
    }
}
