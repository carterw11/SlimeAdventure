using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnMover : MonoBehaviour
{
    public GameObject spawnPoint;
    private void OnTriggerEnter2D(Collider2D other) {
        if(other.tag == "Player") {
            spawnPoint.transform.position = transform.position;
            Destroy(gameObject);
        }
    }
}
