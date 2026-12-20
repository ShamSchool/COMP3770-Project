using UnityEngine;


/// <summary>
/// Causes a platform to drop a short time after the player lands on it. Platform respawns after a delay.
/// </summary>
public class FallingPlatform: MonoBehaviour
{


    /// <summary>Seconds between player contact and the platform becoming dynamic.</summary>
    [SerializeField] private float fallWait = 0.5f;
    /// <summary>Seconds after the fall begins before the platform resets.</summary>
    [SerializeField] private float resetWait = 5f;
    /// <summary>How far the platform moves side to side while shaking.</summary>
    [SerializeField] private float shakeAmount = 0.05f;
    /// <summary>How fast the platform shakes back and forth</summary>
    [SerializeField] private float shakeSpeed = 60f;

    /// <summary>Whether a player has triggered the fall sequence.</summary>
    private bool isFalling;
    /// <summary>Physics body switched between kinematic and dynamic.</summary>
    private Rigidbody2D rigidBody;
    /// <summary>Initial body position restored on reset.</summary>
    private Vector2 startPosition;
    /// <summary>Elapsed physics time since the fall was triggered.</summary>
    private float timer;

    /// <summary>Caches the physics body and its initial position.</summary>
    private void Start()
    {

        rigidBody = GetComponent<Rigidbody2D>();
        startPosition = rigidBody.position;

    }

    //Drop platform
    /// <summary>Advances the fall timer and drops or resets the platform at the configured delays.</summary>
    private void FixedUpdate()
    {

        if (!isFalling)
        {

            return;

        }

        timer += Time.fixedDeltaTime;

        //Shake side to side while waiting to drop
        if (timer < fallWait)
        {

            float offset = Mathf.Sin(timer * shakeSpeed) * shakeAmount;
            rigidBody.MovePosition(startPosition + new Vector2(offset, 0f));

        }

        if (timer >= fallWait && rigidBody.bodyType == RigidbodyType2D.Kinematic)
        {

            rigidBody.bodyType = RigidbodyType2D.Dynamic;

        }

        if (timer >= fallWait + resetWait)
        {

            ResetPlatform();

        }

    }

    //Check collision
    /// <summary>Starts the fall sequence on player contact if not already triggered.</summary>
    /// <param name="collision">Collision whose object is checked for the Player tag.</param>
    private void OnCollisionEnter2D(Collision2D collision)
    {
        
        if(!isFalling && collision.gameObject.CompareTag("Player"))
        {

            isFalling = true;

        }

    }

    //Reset platforms position
    /// <summary>Restores the kinematic body, position, velocity and fall timer.</summary>
    private void ResetPlatform()
    {

        rigidBody.bodyType = RigidbodyType2D.Kinematic;
        rigidBody.linearVelocity = Vector2.zero;
        rigidBody.position = startPosition;
        isFalling = false;
        timer = 0f;

    }
}
