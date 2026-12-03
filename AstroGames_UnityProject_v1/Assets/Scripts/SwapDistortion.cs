using UnityEngine;
using System.Collections;
using UnityEngine.Rendering;

/// <summary>
/// Distorts screen when player uses warp ability
/// </summary>
public class SwapDistortion : MonoBehaviour
{

    /// <summary>Post-processing volume whose weight is pulsed.</summary>
    [SerializeField] private Volume volume;
    /// <summary>Duration of the distortion pulse in seconds.</summary>
    [SerializeField] private float pulseDuration = 0.4f;

    /// <summary>Subscribes to successful time swaps.</summary>
    private void OnEnable()
    {

        TimeWarpManager.TimeSwappedEvent += OnSwap;

    }

    /// <summary>Unsubscribes from successful time swaps.</summary>
    private void OnDisable()
    {

        TimeWarpManager.TimeSwappedEvent -= OnSwap;

    }

    /// <summary>Restarts the distortion pulse after a successful swap.</summary>
    /// <param name="inPast">Whether the new timeline is the past; the pulse is the same in either timeline.</param>
    private void OnSwap(bool inPast)
    {

        StopAllCoroutines();
        StartCoroutine(Pulse());

    }

    /// <summary>Raises and lowers the volume weight, then resets it.</summary>
    /// <returns>Coroutine iterator yielding once per frame during the pulse.</returns>
    private IEnumerator Pulse()
    {

        float timer = 0f;

        while (timer < pulseDuration)
        {

            timer += Time.deltaTime;

            float progress = timer / pulseDuration;

            if (progress < 0.5f)
            {

                volume.weight = progress * 2f;

            }
            else
            {

                volume.weight = (1f - progress) * 2f;

            }

            yield return null;

        }

        volume.weight = 0f;
    }

}
