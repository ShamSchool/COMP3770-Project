using System.Collections;
using Unity.Cinemachine;
using UnityEngine;

/// <summary>
/// Flashes the player red and shakes the camera when a swap fails
/// </summary>
///<seealso cref="TimeWarpManager"/>
public class SwapFailAnimation : MonoBehaviour
{

    /// <summary>Player renderer whose color is flashed.</summary>
    [SerializeField] private SpriteRenderer spriteRenderer;
    /// <summary>Cinemachine impulse source used for the camera shake.</summary>
    [SerializeField] private CinemachineImpulseSource impulseSource;
    /// <summary>Color used during each flash.</summary>
    [SerializeField] private Color flashColour = Color.red;
    /// <summary>Seconds spent in each colored and white phase.</summary>
    [SerializeField] private float flashDuration = 0.1f;
    /// <summary>Number of color flashes per failure.</summary>
    [SerializeField] private int flashCount = 2;

    /// <summary>Subscribes to failed swaps.</summary>
    private void OnEnable()
    {

        TimeWarpManager.SwapFailedEvent += SwapFailed;

    }

    /// <summary>Unsubscribes from failed swaps.</summary>
    private void OnDisable()
    {

        TimeWarpManager.SwapFailedEvent -= SwapFailed;

    }

    /// <summary>Generates a camera impulse and restarts the flash coroutine.</summary>
    private void SwapFailed()
    {

        impulseSource.GenerateImpulse();

        //Restart flash if swap fails mid flash
        StopAllCoroutines();
        StartCoroutine(Flash());
    }

    //Switch between red and normal colour a set number of times
    /// <summary>Alternates the sprite between the flash color and white.</summary>
    /// <returns>Coroutine iterator yielding between color changes.</returns>
    private IEnumerator Flash()
    {

        for (int i = 0; i < flashCount; i++)
        {

            spriteRenderer.color = flashColour;
            yield return new WaitForSeconds(flashDuration);

            spriteRenderer.color = Color.white;
            yield return new WaitForSeconds(flashDuration);

        }

    }
}
