using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Saves the highest level the player has unlocked, so completed levels are remembered between sessions.
/// </summary>
/// <remarks> Stored with PlayerPrefs. MainMenu reads it to lock level buttons, and LevelExitTerminal calls CompleteCurrentLevel</remarks>
/// <seealso cref="MainMenu"/>
public static class LevelProgress
{

    //Save highest unlocked level under this name
    /// <summary>PlayerPrefs key storing the highest unlocked level.</summary>
    private const string highestLevel = "HighestUnlockedLevel";

    /// <summary>
    /// Checks whether a level can be played or not. Level 1 remains unlocked, and later levels unlock when the one before is completed.
    /// </summary>
    /// <param name="levelNumber">Level number to check, starting at 1.</param>
    /// <returns>True if the level is unlocked.</returns>
    public static bool IsUnlocked(int levelNumber){


        return levelNumber <= PlayerPrefs.GetInt(highestLevel, 1);

    }

    /// <summary>
    /// Marks the current level as completed, unlocking the next level.
    /// </summary>
    public static void CompleteCurrentLevel()
    {

        string sceneName = SceneManager.GetActiveScene().name;

        //Remove prefix on name
        if (int.TryParse(sceneName.Replace("Level_", ""), out int levelNumber))
        {

            //Keep higher number so replaying an older level doesnt lock later ones again
            PlayerPrefs.SetInt(highestLevel, Mathf.Max(PlayerPrefs.GetInt(highestLevel, 1), levelNumber + 1));

        }
    }

    /// <summary>
    /// Unlocks every level, for testing with the developer shortcut.
    /// </summary>
    /// <param name="levelCount">Total number of levels in the game.</param>
    public static void UnlockAllLevels(int levelCount)
    {

        PlayerPrefs.SetInt(highestLevel, levelCount);

    }


    /// <summary>
    /// Clears saved progress.
    /// </summary>
    public static void ResetProgress()
    {

        PlayerPrefs.DeleteKey(highestLevel);

    }
}
