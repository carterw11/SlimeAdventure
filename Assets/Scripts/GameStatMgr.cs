using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameStatMgr : MonoBehaviour
{
    public static int Xp {
        set {
            xp = value;
            if (xp >= 100) {
                skillPoints += 1;
                xp -= 100;
            }
        }
        get {
            return xp;
        }
    }
    public static int xp = 0;
    public static int skillPoints = 0;
    public static int gold = 0;
    public static int keys = -1;
    public static GameObject coin;
    public GameObject coinObj;

    public void Start() {
        coin = coinObj;
    }

    public static void SpawnRandomGold(Vector2 originPos, int lower, int upper) {
        int num = Random.Range(lower, upper+1);
        for(int i = 0; i < num; i++) {
            if(coin != null) {
                Vector2 randPos = Random.insideUnitCircle * 0.2f;
                GameObject newCoin = Instantiate(coin, originPos + randPos, Quaternion.identity);
            }
        }
    }

    public static void ResetStats() {
        xp = 0;
        skillPoints = 0;
        gold = 0;
        keys = -1;
    }

}
