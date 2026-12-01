using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Chest : MonoBehaviour
{
    public void BreakChest() {
        GameStatMgr.SpawnRandomGold(transform.position, 8, 13);
        Destroy(gameObject);
    }
}
