using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SlimeBullet : MonoBehaviour
{
    Rigidbody2D rb;
    public Vector2 dir = Vector2.zero;
    float projSpeed = 20f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        StartCoroutine(Expire());
    }

    private void FixedUpdate() {
        rb.velocity = dir * projSpeed * Time.fixedDeltaTime;
    }

    IEnumerator Expire() {
        yield return new WaitForSeconds(5.0f);
        Destroy(gameObject);
    }
}
