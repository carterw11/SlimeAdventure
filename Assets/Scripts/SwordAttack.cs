using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SwordAttack : MonoBehaviour
{
    public Collider2D swordCollider; 
    Vector2 rightAttackOffset;
    public float damage = 30;

    private void Start() {
        rightAttackOffset = transform.localPosition;
    }
    
    public void AttackRight() {
        swordCollider.enabled = true;
        transform.localPosition = rightAttackOffset;
    }

    public void AttackLeft() {
        swordCollider.enabled = true;
        transform.localPosition = new Vector2(rightAttackOffset.x * -1, rightAttackOffset.y);
    }

    public void StopAttack() {
        swordCollider.enabled = false;
    }

    private void OnTriggerEnter2D(Collider2D other) {
        if(other.tag == "Enemy") {
            Enemy enemy = other.GetComponent<Enemy>();
            if(enemy != null){
                enemy.Health -= damage;
            }
        } else if(other.tag == "Chest") {
            Chest obj = other.GetComponent<Chest>();
            if(obj != null){
                obj.BreakChest();
            }
        }
    }
}
