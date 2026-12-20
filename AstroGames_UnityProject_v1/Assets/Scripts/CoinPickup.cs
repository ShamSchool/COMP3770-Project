using UnityEngine;

/// <summary>Collects a coin once when the player touches its trigger.</summary>
public class CoinPickup : MonoBehaviour
{
    /// <summary>Counter notified when this coin is collected.</summary>
    private CoinCounter counter;
    /// <summary>Whether this pickup has already been collected.</summary>
    private bool collected;
    /// <summary>Initial local position used as the bobbing center.</summary>
    private Vector3 startPosition;
    /// <summary>Position-derived phase offset for the pickup animation.</summary>
    private float animationOffset;

    /// <summary>Stores the counter and initializes the animation position and phase.</summary>
    /// <param name="owner">Counter to notify on collection.</param>
    public void Initialize(CoinCounter owner)
    {
        counter = owner;
        startPosition = transform.localPosition;
        animationOffset = transform.position.x * 0.7f;
    }

    /// <summary>Animates the coin position and horizontal scale.</summary>
    private void Update()
    {
        float phase = Time.time * 2.5f + animationOffset;
        transform.localPosition = startPosition + Vector3.up * (Mathf.Sin(phase) * 0.09f);
        transform.localScale = new Vector3(0.78f + 0.22f * Mathf.Abs(Mathf.Cos(phase * 0.65f)), 1f, 1f);
    }

    /// <summary>Collects and hides the coin when a player enters its trigger.</summary>
    /// <param name="other">Collider entering the trigger.</param>
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (collected || counter == null || other.GetComponentInParent<PlayerRespawn>() == null) return;
        collected = true;
        counter.CollectCoin();
        gameObject.SetActive(false);
    }
}
