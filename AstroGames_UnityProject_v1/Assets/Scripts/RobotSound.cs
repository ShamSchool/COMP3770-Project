using UnityEngine;

/// <summary>
/// Plays a looping motor sound while the robot is moving.
/// </summary>
/// <remarks>
/// The sound gets louder as the player gets closer, and is panned left or right toward the robot. It fades out when the robot stops, when the game is paused, and when the robot is turned off,
/// for example when the player warps to the other time. Movement is read from the robot's Rigidbody2D,
/// with a short hold on position changes as a backup, so the sound stays steady between physics updates.
/// </remarks>
/// <seealso cref="EnemyMovement"/>
public class RobotSound : MonoBehaviour
{
    /// <summary>
    /// Looping motor sound for the robot.
    /// </summary>
    [Header("Sound")]
    public AudioClip motorLoop;
    /// <summary>
    /// Volume when the robot is right next to the player, from 0 to 1.
    /// </summary>
    [Range(0f, 1f)]
    public float maxVolume = 0.5f;
    /// <summary>
    /// Random pitch change per robot, so several robots do not sound identical.
    /// </summary>
    [Range(0f, 0.3f)]
    public float pitchVariation = 0.08f;

    /// <summary>
    /// Distance in world units within which the robot plays at full volume.
    /// </summary>
    [Header("Hearing distance")]
    public float fullVolumeDistance = 3f;
    /// <summary>
    /// Distance in world units beyond which the robot cannot be heard.
    /// </summary>
    public float silentDistance = 12f;
    /// <summary>
    /// How strongly the sound is panned toward the robot's side of the screen, from 0 (centred) to 1 (fully left or right).
    /// </summary>
    [Range(0f, 1f)]
    public float stereoAmount = 0.6f;

    /// <summary>
    /// Speed in world units per second below which the robot counts as stopped.
    /// </summary>
    [Header("Movement")]
    public float stoppedSpeed = 0.1f;
    /// <summary>
    /// How quickly the sound fades in and out, in full fades per second.
    /// </summary>
    public float fadeSpeed = 6f;

    /// <summary>
    /// Audio source that loops the motor sound.
    /// </summary>
    AudioSource source;
    /// <summary>
    /// What distance and side are measured from: the object tagged Player, or the main camera if there is none.
    /// </summary>
    Transform listener;
    /// <summary>
    /// Robot position on the previous frame, used to tell whether it moved.
    /// </summary>
    Vector3 lastPosition;
    /// <summary>
    /// Real time when the robot's position last changed.
    /// </summary>
    float lastMoveTime = -1f;
    /// <summary>
    /// The robot's physics body, if it has one.
    /// </summary>
    Rigidbody2D rb;

    /// <summary>
    /// Creates the looping audio source with a slightly different pitch for each robot.
    /// </summary>
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        source = gameObject.AddComponent<AudioSource>();
        source.clip = motorLoop;
        source.loop = true;
        source.playOnAwake = false;
        source.spatialBlend = 0f;
        source.volume = 0f;
        source.pitch = 1f + Random.Range(-pitchVariation, pitchVariation);
    }

    /// <summary>
    /// Starts the loop silently whenever the robot is turned on; Update fades it in.
    /// </summary>
    void OnEnable()
    {
        lastPosition = transform.position;

        if (motorLoop != null)
        {
            source.volume = 0f;
            // start at a random point so several robots are not in sync
            source.time = Random.Range(0f, motorLoop.length);
            source.Play();
        }
    }

    /// <summary>
    /// Works out whether the robot is moving and moves the volume and pan toward their targets.
    /// </summary>
    void Update()
    {
        if (listener == null)
            FindListener();

        if (IsMoving())
            lastMoveTime = Time.unscaledTime;

        // physics moves the robot less often than the screen redraws, so count it as moving
        // for a short moment after its last movement instead of switching off between physics steps
        bool moving = lastMoveTime >= 0f && Time.unscaledTime - lastMoveTime < 0.15f && Time.timeScale > 0f;

        float target = 0f;

        if (listener != null && moving && !PauseMenu.paused)
        {
            float distance = Vector2.Distance(transform.position, listener.position);
            float closeness = Mathf.InverseLerp(silentDistance, fullVolumeDistance, distance);
            target = maxVolume * closeness * closeness;

            float side = (transform.position.x - listener.position.x) / silentDistance;
            source.panStereo = Mathf.Clamp(side, -1f, 1f) * stereoAmount;
        }

        source.volume = Mathf.MoveTowards(source.volume, target, fadeSpeed * maxVolume * Time.unscaledDeltaTime);
    }

    /// <summary>
    /// Whether the robot is moving this frame, from its physics speed or from a change in its position.
    /// </summary>
    /// <returns>True when the robot is moving.</returns>
    bool IsMoving()
    {
        bool physicsMoving = rb != null && rb.linearVelocity.magnitude > stoppedSpeed;
        bool positionChanged = (transform.position - lastPosition).sqrMagnitude > 0.000001f;
        lastPosition = transform.position;
        return physicsMoving || positionChanged;
    }

    /// <summary>
    /// Finds the player to measure from. Measuring from the player, not a camera, keeps it working
    /// in levels with more than one camera. Falls back to the main camera if no object is tagged Player.
    /// </summary>
    void FindListener()
    {
        GameObject player = GameObject.FindWithTag("Player");

        if (player != null)
            listener = player.transform;
        else if (Camera.main != null)
            listener = Camera.main.transform;
    }
}