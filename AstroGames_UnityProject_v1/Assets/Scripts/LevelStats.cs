using UnityEngine;
using TMPro;

/// <summary>
/// Tracks time player has spent in level and the number of deaths
/// </summary>

public class LevelStats : MonoBehaviour
{

    /// <summary>Label displaying elapsed level time.</summary>
    [SerializeField] private TMP_Text timeText;
    /// <summary>Label displaying the player death count.</summary>
    [SerializeField] private TMP_Text deathsText;

    /// <summary>Player reference declared by this component; currently unused.</summary>
    private PlayerRespawn player;

    /// <summary>Displays elapsed level time and the current static death count.</summary>
    private void Update()
    {

        float time = Time.timeSinceLevelLoad;

        int minutes = (int)(time / 60);
        int seconds = (int)(time % 60);

        timeText.text = minutes + ":" + seconds.ToString("00");
        deathsText.text = PlayerRespawn.deaths.ToString();

    }
}