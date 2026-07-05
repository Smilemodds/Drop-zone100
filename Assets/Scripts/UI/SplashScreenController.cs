using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// DROP ZONE Splash Screen Controller
/// SMILEY STUDIOS - Animated splash with fade-in/fade-out
/// </summary>
public class SplashScreenController : MonoBehaviour
{
    [Header("Splash Settings")]
    public Image splashImage;          // SMILEY STUDIOS logo
    public float displayDuration = 2f; // How long to show splash
    public float fadeDuration = 0.5f;  // Fade-in/out duration
    public string nextScene = "Loading";

    void Start()
    {
        StartCoroutine(PlaySplashSequence());
    }

    IEnumerator PlaySplashSequence()
    {
        // Fade in splash
        yield return StartCoroutine(FadeImage(splashImage, 0f, 1f, fadeDuration));
        
        // Display splash
        yield return new WaitForSeconds(displayDuration);
        
        // Fade out splash
        yield return StartCoroutine(FadeImage(splashImage, 1f, 0f, fadeDuration));
        
        // Load next scene
        SceneManager.LoadScene(nextScene);
    }

    IEnumerator FadeImage(Image image, float startAlpha, float endAlpha, float duration)
    {
        float elapsed = 0f;
        Color color = image.color;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            color.a = Mathf.Lerp(startAlpha, endAlpha, elapsed / duration);
            image.color = color;
            yield return null;
        }

        color.a = endAlpha;
        image.color = color;
    }
}
