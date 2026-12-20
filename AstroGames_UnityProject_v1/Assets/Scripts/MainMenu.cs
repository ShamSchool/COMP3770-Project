using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Displays the main, level-selection and settings panels and creates buttons for numbered level scenes.
/// </summary>
/// <remarks>
/// Creates LevelButton instances from a prefab and enables buttons for available scenes.
/// </remarks>
/// <seealso cref="LevelButton"/>
/// <seealso cref="MovingBackground"/>
/// <seealso cref="MovingProps"/>
/// <seealso cref="LevelProgress"/>
public class MainMenu: MonoBehaviour
{

    /// <summary>
    /// Number of level-selection buttons to create, including unavailable levels.
    /// </summary>
    private int levelCount = 6;
    /// <summary>
    /// Prefix combined with each level number to form a scene name.
    /// </summary>
    private string prefix = "Level_";

    /// <summary>
    /// Root panel shown on the main menu screen.
    /// </summary>
    [Header("Panels")]
    [SerializeField] private GameObject mainPanel;
    /// <summary>
    /// Root panel containing the level selector.
    /// </summary>
    [SerializeField] private GameObject selectLevelPanel;

    /// <summary>
    /// Panel containing game settings.
    /// </summary>
    [SerializeField] private GameObject settingsPanel;

    /// <summary>
    /// Confirmation box shown before progress is reset.
    /// </summary>
    [SerializeField] private GameObject confirmResetPanel;

    /// <summary>
    /// Parent Transform into which level-button instances are created.
    /// </summary>
    [Header("Buttons")]
    [SerializeField] private Transform levelButtonGrid;
    /// <summary>
    /// Prefab providing a LevelButton and its referenced UI controls.
    /// </summary>
    [SerializeField] private LevelButton levelButtonPrefab;

    /// <summary>
    /// Level preview sprites, indexed by level number minus one.
    /// </summary>
    [Header("Previews")]
    [SerializeField] private Sprite[] levelPreviews;
    /// <summary>
    /// Fallback image for levels without an assigned preview.
    /// </summary>
    [SerializeField] private Sprite placeholderPreview;

    /// <summary>
    /// Creates the level buttons and initially shows the main panel.
    /// </summary>
    private void Start()
    {

        CreateLevelButtons();
        BackButton();

    }

    /// <summary>
    /// Checks for input shortcut to unlock every level (Ctrl + Shift + U).
    /// </summary>
    private void Update()
    {
        
        if (Keyboard.current.ctrlKey.isPressed && Keyboard.current.shiftKey.isPressed && Keyboard.current.uKey.wasPressedThisFrame)
        {

            UnlockAllLevels();

        }

    }

    /// <summary>
    /// Creates numbered level buttons, assigns previews, and disables buttons for scenes that cannot be loaded or if the previous level isn't completed.
    /// </summary>
    /// <seealso cref="LevelButton.LoadLevel"/>
    private void CreateLevelButtons()
    {

        for(int i = 1; i <= levelCount; i++)
        {

            string sceneName = prefix + i;

            //Create button and set number
            LevelButton levelButton = Instantiate(levelButtonPrefab, levelButtonGrid);
            levelButton.number.text = i.ToString();


            //Use assigned image or placeholder if none is assigned
            Sprite previewSprite = i - 1 < levelPreviews.Length ? levelPreviews[i - 1] : null;
            levelButton.preview.sprite = previewSprite != null ? previewSprite : placeholderPreview;

            //Unavailable if the scene is missing or the previous level isn't completed yet
            bool levelAvailable = Application.CanStreamedLevelBeLoaded(sceneName) && LevelProgress.IsUnlocked(i);
            levelButton.button.interactable = levelAvailable;

            //Darken image for unavailable levels
            levelButton.preview.color = levelAvailable ? Color.white : Color.gray;

            //Load Level
            levelButton.sceneName = sceneName;
            levelButton.button.onClick.AddListener(levelButton.LoadLevel);

        }

    }

    /// <summary>
    /// Remove the old level buttons and create them again
    /// </summary>
    private void RefreshButtons()
    {

        foreach (Transform b in levelButtonGrid)
        {

            Destroy(b.gameObject);

        }

        CreateLevelButtons();

    }

    /// <summary>
    /// Unlock every level and update buttons after shortcut is entered
    /// </summary>
    private void UnlockAllLevels()
    {

        LevelProgress.UnlockAllLevels(levelCount);
        RefreshButtons();

    }

    /// <summary>
    /// Hides the main panel and shows the level-selection panel.
    /// </summary>
    public void PlayButton()
    {

        mainPanel.SetActive(false);
        selectLevelPanel.SetActive(true);

    }

    /// <summary>
    /// Hides the level-selection and settings panel and shows the main panel.
    /// </summary>
    public void BackButton()
    {

        mainPanel.SetActive(true);
        selectLevelPanel.SetActive(false);
        settingsPanel.SetActive(false);
        confirmResetPanel.SetActive(false);

    }

    /// <summary>
    /// Open the settings panel on top of the main menu.
    /// </summary>
    public void SettingsButton()
    {

        settingsPanel.SetActive(true);
        confirmResetPanel.SetActive(false);

    }

    /// <summary>
    /// Closes the settings panel.
    /// </summary>
    public void CloseSettingsButton()
    {

        settingsPanel.SetActive(false);
        confirmResetPanel.SetActive(false);

    }

    /// <summary>
    /// Shows the confirmation box before resetting progress.
    /// </summary>
    public void ResetProgressButton()
    {

        confirmResetPanel.SetActive(true);

    }

    /// <summary>
    /// Resets saved progress, then closes the confirmation box.
    /// </summary>
    public void ConfirmResetButton()
    {

        LevelProgress.ResetProgress();
        RefreshButtons();
        confirmResetPanel.SetActive(false);

    }

    /// <summary>
    /// Closes the confirmation box without resetting progress.
    /// </summary>
    public void CancelResetButton()
    {

        confirmResetPanel.SetActive(false);

    }

    /// <summary>
    /// Requests application exit through Unity Application.Quit.
    /// </summary>
    public void QuitButton()
    {

        Application.Quit();

    }

}
