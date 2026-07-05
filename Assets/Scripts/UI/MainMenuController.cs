using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

/// <summary>
/// DROP ZONE Main Menu Controller
/// SMILEY STUDIOS - Main menu UI and navigation
/// </summary>
public class MainMenuController : MonoBehaviour
{
    [Header("UI Buttons")]
    public Button playButton;
    public Button settingsButton;
    public Button creditsButton;
    public Button exitButton;

    [Header("UI Panels")]
    public GameObject mainMenuPanel;
    public GameObject settingsPanel;
    public GameObject creditsPanel;

    [Header("Settings")]
    public Slider volumeSlider;
    public TextMeshProUGUI versionText;
    public string gameVersion = "v1.0.0 - ALPHA";

    [Header("Branding")]
    public TextMeshProUGUI studioText;
    public TextMeshProUGUI gameTitle;

    [Header("Scene")]
    public string gameplayScene = "GameScene";

    void Start()
    {
        // Set branding
        if (studioText != null) studioText.text = "SMILEY STUDIOS";
        if (gameTitle != null) gameTitle.text = "DROP ZONE";
        if (versionText != null) versionText.text = gameVersion;

        // Setup button listeners
        if (playButton != null) playButton.onClick.AddListener(PlayGame);
        if (settingsButton != null) settingsButton.onClick.AddListener(OpenSettings);
        if (creditsButton != null) creditsButton.onClick.AddListener(OpenCredits);
        if (exitButton != null) exitButton.onClick.AddListener(ExitGame);

        // Setup volume slider
        if (volumeSlider != null)
            volumeSlider.onValueChanged.AddListener(SetVolume);

        // Show main menu, hide others
        ShowPanel(mainMenuPanel);
    }

    void PlayGame()
    {
        Debug.Log("[DROP ZONE] Loading gameplay scene...");
        SceneManager.LoadScene(gameplayScene);
    }

    void OpenSettings()
    {
        Debug.Log("[DROP ZONE] Opening settings...");
        ShowPanel(settingsPanel);
    }

    void OpenCredits()
    {
        Debug.Log("[DROP ZONE] Opening credits...");
        ShowPanel(creditsPanel);
    }

    void ExitGame()
    {
        Debug.Log("[DROP ZONE] Exiting game...");
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }

    void ShowPanel(GameObject panel)
    {
        // Hide all panels
        if (mainMenuPanel != null) mainMenuPanel.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(false);
        if (creditsPanel != null) creditsPanel.SetActive(false);

        // Show selected panel
        if (panel != null) panel.SetActive(true);
    }

    void SetVolume(float value)
    {
        AudioListener.volume = value;
        Debug.Log($"[DROP ZONE] Volume set to {value * 100}%");
    }
}
