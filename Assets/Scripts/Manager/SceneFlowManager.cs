using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// DROP ZONE Scene Flow Manager
/// SMILEY STUDIOS - Manages overall scene transitions
/// Singleton pattern for cross-scene management
/// </summary>
public class SceneFlowManager : MonoBehaviour
{
    public static SceneFlowManager Instance { get; private set; }

    [Header("Scene Names")]
    public string splashScene = "Splash";
    public string loadingScene = "Loading";
    public string introScene = "Intro";
    public string menuScene = "MainMenu";
    public string gameplayScene = "GameScene";

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    /// <summary>
    /// Load a scene with optional loading screen
    /// </summary>
    public void LoadScene(string sceneName, bool showLoading = true)
    {
        if (showLoading && sceneName != loadingScene)
        {
            SceneManager.LoadScene(loadingScene);
            // After loading scene loads, it will load the target scene
        }
        else
        {
            SceneManager.LoadScene(sceneName);
        }
    }

    /// <summary>
    /// Start the game flow from splash
    /// </summary>
    public void StartGameFlow()
    {
        SceneManager.LoadScene(splashScene);
    }

    /// <summary>
    /// Jump to main menu
    /// </summary>
    public void GoToMainMenu()
    {
        SceneManager.LoadScene(menuScene);
    }

    /// <summary>
    /// Start gameplay
    /// </summary>
    public void StartGameplay()
    {
        SceneManager.LoadScene(gameplayScene);
    }

    /// <summary>
    /// Return to main menu from gameplay
    /// </summary>
    public void ReturnToMenu()
    {
        Time.timeScale = 1f; // Unpause if paused
        SceneManager.LoadScene(menuScene);
    }
}
