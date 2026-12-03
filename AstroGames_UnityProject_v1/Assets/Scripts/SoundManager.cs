using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Controls the games volume from the pause menu button and slider
/// </summary>
public class SoundManager : MonoBehaviour
{

    /// <summary>Pause menu slider displaying and setting volume.</summary>
    [SerializeField] Slider volumeSlider;
    /// <summary>Shared mute state retained across instances.</summary>
    private static bool muted = false;
    /// <summary>Shared unmuted volume retained across instances.</summary>
    private static float volume = 1f;
    /// <summary>Applies the stored mute and volume settings.</summary>
    private void Start()
    {

        SetVolume();
        

    }

    //Stores slider value as volume
    /// <summary>Unmutes and saves the slider value before applying it.</summary>
    public void ChangeVolume()
    {

        muted = false;
        volume = volumeSlider.value;
        SetVolume();

    }

    //Switch between unmuted and muted
    /// <summary>Toggles the mute state and applies it.</summary>
    public void ToggleMute()
    {

        muted = !muted;
        SetVolume();

    }

    //Set volume
    /// <summary>Updates the audio listener and slider from the stored settings.</summary>
    private void SetVolume()
    {

        if (muted)
        {

            AudioListener.volume = 0f;
            volumeSlider.SetValueWithoutNotify(0f);

        }
        else
        {

            AudioListener.volume = volume;
            volumeSlider.SetValueWithoutNotify(volume);

        }
    }
}
