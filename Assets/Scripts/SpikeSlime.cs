using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpikeSlime : MonoBehaviour
{
    Transform parentTransform;
    Enemy parentEnemy;
    public Collider2D rangeCollider; 
    private bool canShoot = true;

    void Start() {
        parentTransform = transform.parent;
        if(parentTransform != null) {
            parentEnemy = parentTransform.GetComponent<Enemy>();
        } 
    }

    IEnumerator ShootProjectile() {
        canShoot = false;
        yield return new WaitForSeconds(5.0f);
        canShoot = true;
        rangeCollider.enabled = false;
        rangeCollider.enabled = true;
    }

    private void OnTriggerStay2D(Collider2D other) {
        if(other.tag == "Player") {
            PlayerController player = other.GetComponent<PlayerController>();
            if(player != null) {
                if(parentEnemy != null){
                    Vector2 playerPos = new Vector2(player.transform.position.x, player.transform.position.y - 0.11f);
                    Vector2 parentPos = parentEnemy.transform.position;
                    Vector2 newDir = (playerPos - parentPos).normalized;
                    if(canShoot){
                        parentEnemy.Shoot(newDir, playerPos);
                        StartCoroutine(ShootProjectile());
                    }
                }
            }
        }
    }
}
