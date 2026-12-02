using UnityEngine;

/// <summary>Collects a coin once when the player touches its trigger.</summary>
public class CoinPickup : MonoBehaviour
{
    private CoinCounter counter;
    private bool collected;
    private Vector3 startPosition;
    private float animationOffset;

    public void Initialize(CoinCounter owner)
    {
        counter = owner;
        startPosition = transform.localPosition;
        animationOffset = transform.position.x * 0.7f;
    }

    private void Update()
    {
        float phase = Time.time * 2.5f + animationOffset;
        transform.localPosition = startPosition + Vector3.up * (Mathf.Sin(phase) * 0.09f);
        transform.localScale = new Vector3(0.78f + 0.22f * Mathf.Abs(Mathf.Cos(phase * 0.65f)), 1f, 1f);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (collected || counter == null || other.GetComponentInParent<PlayerRespawn>() == null) return;
        collected = true;
        counter.CollectCoin();
        gameObject.SetActive(false);
    }
}
