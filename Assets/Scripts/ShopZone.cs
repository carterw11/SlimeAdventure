using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShopZone : MonoBehaviour
{
    public ShopMenu menu;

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
