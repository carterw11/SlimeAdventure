using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bomb : MonoBehaviour
{
    Rigidbody2D rb;
    SpriteRenderer sprite;
    CircleCollider2D explosionCollider;
    public Vector2 dir = Vector2.zero;
    public float projSpeed = 80f;
    public float damage = 60;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
        explosionCollider = GetComponent<CircleCollider2D>();
        explosionCollider.enabled = false;
        sprite.enabled = false;
        StartCoroutine(Expire());
    }

    private void FixedUpdate() {
        rb.velocity = dir * projSpeed * Time.fixedDeltaTime;
        projSpeed -= 80f * Time.fixedDeltaTime;
        if (projSpeed < 0f) {
            projSpeed = 0f;
        }
    }

    IEnumerator Expire() {
        yield return new WaitForSeconds(1.8f);
        explosionCollider.enabled = true;
        sprite.enabled = true;
        yield return new WaitForSeconds(0.25f);
        Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D other) {
        if(other.tag == "Enemy") {
            Enemy enemy = other.GetComponent<Enemy>();
            if(enemy != null){
                enemy.Health -= damage;
            }
        } 
    }
}
