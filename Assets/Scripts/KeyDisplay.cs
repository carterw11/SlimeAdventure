using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class KeyDisplay : MonoBehaviour
{
    private TextMeshProUGUI textDisplay;

    void Start() {
        textDisplay = GetComponent<TextMeshProUGUI>();
    }

    void Update()
    {
        textDisplay.text = "";
        if(GameStatMgr.keys >= 0) {
            textDisplay.text = "Keys: " + GameStatMgr.keys + "/3";
        }
    }
}
