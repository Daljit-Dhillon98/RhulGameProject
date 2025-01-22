using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class TextFadeInOut : MonoBehaviour
{
    public float fadeDuration = 2f;  // Duration for each fade (in and out)
    private TextMeshProUGUI textComponent;
    private Color originalColor;

    private void Start()
    {
        // Get the TextMeshPro component and set its initial alpha to 0 (fully transparent)
        textComponent = GetComponent<TextMeshProUGUI>();
        originalColor = textComponent.color;
        originalColor.a = 0;
        textComponent.color = originalColor;

        // Start the repeated fade-in and fade-out effect
        StartCoroutine(FadeInOutLoop());
    }

    private IEnumerator FadeInOutLoop()
    {
        while (true)
        {
            // Fade In
            yield return StartCoroutine(FadeText(0f, 1f));

            // Fade Out
            yield return StartCoroutine(FadeText(1f, 0f));
        }
    }

    private IEnumerator FadeText(float startAlpha, float endAlpha)
    {
        float elapsedTime = 0f;

        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;
            float alpha = Mathf.Lerp(startAlpha, endAlpha, elapsedTime / fadeDuration);

            // Set the alpha value of the text color
            textComponent.color = new Color(originalColor.r, originalColor.g, originalColor.b, alpha);

            yield return null;  // Wait until the next frame
        }

        // Ensure the text reaches the final alpha
        textComponent.color = new Color(originalColor.r, originalColor.g, originalColor.b, endAlpha);
    }
}
