using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    Animator animator;
    Rigidbody2D rb;
    SpriteRenderer sprite;
    [SerializeField] GameObject projectile;

    public float moveSpeed = 20f;
    private Vector2 moveDir = Vector2.zero;
    public bool canMove = true;
    public bool isStunned = false;
    public bool isAngrySlime = false;

    public float Health {
        set {
            health = value;
            TakeDamage();
            if (health <= 0) {
                Defeated();
            }
        }
        get {
            return health;
        }
    }

    public float health = 90;

    void Start() {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        sprite = GetComponent<SpriteRenderer>();
    }

    private void FixedUpdate() {
        if(!canMove){
            moveDir = Vector2.zero;
        }
        rb.velocity = moveDir * moveSpeed * Time.fixedDeltaTime;
        animator.SetBool("isMoving", rb.velocity != Vector2.zero);
        if(rb.velocity.x > 0) {
            sprite.flipX = false;
        }
        if(rb.velocity.x < 0) {
            sprite.flipX = true;
        }
    }

    public void TakeDamage() {
        animator.SetTrigger("takeDamage");
        if(isAngrySlime) {
            transform.localScale += new Vector3(0.4f, 0.4f, 0f);
        }
        if(!isStunned) {
            StartCoroutine(DamageStun());
        }
    }

    IEnumerator DamageStun() {
        isStunned = true;
        canMove = false;
        yield return new WaitForSeconds(1.0f);
        if (health >= 0) {
            isStunned = false;
            canMove = true;
        }
    }

    public void Defeated() {
        animator.SetTrigger("Defeated");
    }

    public void RemoveEnemy() {
        GameStatMgr.Xp += 10;
        GameStatMgr.SpawnRandomGold(transform.position, 1, 3);
        Destroy(gameObject);
    }

    public void Move(Vector2 dir) {
        if(canMove) {
            moveDir = dir;
        } else {
            moveDir = Vector2.zero;
        }
    }

    public void Shoot(Vector2 dir, Vector3 projectilePos = default(Vector3)) {
        if(projectilePos == Vector3.zero) {
            projectilePos = transform.position;
        }
        if(projectile != null && !isStunned) {
            GameObject newBullet = Instantiate(projectile, projectilePos, Quaternion.Euler(0f, 0f, 0f));
            if(newBullet != null) {
                if(newBullet.GetComponent<SlimeBullet>() != null) {
                    SlimeBullet bulletScript = newBullet.GetComponent<SlimeBullet>();
                    bulletScript.dir = dir;
                } else if(newBullet.GetComponent<SlimeSpikes>() != null) {
                    SlimeSpikes spikeScript = newBullet.GetComponent<SlimeSpikes>();
                }
            }
            if(dir.x > 0) {
                sprite.flipX = false;
            }
            if(dir.x < 0) {
                sprite.flipX = true;
            }
        }
    }
}
