using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UpgradeZone : MonoBehaviour
{
    public UpgradeMenu menu;

    private void OnTriggerEnter2D(Collider2D other) {
        if(other.tag == "Player") {
            menu.gameObject.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other) {
        if(other.tag == "Player") {
            menu.gameObject.SetActive(false);
        }
    }
}
