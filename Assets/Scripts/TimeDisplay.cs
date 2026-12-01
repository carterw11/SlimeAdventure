using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class TimeDisplay : MonoBehaviour
{
    private TextMeshProUGUI textDisplay;

    void Start() {
        textDisplay = GetComponent<TextMeshProUGUI>();
    }

    void Update()
    {
        textDisplay.text = "Time: " + Mathf.Floor(Timer.timeElapsed);
    }
}
