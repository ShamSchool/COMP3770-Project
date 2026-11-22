using UnityEngine;


//Summary:
//Moves a platform back and forth and moves the player while they stand on it.

public class MovingPlatform : MonoBehaviour
{

    [SerializeField] private Vector2 direction = Vector2.right;
    [SerializeField] private  float speed = 2f;
    [SerializeField] private float maxDistance = 4f;

    private Rigidbody2D rigidBody;
    private Vector2 startPosition;
    private float distanceTraveled;
    private bool movingAway = true;

    private Rigidbody2D playerBody;

    private void Start()
    {

        rigidBody = GetComponent<Rigidbody2D>();
        startPosition = rigidBody.position;

    }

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
    private void OnCollisionEnter2D(Collision2D collision)
    {
        
        if (collision.gameObject.CompareTag("Player") && collision.transform.position.y > collision.otherCollider.bounds.max.y - 0.1f)
        {

            playerBody = collision.rigidbody;

        }

    }

    //Player stops standing on platform, stop movement
    private void OnCollisionExit2D(Collision2D collision)
    {
        
        if (collision.gameObject.CompareTag("Player"))
        {

            playerBody = null;

        }

    }

}
