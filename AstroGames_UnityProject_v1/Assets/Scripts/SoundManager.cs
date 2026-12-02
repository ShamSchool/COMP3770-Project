using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Controls the games volume from the pause menu button and slider
/// </summary>
public class SoundManager : MonoBehaviour
{

    [SerializeField] Slider volumeSlider;
    private static bool muted = false;
    private static float volume = 1f;
    private void Start()
    {

        SetVolume();
        

    }

    //Stores slider value as volume
    public void ChangeVolume()
    {

        muted = false;
        volume = volumeSlider.value;
        SetVolume();

    }

    //Switch between unmuted and muted
    public void ToggleMute()
    {

        muted = !muted;
        SetVolume();

    }

    //Set volume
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
