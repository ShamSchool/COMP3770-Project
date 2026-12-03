using UnityEngine;


//Summary:
//Moves a platform back and forth and moves the player while they stand on it.

/// <summary>Moves a platform back and forth and carries a player in contact above it.</summary>
public class MovingPlatform : MonoBehaviour
{

    /// <summary>Direction from the starting position toward the far endpoint.</summary>
    [SerializeField] private Vector2 direction = Vector2.right;
    /// <summary>Travel speed in world units per second.</summary>
    [SerializeField] private  float speed = 2f;
    /// <summary>Maximum travel distance from the starting position.</summary>
    [SerializeField] private float maxDistance = 4f;

    /// <summary>Physics body moved by the platform.</summary>
    private Rigidbody2D rigidBody;
    /// <summary>Starting position and near endpoint.</summary>
    private Vector2 startPosition;
    /// <summary>Current distance along the travel direction.</summary>
    private float distanceTraveled;
    /// <summary>Whether the platform is moving toward the far endpoint.</summary>
    private bool movingAway = true;

    /// <summary>Player body carried while in contact above the platform.</summary>
    private Rigidbody2D playerBody;

    /// <summary>Caches the platform body and its starting position.</summary>
    private void Start()
    {

        rigidBody = GetComponent<Rigidbody2D>();
        startPosition = rigidBody.position;

    }

    /// <summary>Moves between endpoints and applies the same displacement to a carried player.</summary>
    private void FixedUpdate()
    {

        //Move distance
        float step = speed * Time.fixedDeltaTime;

        if (movingAway)
        {

            distanceTraveled += step;

        }
        else
        {

            distanceTraveled -= step;

        }
        //Reached max distance, swap direction
        if (distanceTraveled >= maxDistance)
        {

            distanceTraveled = maxDistance;
            movingAway = false;

        }
        //Back at start, swap directions
        else if (distanceTraveled <= 0f)
        {
            distanceTraveled = 0f;
            movingAway = true;

        }

        Vector2 newPosition = startPosition + direction.normalized * distanceTraveled;
        Vector2 movement = newPosition - rigidBody.position;

        rigidBody.MovePosition(newPosition);

        if (playerBody != null)
        {

            playerBody.position += movement;

        }

    }

    //Move player while standing on platform
    /// <summary>Begins carrying a player whose position is above the platform.</summary>
    /// <param name="collision">Collision used to identify and locate the player.</param>
    private void OnCollisionEnter2D(Collision2D collision)
    {
        
        if (collision.gameObject.CompareTag("Player") && collision.transform.position.y > collision.otherCollider.bounds.max.y - 0.1f)
        {

            playerBody = collision.rigidbody;

        }

    }

    //Player stops standing on platform, stop movement
    /// <summary>Stops carrying the player on collision exit.</summary>
    /// <param name="collision">Collision whose object is checked for the Player tag.</param>
    private void OnCollisionExit2D(Collision2D collision)
    {
        
        if (collision.gameObject.CompareTag("Player"))
        {

            playerBody = null;

        }

    }

}
