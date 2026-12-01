using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ItemsDisplay : MonoBehaviour
{
    private TextMeshProUGUI textDisplay;
    public PlayerController player;

    void Start() {
        textDisplay = GetComponent<TextMeshProUGUI>();
    }

    void Update()
    {
        textDisplay.text = "";
        if(player.potionCount >= 0) {
            textDisplay.text += "Potions [ Q ]: " + player.potionCount + "\n";
        }
        if(player.daggerCount >= 0) {
            textDisplay.text += "Daggers [ E ]: " + player.daggerCount + "\n";
        }
        if(player.bombCount >= 0) {
            textDisplay.text += "Bombs [ R ]: " + player.bombCount;
        }
    }
}
