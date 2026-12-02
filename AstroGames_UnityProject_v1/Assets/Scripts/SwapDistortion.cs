using UnityEngine;
using System.Collections;
using UnityEngine.Rendering;

/// <summary>
/// Distorts screen when player uses warp ability
/// </summary>
public class SwapDistortion : MonoBehaviour
{

    [SerializeField] private Volume volume;
    [SerializeField] private float pulseDuration = 0.4f;

    private void OnEnable()
    {

        TimeWarpManager.TimeSwappedEvent += OnSwap;

    }

    private void OnDisable()
    {

        TimeWarpManager.TimeSwappedEvent -= OnSwap;

    }

    private void OnSwap(bool inPast)
    {

        StopAllCoroutines();
        StartCoroutine(Pulse());

    }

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
