using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class HPDisplay : MonoBehaviour
{
    public PlayerController player;
    private TextMeshProUGUI textDisplay;

    void Start() {
        textDisplay = GetComponent<TextMeshProUGUI>();
    }

    void Update()
    {
        textDisplay.text = "HP: " + Mathf.Floor(player.health) + "/" + Mathf.Floor(player.maxHealth);
    }
}
