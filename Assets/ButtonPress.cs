using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ButtonPress : MonoBehaviour
{
    GameManager gm;

    private void Start() {
        gm = GameObject.FindGameObjectWithTag("GMtag").GetComponent<GameManager>();
    }

    public void OnButtonClick() {
        Debug.Log("button pressed");
        gm.getGold(50);
    }
}
