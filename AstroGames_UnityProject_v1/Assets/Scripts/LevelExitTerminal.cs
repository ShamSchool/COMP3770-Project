using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

/// <summary>
/// Lets a nearby player press F to finish the level and load the next one.
/// </summary>
/// <remarks>
/// Uses a 2D trigger and the Player tag, like CheckpointTerminal. The next scene is found by adding 1 to the
/// number at the end of the current scene name (Level_1 loads Level_2). If there is no next level in the
/// Build Settings, the main menu is loaded instead.
/// </remarks>
/// <seealso cref="CheckpointTerminal"/>
/// <seealso cref="MainMenu"/>
public class LevelExitTerminal : MonoBehaviour
{
    /// <summary>
    /// Optional scene to load instead of the next numbered level. Leave empty to use Level_(n+1).
    /// </summary>
    [Header("Next Level")]
    [SerializeField] private string nextSceneOverride = "";

    /// <summary>
    /// Scene loaded when there is no next level, such as after the last level.
    /// </summary>
    [SerializeField] private string mainMenuScene = "Main_Menu";

    /// <summary>
    /// Prefix shared by all level scene names, matching MainMenu.
    /// </summary>
    [SerializeField] private string levelPrefix = "Level_";

    /// <summary>
    /// Optional UI object displaying the interaction prompt.
    /// </summary>
    [Header("Interaction Prompt")]
    [SerializeField] private GameObject interactionPrompt;

    /// <summary>
    /// Optional text label displaying the prompt.
    /// </summary>
    [SerializeField] private TMP_Text promptText;

    /// <summary>
    /// Whether a Player-tagged collider is inside the terminal trigger.
    /// </summary>
    private bool playerInRange = false;

    /// <summary>
    /// Whether the next level is already loading, so F cannot trigger it twice.
    /// </summary>
    private bool loading = false;

    /// <summary>
    /// Hides the interaction prompt when assigned.
    /// </summary>
    private void Start()
    {
        if (interactionPrompt != null)
        {
            interactionPrompt.SetActive(false);
        }
    }

    /// <summary>
    /// Loads the next level when the nearby player presses F and the game is not paused.
    /// </summary>
    private void Update()
    {
        if (playerInRange && !loading && !PauseMenu.paused && Input.GetKeyDown(KeyCode.F))
        {
            LoadNextLevel();
        }
    }

    /// <summary>
    /// Shows the prompt when the player enters the terminal trigger.
    /// </summary>
    /// <param name="other">Collider entering the trigger; only the Player tag is accepted.</param>
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
        {
            return;
        }

        playerInRange = true;

        if (interactionPrompt != null)
        {
            interactionPrompt.SetActive(true);
        }

        if (promptText != null)
        {
            promptText.text = "Press F to go to the next level";
        }
    }

    /// <summary>
    /// Hides the prompt when the player leaves the terminal trigger.
    /// </summary>
    /// <param name="other">Collider leaving the trigger; only the Player tag is accepted.</param>
    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
        {
            return;
        }

        playerInRange = false;

        if (interactionPrompt != null)
        {
            interactionPrompt.SetActive(false);
        }
    }

    /// <summary>
    /// Loads the override scene, the next numbered level, or the main menu if no next level exists.
    /// </summary>
    private void LoadNextLevel()
    {
        loading = true;
        Time.timeScale = 1;

        string sceneToLoad = !string.IsNullOrEmpty(nextSceneOverride)
            ? nextSceneOverride
            : GetNextLevelName();

        if (string.IsNullOrEmpty(sceneToLoad) || !Application.CanStreamedLevelBeLoaded(sceneToLoad))
        {
            Debug.Log("No next level found, returning to the main menu.");
            sceneToLoad = mainMenuScene;
        }

        LevelProgress.CompleteCurrentLevel();
        SceneManager.LoadScene(sceneToLoad);
    }

    /// <summary>
    /// Builds the next level's scene name from the current one, for example Level_1 to Level_2.
    /// </summary>
    /// <returns>The next level's scene name, or an empty string if the current scene is not a numbered level.</returns>
    private string GetNextLevelName()
    {
        string current = SceneManager.GetActiveScene().name;

        if (!current.StartsWith(levelPrefix))
        {
            return "";
        }

        if (int.TryParse(current.Substring(levelPrefix.Length), out int number))
        {
            return levelPrefix + (number + 1);
        }

        return "";
    }
}