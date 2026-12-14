using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Rigidbody2D), typeof(Animator))]
public class PlayerController : MonoBehaviour
{
    public float jumpForce = 680f;
    public float moveSpeed = 3f;
    public float fallLimit = -10f;

    Rigidbody2D rb;
    Animator animator;
    ContactFilter2D groundFilter;
    float direction;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

        // Only contacts that support the player from below count as ground
        groundFilter.useTriggers = false;
        groundFilter.SetNormalAngle(45f, 135f);
    }

    void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null) return;

        direction = 0f;
        if (keyboard.leftArrowKey.isPressed) direction = -1f;
        if (keyboard.rightArrowKey.isPressed) direction = 1f;

        // Jump only when standing on a platform
        if (keyboard.spaceKey.wasPressedThisFrame && rb.IsTouching(groundFilter))
        {
            rb.AddForce(Vector2.up * jumpForce);
        }

        // Flip the sprite to face the moving direction
        if (direction != 0f)
        {
            transform.localScale = new Vector3(direction, 1f, 1f);
        }

        // Play the walk animation only while moving
        animator.speed = direction != 0f ? 1f : 0f;

        // Restart if the player falls off the map
        if (transform.position.y < fallLimit)
        {
            SceneManager.LoadScene("GameScene");
        }
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(direction * moveSpeed, rb.linearVelocity.y);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Flag"))
        {
            SceneManager.LoadScene("ClearScene");
        }
    }
}
