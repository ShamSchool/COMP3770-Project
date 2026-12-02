using UnityEngine;
using TMPro;

/// <summary>
/// Tracks time player has spent in level and the number of deaths
/// </summary>

public class LevelStats : MonoBehaviour
{

    [SerializeField] private TMP_Text timeText;
    [SerializeField] private TMP_Text deathsText;

    private PlayerRespawn player;

    private void Update()
    {

        float time = Time.timeSinceLevelLoad;

        int minutes = (int)(time / 60);
        int seconds = (int)(time % 60);

        timeText.text = minutes + ":" + seconds.ToString("00");
        deathsText.text = PlayerRespawn.deaths.ToString();

    }
}