using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class TextFadeIn : MonoBehaviour
{
    public float fadeDuration = 2f;  // Duration of the fade-in effect

    private TextMeshProUGUI textComponent;
    private Color originalColor;

    void Start()
    {
        // Get the TextMeshPro component and set its initial alpha to 0 (fully transparent)
        textComponent = GetComponent<TextMeshProUGUI>();
        originalColor = textComponent.color;
        originalColor.a = 0;
        textComponent.color = originalColor;

        // Start the fade-in effect
        StartCoroutine(FadeInText());
    }

    private IEnumerator FadeInText()
    {
        float elapsedTime = 0f;

        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;
            float alpha = Mathf.Clamp01(elapsedTime / fadeDuration);

            // Set the alpha value of the text color
            textComponent.color = new Color(originalColor.r, originalColor.g, originalColor.b, alpha);

            yield return null;  // Wait until the next frame
        }

        // Ensure the text is fully opaque after fading in
        textComponent.color = new Color(originalColor.r, originalColor.g, originalColor.b, 1f);
    }
}
