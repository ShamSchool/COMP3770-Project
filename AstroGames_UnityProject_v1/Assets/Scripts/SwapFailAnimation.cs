using System.Collections;
using Unity.Cinemachine;
using UnityEngine;

/// <summary>
/// Flashes the player red and shakes the camera when a swap fails
/// </summary>
///<seealso cref="TimeWarpManager"/>
public class SwapFailAnimation : MonoBehaviour
{

    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private CinemachineImpulseSource impulseSource;
    [SerializeField] private Color flashColour = Color.red;
    [SerializeField] private float flashDuration = 0.1f;
    [SerializeField] private int flashCount = 2;

    private void OnEnable()
    {

        TimeWarpManager.SwapFailedEvent += SwapFailed;

    }

    private void OnDisable()
    {

        TimeWarpManager.SwapFailedEvent -= SwapFailed;

    }

    private void SwapFailed()
    {

        impulseSource.GenerateImpulse();

        //Restart flash if swap fails mid flash
        StopAllCoroutines();
        StartCoroutine(Flash());
    }

    //Switch between red and normal colour a set number of times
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
