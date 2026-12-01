using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class GoldDisplay : MonoBehaviour
{
    private TextMeshProUGUI textDisplay;

    void Start() {
        textDisplay = GetComponent<TextMeshProUGUI>();
    }

    void Update()
    {
        textDisplay.text = "Gold: " + GameStatMgr.gold;
    }
}
