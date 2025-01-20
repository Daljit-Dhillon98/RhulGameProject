using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FadeImage : MonoBehaviour
{
    public float fadeDuration = 1f; // Configurable in the Inspector

    private CanvasGroup canvasGroup;
    private bool isFadingIn = true; // Start with fading in

    private void Awake()
    {
        // Automatically get the CanvasGroup component on the GameObject
        canvasGroup = GetComponent<CanvasGroup>();

        if (canvasGroup == null)
        {
            Debug.LogError("CanvasGroup component is missing on this GameObject.");
            enabled = false;
        }
        else
        {
            canvasGroup.alpha = 0f; // Start fully transparent
        }
    }

    private void Update()
    {
        if (fadeDuration <= 0f)
        {
            Debug.LogWarning("Fade duration must be greater than 0. Setting default duration of 1 second.");
            fadeDuration = 1f;
        }

        // Calculate the fade step
        float fadeStep = Time.deltaTime / fadeDuration;

        // Perform fade in and out
        if (isFadingIn)
        {
            canvasGroup.alpha += fadeStep;
            if (canvasGroup.alpha >= 1f)
            {
                canvasGroup.alpha = 1f;
                isFadingIn = false; // Switch to fade out
            }
        }
        else
        {
            canvasGroup.alpha -= fadeStep;
            if (canvasGroup.alpha <= 0f)
            {
                canvasGroup.alpha = 0f;
                isFadingIn = true; // Switch to fade in
            }
        }
    }
}


