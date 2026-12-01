using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Potion : MonoBehaviour
{
    SpriteRenderer sprite;
    Color baseColor;
    void Start()
    {
        sprite = GetComponent<SpriteRenderer>();
        baseColor = sprite.color;
        StartCoroutine(Expire());
    }

    private void Update() {
        baseColor.a -= 1f * Time.deltaTime;
        sprite.color = baseColor;
    }

    IEnumerator Expire() {
        yield return new WaitForSeconds(1.0f);
        Destroy(gameObject);
    }
}
