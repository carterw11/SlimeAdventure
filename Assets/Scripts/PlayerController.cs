using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 40f;
    public float maxHealth = 3;
    public float health = 3;
    public int potionCount = -1;
    [SerializeField] GameObject potion;
    public int bombCount = -1;
    [SerializeField] GameObject bomb;
    public int daggerCount = -1;
    [SerializeField] GameObject dagger;
    private bool dmgEnabled = true;
    public ContactFilter2D movementFilter;
    public SwordAttack swordAttack;
    public bool canMove = true;
    public PauseMenu pauseMenu;
    Vector2 movementInput;
    Rigidbody2D rb;
    Animator animator;
    SpriteRenderer sprite;
    Color baseColor;
    public Collider2D playerCollider;
    public GameObject spawnPoint;

    // Start is called before the first frame update
    void Start() {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        sprite = GetComponent<SpriteRenderer>();
        baseColor = sprite.color;
    }

    private void Update() {
        Vector3 worldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector2 mousePos = new Vector2(worldPos.x - transform.position.x, worldPos.y - transform.position.y).normalized;
        if(Input.GetKeyDown(KeyCode.Escape)) {
            pauseMenu.PauseGame();
        }
        if(Input.GetKeyDown(KeyCode.Q) && potionCount > 0 && health < maxHealth) {
            health = maxHealth;
            potionCount -= 1;
            if(potion != null) {
                GameObject newPotion = Instantiate(potion, transform.position + new Vector3(0f, 0.1f, 0f), Quaternion.Euler(0f, 0f, 0f));
            }
        }
        if(Input.GetKeyDown(KeyCode.E) && daggerCount > 0) {
            if(dagger != null) {
                daggerCount -= 1;
                GameObject newDagger = Instantiate(dagger, transform.position + new Vector3(0f, -0.1f, 0f), Quaternion.Euler(0f, 0f, Mathf.Atan(mousePos.y / mousePos.x) * Mathf.Rad2Deg - 90));
                if(newDagger != null) {
                    Dagger daggerScript = newDagger.GetComponent<Dagger>();
                    if(daggerScript != null) {
                        daggerScript.dir = mousePos;
                    }
                }
            }
        }
        if(Input.GetKeyDown(KeyCode.R) && bombCount > 0) {
            if(bomb != null) {
                bombCount -= 1;
                GameObject newBomb = Instantiate(bomb, transform.position + new Vector3(0f, -0.1f, 0f), Quaternion.Euler(0f, 0f, 0f));
                if(newBomb != null) {
                    Bomb bombScript = newBomb.GetComponent<Bomb>();
                    if(bombScript != null) {
                        bombScript.dir = mousePos;
                    }
                }
            }
        }
    }

    private void FixedUpdate() {
        if(canMove) {
            rb.velocity = movementInput * moveSpeed * Time.fixedDeltaTime;
            animator.SetBool("isMoving", rb.velocity != Vector2.zero);
        }
        if(rb.velocity.x > 0) {
            sprite.flipX = false;
        }
        if(rb.velocity.x < 0) {
            sprite.flipX = true;
        }
        if(!dmgEnabled) {
            baseColor.a = 0.75f;
            sprite.color = baseColor;
        } else {
            baseColor.a = 1.0f;
            sprite.color = baseColor;
        }
    }

    void OnMove(InputValue movementValue) {
        movementInput = movementValue.Get<Vector2>();
    }

    void OnFire() {
        animator.SetTrigger("swordAttack");
    }

    public void SwordAttack() {
        LockMovement();
        if(sprite.flipX == true) {
            swordAttack.AttackLeft();
        } else {
            swordAttack.AttackRight();
        }
    }

    public void EndSwordAttack() {
        UnlockMovement();
        swordAttack.StopAttack();
    }

    public void LockMovement() {
        canMove = false;
        rb.velocity = Vector2.zero;
    }

    public void UnlockMovement() {
        canMove = true;
    }

    private void OnTriggerEnter2D(Collider2D other) {
        if(other.tag == "Enemy" || other.tag == "Bomb") {
            TakeDamage();
        }
        if(other.tag == "Door") {
            KeyDoor door = other.GetComponent<KeyDoor>();
            if(door != null){
                door.AttemptOpen();
            }
        }
    }

    public void TakeDamage() {
        if(dmgEnabled) {
            health -= 1;
            if (health <= 0){
                health = 0;
                animator.SetTrigger("Defeated");
                canMove = false;
                rb.velocity = Vector2.zero;
            } else {
                dmgEnabled = false;
                StartCoroutine(DamageImmunity());
            }
        }
    }

    IEnumerator DamageImmunity() {
        yield return new WaitForSeconds(1.0f);
        dmgEnabled = true;
        playerCollider.enabled = false;
        playerCollider.enabled = true;
    }

    public void LoseGame() {
        transform.position = spawnPoint.transform.position;
        health = maxHealth;
        canMove = true;
        /*
        GameStatMgr.ResetStats();
        Timer.ResetTime();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        */
    }
}
