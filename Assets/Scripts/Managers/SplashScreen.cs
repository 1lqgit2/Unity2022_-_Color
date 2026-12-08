using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;
using DG.Tweening;

public class SplashScreen : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Image progressBar;
    [SerializeField] private Text progressText;
    [SerializeField] private CanvasGroup canvasGroup;

    [Header("Settings")]
    [SerializeField] private float splashDuration = 3f;
    [SerializeField] private string gameSceneName = "Game";
    [SerializeField] private float fadeDuration = 0.5f;

    private void Start()
    {
        // Reset progress bar
        if (progressBar != null)
            progressBar.fillAmount = 0f;
        if (progressText != null)
            progressText.text = "0%";

        // Start splash screen sequence
        StartCoroutine(SplashScreenSequence());
    }

    private IEnumerator SplashScreenSequence()
    {
        // Fade in
        if (canvasGroup != null)
        {
            canvasGroup.alpha = 0f;
            canvasGroup.DOFade(1f, fadeDuration);
        }

        float elapsedTime = 0f;
        float startTime = Time.time;

        // Update progress bar
        while (elapsedTime < splashDuration)
        {
            elapsedTime = Time.time - startTime;
            float progress = Mathf.Clamp01(elapsedTime / splashDuration);

            // Update progress bar
            if (progressBar != null)
            {
                progressBar.fillAmount = progress;
            }

            // Update progress text
            if (progressText != null)
            {
                progressText.text = $"{Mathf.RoundToInt(progress * 100)}%";
            }

            yield return null;
        }

        // Ensure progress bar is full
        if (progressBar != null)
            progressBar.fillAmount = 1f;
        if (progressText != null)
            progressText.text = "100%";

        // Fade out
        if (canvasGroup != null)
        {
            yield return canvasGroup.DOFade(0f, fadeDuration).WaitForCompletion();
        }

        // Load game scene
        SceneManager.LoadScene(gameSceneName);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
