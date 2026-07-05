using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// DROP ZONE Intro Controller
/// SMILEY STUDIOS - Cinematic intro sequence with text and imagery
/// </summary>
public class IntroController : MonoBehaviour
{
    [Header("UI Elements")]
    public CanvasGroup introCanvasGroup;  // Main canvas for fade
    public TextMeshProUGUI introText;     // Narrative text
    public Image backgroundImage;        // Background scene
    public Button skipButton;            // Skip intro button
    public CanvasGroup skipButtonGroup;  // Fade skip button

    [Header("Timing")]
    public float fadeDuration = 1f;
    public float textDisplayDuration = 4f;
    public float sceneDuration = 3f;
    public string nextScene = "MainMenu";

    [Header("Intro Sequence")]
    public IntroStep[] introSteps = new IntroStep[]
    {
        new IntroStep { text = "YEAR 2084", duration = 3f },
        new IntroStep { text = "THE WORLD IS DIVIDED", duration = 3f },
        new IntroStep { text = "RESOURCES ARE SCARCE", duration = 3f },
        new IntroStep { text = "ONLY THE STRONGEST SURVIVE", duration = 3f },
        new IntroStep { text = "WELCOME TO THE DROP ZONE", duration = 4f },
    };

    private bool skipped = false;

    [System.Serializable]
    public class IntroStep
    {
        public string text;
        public float duration;
    }

    void Start()
    {
        if (skipButton != null)
            skipButton.onClick.AddListener(SkipIntro);

        StartCoroutine(PlayIntroSequence());
    }

    IEnumerator PlayIntroSequence()
    {
        // Fade in intro
        yield return StartCoroutine(FadeCanvasGroup(introCanvasGroup, 0f, 1f, fadeDuration));
        yield return new WaitForSeconds(0.5f);

        // Play each intro step
        foreach (var step in introSteps)
        {
            if (skipped) break;

            // Fade in text
            if (introText != null)
            {
                introText.text = step.text;
                yield return StartCoroutine(FadeCanvasGroup(introText.GetComponent<CanvasGroup>(), 0f, 1f, fadeDuration * 0.5f));
            }

            // Display text
            yield return new WaitForSeconds(step.duration);

            // Fade out text
            if (introText != null)
                yield return StartCoroutine(FadeCanvasGroup(introText.GetComponent<CanvasGroup>(), 1f, 0f, fadeDuration * 0.5f));
        }

        if (!skipped)
        {
            // Final fade to main menu
            yield return new WaitForSeconds(1f);
            yield return StartCoroutine(FadeCanvasGroup(introCanvasGroup, 1f, 0f, fadeDuration));
        }

        // Load main menu
        SceneManager.LoadScene(nextScene);
    }

    void SkipIntro()
    {
        skipped = true;
        StopAllCoroutines();
        SceneManager.LoadScene(nextScene);
    }

    IEnumerator FadeCanvasGroup(CanvasGroup canvasGroup, float startAlpha, float endAlpha, float duration)
    {
        if (canvasGroup == null) yield break;

        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(startAlpha, endAlpha, elapsed / duration);
            yield return null;
        }
        canvasGroup.alpha = endAlpha;
    }
}
