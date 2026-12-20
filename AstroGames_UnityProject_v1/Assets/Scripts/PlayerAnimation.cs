using UnityEngine;

/// <summary>
/// Drives the player's Animator from movement: idle, run, jump, fall and death.
/// Also flips the sprite to face the direction the player is moving.
/// </summary>
/// <remarks>
/// Reads the Rigidbody2D velocity, so it works alongside the existing player controller
/// as long as that controller moves the player through its Rigidbody2D.
/// Animator parameters used: Speed (float), VelocityY (float), IsGrounded (bool), Die (trigger).
/// </remarks>
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerAnimation : MonoBehaviour
{
    /// <summary>
    /// Animator on the player. Found automatically if left empty.
    /// </summary>
    [Header("References")]
    public Animator animator;

    /// <summary>
    /// SpriteRenderer on the player. Found automatically if left empty.
    /// </summary>
    public SpriteRenderer spriteRenderer;

    /// <summary>
    /// Layers that count as ground. Put the Past and Present ground tilemaps on these layers.
    /// </summary>
    [Header("Ground Check")]
    public LayerMask groundLayers;

    /// <summary>
    /// How far below the player's collider to look for ground, in world units.
    /// </summary>
    public float groundCheckDistance = 0.1f;

    /// <summary>
    /// Horizontal speed below which the sprite keeps facing its current direction.
    /// </summary>
    [Header("Tuning")]
    public float turnThreshold = 0.1f;

    /// <summary>
    /// Tick this if the character art faces left instead of right.
    /// </summary>
    public bool artFacesLeft = false;

    /// <summary>
    /// Rigidbody2D whose velocity drives the animations.
    /// </summary>
    private Rigidbody2D rb;

    /// <summary>
    /// Player collider used to position the ground check.
    /// </summary>
    private Collider2D col;

    /// <summary>
    /// Whether the death animation is playing, which pauses movement-driven animation.
    /// </summary>
    private bool isDead = false;

    /// <summary>Animator parameter hash for horizontal speed.</summary>
    private static readonly int SpeedHash = Animator.StringToHash("Speed");
    /// <summary>Animator parameter hash for vertical velocity.</summary>
    private static readonly int VelocityYHash = Animator.StringToHash("VelocityY");
    /// <summary>Animator parameter hash for grounded state.</summary>
    private static readonly int GroundedHash = Animator.StringToHash("IsGrounded");
    /// <summary>Animator trigger hash for death.</summary>
    private static readonly int DieHash = Animator.StringToHash("Die");

    /// <summary>
    /// Caches components and fills in any references left empty in the Inspector.
    /// </summary>
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();

        if (animator == null)
        {
            animator = GetComponent<Animator>();
        }

        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }
    }

    /// <summary>
    /// Sends the current speed, vertical velocity and grounded state to the Animator, and flips the sprite.
    /// </summary>
    void Update()
    {
        if (isDead)
        {
            return;
        }

        Vector2 velocity = rb.linearVelocity;

        animator.SetFloat(SpeedHash, Mathf.Abs(velocity.x));
        animator.SetFloat(VelocityYHash, velocity.y);
        animator.SetBool(GroundedHash, IsGrounded());

        if (velocity.x > turnThreshold)
        {
            spriteRenderer.flipX = artFacesLeft;
        }
        else if (velocity.x < -turnThreshold)
        {
            spriteRenderer.flipX = !artFacesLeft;
        }
    }

    /// <summary>
    /// Checks for ground just below the player's collider.
    /// </summary>
    /// <returns>True if a collider on a ground layer is directly below the player.</returns>
    bool IsGrounded()
    {
        if (col == null)
        {
            return true;
        }

        Bounds bounds = col.bounds;
        Vector2 boxSize = new Vector2(bounds.size.x * 0.9f, bounds.size.y);

        RaycastHit2D hit = Physics2D.BoxCast(
            bounds.center, boxSize, 0f, Vector2.down, groundCheckDistance, groundLayers);

        return hit.collider != null;
    }

    /// <summary>
    /// Plays the death animation. Call this from the script that handles hazards.
    /// </summary>
    public void PlayDeath()
    {
        isDead = true;
        animator.SetTrigger(DieHash);
    }

    /// <summary>
    /// Returns the Animator to Idle after a respawn. Call this from the checkpoint or respawn script.
    /// </summary>
    public void ResetAnimation()
    {
        isDead = false;
        animator.Rebind();
        animator.Update(0f);
    }
}
