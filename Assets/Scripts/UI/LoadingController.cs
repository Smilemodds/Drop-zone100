using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

/// <summary>
/// DROP ZONE Loading Screen Controller
/// Handles async scene loading, progress visualization, and smooth UI animations
/// Studio: SMILEY STUDIOS
/// </summary>
public class LoadingController : MonoBehaviour
{
    [Header("UI Bindings")]
    public Image gameIcon;              // Assign DROP ZONE icon (Image 1)
    public Image circularProgressRing;  // Radial fill for progress
    public TextMeshProUGUI percentText;
    public TextMeshProUGUI phaseText;
    public TextMeshProUGUI studioText;
    public TextMeshProUGUI gameTitle;
    public CanvasGroup fadingCanvasGroup; // Optional: for fade-out transition

    [Header("Animation & Timing")]
    public float progressSmoothSpeed = 3f;
    public float phaseChangeInterval = 3f;
    public string targetScene = "GameScene";

    private float displayedProgress = 0f;
    private float targetProgress = 0f;
    private AsyncOperation sceneLoader;
    private float phaseChangeTimer = 0f;
    private int currentPhaseIndex = 0;
    private string[] loadingPhases = new string[]
    {
        "Initializing DROP ZONE...",
        "Downloading assets...",
        "Preparing shaders...",
        "Warming up textures...",
        "Finalizing deployment..."
    };

    void Start()
    {
        // Set branding
        studioText.text = "SMILEY STUDIOS Presents";
        gameTitle.text = "DROP ZONE";
        phaseText.text = loadingPhases[0];

        // Start loading
        StartCoroutine(InitializeAndLoadGame());
    }

    void Update()
    {
        // Smooth progress ring animation
        displayedProgress = Mathf.MoveTowards(displayedProgress, targetProgress, Time.deltaTime * progressSmoothSpeed);
        if (circularProgressRing != null)
            circularProgressRing.fillAmount = displayedProgress;

        if (percentText != null)
            percentText.text = Mathf.RoundToInt(displayedProgress * 100f) + "%";

        // Rotate phase text
        phaseChangeTimer += Time.deltaTime;
        if (phaseChangeTimer >= phaseChangeInterval && displayedProgress < 0.95f)
        {
            phaseChangeTimer = 0f;
            currentPhaseIndex = (currentPhaseIndex + 1) % loadingPhases.Length;
            if (phaseText != null)
                phaseText.text = loadingPhases[currentPhaseIndex];
        }
    }

    IEnumerator InitializeAndLoadGame()
    {
        // Warm up shaders (platform-dependent)
        yield return StartCoroutine(WarmupShaders());

        // Begin async scene load without activation
        sceneLoader = SceneManager.LoadSceneAsync(targetScene);
        sceneLoader.allowSceneActivation = false;

        // Monitor loading progress
        while (!sceneLoader.isDone)
        {
            // loader.progress goes from 0 to 0.9 when loaded
            float rawProgress = Mathf.Clamp01(sceneLoader.progress / 0.9f);
            targetProgress = rawProgress;

            // When fully loaded, play finish sequence
            if (displayedProgress >= 0.99f && sceneLoader.progress >= 0.89f)
            {
                phaseText.text = "DEPLOYING...";
                yield return StartCoroutine(PlayCompletionSequence());
                sceneLoader.allowSceneActivation = true;
            }

            yield return null;
        }
    }

    IEnumerator WarmupShaders()
    {
        // Optional shader warmup (call platform-specific if available)
        // Shader.WarmupAllShaders(); // Uncomment if needed, but may add latency
        yield return null;
    }

    IEnumerator PlayCompletionSequence()
    {
        // Icon glow pulse + ring flash
        if (circularProgressRing != null)
        {
            Color originalColor = circularProgressRing.color;
            Color glowColor = new Color(1f, 0.84f, 0.42f, 1f); // Golden glow
            float duration = 0.5f;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                circularProgressRing.color = Color.Lerp(originalColor, glowColor, Mathf.SmoothStep(0f, 1f, elapsed / duration));
                yield return null;
            }
        }

        // Optional: scale icon
        if (gameIcon != null)
        {
            RectTransform iconRect = gameIcon.GetComponent<RectTransform>();
            Vector3 originalScale = iconRect.localScale;
            Vector3 targetScale = originalScale * 1.05f;
            float duration = 0.3f;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                iconRect.localScale = Vector3.Lerp(originalScale, targetScale, Mathf.SmoothStep(0f, 1f, elapsed / duration));
                yield return null;
            }

            iconRect.localScale = originalScale;
        }

        yield return new WaitForSeconds(0.2f);
    }
}
