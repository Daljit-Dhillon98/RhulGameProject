using System.Collections;
using TMPro;
using UnityEngine;

public class TypewriterEffect : MonoBehaviour
{
    public TextMeshProUGUI textMeshPro;
    public float typingSpeed = 0.05f; // Time delay between each character
    private string fullText;

    private void Awake()
    {
        // Store the full text initially
        if (textMeshPro != null)
        {
            fullText = textMeshPro.text;
            textMeshPro.text = ""; // Start with an empty text
        }
    }

    public IEnumerator PlayTypewriterEffect()
    {
        if (textMeshPro == null || string.IsNullOrEmpty(fullText))
        {
            Debug.LogError("TextMeshPro component or text content is missing.");
            yield break;
        }

        textMeshPro.text = ""; // Clear the text before starting
        foreach (char c in fullText)
        {
            // Check for mouse input to skip the effect
            if (Input.GetMouseButton(0))
            {
                textMeshPro.text = fullText; // Immediately display the full text
                yield break; // Exit the coroutine early
            }

            textMeshPro.text += c; // Append each character
            yield return new WaitForSeconds(typingSpeed); // Wait before adding the next
        }

        yield return new WaitForSeconds(0.5f); // Optional delay after typing finishes
    }

}
