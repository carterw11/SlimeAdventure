using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Dagger : MonoBehaviour
{
    Rigidbody2D rb;
    public Vector2 dir = Vector2.zero;
    SpriteRenderer sprite;
    public float projSpeed = 80f;
    public float damage = 30;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
        StartCoroutine(Expire());
    }

    private void FixedUpdate() {
        rb.velocity = dir * projSpeed * Time.fixedDeltaTime;
        if(rb.velocity.x > 0) {
            sprite.flipY = false;
        }
        if(rb.velocity.x < 0) {
            sprite.flipY = true;
        }
    }

    IEnumerator Expire() {
        yield return new WaitForSeconds(0.8f);
        Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D other) {
        if(other.tag == "Enemy") {
            Enemy enemy = other.GetComponent<Enemy>();
            if(enemy != null){
                enemy.Health -= damage;
                Destroy(gameObject);
            }
        } 
    }
}
