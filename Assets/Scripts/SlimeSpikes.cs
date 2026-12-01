using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SlimeSpikes : MonoBehaviour
{
    SpriteRenderer sprite;
    BoxCollider2D spikeCollider;
    public SpriteRenderer indicatorSprite; 

    void Start()
    {
        sprite = GetComponent<SpriteRenderer>();
        spikeCollider = GetComponent<BoxCollider2D>();
        spikeCollider.enabled = false;
        sprite.enabled = false;
        StartCoroutine(Expire());
    }

    IEnumerator Expire() {
        yield return new WaitForSeconds(2.0f);
        indicatorSprite.enabled = false;
        spikeCollider.enabled = true;
        sprite.enabled = true;
        yield return new WaitForSeconds(5.0f);
        Destroy(gameObject);
    }
}
