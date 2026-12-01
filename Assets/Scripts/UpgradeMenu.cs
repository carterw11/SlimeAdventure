using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class UpgradeMenu : MonoBehaviour
{
    public TextMeshProUGUI textDisplay;
    public PlayerController player;

    void Start() {
        
    }

    void Update()
    {
        textDisplay.text = GameStatMgr.skillPoints + " Skill Points";
    }

    public void UpgradeHP(){
        if(GameStatMgr.skillPoints > 0) {
            GameStatMgr.skillPoints -= 1;
            player.maxHealth += 1;
            player.health += 1;
        }
    }

    public void UpgradeDmg(){
        if(GameStatMgr.skillPoints > 0) {
            GameStatMgr.skillPoints -= 1;
            player.swordAttack.damage += 10;
        }
    }

    public void UpgradeSpd(){
        if(GameStatMgr.skillPoints > 0) {
            GameStatMgr.skillPoints -= 1;
            player.moveSpeed += 10f;
        }
    }
}
