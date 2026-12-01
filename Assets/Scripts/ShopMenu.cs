using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShopMenu : MonoBehaviour
{
    public PlayerController player;

    public void BuyPotion(){
        if(GameStatMgr.gold >= 10) {
            GameStatMgr.gold -= 10;
            if(player.potionCount < 0) {
                player.potionCount = 0;
            }
            player.potionCount += 1;
        }
    }

    public void BuyBomb(){
        if(GameStatMgr.gold >= 10) {
            GameStatMgr.gold -= 10;
            if(player.bombCount < 0) {
                player.bombCount = 0;
            }
            player.bombCount += 1;
        }
    }

    public void BuyDagger(){
        if(GameStatMgr.gold >= 2) {
            GameStatMgr.gold -= 2;
            if(player.daggerCount < 0) {
                player.daggerCount = 0;
            }
            player.daggerCount += 1;
        }
    }
}
