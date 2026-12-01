using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KeyDoor : MonoBehaviour
{
    public void AttemptOpen() {
        if(GameStatMgr.keys < 0) {
            GameStatMgr.keys = 0;
        }
        if(GameStatMgr.keys >= 3) {
            GameStatMgr.keys -= 3;
            Destroy(gameObject);
        }
    }
}
