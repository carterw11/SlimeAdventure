using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Key : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other) {
        if(other.tag == "Player") {
            if(GameStatMgr.keys < 0) {
                GameStatMgr.keys = 0;
            }
            GameStatMgr.keys += 1;
            Destroy(gameObject);
        }
    }
}
