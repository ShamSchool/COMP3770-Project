using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Plays the menu music and the UI button sounds on the main menu and level select screens.
/// </summary>
/// <remarks>
/// Stays alive for the whole game once the main menu has loaded. The music plays only in the scenes
/// listed in menuScenes: it fades out when a level loads, so the level's own music can take over,
/// and fades back in when the player returns to a menu. The button sounds work in every scene,
/// including the pause menu, and still play while the game is paused.
/// Button clicks play through this object, so a click sound is not cut off when its button loads a new scene.
/// </remarks>
/// <seealso cref="UIButtonSound"/>
public class MenuAudio : MonoBehaviour
{
    /// <summary>
    /// The MenuAudio currently playing, or null when no menu scene is open.
    /// </summary>
    public static MenuAudio Instance { get; private set; }

    /// <summary>
    /// Looping music for the menu screens.
    /// </summary>
    [Header("Music")]
    public AudioClip menuMusic;
    /// <summary>
    /// Music volume from 0 (silent) to 1 (full volume).
    /// </summary>
    [Range(0f, 1f)]
    public float musicVolume = 0.6f;
    /// <summary>
    /// Seconds for the music to fade in when the menu first opens.
    /// </summary>
    public float fadeInTime = 1f;
    /// <summary>
    /// Seconds for the music to fade out when a level loads.
    /// </summary>
    public float fadeOutTime = 0.5f;

    /// <summary>
    /// Sound played when the mouse moves onto a button, or the keyboard moves to it.
    /// </summary>
    [Header("Button sounds")]
    public AudioClip hoverSfx;
    /// <summary>
    /// Sound played when a button is clicked or pressed with Enter.
    /// </summary>
    public AudioClip clickSfx;
    /// <summary>
    /// Button sound volume from 0 (silent) to 1 (full volume).
    /// </summary>
    [Range(0f, 1f)]
    public float sfxVolume = 0.8f;

    /// <summary>
    /// Exact names of the scenes that count as menus. The music keeps playing while moving between these.
    /// </summary>
    [Header("Menu scenes")]
    [Tooltip("Exact scene names, as shown in the Project window. The music keeps playing between these scenes.")]
    public string[] menuScenes = { "MainMenu", "LevelSelect" };

    /// <summary>
    /// Audio source that loops the menu music.
    /// </summary>
    AudioSource musicSource;
    /// <summary>
    /// Audio source used for one-shot button sounds.
    /// </summary>
    AudioSource sfxSource;
    /// <summary>
    /// The music fade currently running, if any, so a new fade can replace it.
    /// </summary>
    Coroutine fade;

    /// <summary>
    /// Keeps only one MenuAudio alive, creates the two audio sources, and listens for scene changes.
    /// The copy in the main menu scene removes itself when the player returns to the menu, because the
    /// first MenuAudio is still alive and handles the music.
    /// </summary>
    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.clip = menuMusic;
        musicSource.loop = true;
        musicSource.playOnAwake = false;
        musicSource.volume = 0f;

        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.playOnAwake = false;
        // keep button sounds working if the pause menu pauses all audio
        sfxSource.ignoreListenerPause = true;

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    /// <summary>
    /// Starts the menu music when the game opens on a menu scene.
    /// </summary>
    void Start()
    {
        if (Instance != this)
            return;

        if (IsMenuScene(SceneManager.GetActiveScene().name))
            MusicIn();
    }

    /// <summary>
    /// Stops listening for scene changes and clears Instance when this object is removed.
    /// </summary>
    void OnDestroy()
    {
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            Instance = null;
        }
    }

    /// <summary>
    /// Plays the hover sound once.
    /// </summary>
    public void PlayHover()
    {
        if (hoverSfx != null)
            sfxSource.PlayOneShot(hoverSfx, sfxVolume);
    }

    /// <summary>
    /// Plays the click sound once.
    /// </summary>
    public void PlayClick()
    {
        if (clickSfx != null)
            sfxSource.PlayOneShot(clickSfx, sfxVolume);
    }

    /// <summary>
    /// Fades the menu music in when a menu scene loads, and out when any other scene loads.
    /// </summary>
    /// <param name="scene">The scene that just loaded.</param>
    /// <param name="mode">How the scene was loaded.</param>
    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (IsMenuScene(scene.name))
            MusicIn();
        else
            MusicOut();
    }

    /// <summary>
    /// Whether the named scene is listed in menuScenes.
    /// </summary>
    /// <param name="sceneName">Scene name to check.</param>
    /// <returns>True for a menu scene.</returns>
    bool IsMenuScene(string sceneName)
    {
        return System.Array.IndexOf(menuScenes, sceneName) >= 0;
    }

    /// <summary>
    /// Starts the menu music if it is not already playing, and fades it up to musicVolume.
    /// </summary>
    void MusicIn()
    {
        if (menuMusic == null)
            return;

        if (!musicSource.isPlaying)
        {
            musicSource.volume = 0f;
            musicSource.Play();
        }

        StartFade(FadeMusic(musicVolume, fadeInTime, false));
    }

    /// <summary>
    /// Fades the menu music out and stops it.
    /// </summary>
    void MusicOut()
    {
        if (musicSource.isPlaying)
            StartFade(FadeMusic(0f, fadeOutTime, true));
    }

    /// <summary>
    /// Replaces any running music fade with a new one.
    /// </summary>
    /// <param name="routine">The fade to run.</param>
    void StartFade(IEnumerator routine)
    {
        if (fade != null)
            StopCoroutine(fade);

        fade = StartCoroutine(routine);
    }

    /// <summary>
    /// Changes the music volume smoothly. Uses unscaled time so it still works if the game was paused
    /// (time scale 0) when the player returned to the menu.
    /// </summary>
    /// <param name="target">Volume to end at.</param>
    /// <param name="duration">Seconds the fade takes.</param>
    /// <param name="stopAtEnd">Whether to stop the music once the fade finishes.</param>
    /// <returns>Coroutine iterator.</returns>
    IEnumerator FadeMusic(float target, float duration, bool stopAtEnd)
    {
        float start = musicSource.volume;
        float t = 0f;

        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            musicSource.volume = Mathf.Lerp(start, target, t / duration);
            yield return null;
        }

        musicSource.volume = target;

        if (stopAtEnd)
            musicSource.Stop();

        fade = null;
    }
}