using UnityEngine;
using UnityEngine.InputSystem;

public class EnemyController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 7f;
    
    private Rigidbody2D rb;
    private Animator anim;
    private float moveInput;
    
    // Assuming the enemy starts facing the player (looking Left)
    private bool facingRight = false; 

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        // 1. Handle Movement Input (J and L)
        float left = Keyboard.current.jKey.isPressed ? -1f : 0f;
        float right = Keyboard.current.lKey.isPressed ? 1f : 0f;
        moveInput = left + right;

        // 2. Handle Attack Input (K)
        if (Keyboard.current.kKey.wasPressedThisFrame)
        {
            anim.SetTrigger("attack");
        }

        // 3. Update Animation State
        anim.SetBool("isWalking", moveInput != 0);

        // 4. Flip Logic (Inverted to match your character's needs)
        if (moveInput > 0 && !facingRight)
        {
            Flip();
        }
        else if (moveInput < 0 && facingRight)
        {
            Flip();
        }
    }

    void FixedUpdate()
    {
        // Apply physics-based movement
        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);
    }

    void Flip()
    {
        facingRight = !facingRight;
        Vector3 currentScale = transform.localScale;
        currentScale.x *= -1;
        transform.localScale = currentScale;
    }
}
