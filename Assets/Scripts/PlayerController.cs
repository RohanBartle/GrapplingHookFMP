using UnityEngine;
using static UnityEditor.Searcher.SearcherWindow.Alignment;

/// <summary>
/// Basic 2D Player Controller for Unity.
/// Supports horizontal movement and jumping.
/// Attach this script to a GameObject with a Rigidbody2D and a Collider2D.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class PlayerController : MonoBehaviour
{
    public ParticleSystem dust;

    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 5f;     // Horizontal movement speed
    [SerializeField] private float jumpForce = 12f;    // Jump force

    [Header("Ground Check Settings")]
    [SerializeField] private Transform groundCheck;    // Empty GameObject at player's feet
    [SerializeField] private float groundCheckRadius = 0.2f;
    [SerializeField] private LayerMask groundLayer;    // Layer for ground detection

    private Rigidbody2D rb;
    private bool isGrounded;
    private float moveInput;
    private float horizontal;

    AudioSource audioSource;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        // Safety check for groundCheck
        if (groundCheck == null)
        {
            Debug.LogError("GroundCheck Transform is not assigned in the inspector.");
            audioSource = GetComponent<AudioSource>();
        }
    }


    private void Update()
    {
        // Get horizontal input (-1 to 1)
        moveInput = Input.GetAxisRaw("Horizontal");

        // Check if player is on the ground
        if (groundCheck != null)
        {
            isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
        }

        // Jump input
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            Jump();
        }
    }

    private void FixedUpdate()
    {
        horizontal = Input.GetAxis("Horizontal");

        // Apply horizontal movement
        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);

        if (horizontal > 0)
        {
            gameObject.transform.localScale = new Vector3(0.15f, 0.15f, 0);
            CreateDust();
        }
        if (horizontal < 0)
        {
            gameObject.transform.localScale = new Vector3(-0.15f, 0.15f, 0);
            CreateDust();
        }


    }

    private void Jump()
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
    }

    private void OnDrawGizmosSelected()
    {
        // Draw ground check radius in editor
        if (groundCheck != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
    }

    void CreateDust()
    {
        dust.Play();
    }
}