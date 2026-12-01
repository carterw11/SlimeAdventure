using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class XPDisplay : MonoBehaviour
{
    private TextMeshProUGUI textDisplay;

    void Start() {
        textDisplay = GetComponent<TextMeshProUGUI>();
    }

    void Update()
    {
        textDisplay.text = "XP: " + GameStatMgr.xp + "/100";
    }
}
