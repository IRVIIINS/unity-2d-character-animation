using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 7f;
    
    private Rigidbody2D rb;
    private Animator anim;
    private float moveInput;
    
    // Changing the initial state to true sometimes forces 
    // the system to sync up with a left-drawn sprite.
    private bool facingRight = true; 

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        // 1. Get Input
        float left = Keyboard.current.aKey.isPressed ? -1f : 0f;
        float right = Keyboard.current.dKey.isPressed ? 1f : 0f;
        moveInput = left + right;

        // 2. Handle Attack (S)
        if (Keyboard.current.sKey.wasPressedThisFrame)
        {
            anim.SetTrigger("attack");
        }

        // 3. Set Walking Animation
        anim.SetBool("isWalking", moveInput != 0);

        // --- INVERTED FLIP LOGIC ---
        // We are intentionally calling Flip() when the movement
        // is OPPOSITE to the 'facingRight' flag to get the sprite to mirror correctly.

        // If moving LEFT (A) and we are flagged as Facing Right
        if (moveInput < 0 && facingRight)
        {
            Flip();
        }
        // If moving RIGHT (D) and we are NOT flagged as Facing Right
        else if (moveInput > 0 && !facingRight)
        {
            Flip();
        }
    }

    void FixedUpdate()
    {
        // Apply physics movement
        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);
    }

    // This function physically mirrors the character by changing Scale X to -1 or 1.
    void Flip()
    {
        // Toggle the flag state
        facingRight = !facingRight;

        // Get current scale and invert the X value
        Vector3 currentScale = transform.localScale;
        currentScale.x *= -1;
        transform.localScale = currentScale;
    }
}
