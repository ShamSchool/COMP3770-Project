using UnityEngine;


/// <summary>
/// Causes a platform to drop a short time after the player lands on it. Platform respawns after a delay.
/// </summary>
public class FallingPlatform: MonoBehaviour
{


    [SerializeField] private float fallWait = 0.5f;
    [SerializeField] private float resetWait = 5f;

    private bool isFalling;
    private Rigidbody2D rigidBody;
    private Vector2 startPosition;
    private float timer;

    private void Start()
    {

        rigidBody = GetComponent<Rigidbody2D>();
        startPosition = rigidBody.position;

    }

    //Drop platform
    private void FixedUpdate()
    {

        if (!isFalling)
        {

            return;

        }

        timer += Time.fixedDeltaTime;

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
    private void OnCollisionEnter2D(Collision2D collision)
    {
        
        if(!isFalling && collision.gameObject.CompareTag("Player"))
        {

            isFalling = true;

        }

    }

    //Reset platforms position
    private void ResetPlatform()
    {

        rigidBody.bodyType = RigidbodyType2D.Kinematic;
        rigidBody.linearVelocity = Vector2.zero;
        rigidBody.position = startPosition;
        isFalling = false;
        timer = 0f;

    }
}
